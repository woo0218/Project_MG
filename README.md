# Project MG Racing Platform

Unity WebGL로 만든 3랩 타임어택 레이싱 게임을 Next.js 웹 플랫폼에 연결한 프로젝트입니다.
비로그인 상태에서도 바로 게임을 플레이할 수 있고, 로그인하면 완주 기록을 저장하고 순위표에서 다른 기록과 비교할 수 있습니다.

## 어떤 서비스인가요?

Project MG는 웹에서 바로 실행되는 데스크톱용 레이싱 타임어택 플랫폼입니다.

플레이어는 British GP 스타일의 3D 탑다운 트랙을 3바퀴 주행합니다. 게임은 랩타임과 섹터 기록을 측정하고, 완주 후 결과를 웹 플랫폼으로 전달합니다. 로그인한 사용자는 이 기록을 저장할 수 있고, 순위표에서는 각 유저의 최고 기록을 확인할 수 있습니다.

## 주요 기능

- Unity WebGL 기반 3D 탑다운 레이싱 게임
- 3랩 타임어택 진행
- 랩타임과 3개 섹터 기록 측정
- 체크포인트 기반 완주 검증
- 이메일 로그인/회원가입
- Google, GitHub 간편 로그인
- 닉네임과 차량 색상 설정
- 레이스 기록 저장
- 상위 20위 순위표
- 내 레이스 기록 히스토리

## 게임 진행 방법

1. `/game` 페이지로 이동합니다.
2. 게임이 로드되면 출발선에서 레이스가 시작됩니다.
3. 키보드로 차량을 조작해 총 3바퀴를 완주합니다.
4. 트랙 곳곳의 체크포인트를 순서대로 지나야 랩이 인정됩니다.
5. 체크포인트를 건너뛰거나 잘못된 순서로 지나면 경고가 표시됩니다.
6. 3랩을 모두 정상 완주하면 결과 패널이 열립니다.
7. 로그인한 사용자는 기록이 서버에 저장됩니다.
8. 비로그인 사용자는 플레이는 가능하지만, 기록 저장은 로그인 후에 할 수 있습니다.

### 조작 방법

| 키 | 동작 |
| --- | --- |
| `W` 또는 `↑` | 가속 |
| `S` 또는 `↓` | 브레이크 / 후진 |
| `A` 또는 `←` | 왼쪽 조향 |
| `D` 또는 `→` | 오른쪽 조향 |
| `Space` | 강한 브레이크 |

트랙 밖으로 나가면 속도가 줄어듭니다. 빠른 기록을 내려면 코너에서 무리하지 않고 체크포인트를 정확히 통과하는 것이 중요합니다.

## 페이지 구성

| 페이지 | 설명 |
| --- | --- |
| `/` | 프로젝트 소개와 주요 이동 버튼 |
| `/game` | Unity WebGL 레이싱 게임 |
| `/leaderboard` | 상위 20위 기록 순위표 |
| `/profile` | 내 기록 히스토리 |
| `/login` | 로그인, 회원가입, 간편 로그인 |
| `/setup` | 닉네임과 차량 색상 설정 |

## 작업은 어떤 순서로 진행했나요?

### 1. MVP 범위 정리

처음에는 레이싱 게임뿐 아니라 게시판, 관리자 기능, 모바일 대응까지 포함한 넓은 플랫폼을 생각했습니다. 제출 가능한 완성도를 위해 범위를 줄이고, 핵심 기능을 레이스 플레이, 로그인, 프로필 설정, 기록 저장, 순위표, 내 기록 조회로 정리했습니다.

### 2. 최종 기획서 작성

구현 전에 `docs/racing-web-platform-final-plan.md`에 최종 기획서를 정리했습니다.
라우트 접근 정책, Supabase 테이블 구조, RLS 정책, 레이스 저장 API, Unity와 Next.js 통신 방식, MVP 완료 기준을 먼저 문서화했습니다.

### 3. Next.js와 Supabase 기반 구현

Next.js 14 App Router 기반으로 웹 플랫폼을 만들었습니다.
Supabase Auth로 로그인 상태를 관리하고, PostgreSQL에는 프로필과 레이스 기록을 저장합니다.

기록 저장은 클라이언트에서 직접 DB에 넣지 않고 `/api/race/save` 서버 API를 통해서만 처리합니다. 서버는 로그인 사용자와 프로필 상태를 확인하고, Unity에서 받은 기록이 유효한지 다시 검증한 뒤 저장합니다.

### 4. 레이스 저장 검증 구현

Unity가 보내는 기록을 그대로 믿지 않도록 서버 검증을 넣었습니다.

- payload 구조 검증
- 랩/섹터 시간이 양수인지 확인
- 너무 빠르거나 느린 기록 거부
- 섹터 합산과 랩타임 비교
- 전체 기록과 3랩 합산 비교
- 같은 `clientRaceId` 중복 저장 방지

DB의 `total_time_ms`, `best_lap_ms`, `best_sector*_ms` 값은 서버가 직접 넣지 않고 PostgreSQL generated column으로 계산합니다.

