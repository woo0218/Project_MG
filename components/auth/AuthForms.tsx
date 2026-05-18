"use client";

import { useFormState, useFormStatus } from "react-dom";
import { login, signInWithOAuth, signup, type AuthFormState } from "@/lib/actions/auth";

const initialState: AuthFormState = {};

function SubmitButton({ label }: { label: string }) {
  const { pending } = useFormStatus();

  return (
    <button
      type="submit"
      disabled={pending}
      className="bg-primary px-5 py-3 text-sm font-black uppercase text-white disabled:cursor-not-allowed disabled:opacity-50"
    >
      {pending ? "처리 중" : label}
    </button>
  );
}

function AuthForm({
  title,
  action,
  submitLabel
}: {
  title: string;
  action: typeof login;
  submitLabel: string;
}) {
  const [state, formAction] = useFormState(action, initialState);

  return (
    <form action={formAction} className="border border-border bg-surface p-6">
      <h2 className="text-xl font-black uppercase">{title}</h2>
      <div className="mt-5 grid gap-4">
        <label className="grid gap-2">
          <span className="text-xs font-black uppercase tracking-[0.2em] text-muted">이메일</span>
          <input
            name="email"
            type="email"
            required
            className="border border-border bg-bg px-4 py-3 text-white outline-none focus:border-primary"
          />
        </label>
        <label className="grid gap-2">
          <span className="text-xs font-black uppercase tracking-[0.2em] text-muted">비밀번호</span>
          <input
            name="password"
            type="password"
            required
            minLength={6}
            className="border border-border bg-bg px-4 py-3 text-white outline-none focus:border-primary"
          />
        </label>
      </div>
      <div className="mt-5 flex items-center gap-4">
        <SubmitButton label={submitLabel} />
        {state.error ? <p className="text-sm text-primary">{state.error}</p> : null}
        {state.message ? <p className="text-sm text-accent">{state.message}</p> : null}
      </div>
    </form>
  );
}

function SocialLoginButton({ provider, label }: { provider: "google" | "github"; label: string }) {
  return (
    <form action={signInWithOAuth}>
      <input type="hidden" name="provider" value={provider} />
      <button
        type="submit"
        className="w-full border border-border bg-bg px-5 py-3 text-sm font-black uppercase text-white transition hover:border-primary"
      >
        {label}
      </button>
    </form>
  );
}

export function AuthForms() {
  return (
    <div className="mt-8 grid gap-4">
      <section className="border border-border bg-surface p-6">
        <h2 className="text-xl font-black uppercase">간편 로그인</h2>
        <p className="mt-3 text-sm leading-6 text-muted">Google 또는 GitHub 계정으로 빠르게 시작할 수 있습니다.</p>
        <div className="mt-5 grid gap-3">
          <SocialLoginButton provider="google" label="Google로 계속하기" />
          <SocialLoginButton provider="github" label="GitHub로 계속하기" />
        </div>
      </section>
      <AuthForm title="로그인" action={login} submitLabel="로그인" />
      <AuthForm title="새 계정 만들기" action={signup} submitLabel="회원가입" />
    </div>
  );
}
