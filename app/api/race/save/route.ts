import { NextResponse } from "next/server";
import { CLIENT_VERSION } from "@/lib/constants/race";
import { raceResultSchema } from "@/lib/schemas/race";
import { hasSupabaseEnv } from "@/lib/supabase/env";
import { createClient } from "@/lib/supabase/server";
import { createServiceClient } from "@/lib/supabase/service";
import { validateRaceRecord } from "@/lib/utils/validateRecord";
import type { LapData, RaceSaveError, RaceSaveRecord, RaceSaveResponse } from "@/types/race";

const RECORD_SELECT = `
  id,
  total_time_ms,
  best_lap_ms,
  best_sector1_ms,
  best_sector2_ms,
  best_sector3_ms,
  created_at
`;

function failure(error: RaceSaveError, status: number) {
  return NextResponse.json<RaceSaveResponse>({ success: false, error }, { status });
}

async function findExistingRecord(serviceSupabase: ReturnType<typeof createServiceClient>, userId: string, clientRaceId: string) {
  const { data } = await serviceSupabase
    .from("race_records")
    .select(RECORD_SELECT)
    .eq("user_id", userId)
    .eq("client_race_id", clientRaceId)
    .maybeSingle();

  return data as RaceSaveRecord | null;
}

export async function POST(request: Request) {
  if (!hasSupabaseEnv()) {
    return failure("SERVER_ERROR", 500);
  }

  const supabase = createClient();
  const {
    data: { user }
  } = await supabase.auth.getUser();

  if (!user) {
    return failure("UNAUTHORIZED", 401);
  }

  let body: unknown;
  try {
    body = await request.json();
  } catch {
    return failure("INVALID_PAYLOAD", 400);
  }

  const parsed = raceResultSchema.safeParse(body);
  if (!parsed.success) {
    return failure("INVALID_PAYLOAD", 400);
  }

  const { clientRaceId, carColor, totalTimeMs, laps, clientVersion } = parsed.data;

  const { data: profile } = await supabase
    .from("profiles")
    .select("id, nickname")
    .eq("id", user.id)
    .maybeSingle();

  if (!profile || !String(profile.nickname || "").trim()) {
    return failure("PROFILE_REQUIRED", 403);
  }

  const validation = validateRaceRecord({ totalTimeMs, laps: laps as LapData[] });
  if (!validation.valid) {
    return failure(validation.error, 400);
  }

  const serviceSupabase = createServiceClient();
  const existing = await findExistingRecord(serviceSupabase, user.id, clientRaceId);

  if (existing) {
    return NextResponse.json<RaceSaveResponse>({
      success: true,
      duplicate: true,
      record: existing
    });
  }

  const [lap1, lap2, lap3] = laps;
  const { data, error } = await serviceSupabase
    .from("race_records")
    .insert({
      user_id: user.id,
      client_race_id: clientRaceId,
      car_color: carColor,
      lap1_time_ms: lap1.lapTimeMs,
      lap1_sector1_ms: lap1.sector1Ms,
      lap1_sector2_ms: lap1.sector2Ms,
      lap1_sector3_ms: lap1.sector3Ms,
      lap2_time_ms: lap2.lapTimeMs,
      lap2_sector1_ms: lap2.sector1Ms,
      lap2_sector2_ms: lap2.sector2Ms,
      lap2_sector3_ms: lap2.sector3Ms,
      lap3_time_ms: lap3.lapTimeMs,
      lap3_sector1_ms: lap3.sector1Ms,
      lap3_sector2_ms: lap3.sector2Ms,
      lap3_sector3_ms: lap3.sector3Ms,
      is_valid: true,
      is_flagged: false,
      client_version: clientVersion || CLIENT_VERSION
    })
    .select(RECORD_SELECT)
    .single();

  if (error) {
    if (error.code === "23505") {
      const raceConditionExisting = await findExistingRecord(serviceSupabase, user.id, clientRaceId);

      if (raceConditionExisting) {
        return NextResponse.json<RaceSaveResponse>({
          success: true,
          duplicate: true,
          record: raceConditionExisting
        });
      }
    }

    return failure("SERVER_ERROR", 500);
  }

  return NextResponse.json<RaceSaveResponse>({
    success: true,
    duplicate: false,
    record: data as RaceSaveRecord
  });
}