### 5. Unity 트랙 제작

처음에는 단순한 사각형 테스트 트랙이 있었지만, 이후 British GP 스타일의 3D 탑다운 트랙으로 교체했습니다.
절차적으로 트랙 중심선을 만들고, 도로 메쉬, 연석, 잔디, 런오프, 출발선, 섹터 마커, 체크포인트를 구성했습니다.

트랙은 너무 넓고 산만하지 않도록 크기를 줄였고, 출발 지점은 직선 구간 중앙에 다시 배치했습니다.

### 6. 플레이어 차량 제작

초기 F1 스타일 차량 대신, 프로젝트 분위기에 맞게 가볍고 웃긴 느낌의 `FunnyKart` 차량으로 바꿨습니다.
차량은 3D 오브젝트와 Rigidbody 기반으로 움직이며, 탑다운 카메라에서 방향과 움직임이 잘 보이도록 구성했습니다.

### 7. 랩, 섹터, 체크포인트 시스템 구현

결승선만 통과한다고 랩이 올라가지 않도록 체크포인트 검증을 넣었습니다.
플레이어는 정해진 순서대로 체크포인트를 지나야 하고, 3랩을 모두 정상 완료하면 레이스 결과 JSON이 생성됩니다.

Unity에서 생성하는 결과는 웹 플랫폼이 받는 schema와 맞춰져 있습니다.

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
    },
    {
      "lap": 2,
      "lapTimeMs": 60000,
      "sector1Ms": 20000,
      "sector2Ms": 20000,
      "sector3Ms": 20000
    },
    {
      "lap": 3,
      "lapTimeMs": 60000,
      "sector1Ms": 20000,
      "sector2Ms": 20000,
      "sector3Ms": 20000
    }
  ],
  "clientVersion": "unity-mvp"
}
```

### 8. HUD와 결과 화면 구성

게임 안에서는 현재 랩, 현재 기록, 전체 시간, 섹터, 베스트 랩, 경고 메시지를 볼 수 있습니다.
3랩을 완주하면 결과 패널이 열리고, 랩별 기록과 섹터 기록을 확인할 수 있습니다.

### 9. 트랙 환경 정리

초기에는 트랙 안쪽 필드에 장식 오브젝트가 많아 주행 라인이 잘 보이지 않았습니다.
최종적으로는 트랙과 차량이 가장 잘 보이도록 중앙 필드를 비우고, 불필요한 오브젝트를 제거했습니다. 나무와 장식 요소는 주행에 방해되지 않는 트랙 바깥쪽 중심으로 정리했습니다.

### 10. Unity WebGL과 Next.js 연결

Unity WebGL 빌드 결과물을 `public/unity`에 배치하고, Next.js의 `/game` 페이지에서 동적으로 불러오도록 연결했습니다.
Unity에서 3랩 완주 결과가 나오면 `postMessage`로 Next.js에 전달되고, Next.js는 origin과 payload를 검증한 뒤 저장 API를 호출합니다.

## 기술 스택

- Next.js 14 App Router
- TypeScript
- Tailwind CSS
- Supabase Auth
- Supabase PostgreSQL
- Supabase RLS
- Unity WebGL
- Zod

## 실행 방법

의존성을 설치합니다.

```sh
npm install
```

환경 변수를 준비합니다.

```txt
NEXT_PUBLIC_SUPABASE_URL=
NEXT_PUBLIC_SUPABASE_ANON_KEY=
SUPABASE_SERVICE_ROLE_KEY=

NEXT_PUBLIC_UNITY_BUILD_URL=/unity
NEXT_PUBLIC_APP_ORIGIN=http://localhost:3000
NEXT_PUBLIC_UNITY_ORIGIN=http://localhost:3000
```

개발 서버를 실행합니다.

```sh
npm run dev
```

브라우저에서 접속합니다.

```txt
http://localhost:3000
```

## Unity WebGL 파일 구조

Unity WebGL 빌드 파일은 Next.js의 `public/unity` 아래에 둡니다.

```txt
public/unity/
  Build/
    unity-build.loader.js
    unity-build.data
    unity-build.framework.js
    unity-build.wasm
```

`NEXT_PUBLIC_UNITY_BUILD_URL=/unity`로 설정하면 `/game` 페이지가 위 파일들을 불러옵니다.

## 확인 명령

작업 후에는 아래 명령으로 타입과 빌드 상태를 확인했습니다.

```sh
npm run typecheck
npm run lint
npm run build
```

## 데이터 저장 방식

레이스 기록은 Supabase PostgreSQL에 저장됩니다.
클라이언트가 직접 기록을 DB에 넣지 않고, 서버 API가 로그인 사용자와 기록 유효성을 확인한 뒤 저장합니다.

저장되는 주요 기록은 다음과 같습니다.

- 1~3랩 기록
- 각 랩의 섹터 1, 2, 3 기록
- 총 기록
- 베스트 랩
- 섹터별 최고 기록
- 차량 색상
- 기록 생성 시간

순위표는 유저별 최고 기록 1개만 사용해 상위 20개를 보여줍니다.
