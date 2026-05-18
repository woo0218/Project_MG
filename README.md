# Project MG Racing Platform MVP

Unity WebGL 3랩 타임어택 게임과 Next.js/Supabase 웹 플랫폼을 연결하는 레이싱 플랫폼 MVP입니다.

이 README는 제출용 정리 문서입니다. 현재 구현된 범위, 작업 진행 순서, 실행 방법, 검증 방법, 그리고 이후 AI 협업 시 지켜야 할 문서 운영 규칙을 한 곳에 정리합니다.

## 1. 프로젝트 개요

### 핵심 목표

- 비로그인 사용자는 `/game`에서 Unity WebGL 레이스를 플레이할 수 있습니다.
- 비로그인 사용자는 레이스 기록을 저장할 수 없습니다.
- 사용자는 이메일/비밀번호로 회원가입 및 로그인할 수 있습니다.
- 로그인 사용자는 닉네임과 차량 색상 설정을 완료해야 기록을 저장할 수 있습니다.
- 레이스 완료 시 Unity가 3랩 기록 JSON을 생성하고 Next.js가 이를 검증합니다.
- 로그인 사용자의 기록은 Supabase PostgreSQL에 저장됩니다.
- 리더보드는 유저별 최고 기록 기준 상위 20개를 표시합니다.
- 프로필 페이지에서는 내 기록 히스토리를 확인합니다.

### MVP 포함 범위

- Unity WebGL 3랩 타임어택 게임
- 이메일/비밀번호 인증
- 닉네임 + 차량 색상 설정
- 레이스 기록 저장 API
- 서버 검증 및 중복 제출 방지
- 리더보드 상위 20개
- 프로필 기록 히스토리

### MVP 제외 범위

- 소셜 로그인
- 게시판, 댓글, 좋아요
- 관리자 페이지
- 모바일 대응
- 멀티플레이
- 실시간 레이싱

## 2. 기술 스택

- Next.js 14 App Router
- TypeScript
- Tailwind CSS
- Supabase Auth
- Supabase PostgreSQL
- Supabase RLS
- Supabase service role client
- Unity WebGL
- Zod validation

## 3. 작업 진행 순서

이번 MVP는 아래 순서로 진행했습니다.

### 3.1 MVP 범위 확정

처음에는 인증, 레이스 게임, 리더보드, 게시판, 관리자 기능 등 넓은 범위의 플랫폼으로 출발했습니다. 이후 제출 가능한 MVP를 만들기 위해 범위를 줄였습니다.

최종 MVP에는 레이스 플레이, 이메일 인증, 프로필 설정, 기록 저장, 리더보드, 프로필 기록 히스토리만 포함했습니다. 소셜 로그인, 게시판, 관리자 페이지, 모바일 지원, 멀티플레이는 백로그로 제외했습니다.

### 3.2 최종 기획서 작성

`docs/racing-web-platform-final-plan.md`에 v4.1 기준 최종 기획서를 작성했습니다.

기획서에는 다음 내용을 정리했습니다.

- 라우트 접근 정책
- Supabase DB 구조
- RLS 정책
- `/api/race/save` 저장 흐름
- Unity WebGL 통신 구조
- `postMessage` origin 검증
- MVP 완료 기준
- WebGL 빌드 환경 변수

### 3.3 Supabase / Next.js 기반 구현

Next.js 14 App Router 기반으로 웹 플랫폼 구조를 구성했습니다.

구현 방향은 다음과 같습니다.

- `/game`은 비로그인 사용자도 접근 가능
- `/profile`, `/setup`은 로그인 필요
- 로그인했지만 프로필이 없는 사용자는 `/setup`으로 유도
- `/api/race/save`는 서버 세션의 `user.id`만 사용
- 클라이언트 payload의 `user_id`는 사용하지 않음
- 기록 insert는 service role client를 사용하는 서버 API에서만 수행

Supabase 쪽 설계는 다음 원칙을 따릅니다.

- `profiles`는 닉네임과 선택 차량 색상을 관리
- `race_records`는 raw lap/sector 값만 insert
- `total_time_ms`, `best_lap_ms`, `best_sector*_ms`는 PostgreSQL generated column
- `race_records`에는 클라이언트 insert/update/delete RLS 정책 없음
- 리더보드는 유저별 최고 기록을 먼저 고르고 그 다음 rank를 계산
- `get_leaderboard(p_limit)`는 MVP 기준 최대 20개로 제한

