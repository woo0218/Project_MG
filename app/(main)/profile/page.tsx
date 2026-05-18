import Link from "next/link";
import { RecordHistory } from "@/components/profile/RecordHistory";
import { CAR_COLOR_MAP, type CarColor } from "@/lib/constants/race";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";
import type { Profile, RaceHistoryRecord } from "@/types/database";

export default async function ProfilePage() {
  let profile: Profile | null = null;
  let records: RaceHistoryRecord[] = [];
  let isLoggedIn = false;

  if (hasSupabaseEnv()) {
    const supabase = createClient();
    const {
      data: { user }
    } = await supabase.auth.getUser();

    isLoggedIn = Boolean(user);

    if (user) {
      const { data: profileData } = await supabase.from("profiles").select("*").eq("id", user.id).maybeSingle();
      profile = profileData as Profile | null;

      const { data: recordsData } = await supabase
        .from("race_records")
        .select(
          `
          id,
          user_id,
          car_color,
          total_time_ms,
          lap1_time_ms,
          lap1_sector1_ms,
          lap1_sector2_ms,
          lap1_sector3_ms,
          lap2_time_ms,
          lap2_sector1_ms,
          lap2_sector2_ms,
          lap2_sector3_ms,
          lap3_time_ms,
          lap3_sector1_ms,
          lap3_sector2_ms,
          lap3_sector3_ms,
          best_lap_ms,
          best_sector1_ms,
          best_sector2_ms,
          best_sector3_ms,
          created_at
        `
        )
        .eq("user_id", user.id)
        .order("created_at", { ascending: false })
        .limit(20);

      records = (recordsData || []) as RaceHistoryRecord[];
    }
  }

  return (
    <section>
      <p className="text-sm font-black uppercase tracking-[0.3em] text-primary">내 정보</p>
      <h1 className="mt-3 text-5xl font-black uppercase">나의 레이스 기록</h1>
      {!isLoggedIn ? (
        <Link href="/login" className="mt-8 inline-block bg-primary px-6 py-3 text-sm font-black uppercase">
          로그인하기
        </Link>
      ) : (
        <>
          <div className="mt-8 border border-border bg-surface p-6">
            <p className="text-xs font-black uppercase tracking-[0.25em] text-muted">드라이버</p>
            <h2 className="mt-2 text-2xl font-black">{profile?.nickname || "닉네임을 설정해 주세요"}</h2>
            <p className="mt-1 text-muted">
              선택한 색상:{" "}
              {profile?.selected_car_color
                ? CAR_COLOR_MAP[profile.selected_car_color as CarColor]?.label || profile.selected_car_color
                : "아직 선택하지 않음"}
            </p>
            <Link href="/setup" className="mt-5 inline-block border border-border px-4 py-2 text-sm font-black uppercase">
              프로필 수정
            </Link>
          </div>
          <RecordHistory records={records} />
        </>
      )}
    </section>
  );
}
