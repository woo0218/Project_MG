import Link from "next/link";
import { ReactNode } from "react";
import { logout } from "@/lib/actions/auth";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";

const navItems = [
  { href: "/", label: "홈" },
  { href: "/game", label: "레이스" },
  { href: "/leaderboard", label: "순위표" },
  { href: "/profile", label: "내 기록" }
];

export default async function MainLayout({ children }: { children: ReactNode }) {
  let isLoggedIn = false;

  if (hasSupabaseEnv()) {
    const supabase = createClient();
    const {
      data: { user }
    } = await supabase.auth.getUser();
    isLoggedIn = Boolean(user);
  }

  return (
    <div className="min-h-screen bg-bg text-white">
      <header className="border-b border-border bg-surface">
        <div className="mx-auto flex min-w-[1280px] max-w-[1440px] items-center justify-between px-10 py-5">
          <Link href="/" className="flex items-center gap-3">
            <span className="h-3 w-12 bg-primary" />
            <span className="text-lg font-black uppercase tracking-[0.2em]">Project MG</span>
          </Link>
          <nav className="flex items-center gap-2">
            {navItems.map((item) => (
              <Link
                key={item.href}
                href={item.href}
                className="border border-border px-4 py-2 text-sm font-black uppercase text-muted transition hover:border-primary hover:text-white"
              >
                {item.label}
              </Link>
            ))}
            {isLoggedIn ? (
              <form action={logout}>
                <button className="bg-primary px-4 py-2 text-sm font-black uppercase">로그아웃</button>
              </form>
            ) : (
              <Link href="/login" className="bg-primary px-4 py-2 text-sm font-black uppercase">
                로그인
              </Link>
            )}
          </nav>
        </div>
      </header>
      <main className="mx-auto min-w-[1280px] max-w-[1440px] px-10 py-8">{children}</main>
    </div>
  );
}
