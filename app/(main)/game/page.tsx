import { GameCanvas } from "@/components/game/GameCanvas";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";

export default async function GamePage() {
  let isLoggedIn = false;

  if (hasSupabaseEnv()) {
    const supabase = createClient();
    const {
      data: { user }
    } = await supabase.auth.getUser();
    isLoggedIn = Boolean(user);
  }

  return (
    <section>
      <p className="text-sm font-black uppercase tracking-[0.3em] text-primary">레이스</p>
      <h1 className="mt-3 text-5xl font-black uppercase">타임어택 시작</h1>
      <div className="mt-8">
        <GameCanvas isLoggedIn={isLoggedIn} />
      </div>
    </section>
  );
}
