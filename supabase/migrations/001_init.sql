-- Racing Web Platform MVP initial schema
-- Run this in Supabase SQL Editor for project nmyfdolqxrjncxjlbqjq.
-- This migration creates schema objects only. It does not insert seed data.

create extension if not exists pgcrypto;

-- ---------------------------------------------------------------------------
-- Shared helpers
-- ---------------------------------------------------------------------------

create or replace function public.update_updated_at()
returns trigger
language plpgsql
as $$
begin
  new.updated_at = now();
  return new;
end;
$$;

-- ---------------------------------------------------------------------------
-- profiles
-- ---------------------------------------------------------------------------

create table if not exists public.profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  nickname text unique not null
    check (char_length(nickname) between 2 and 20),
  selected_car_color text not null default 'red'
    check (selected_car_color in (
      'red',
      'orange',
      'yellow',
      'green',
      'blue',
      'navy',
      'purple'
    )),
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now()
);

create index if not exists idx_profiles_nickname
  on public.profiles (nickname);

drop trigger if exists profiles_updated_at on public.profiles;

create trigger profiles_updated_at
  before update on public.profiles
  for each row execute function public.update_updated_at();

-- ---------------------------------------------------------------------------
-- race_records
-- ---------------------------------------------------------------------------

create table if not exists public.race_records (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references auth.users(id) on delete cascade,

  client_race_id text not null,
  unique (user_id, client_race_id),

  car_color text not null
    check (car_color in (
      'red',
      'orange',
      'yellow',
      'green',
      'blue',
      'navy',
      'purple'
    )),

  lap1_time_ms integer not null check (lap1_time_ms > 0),
  lap1_sector1_ms integer not null check (lap1_sector1_ms > 0),
  lap1_sector2_ms integer not null check (lap1_sector2_ms > 0),
  lap1_sector3_ms integer not null check (lap1_sector3_ms > 0),

  lap2_time_ms integer not null check (lap2_time_ms > 0),
  lap2_sector1_ms integer not null check (lap2_sector1_ms > 0),
  lap2_sector2_ms integer not null check (lap2_sector2_ms > 0),
  lap2_sector3_ms integer not null check (lap2_sector3_ms > 0),

  lap3_time_ms integer not null check (lap3_time_ms > 0),
  lap3_sector1_ms integer not null check (lap3_sector1_ms > 0),
  lap3_sector2_ms integer not null check (lap3_sector2_ms > 0),
  lap3_sector3_ms integer not null check (lap3_sector3_ms > 0),

  total_time_ms integer generated always as
    (lap1_time_ms + lap2_time_ms + lap3_time_ms) stored,

  best_lap_ms integer generated always as
    (least(lap1_time_ms, lap2_time_ms, lap3_time_ms)) stored,

  best_sector1_ms integer generated always as
    (least(lap1_sector1_ms, lap2_sector1_ms, lap3_sector1_ms)) stored,

  best_sector2_ms integer generated always as
    (least(lap1_sector2_ms, lap2_sector2_ms, lap3_sector2_ms)) stored,

  best_sector3_ms integer generated always as
    (least(lap1_sector3_ms, lap2_sector3_ms, lap3_sector3_ms)) stored,

  is_valid boolean not null default true,
  is_flagged boolean not null default false,
  client_version text,
  created_at timestamptz not null default now()
);

create index if not exists idx_race_records_leaderboard
  on public.race_records (total_time_ms asc, best_lap_ms asc, created_at asc)
  where is_valid = true and is_flagged = false;

create index if not exists idx_race_records_user_id
  on public.race_records (user_id, created_at desc);

-- ---------------------------------------------------------------------------
-- RLS
-- ---------------------------------------------------------------------------

alter table public.profiles enable row level security;
alter table public.race_records enable row level security;

drop policy if exists profiles_select_public on public.profiles;
drop policy if exists profiles_insert_own on public.profiles;
drop policy if exists profiles_update_own on public.profiles;

