import { ProfileForm } from "@/components/profile/ProfileForm";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";

export default async function SetupPage() {
  let profile: { nickname: string | null; selected_car_color: string | null } | null = null;

  if (hasSupabaseEnv()) {
    const supabase = createClient();
    const {
      data: { user }
    } = await supabase.auth.getUser();

    if (user) {
      const { data } = await supabase
        .from("profiles")
        .select("nickname, selected_car_color")
        .eq("id", user.id)
        .maybeSingle();
      profile = data;
    }
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-bg text-white">
      <section className="w-[560px] border border-border bg-surface p-8">
        <p className="text-sm font-black uppercase tracking-[0.3em] text-primary">드라이버 설정</p>
        <h1 className="mt-4 text-4xl font-black uppercase">프로필</h1>
        <p className="mt-4 text-muted">기록을 저장하려면 먼저 닉네임과 차량 색상을 정해 주세요.</p>
        <ProfileForm nickname={profile?.nickname} selectedCarColor={profile?.selected_car_color} />
      </section>
    </main>
  );
}
