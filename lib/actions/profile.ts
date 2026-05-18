"use server";

import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import { updateProfileSchema } from "@/lib/schemas/profile";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";

export type ProfileFormState = {
  error?: string;
};

export async function updateProfile(_prevState: ProfileFormState, formData: FormData): Promise<ProfileFormState> {
  if (!hasSupabaseEnv()) {
    return { error: "Supabase 환경 변수가 설정되지 않았습니다." };
  }

  const supabase = createClient();
  const {
    data: { user }
  } = await supabase.auth.getUser();

  if (!user) {
    return { error: "로그인이 필요합니다." };
  }

  const parsed = updateProfileSchema.safeParse({
    nickname: formData.get("nickname"),
    selected_car_color: formData.get("selected_car_color")
  });

  if (!parsed.success) {
    return { error: parsed.error.issues[0]?.message || "프로필 정보를 다시 확인해 주세요." };
  }

  const { error } = await supabase.from("profiles").upsert({
    id: user.id,
    nickname: parsed.data.nickname,
    selected_car_color: parsed.data.selected_car_color
  });

  if (error) {
    if (error.code === "23505") {
      return { error: "이미 사용 중인 닉네임입니다." };
    }

    return { error: "프로필을 저장하는 중 문제가 생겼습니다. 잠시 후 다시 시도해 주세요." };
  }

  revalidatePath("/", "layout");
  redirect("/game");
}
