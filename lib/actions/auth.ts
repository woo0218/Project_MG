"use server";

import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import { createClient } from "@/lib/supabase/server";
import { getAppOrigin, hasSupabaseEnv } from "@/lib/supabase/env";

export type AuthFormState = {
  error?: string;
  message?: string;
};

function getCredentials(formData: FormData) {
  return {
    email: String(formData.get("email") || "").trim(),
    password: String(formData.get("password") || "")
  };
}

export async function login(_prevState: AuthFormState, formData: FormData): Promise<AuthFormState> {
  if (!hasSupabaseEnv()) {
    return { error: "Supabase 환경 변수가 설정되지 않았습니다." };
  }

  const { email, password } = getCredentials(formData);
  if (!email || !password) {
    return { error: "이메일과 비밀번호를 모두 입력해 주세요." };
  }

  const supabase = createClient();
  const { error } = await supabase.auth.signInWithPassword({ email, password });

  if (error) {
    return { error: "로그인에 실패했습니다. 이메일과 비밀번호를 다시 확인해 주세요." };
  }

  revalidatePath("/", "layout");
  redirect("/");
}

export async function signup(_prevState: AuthFormState, formData: FormData): Promise<AuthFormState> {
  if (!hasSupabaseEnv()) {
    return { error: "Supabase 환경 변수가 설정되지 않았습니다." };
  }

  const { email, password } = getCredentials(formData);
  if (!email || !password) {
    return { error: "이메일과 비밀번호를 모두 입력해 주세요." };
  }

  if (password.length < 6) {
    return { error: "비밀번호는 6자 이상으로 입력해 주세요." };
  }

  const supabase = createClient();
  const { data, error } = await supabase.auth.signUp({
    email,
    password,
    options: {
      emailRedirectTo: `${getAppOrigin()}/auth/callback?next=/setup`
    }
  });

  if (error) {
    return { error: "회원가입에 실패했습니다. 이미 가입된 이메일인지 확인해 주세요." };
  }

  if (data.user && !data.session) {
    return { message: "가입 확인 메일을 보냈습니다. 메일의 링크를 눌러 인증을 마치면 계속 진행할 수 있습니다." };
  }

  revalidatePath("/", "layout");
  redirect("/setup");
}

export async function signInWithOAuth(formData: FormData) {
  if (!hasSupabaseEnv()) {
    redirect("/login?error=missing-env");
  }

  const provider = String(formData.get("provider") || "");
  if (provider !== "google" && provider !== "github") {
    redirect("/login?error=invalid-provider");
  }

  const supabase = createClient();
  const { data, error } = await supabase.auth.signInWithOAuth({
    provider,
    options: {
      redirectTo: `${getAppOrigin()}/auth/callback?next=/setup`
    }
  });

  if (error || !data.url) {
    redirect("/login?error=oauth-failed");
  }

  redirect(data.url);
}

export async function logout() {
  if (hasSupabaseEnv()) {
    const supabase = createClient();
    await supabase.auth.signOut();
  }

  revalidatePath("/", "layout");
  redirect("/");
}