create policy profiles_select_public
  on public.profiles
  for select
  using (true);

create policy profiles_insert_own
  on public.profiles
  for insert
  to authenticated
  with check (auth.uid() = id);

create policy profiles_update_own
  on public.profiles
  for update
  to authenticated
  using (auth.uid() = id)
  with check (auth.uid() = id);

drop policy if exists race_records_select_valid on public.race_records;
drop policy if exists race_records_select_own on public.race_records;

create policy race_records_select_valid
  on public.race_records
  for select
  using (is_valid = true and is_flagged = false);

create policy race_records_select_own
  on public.race_records
  for select
  to authenticated
  using (auth.uid() = user_id);

-- Intentionally no race_records INSERT, UPDATE, or DELETE policies.
-- Race record inserts must go through /api/race/save using the service role key.

-- ---------------------------------------------------------------------------
-- leaderboard_view
-- ---------------------------------------------------------------------------

create or replace view public.leaderboard_view
with (security_invoker = true)
as
with best_per_user as (
  select distinct on (r.user_id)
    r.id,
    r.user_id,
    p.nickname,
    r.car_color,
    r.total_time_ms,
    r.lap1_time_ms,
    r.lap1_sector1_ms,
    r.lap1_sector2_ms,
    r.lap1_sector3_ms,
    r.lap2_time_ms,
    r.lap2_sector1_ms,
    r.lap2_sector2_ms,
    r.lap2_sector3_ms,
    r.lap3_time_ms,
    r.lap3_sector1_ms,
    r.lap3_sector2_ms,
    r.lap3_sector3_ms,
    r.best_lap_ms,
    r.best_sector1_ms,
    r.best_sector2_ms,
    r.best_sector3_ms,
    r.created_at
  from public.race_records r
  join public.profiles p on p.id = r.user_id
  where r.is_valid = true
    and r.is_flagged = false
  order by r.user_id,
           r.total_time_ms asc,
           r.best_lap_ms asc,
           r.created_at asc
)
select
  row_number() over (
    order by total_time_ms asc, best_lap_ms asc, created_at asc
  ) as rank,
  *
from best_per_user;

grant select on public.leaderboard_view to anon, authenticated;

-- ---------------------------------------------------------------------------
-- get_leaderboard RPC
-- ---------------------------------------------------------------------------

create or replace function public.get_leaderboard(p_limit integer default 20)
returns table (
  rank bigint,
  id uuid,
  user_id uuid,
  nickname text,
  car_color text,
  total_time_ms integer,
  lap1_time_ms integer,
  lap1_sector1_ms integer,
  lap1_sector2_ms integer,
  lap1_sector3_ms integer,
  lap2_time_ms integer,
  lap2_sector1_ms integer,
  lap2_sector2_ms integer,
  lap2_sector3_ms integer,
  lap3_time_ms integer,
  lap3_sector1_ms integer,
  lap3_sector2_ms integer,
  lap3_sector3_ms integer,
  best_lap_ms integer,
  best_sector1_ms integer,
  best_sector2_ms integer,
  best_sector3_ms integer,
  created_at timestamptz
)
language sql
stable
security invoker
as $$
  select
    rank,
    id,
    user_id,
    nickname,
    car_color,
    total_time_ms,
    lap1_time_ms,
    lap1_sector1_ms,
    lap1_sector2_ms,
    lap1_sector3_ms,
    lap2_time_ms,
    lap2_sector1_ms,
    lap2_sector2_ms,
    lap2_sector3_ms,
    lap3_time_ms,
    lap3_sector1_ms,
    lap3_sector2_ms,
    lap3_sector3_ms,
    best_lap_ms,
    best_sector1_ms,
    best_sector2_ms,
    best_sector3_ms,
    created_at
  from public.leaderboard_view
  order by total_time_ms asc, best_lap_ms asc, created_at asc
  limit least(greatest(coalesce(p_limit, 20), 1), 20);
$$;

grant execute on function public.get_leaderboard(integer) to anon, authenticated;