### 3.4 레이스 저장 API 검증 로직 구현

`/api/race/save`는 다음 순서로 동작하도록 설계했습니다.

1. Supabase 서버 세션에서 사용자 확인
2. 프로필 존재 및 닉네임 완료 여부 확인
3. Zod로 race payload 검증
4. lap/sector 값 검증
5. `totalTimeMs`와 서버 계산 lap 합산값 비교
6. `clientRaceId` 중복 제출 사전 확인
7. raw lap/sector 값만 insert
8. PostgreSQL unique violation `23505` 발생 시 기존 기록을 조회해 duplicate success로 반환
9. 성공, 중복, 실패 응답 형태 표준화

### 3.5 Unity 트랙 프로토타입 구현

처음에는 단순 직사각형 placeholder 트랙이 있었습니다. 이를 제거하고 British GP / Silverstone-inspired 형태의 절차적 3D 트랙으로 교체했습니다.

트랙 작업 순서는 다음과 같습니다.

1. `GameRoot` 기반의 깨끗한 씬 계층 구성
2. 기존 `RacingPrototype` placeholder 비활성화
3. British GP 스타일 컨트롤 포인트 정의
4. Catmull-Rom 기반 centerline 생성
5. road mesh, curbs, grass, runoff, edge lines 생성
6. start/finish line, sector marker, checkpoint marker 배치
7. 트랙 크기를 기존 대비 약 1/3로 축소
8. 시작 위치를 직선 구간 중앙으로 재배치
9. 2D처럼 보이지 않도록 3D mesh, 3D collider, Rigidbody 기반으로 정리

### 3.6 플레이어 차량 변경

초기에는 F1 스타일 차량을 만들었지만, 이후 요구사항에 맞춰 병맛 컨셉의 FunnyKart로 교체했습니다.

최종 방향은 다음과 같습니다.

- F1 차량은 active player에서 제외
- `FunnyKart`를 active player로 사용
- 3D primitive 기반 차량
- 3D Rigidbody 사용
- WASD / 방향키 조작
- 트랙 밖으로 나가면 감속
- 카메라는 orthographic top-down follow 방식

### 3.7 체크포인트, 섹터, 랩타임 구현

레이스는 finish line만 통과한다고 lap이 올라가지 않도록 구성했습니다.

구현 흐름은 다음과 같습니다.

1. ordered checkpoint validation
2. checkpoint skip 방지
3. wrong checkpoint 경고
4. sector 1/2/3 기록
5. lap time 기록
6. 3랩 완료 시 RaceResultData 생성
7. Unity Editor에서는 JSON을 Console에 로그

생성되는 RaceResult JSON 구조는 Next.js의 `raceResultSchema`와 맞춰져 있습니다.

```json
{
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
  "clientVersion": "unity-mvp"
}
```

실제 payload는 `laps` 배열에 정확히 3개 lap을 포함해야 합니다.

### 3.8 HUD와 결과 패널 구현

Unity 게임 안에는 기본 레이싱 HUD와 결과 패널을 추가했습니다.

HUD는 다음 정보를 표시하도록 구성했습니다.

- 현재 lap
- 현재 lap time
- total time
- 현재 sector
- last sector
- best lap
- checkpoint / finish 관련 warning
- countdown
- race complete 상태

결과 패널은 3랩 완료 후 total time, lap별 기록, sector별 기록, best lap, `clientRaceId`, `carColor`, `clientVersion`을 표시합니다.

### 3.9 Unity 환경 정리

초기 환경 polish 과정에서 중앙 필드에 불필요한 prop이 많아져 트랙 가독성이 떨어졌습니다. 이후 cleanup pass를 통해 다음 기준으로 정리했습니다.

- 중앙 필드는 대부분 비워 둠
- 코스와 차량 외의 불필요한 에셋 제거
- 트랙 밖에만 나무 배치
- start/finish 구역은 start line 중심으로 단순화
- 출발 위치를 코너가 아닌 직선 구간 중앙으로 이동
- 트랙 라인과 차량이 top-down 카메라에서 우선 보이도록 정리

