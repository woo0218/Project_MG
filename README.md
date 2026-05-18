# Project MG Racing Platform

Unity WebGL로 만든 3랩 타임어택 레이싱 게임을 Next.js 웹 플랫폼에 연결한 프로젝트입니다.
비로그인 상태에서도 바로 게임을 플레이할 수 있고, 로그인하면 완주 기록을 저장해 순위표에서 다른 기록과 비교할 수 있습니다.

---

# 프로젝트 개요

Project MG는 웹에서 바로 실행되는 데스크톱용 레이싱 타임어택 플랫폼입니다.

플레이어는 British GP 스타일의 3D 탑다운 트랙을 3바퀴 주행합니다. 게임은 랩타임과 섹터 기록을 측정하고, 3랩 완주 후 결과를 웹 플랫폼으로 전달합니다. 로그인한 사용자는 기록을 서버에 저장할 수 있고, 순위표에서는 각 유저의 최고 기록을 확인할 수 있습니다.

이 프로젝트는 단순히 Unity 게임을 웹에 올리는 것에서 끝나지 않고, 웹 서비스의 인증, 프로필, 기록 저장, 순위표까지 하나의 흐름으로 연결하는 것을 목표로 했습니다. 게임 플레이 결과가 실제 DB 기록으로 이어지는 구조를 만들면서 Unity와 Next.js, Supabase가 어떻게 함께 동작하는지 확인할 수 있도록 구성했습니다.

해결하고자 한 문제는 다음과 같습니다.

- Unity WebGL 게임을 Next.js 페이지 안에서 안정적으로 불러오기
- 게임 완료 결과를 웹 플랫폼으로 안전하게 전달하기
- 클라이언트가 보낸 기록을 서버에서 다시 검증하기
- 로그인 사용자만 기록을 저장하도록 제한하기
- 유저별 최고 기록을 기준으로 순위표를 보여주기

---

# 기술 스택

## Frontend

- Next.js 14 App Router
- React
- TypeScript
- TailwindCSS

## Backend

- Supabase Auth
- Supabase PostgreSQL
- Supabase RLS
- Supabase RPC
- Next.js Route Handler

## Game

- Unity
- Unity WebGL
- C# Script
- WebGL JavaScript Bridge

## AI Agent

- Codex
- Unity MCP
- Supabase MCP

---

# 주요 기능

- Unity WebGL 기반 3D 탑다운 레이싱 게임
- British GP 스타일의 3랩 타임어택 트랙
- FunnyKart 차량 주행
- 키보드 기반 주행 조작
- 체크포인트 기반 랩 검증
- 랩타임과 3개 섹터 기록 측정
- 3랩 완주 후 RaceResult JSON 생성
- Next.js `/game` 페이지에서 Unity WebGL 빌드 로드
- Unity `postMessage` 결과 수신
- Zod 기반 race payload 검증
- 이메일 로그인/회원가입
- Google, GitHub 간편 로그인
- 닉네임과 차량 색상 설정
- 로그인 사용자 기록 저장
- 중복 기록 제출 방지
- 상위 20위 순위표
- 내 레이스 기록 히스토리

## 게임 진행 방법

1. `/game` 페이지로 이동합니다.
2. 게임이 로드되면 출발선에서 레이스가 시작됩니다.
3. 키보드로 차량을 조작해 총 3바퀴를 완주합니다.
4. 트랙의 체크포인트를 순서대로 지나야 랩이 인정됩니다.
5. 체크포인트를 건너뛰거나 잘못된 순서로 지나면 경고가 표시됩니다.
6. 3랩을 모두 정상 완주하면 결과 패널이 열립니다.
7. 로그인한 사용자는 기록이 서버에 저장됩니다.
8. 비로그인 사용자는 플레이는 가능하지만 기록 저장은 로그인 후에 할 수 있습니다.

## 조작 방법

