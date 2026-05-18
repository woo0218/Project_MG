# Racing Web Platform MVP - Final Development Plan v4.1

작성일: 2026-05-15  
상태: 구현 준비용 최종 기획서  
목표: 이 문서를 기준으로 코딩을 시작한다.

## 1. Project Overview

Racing Web Platform MVP는 Unity WebGL 기반 3랩 타임어택 게임과 Next.js/Supabase 기반 웹 플랫폼을 결합한 데스크톱 전용 MVP다.

핵심 목표:

- 비로그인 사용자는 `/game`에서 Unity WebGL 레이스를 플레이할 수 있다.
- 비로그인 사용자는 기록 저장은 할 수 없다.
- 이메일/비밀번호로 회원가입 및 로그인할 수 있다.
- 로그인 사용자는 `/setup`에서 닉네임과 차량 색상을 설정해야 한다.
- 프로필이 완성된 로그인 사용자만 레이스 기록을 저장할 수 있다.
- 리더보드는 유저별 최고 기록 1개만 상위 20개까지 보여준다.
- `/profile`에서 내 기록 히스토리를 볼 수 있다.

## 2. Fixed MVP Scope

### Included

- Unity WebGL 3-lap time attack game embed
- Email/password auth
- Nickname and car color setup
- Race record save API
- Server-side record validation
- Duplicate race submission prevention
- Leaderboard top 20 with sector records
- Profile page with user race history

### Excluded

- Social login
- Board, comments, likes
- Admin pages
- Mobile support
- Multiplayer
- Real-time racing
- Anti-cheat beyond server validation

## 3. Core Stack

- Next.js 14 App Router
- TypeScript
- Tailwind CSS
- Supabase Auth
- Supabase PostgreSQL
- Supabase RLS
- Supabase service role client on server only
- Unity WebGL build embed
- Zod validation
- Vercel deployment target

## 4. Route Access Policy

| Route | Anonymous | Logged in without profile | Logged in with profile |
| --- | --- | --- | --- |
| `/` | Allowed | Allowed | Allowed |
| `/login` | Allowed | Redirect to `/setup` | Redirect to `/` |
| `/setup` | Redirect to `/login` | Allowed | Allowed |
| `/game` | Allowed, cannot save | Redirect to `/setup` | Allowed |
| `/leaderboard` | Allowed | Allowed | Allowed |
| `/profile` | Redirect to `/login` | Redirect to `/setup` | Allowed |

Middleware must enforce this policy.

Important distinction:

- Anonymous users may enter `/game`.
- Logged-in users without a completed profile must be redirected to `/setup` before entering `/game`.
- `/api/race/save` must independently enforce profile completion and return `PROFILE_REQUIRED` if profile data is missing.

## 5. Environment Variables

`.env.example` must include:

```txt
NEXT_PUBLIC_SUPABASE_URL=
NEXT_PUBLIC_SUPABASE_ANON_KEY=
SUPABASE_SERVICE_ROLE_KEY=

NEXT_PUBLIC_APP_ORIGIN=
NEXT_PUBLIC_UNITY_ORIGIN=
NEXT_PUBLIC_UNITY_BUILD_URL=
```

Meanings:

- `NEXT_PUBLIC_APP_ORIGIN`: current Next.js app origin.
- `NEXT_PUBLIC_UNITY_ORIGIN`: allowed `postMessage` origin for Unity WebGL build.
- `NEXT_PUBLIC_UNITY_BUILD_URL`: base URL where Unity WebGL build files are hosted.
- `SUPABASE_SERVICE_ROLE_KEY`: server-only. Never import or expose it in client code.

Expected Unity WebGL files under `NEXT_PUBLIC_UNITY_BUILD_URL`:

```txt
Build/game.loader.js
Build/game.data
Build/game.framework.js
Build/game.wasm
```

If `NEXT_PUBLIC_UNITY_BUILD_URL` is missing, `GameCanvas` must show:

```txt
Unity WebGL build URL is not configured.
```

The page must not crash.

## 6. Database Design

### 6.1 profiles

```sql
create table profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  nickname text unique not null
    check (char_length(nickname) between 2 and 20),
  selected_car_color text not null default 'red'
    check (selected_car_color in (
      'red','orange','yellow','green','blue','navy','purple'
    )),
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now()
);
```