### 3.10 Unity WebGL Bridge 준비

Unity에서 3랩 완료 후 생성한 JSON을 WebGL 환경에서 Next.js로 전달할 수 있도록 bridge를 준비했습니다.

구성은 다음과 같습니다.

- `WebGLBridge.cs`
  - Unity Editor에서는 JSON을 `Debug.Log`로 출력
  - WebGL build에서는 `.jslib`의 `SendRaceResultToJS` 호출
- `WebGLBridge.jslib`
  - Unity string pointer를 JS string으로 변환
  - JSON parse
  - `window.parent.postMessage({ type: "RACE_COMPLETE", payload }, targetOrigin)` 호출

개발 중 `targetOrigin`은 임시로 `*`를 사용할 수 있지만, Next.js `GameCanvas`는 반드시 `event.origin`과 payload schema를 검증해야 합니다.

### 3.11 Next.js `/game` Unity 연동

Next.js `/game` 페이지는 Unity WebGL build를 동적으로 로드하도록 구성했습니다.

동작 기준은 다음과 같습니다.

- `NEXT_PUBLIC_UNITY_BUILD_URL`을 읽음
- 값이 없으면 `Unity WebGL build URL is not configured.` 메시지 표시
- `${NEXT_PUBLIC_UNITY_BUILD_URL}/Build/game.loader.js` 로드
- Unity build 파일이 있으면 `createUnityInstance` 실행
- Unity에서 `RACE_COMPLETE` message를 보내면 origin 검증
- payload를 `raceResultSchema`로 검증
- 비로그인 사용자는 로그인 필요 모달 표시
- 로그인 사용자는 `/api/race/save` 호출
- duplicate response도 성공으로 표시

### 3.12 최종 검증 상태

최근 검증 기준은 다음과 같습니다.

- `npm run typecheck` 통과
- `npm run lint` 통과
- `npm run build` 통과
- Unity Editor에서 3랩 완료 RaceResult JSON 로그 확인
- WebGL build 산출물은 아직 repository에 없음
- `public/unity/Build/game.loader.js` 등 실제 빌드 파일은 수동 Unity WebGL build 후 복사 필요

## 4. 실행 방법

### 4.1 의존성 설치

```sh
npm install
```

### 4.2 환경 변수 설정

`.env.example`을 참고해 `.env.local`을 준비합니다.

```txt
NEXT_PUBLIC_SUPABASE_URL=
NEXT_PUBLIC_SUPABASE_ANON_KEY=
SUPABASE_SERVICE_ROLE_KEY=

NEXT_PUBLIC_UNITY_BUILD_URL=/unity
NEXT_PUBLIC_APP_ORIGIN=http://localhost:3000
NEXT_PUBLIC_UNITY_ORIGIN=http://localhost:3000
```

주의사항:

- `SUPABASE_SERVICE_ROLE_KEY`는 서버 전용입니다.
- Client Component에서 service role key를 import하거나 참조하면 안 됩니다.
- 실제 secret 값은 README나 public repo에 기록하지 않습니다.

### 4.3 개발 서버 실행

```sh
npm run dev
```

기본 접속 주소:

```txt
http://localhost:3000
```

주요 페이지:

- `/game`
- `/leaderboard`
- `/profile`
- `/login`
- `/setup`

## 5. Supabase 설정

Supabase DB는 migration SQL 기준으로 구성합니다.

주요 구성:

- `profiles`
- `race_records`
- generated columns
  - `total_time_ms`
  - `best_lap_ms`
  - `best_sector1_ms`
  - `best_sector2_ms`
  - `best_sector3_ms`
- RLS 정책
- `leaderboard_view`
- `get_leaderboard(p_limit)` RPC

보안 원칙:

- `race_records`는 client insert/update/delete를 허용하지 않습니다.
- 기록 저장은 `/api/race/save`에서 service role client로만 수행합니다.
- `user_id`는 request payload가 아니라 서버 세션에서만 가져옵니다.
- generated column은 insert 대상에 넣지 않습니다.

## 6. Unity WebGL 빌드 설정

현재 Unity Editor 버전에서는 3랩 완료 후 RaceResult JSON 로그가 확인되었습니다. 다만 WebGL build 산출물은 repository에 포함되어 있지 않습니다.