| 키 | 동작 |
| --- | --- |
| `W` 또는 `↑` | 가속 |
| `S` 또는 `↓` | 브레이크 / 후진 |
| `A` 또는 `←` | 왼쪽 조향 |
| `D` 또는 `→` | 오른쪽 조향 |
| `Space` | 강한 브레이크 |

트랙 밖으로 나가면 속도가 줄어듭니다. 빠른 기록을 내려면 코너에서 무리하지 않고 체크포인트를 정확히 통과하는 것이 중요합니다.

---

# 프로젝트 구조

```text
Project_MG/
 ├── app/
 │   ├── (auth)/
 │   │   ├── login/
 │   │   └── setup/
 │   ├── (main)/
 │   │   ├── game/
 │   │   ├── leaderboard/
 │   │   └── profile/
 │   ├── api/
 │   │   └── race/
 │   │       └── save/
 │   └── auth/
 │       └── callback/
 ├── components/
 │   ├── auth/
 │   ├── game/
 │   ├── leaderboard/
 │   └── profile/
 ├── docs/
 ├── lib/
 │   ├── actions/
 │   ├── constants/
 │   ├── schemas/
 │   ├── supabase/
 │   └── utils/
 ├── public/
 │   └── unity/
 │       ├── Build/
 │       └── TemplateData/
 ├── supabase/
 │   └── migrations/
 ├── types/
 └── unity-templates/
```

Unity WebGL 빌드 파일은 `public/unity` 아래에 둡니다.

```text
public/unity/
 └── Build/
     ├── unity-build.loader.js
     ├── unity-build.data
     ├── unity-build.framework.js
     └── unity-build.wasm
```

---

# 실행 방법

## 1. 프로젝트 설치

```bash
npm install
```

## 2. 환경변수 설정

`.env` 또는 `.env.local`에 아래 값을 설정합니다.

```env
NEXT_PUBLIC_SUPABASE_URL=
NEXT_PUBLIC_SUPABASE_ANON_KEY=
SUPABASE_SERVICE_ROLE_KEY=

NEXT_PUBLIC_UNITY_BUILD_URL=/unity
NEXT_PUBLIC_APP_ORIGIN=http://localhost:3000
NEXT_PUBLIC_UNITY_ORIGIN=http://localhost:3000
```

`SUPABASE_SERVICE_ROLE_KEY`는 서버에서만 사용합니다. 클라이언트 컴포넌트에서는 절대 사용하지 않습니다.

## 3. 실행

```bash
npm run dev
```

브라우저에서 아래 주소로 접속합니다.

```text
http://localhost:3000
```

주요 페이지는 다음과 같습니다.

| 페이지 | 설명 |
| --- | --- |
| `/` | 프로젝트 소개 |
| `/game` | Unity WebGL 레이싱 게임 |
| `/leaderboard` | 상위 20위 순위표 |
| `/profile` | 내 레이스 기록 |
| `/login` | 로그인, 회원가입, 간편 로그인 |
| `/setup` | 닉네임과 차량 색상 설정 |

---

# Supabase 설정

## Authentication

Supabase Auth를 사용했습니다.

지원하는 로그인 방식은 다음과 같습니다.

- 이메일/비밀번호 로그인
- Google OAuth
- GitHub OAuth

Google/GitHub 로그인을 사용하려면 Supabase Dashboard에서 각 Provider를 켜고, Google Cloud 또는 GitHub OAuth App에서 발급한 Client ID와 Client Secret을 등록해야 합니다.

로컬 개발 기준 Redirect URL은 아래처럼 설정합니다.

```text
http://localhost:3000/auth/callback
http://localhost:3001/auth/callback
```

배포 후에는 배포 도메인의 callback URL도 추가해야 합니다.

```text
https://배포도메인/auth/callback
```

## 사용한 테이블

### `profiles`

사용자 프로필을 저장합니다.

- `id`
- `nickname`
- `selected_car_color`
- `created_at`
- `updated_at`

