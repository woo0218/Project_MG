import Link from "next/link";
import { AuthForms } from "@/components/auth/AuthForms";

export default function LoginPage() {
  return (
    <main className="flex min-h-screen items-center justify-center bg-bg px-8 text-white">
      <section className="w-[560px]">
        <p className="text-sm font-black uppercase tracking-[0.3em] text-primary">계정</p>
        <h1 className="mt-4 text-4xl font-black uppercase">로그인</h1>
        <p className="mt-4 text-muted">이메일과 비밀번호로 접속해 주세요. 소셜 로그인은 이번 MVP 범위에 포함하지 않았습니다.</p>
        <AuthForms />
        <Link href="/" className="mt-6 inline-block text-sm font-bold uppercase text-muted hover:text-white">
          홈으로 돌아가기
        </Link>
      </section>
    </main>
  );
}