Notes:

- DB validates nickname length only.
- Character rules are handled by the profile Server Action because Korean regex behavior can vary by PostgreSQL environment.
- Profile updates must only allow `nickname` and `selected_car_color`.

### 6.2 race_records

```sql
create table race_records (
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null references auth.users(id) on delete cascade,

  client_race_id text not null,
  unique (user_id, client_race_id),

  car_color text not null
    check (car_color in (
      'red','orange','yellow','green','blue','navy','purple'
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
```

Critical rule:

- Generated columns must never be inserted manually by `/api/race/save`.
- The API inserts raw lap/sector values only.

### 6.3 Indexes

```sql
create index idx_race_records_leaderboard
  on race_records (total_time_ms asc, best_lap_ms asc, created_at asc)
  where is_valid = true and is_flagged = false;

create index idx_race_records_user_id
  on race_records (user_id, created_at desc);
```

The unique constraint `(user_id, client_race_id)` handles duplicate submission lookup.

## 7. Leaderboard View And RPC

`leaderboard_view` must use a CTE:

1. Select each user's best record first.
2. Calculate rank after best records are selected.

```sql
create or replace view leaderboard_view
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
  from race_records r
  join profiles p on p.id = r.user_id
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
```

`get_leaderboard(p_limit integer default 20)` should return the top records from `leaderboard_view`, ordered by:

1. `total_time_ms asc`
2. `best_lap_ms asc`
3. `created_at asc`

The RPC must clamp `p_limit` to a safe maximum:

- MVP preferred maximum: `20`
- Absolute maximum if pagination is later added: `100`

For this MVP, use `least(greatest(p_limit, 1), 20)` inside the SQL function.

If `security_invoker` is not supported in the target PostgreSQL version, document the limitation and avoid exposing unintended columns.

## 8. RLS Policies

Enable RLS on every public table.

### profiles

Required policies:

- Public select allowed.
- Authenticated users can insert only their own profile.
- Authenticated users can update only their own profile.

Application-level restriction:

- Profile creation and updates must go through the profile Server Action.
- Do not perform direct client-side inserts or updates to `profiles`.
- Profile Server Action must only write `id`, `nickname`, and `selected_car_color`.

### race_records

Required policies:

- Public select only for valid, non-flagged records.
- User can select their own records for profile history.
- No client insert policy.
- No client update policy.
- No client delete policy.

All inserts must happen only through `/api/race/save` using the service role client.

The service role client must never be imported or called from a Client Component.

## 9. Race Validation

### 9.1 Constants

```ts
export const RACE_CONSTANTS = {
  LAP_COUNT: 3,
  MIN_LAP_TIME_MS: 30_000,
  MAX_LAP_TIME_MS: 600_000,
  MIN_SECTOR_MS: 5_000,
  SECTOR_SUM_TOLERANCE: 10,
  FINISH_COOLDOWN_MS: 5_000,
} as const;
```

Important:

- `FINISH_COOLDOWN_MS` is used in Unity to prevent repeated finish-line triggers.
- `MIN_LAP_TIME_MS` is used on the server to reject unrealistic lap records.
- Unity must not use `MIN_LAP_TIME_MS` as finish-line cooldown.

### 9.2 Zod schema

`raceResultSchema` must include:

- `clientRaceId`
- `carColor`
- `totalTimeMs`
- `laps`
- `clientVersion`

Each lap must include:

- `lap`
- `lapTimeMs`
- `sector1Ms`
- `sector2Ms`
- `sector3Ms`

### 9.3 validateRaceRecord

Required signature:

```ts
validateRaceRecord({
  totalTimeMs,
  laps,
}: {
  totalTimeMs: number;
  laps: LapData[];
})
```

Validation rules:

- Lap and sector values must be positive.
- Lap time must be between `MIN_LAP_TIME_MS` and `MAX_LAP_TIME_MS`.
- Each sector must be at least `MIN_SECTOR_MS`.
- Sector sum must match lap time within `SECTOR_SUM_TOLERANCE`.
- Server-calculated total lap sum must match payload `totalTimeMs` within `SECTOR_SUM_TOLERANCE`.

Required total check:

```ts
const serverTotal = laps.reduce((acc, lap) => acc + lap.lapTimeMs, 0);

if (Math.abs(serverTotal - totalTimeMs) > RACE_CONSTANTS.SECTOR_SUM_TOLERANCE) {
  return { valid: false, error: 'TOTAL_MISMATCH' as const };
}
```

Generated DB columns remain the final source of truth.

## 10. Race Save API

Route:

```txt
POST /api/race/save
```

Required behavior:

1. Read the current Supabase session on the server.
2. If no user exists, return `UNAUTHORIZED`.
3. Validate request payload with `raceResultSchema`.
4. Query `profiles` for the current user.
5. If profile is missing or nickname is empty, return `PROFILE_REQUIRED`.
6. Validate race record with `validateRaceRecord({ totalTimeMs, laps })`.
7. Check duplicate `(user_id, client_race_id)` before insert.
8. Insert raw lap/sector values using service role client.
9. Never insert generated columns.
10. If insert returns PostgreSQL code `23505`, query existing record and return duplicate success.
11. Do not return raw database error messages to the client.

The API must never read or trust `user_id` from the request payload.

### 10.1 Response Shapes

Success:

```json
{
  "success": true,
  "duplicate": false,
  "record": {
    "id": "uuid",
    "total_time_ms": 180000,
    "best_lap_ms": 59000,
    "best_sector1_ms": 19000,
    "best_sector2_ms": 20000,
    "best_sector3_ms": 19500,
    "created_at": "timestamp"
  }
}
```

Duplicate:

```json
{
  "success": true,
  "duplicate": true,
  "record": {
    "id": "uuid",
    "total_time_ms": 180000,
    "best_lap_ms": 59000,
    "best_sector1_ms": 19000,
    "best_sector2_ms": 20000,
    "best_sector3_ms": 19500,
    "created_at": "timestamp"
  }
}
```

Failure:

```json
{
  "success": false,
  "error": "INVALID_PAYLOAD"
}
```

Allowed failure codes:

- `INVALID_PAYLOAD`
- `UNAUTHORIZED`
- `PROFILE_REQUIRED`
- `TOTAL_MISMATCH`
- `NEGATIVE_TIME`
- `LAP_TOO_FAST`
- `LAP_TOO_SLOW`
- `SECTOR_TOO_FAST`
- `SECTOR_SUM_MISMATCH`
- `INVALID_CAR_COLOR`
- `SERVER_ERROR`

Required select shape for insert, duplicate lookup, and `23505` recovery:

```txt
id,
total_time_ms,
best_lap_ms,
best_sector1_ms,
best_sector2_ms,
best_sector3_ms,
created_at
```

## 11. Auth And Profile

### 11.1 Auth

MVP uses email/password auth only.

Do not implement:

- Google login
- GitHub login
- Any social login

Required pages:

- `/login`: email/password login and signup
- `/setup`: nickname and car color setup
- `/profile`: user record history and profile summary

### 11.2 Profile Server Action

Profile creation/update action must:

- Require authenticated user.
- Validate nickname length: 2 to 20.
- Validate nickname characters with application regex.
- Validate selected car color against `CAR_COLORS`.
- Upsert only:
  - `id`
  - `nickname`
  - `selected_car_color`
- Ignore all other fields.
- Be the only application path that creates or updates `profiles`.

Client Components may render the form and call the Server Action, but must not call Supabase directly to mutate `profiles`.

## 12. Unity WebGL Integration

### 12.1 Implementation Boundary

Unity scene, prefab, material, and WebGL build work is marked:

```txt
Unity Editor setup required
```

Codex may implement:

- C# script templates
- `WebGLBridge.cs`
- `WebGLBridge.jslib`
- `RaceResult` data classes
- Integration documentation
- Next.js `GameCanvas` for loading an existing Unity WebGL build

Codex must not claim completion of:

- Unity scene configuration
- Prefabs
- Materials
- WebGL build artifacts

unless actual files exist in the repository.

If a Unity WebGL build is not present, implementation is limited to:

- `GameCanvas` fallback UI
- Unity C# script templates
- `WebGLBridge.jslib`
- integration documentation

In that state, Unity gameplay must not be marked complete.

### 12.2 Unity result payload

Unity should send:

```json
{
  "type": "RACE_COMPLETE",
  "payload": {
    "clientRaceId": "uuid",
    "carColor": "red",
    "totalTimeMs": 180000,
    "laps": [
      {
        "lap": 1,
        "lapTimeMs": 60000,
        "sector1Ms": 20000,
        "sector2Ms": 20000,
        "sector3Ms": 20000
      }
    ],
    "clientVersion": "mvp"
  }
}
```

### 12.3 Finish-line cooldown

Correct Unity checkpoint rule:

```txt
lastFinishTime 이후 FINISH_COOLDOWN_MS 경과 확인 (결승선 중복 트리거 방지)
```

Do not use `MIN_LAP_TIME_MS` as Unity finish-line cooldown.

## 13. GameCanvas postMessage Handling

`GameCanvas` must:

- Read `NEXT_PUBLIC_UNITY_BUILD_URL`.
- Show fallback text if it is missing.
- Load Unity WebGL build files only from `NEXT_PUBLIC_UNITY_BUILD_URL`.
- Validate `event.origin`.
- Validate `event.data.type === 'RACE_COMPLETE'`.
- Validate `event.data.payload` with `raceResultSchema`.
- Show login-required modal for anonymous users.
- Send valid payloads to `/api/race/save` for logged-in users.
- Show save result modal.

Allowed origins must be built safely:

```ts
const ALLOWED_ORIGINS = [
  process.env.NEXT_PUBLIC_APP_ORIGIN,
  process.env.NEXT_PUBLIC_UNITY_ORIGIN,
  ...(process.env.NODE_ENV === 'development' ? ['http://localhost:3000'] : []),
].filter(Boolean) as string[];
```

If `ALLOWED_ORIGINS` is empty in production:

- Log a setup warning.
- Ignore `postMessage` events.
- Do not crash.

## 14. Design System

Colors:

```css
:root {
  --color-bg: #0A0A0A;
  --color-surface: #141414;
  --color-border: #2A2A2A;
  --color-primary: #E10600;
  --color-text: #FFFFFF;
  --color-muted: #888888;
  --color-gold: #FFD700;
  --color-silver: #C0C0C0;
  --color-bronze: #CD7F32;
  --color-accent: #00D2BE;
}
```

Vehicle colors:

```ts
export const CAR_COLORS = [
  'red',
  'orange',
  'yellow',
  'green',
  'blue',
  'navy',
  'purple',
] as const;
```

Desktop-only layout:

- No mobile optimization in MVP.
- UI should be centered around desktop width.
- Lap and sector times use monospace/tabular number styling.

## 15. File Structure

```txt
app/
  (auth)/
    login/page.tsx
    setup/page.tsx
  (main)/
    layout.tsx
    page.tsx
    game/page.tsx
    leaderboard/page.tsx
    profile/page.tsx
  api/
    race/save/route.ts

components/
  game/
    GameCanvas.tsx
    ResultModal.tsx
  leaderboard/
    LeaderboardTable.tsx
    LeaderboardRow.tsx
  profile/
    ProfileForm.tsx
    RecordHistory.tsx
  ui/
    Button.tsx
    Card.tsx
    Timer.tsx

lib/
  actions/
    profile.ts
  constants/
    race.ts
  schemas/
    profile.ts
    race.ts
  supabase/
    client.ts
    server.ts
    service.ts
  utils/
    formatTime.ts
    validateRecord.ts

supabase/migrations/
  001_profiles.sql
  002_race_records.sql
  003_rls_policies.sql
  004_leaderboard_view.sql

types/
  database.ts
  race.ts

middleware.ts
```

Optional Unity template files may be added under:

```txt
unity-templates/
  Assets/_Game/Scripts/
  Assets/Plugins/WebGL/
```

These are templates only unless a real Unity project and build artifacts exist.

## 16. MVP Completion Checklist

All items must pass before MVP is considered complete.