닉네임과 차량 색상을 설정해야 레이스 기록을 저장할 수 있습니다.

### `race_records`

레이스 완주 기록을 저장합니다.

- `user_id`
- `client_race_id`
- `car_color`
- 1~3랩 기록
- 각 랩의 섹터 1, 2, 3 기록
- `total_time_ms`
- `best_lap_ms`
- `best_sector1_ms`
- `best_sector2_ms`
- `best_sector3_ms`
- `created_at`

`total_time_ms`, `best_lap_ms`, `best_sector*_ms`는 PostgreSQL generated column으로 계산합니다. API에서 직접 insert하지 않습니다.

## 주요 정책(RLS)

- `profiles`는 공개 조회가 가능하고, 생성/수정은 본인만 가능합니다.
- `race_records`는 유효한 기록만 공개 조회할 수 있습니다.
- 내 기록은 본인만 조회할 수 있습니다.
- `race_records`에 대한 클라이언트 insert/update/delete 정책은 만들지 않았습니다.
- 기록 저장은 `/api/race/save`에서 service role client로만 처리합니다.

## Storage 사용 여부

Supabase Storage는 이번 MVP에서 사용하지 않았습니다. Unity WebGL 빌드 파일은 Next.js의 `public/unity` 경로에 배치했습니다.

---

# AI 에이전트 활용 방식

이번 프로젝트는 AI 에이전트를 기획, 구현, 검증 전 과정에 활용했습니다.

## 사용한 도구

- Codex
- Unity MCP
- Supabase MCP

## 어떤 작업에 활용했는지

- MVP 범위 정리
- 최종 기획서 작성
- Supabase DB 설계 검토
- RLS 정책 설계
- Next.js 페이지 및 API 구현
- Unity 트랙 생성 방향 설계
- Unity 씬 구성 및 스크립트 구현 보조
- Unity WebGL Bridge 구성
- WebGL 빌드 파일 연결
- README 정리
- 빌드 오류 및 런타임 오류 수정

## 문서 기반 작업 방식

먼저 `docs/racing-web-platform-final-plan.md`에 구현 기준을 정리한 뒤 작업했습니다. 기능을 바로 추가하기보다, 라우트 접근 정책, DB 구조, 저장 API 응답 형식, Unity와 Next.js 통신 방식처럼 나중에 흔들리면 안 되는 내용을 먼저 문서화했습니다.

작업 중 요구사항이 바뀐 부분은 코드와 문서를 함께 맞췄습니다. 예를 들어 처음에는 소셜 로그인을 MVP에서 제외했지만, 이후 Google/GitHub 간편 로그인 요구가 생겨 Supabase OAuth 흐름을 추가했습니다.

## 프롬프트 전략

작업을 한 번에 크게 맡기지 않고 단계별로 쪼갰습니다.

1. MVP 범위와 기획서 정리
2. Supabase schema와 RLS 구성
3. Next.js 인증/프로필/기록 저장 구현
4. Unity 트랙 생성
5. 차량과 카메라 구현
6. 체크포인트와 랩타임 구현
7. HUD와 결과 패널 구현
8. Unity WebGL Bridge 연결
9. Next.js `/game` 연동
10. README 정리

각 단계마다 “이번 단계에서 하지 않을 것”도 같이 명시했습니다. 덕분에 게시판, 관리자 페이지, 모바일 대응처럼 MVP 밖의 기능이 섞이지 않도록 범위를 관리할 수 있었습니다.

## 코드 검증 방식

작업 후에는 아래 명령으로 타입과 빌드 상태를 확인했습니다.

```bash
npm run typecheck
npm run lint
npm run build
```

README처럼 문서만 수정한 경우에는 Markdown 공백 문제를 확인하기 위해 아래 명령도 사용했습니다.

```bash
git diff --check
```

---

# 트러블 슈팅

## 문제 상황 1

`/game` 페이지에서 `Unity WebGL build URL is not configured.` 메시지가 표시됐습니다.

## 원인

