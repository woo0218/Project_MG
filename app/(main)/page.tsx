import Link from "next/link";

export default function HomePage() {
  return (
    <section className="grid min-h-[720px] grid-cols-[1.2fr_0.8fr] gap-10">
      <div className="flex flex-col justify-center border-l-4 border-primary pl-10">
        <p className="text-sm font-black uppercase tracking-[0.35em] text-primary">3랩 타임어택</p>
        <h1 className="mt-5 max-w-5xl text-7xl font-black uppercase leading-none">
          딱 세 바퀴, 가장 깔끔한 기록으로.
        </h1>
        <p className="mt-8 max-w-2xl text-lg leading-8 text-muted">
          웹에서 바로 달리고, 로그인하면 내 기록을 저장할 수 있는 데스크톱 레이싱 MVP입니다.
        </p>
        <div className="mt-10 flex gap-4">
          <Link href="/game" className="bg-primary px-8 py-4 text-sm font-black uppercase">
            바로 달리기
          </Link>
          <Link href="/leaderboard" className="border border-border px-8 py-4 text-sm font-black uppercase">
            순위표 보기
          </Link>
        </div>
      </div>
      <div className="grid content-center gap-4">
        {[
          ["비로그인 플레이", "로그인하지 않아도 먼저 레이스를 체험할 수 있습니다."],
          ["기록 저장", "로그인 후 닉네임 설정을 마치면 완주 기록을 저장합니다."],
          ["상위 20위", "순위표는 각 드라이버의 가장 좋은 유효 기록만 보여줍니다."]
        ].map(([title, body]) => (
          <div key={title} className="border border-border bg-surface p-6">
            <p className="text-xs font-black uppercase tracking-[0.25em] text-primary">{title}</p>
            <p className="mt-3 leading-7 text-muted">{body}</p>
          </div>
        ))}
      </div>
    </section>
  );
}