수동 빌드 절차:

1. Unity Editor에서 프로젝트 열기
2. `File > Build Settings` 열기
3. Platform을 `WebGL`로 선택
4. 필요한 경우 `Switch Platform`
5. `Assets/Scenes/SampleScene.unity`가 Scenes In Build에 포함되어 있는지 확인
6. build output 폴더를 `unity-build`로 지정
7. 가능하면 build name을 `game`으로 설정
8. 빌드 완료 후 결과물을 Next.js `public/unity`로 복사

Next.js가 기대하는 구조:

```txt
public/unity/
  Build/
    game.loader.js
    game.data
    game.framework.js
    game.wasm
```

브라우저에서는 다음 경로로 접근됩니다.

```txt
/unity/Build/game.loader.js
```

## 7. 검증 방법

작업 완료 기준으로 아래 명령을 확인합니다.

```sh
npm run typecheck
npm run lint
npm run build
git diff --check
```

Unity 쪽 검증:

- Play Mode에서 FunnyKart가 StartPosition에서 시작하는지 확인
- W / 방향키 위 입력 시 올바른 방향으로 출발하는지 확인
- checkpoint를 건너뛰면 lap이 올라가지 않는지 확인
- sector 1/2/3 시간이 기록되는지 확인
- 3랩 완료 후 RaceResult JSON이 Console에 출력되는지 확인
- ResultPanel의 lap/sector 값이 JSON과 일치하는지 확인

Next.js 쪽 검증:

- `NEXT_PUBLIC_UNITY_BUILD_URL`이 없을 때 `/game`이 crash 없이 fallback 메시지를 표시하는지 확인
- Unity build 파일이 있을 때 `/game`에서 Unity가 로드되는지 확인
- `RACE_COMPLETE` message의 origin이 검증되는지 확인
- payload가 `raceResultSchema`를 통과해야만 `/api/race/save`가 호출되는지 확인
- 비로그인 사용자는 저장 API를 호출하지 않고 로그인 필요 모달을 보는지 확인
- 로그인 사용자는 저장 성공, duplicate, 실패 상태를 확인할 수 있는지 확인

## 8. AI 협업 기본 원칙

이 프로젝트를 AI와 함께 작업할 때는 아래 원칙을 따릅니다.

- 모든 문서를 한 번에 읽지 말고, 필요한 문서만 선택해서 읽습니다.
- 문서를 기준으로 작업하고, 문서 없이 추측하지 않습니다.
- 문서가 부족하거나 충돌하면 추측하지 말고 기록하거나 보고합니다.
- 가능하다면 TDD를 수행합니다.
- 모든 테스트/린트가 통과해야 작업 완료로 판단합니다.
- `CONTEXT.md`를 로그 저장소로 사용하지 않습니다.
- 요청된 작업 범위를 벗어난 기능을 임의로 추가하지 않습니다.
- 에이전트가 생성한 코드도 사람이 이해할 수 있는 구조로 작성합니다.

## 9. 문서 체계

현재 repository에는 `docs/racing-web-platform-final-plan.md`가 존재합니다.

아래 문서 체계는 이후 작업자가 생성하고 유지해야 하는 운영 기준입니다. 아직 없는 문서는 실제 작업이 시작될 때 생성합니다.

### 9.1 기본 문서

| 문서 | 용도 |
| --- | --- |
| `docs/CONTEXT.md` | 현재 작업 수행에 필요한 최소 정보만 유지하는 캐시 |

`CONTEXT.md` 규칙:

- 현재 작업에 직접 필요한 정보만 저장합니다.
- 항상 최신 상태로 유지합니다.
- 불필요한 내용은 즉시 제거합니다.
- 로그성 데이터나 중복 정보는 저장하지 않습니다.

### 9.2 작업 상태 문서

| 문서 | 용도 |
| --- | --- |
| `docs/TODO-READY.md` | 바로 작업 가능한 작업 목록 |
| `docs/TODO-DOING.md` | 현재 진행 중인 작업 |
| `docs/TODO-BACKLOG.md` | 아직 시작하지 않은 예정 작업 |
| `docs/TODO-DONE.md` | 완료된 작업 기록 |

### 9.3 아키텍처 문서

