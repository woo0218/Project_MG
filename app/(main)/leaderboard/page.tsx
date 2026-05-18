import { LeaderboardTable } from "@/components/leaderboard/LeaderboardTable";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";
import type { LeaderboardRecord } from "@/types/database";

export default async function LeaderboardPage() {
  let records: LeaderboardRecord[] = [];

  if (hasSupabaseEnv()) {
    const supabase = createClient();
    const { data } = await supabase.rpc("get_leaderboard", { p_limit: 20 });
    records = (data || []) as LeaderboardRecord[];
  }

  return (
    <section>
      <p className="text-sm font-black uppercase tracking-[0.3em] text-primary">순위표</p>
      <h1 className="mt-3 text-5xl font-black uppercase">상위 20위</h1>
      <div className="mt-8">
        <LeaderboardTable records={records} />
      </div>
    </section>
  );
}