`.env.example`에는 `NEXT_PUBLIC_UNITY_BUILD_URL=/unity`가 있었지만, 실제 실행에 사용되는 `.env` 파일에는 값이 비어 있었습니다.

## 해결 방법

실제 환경변수 파일에 아래 값을 추가했습니다.

```env
NEXT_PUBLIC_UNITY_BUILD_URL=/unity
```

Next.js는 `NEXT_PUBLIC_*` 값을 서버 시작 시점에 읽기 때문에 dev 서버를 다시 시작했습니다.

---

## 문제 상황 2

Unity WebGL 로딩 중 아래 오류가 발생했습니다.

```text
Failed to execute 'querySelector' on 'Document': '#' is not a valid selector.
```

## 원인

Unity WebGL 런타임이 canvas id를 기준으로 키보드 이벤트 대상을 찾는데, Next.js에서 렌더링한 canvas에 `id`가 없었습니다. 그래서 selector가 `#`만 남아 오류가 발생했습니다.

## 해결 방법

Unity canvas에 id를 추가했습니다.

```tsx
<canvas id="unity-canvas" />
```

---

## 문제 상황 3

Google 로그인 버튼을 눌렀을 때 아래 오류가 발생했습니다.

```json
{
  "code": 400,
  "error_code": "validation_failed",
  "msg": "Unsupported provider: provider is not enabled"
}
```

## 원인

Supabase Authentication Provider에서 Google 또는 GitHub가 제대로 활성화되지 않았거나, Client ID / Client Secret 설정이 끝나지 않은 상태였습니다.

## 해결 방법

Supabase Dashboard에서 Google/GitHub Provider를 켜고, 각 OAuth 앱에서 발급받은 Client ID와 Client Secret을 등록해야 합니다. Google/GitHub OAuth 앱의 callback URL은 Supabase callback 주소를 사용합니다.

```text
https://nmyfdolqxrjncxjlbqjq.supabase.co/auth/v1/callback
```

---

# 회고

가장 어려웠던 부분은 Unity 게임과 웹 플랫폼을 자연스럽게 연결하는 일이었습니다. Unity Editor 안에서 정상 동작하는 것과 WebGL 빌드가 브라우저에서 정상 동작하는 것은 별개의 문제였습니다. 실제로 canvas id 문제나 환경변수 누락처럼, 빌드 후 브라우저에서만 드러나는 문제가 있었습니다.

Supabase 쪽에서는 기록 저장 보안을 신경 써야 했습니다. 클라이언트가 보낸 기록을 그대로 믿으면 안 되기 때문에 Zod 검증, 랩/섹터 합산 검증, 중복 제출 방지, service role 기반 insert 구조를 따로 만들었습니다.

AI 에이전트를 쓰면서 가장 도움이 됐던 부분은 작업을 작게 나눠서 진행한 점입니다. 한 번에 전체를 만들려고 하지 않고, 트랙, 차량, 체크포인트, HUD, WebGL 연결, API 검증처럼 단계별로 나누니 문제를 추적하기 쉬웠습니다.

개선하고 싶은 점도 있습니다. Unity WebGL 빌드는 파일 크기가 크고 초기 로딩 시간이 길기 때문에, 이후에는 압축 설정, CDN 배포, 로딩 화면 개선을 더 다듬고 싶습니다. 또 OAuth 설정처럼 외부 콘솔에서 해야 하는 작업은 README에 더 친절하게 정리해 두는 것이 중요하다는 것도 배웠습니다.

---

# 참고 자료

- [Next.js Documentation](https://nextjs.org/docs)
- [Supabase Documentation](https://supabase.com/docs)
- [Supabase Auth Documentation](https://supabase.com/docs/guides/auth)
- [Unity WebGL Documentation](https://docs.unity3d.com/Manual/webgl.html)
- [Zod Documentation](https://zod.dev/)
- [Tailwind CSS Documentation](https://tailwindcss.com/docs)