| 문서 | 용도 |
| --- | --- |
| `docs/ARCHITECTURE-CONSTITUTION.md` | 아키텍처 핵심 원칙 |
| `docs/ARCHITECTURE-STATUTE.md` | 아키텍처 구현 규칙 |

### 9.4 도메인 문서

| 문서 | 용도 |
| --- | --- |
| `docs/DOMAIN-COMMON-CONSTITUTION.md` | 공통 도메인 원칙 |
| `docs/DOMAIN-COMMON-STATUTE.md` | 공통 도메인 규칙 |
| `docs/DOMAIN-MEMBER-CONSTITUTION.md` | 회원 도메인 원칙 |
| `docs/DOMAIN-MEMBER-STATUTE.md` | 회원 도메인 규칙 |

새로운 도메인이 생기면 반드시 다음 문서를 생성합니다.

- `docs/DOMAIN-XXX-CONSTITUTION.md`
- `docs/DOMAIN-XXX-STATUTE.md`

도메인 문서 없이 해당 도메인의 기능을 구현하지 않습니다.

### 9.5 기록 문서

| 문서 | 용도 |
| --- | --- |
| `docs/AI-ACTION-LOGS.md` | 최근 작업 로그, 최대 100개 유지 |
| `docs/AI-MAJOR-EVENT.md` | 주요 사건 및 의사결정 |
| `docs/AI-MAJOR-EVENT-RECAP.md` | 사람이 빠르게 읽기 위한 주요 사건 요약 |

## 10. 문서 읽기 규칙

- 작업과 직접 관련 있는 문서만 읽습니다.
- 긴 문서는 바로 전체 읽지 않습니다.
- 먼저 `rg` 또는 search로 관련 키워드를 찾은 뒤 필요한 범위만 읽습니다.
- 문서가 부족하면 구현으로 추측하지 않고 부족한 점을 기록하거나 보고합니다.

## 11. 문서 업데이트 규칙

- 작업 중 발생한 사실, 결정, 규칙, 문제, 다음 작업은 관련 문서에 반영합니다.
- 프로젝트 상태가 바뀌면 사용자 요청 없이도 관련 문서를 업데이트합니다.
- 구조/원칙 변경은 임의로 확정하지 말고 기록하거나 보고합니다.
- 로그성 데이터는 `CONTEXT.md`에 넣지 않습니다.

## 12. 작업 후 반영 위치

| 발생 내용 | 반영 위치 |
| --- | --- |
| 완료된 작업 | `docs/TODO-DONE.md` |
| 진행 중인 작업 | `docs/TODO-DOING.md` |
| 신규 예정 작업 | `docs/TODO-BACKLOG.md` |
| 즉시 가능한 작업 | `docs/TODO-READY.md` |
| 구조 변경 | `docs/ARCHITECTURE-STATUTE.md` |
| 원칙 변경 | `docs/ARCHITECTURE-CONSTITUTION.md` |
| 공통 규칙 | `docs/DOMAIN-COMMON-STATUTE.md` |
| 특정 도메인 규칙 | `docs/DOMAIN-XXX-STATUTE.md` |
| 특정 도메인 원칙 | `docs/DOMAIN-XXX-CONSTITUTION.md` |
| 작업 로그 | `docs/AI-ACTION-LOGS.md` |
| 중요한 결정/사건 | `docs/AI-MAJOR-EVENT.md` |
| 주요 사건 요약 | `docs/AI-MAJOR-EVENT-RECAP.md` |
| 현재 작업 수행에 필요한 최소 정보 | `docs/CONTEXT.md` |

## 13. 남은 작업

제출 전후로 남은 핵심 작업은 다음과 같습니다.

- Unity WebGL build 실제 생성
- build 결과물을 `public/unity`에 복사
- `/game`에서 Unity build 로드 확인
- Unity WebGL에서 `RACE_COMPLETE` postMessage 수신 확인
- 로그인 상태에서 `/api/race/save` 실제 저장 확인
- 배포 환경의 Supabase/Vercel 환경 변수 설정

현재 repository에 WebGL build artifact가 없다면 `/game`은 fallback 또는 loading error 상태가 될 수 있습니다. 이는 Unity WebGL build를 생성하고 `public/unity`에 배치한 뒤 해결해야 합니다.