- [ ] `/game` is accessible to anonymous users.
- [ ] Anonymous users can play but cannot save records.
- [ ] Anonymous race completion shows login-required modal.
- [ ] `/profile` and `/setup` redirect anonymous users to `/login`.
- [ ] Logged-in users without profile are redirected to `/setup` before `/game`.
- [ ] `/`, `/leaderboard` are accessible even if logged-in user has no nickname.
- [ ] `race_records` has no client insert/update/delete RLS policies.
- [ ] `/api/race/save` uses session `user.id` and never payload `user_id`.
- [ ] `/api/race/save` rejects missing profile/nickname with `PROFILE_REQUIRED`.
- [ ] `validateRaceRecord` compares `totalTimeMs` against server-calculated lap sum.
- [ ] `total_time_ms`, `best_lap_ms`, and `best_sector*_ms` are generated columns.
- [ ] `/api/race/save` does not insert generated columns manually.
- [ ] Duplicate `(user_id, client_race_id)` returns existing record.
- [ ] PostgreSQL unique violation `23505` returns duplicate success.
- [ ] `/api/race/save` uses standardized success, duplicate, and failure shapes.
- [ ] Unexpected DB errors return `SERVER_ERROR`, not raw DB messages.
- [ ] Leaderboard sorts by `total_time_ms`, then `best_lap_ms`, then `created_at`.
- [ ] Leaderboard shows each user's best valid, non-flagged record only.
- [ ] `get_leaderboard(p_limit)` clamps the limit to 20 for MVP.
- [ ] Profile creation/update goes only through the profile Server Action.
- [ ] Client Components do not directly mutate `profiles`.
- [ ] Profile update allows only `nickname` and `selected_car_color`.
- [ ] `postMessage` validates origin and payload with Zod.
- [ ] `ALLOWED_ORIGINS` filters empty env values.
- [ ] `NEXT_PUBLIC_UNITY_BUILD_URL` exists in `.env.example`.
- [ ] `GameCanvas` handles missing Unity build URL gracefully.
- [ ] Unity lap trigger uses `FINISH_COOLDOWN_MS`, not `MIN_LAP_TIME_MS`.
- [ ] If Unity WebGL build files are missing, only fallback UI and Unity templates are implemented.
- [ ] Codex does not claim Unity WebGL build completion unless build artifacts exist.
- [ ] `SUPABASE_SERVICE_ROLE_KEY` is referenced only in server-only code.
- [ ] No Client Component imports or calls the service role client.
- [ ] `npm run build` passes.

## 17. Implementation Roadmap

### Phase 1 - Web Scaffold

- Create Next.js 14 App Router project.
- Add TypeScript, Tailwind, ESLint.
- Add F1-style desktop layout.
- Add route skeleton.

### Phase 2 - Supabase Schema

- Add migrations for profiles, race records, RLS, leaderboard view/RPC.
- Add generated columns.
- Add no client insert/update/delete policies for `race_records`.

### Phase 3 - Auth And Middleware

- Implement email/password signup/login.
- Implement middleware route protection.
- Implement logout.

### Phase 4 - Profile Setup

- Implement `/setup`.
- Implement profile Server Action.
- Add car color selector.

### Phase 5 - Unity WebGL Shell

- Implement `GameCanvas`.
- Add Unity build URL fallback.
- Add safe origin handling.
- Add postMessage + Zod validation.
- Add result/login modals.

### Phase 6 - Race Save API

- Implement `/api/race/save`.
- Add payload validation.
- Add profile completion check.
- Add duplicate check and `23505` handling.
- Insert only raw fields.

### Phase 7 - Leaderboard

- Implement SSR leaderboard top 20.
- Add expandable sector details.
- Add top 3 styling.

### Phase 8 - Profile History

- Implement `/profile` record history.
- Show lap and sector details.

### Phase 9 - Unity Templates

- Add C# script templates and `.jslib`.
- Document Unity Editor setup requirements.
- Do not claim build completion without actual build files.

### Phase 10 - Verification

- Run `npm run build`.
- Run typecheck/lint if available.
- Verify security constraints by code search.
- Verify Supabase migrations manually or through MCP/CLI when available.

## 18. Final Verification Commands

```sh
npm run build
```

If scripts exist:

```sh
npm run typecheck
npm run lint
```

Required code checks:

```sh
rg "SUPABASE_SERVICE_ROLE_KEY"
rg "user_id" app/api/race/save lib components
rg "total_time_ms|best_lap_ms|best_sector1_ms|best_sector2_ms|best_sector3_ms" app/api/race/save
rg "for insert|for update|for delete" supabase/migrations/003_rls_policies.sql
```

Expected:

- `SUPABASE_SERVICE_ROLE_KEY` appears only in server-only service client code.
- `/api/race/save` does not read `user_id` from request payload.
- Generated columns are selected but not inserted.
- `race_records` has no client insert/update/delete policies.
