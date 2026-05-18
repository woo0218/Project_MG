-- Read-only verification queries for Racing Web Platform MVP schema.
-- Run this in Supabase SQL Editor after 001_init.sql.
-- These queries do not modify schema or data.

-- 1. Public tables
select
  table_schema,
  table_name
from information_schema.tables
where table_schema = 'public'
  and table_name in ('profiles', 'race_records')
order by table_name;

-- 2. Generated columns
select
  table_name,
  column_name,
  generation_expression
from information_schema.columns
where table_schema = 'public'
  and table_name = 'race_records'
  and column_name in (
    'total_time_ms',
    'best_lap_ms',
    'best_sector1_ms',
    'best_sector2_ms',
    'best_sector3_ms'
  )
order by column_name;

-- 3. race_records policies. Expected: SELECT policies only.
select
  policyname,
  cmd
from pg_policies
where schemaname = 'public'
  and tablename = 'race_records'
order by policyname;

-- 4. profiles policies. Expected: SELECT, INSERT, UPDATE.
select
  policyname,
  cmd
from pg_policies
where schemaname = 'public'
  and tablename = 'profiles'
order by policyname;

-- 5. Leaderboard view exists.
select
  table_schema,
  table_name
from information_schema.views
where table_schema = 'public'
  and table_name = 'leaderboard_view';

-- 6. get_leaderboard RPC exists.
select
  n.nspname as schema_name,
  p.proname as function_name
from pg_proc p
join pg_namespace n on n.oid = p.pronamespace
where n.nspname = 'public'
  and p.proname = 'get_leaderboard';
