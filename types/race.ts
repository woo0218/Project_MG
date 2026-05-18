import type { z } from "zod";
import type { raceResultSchema } from "@/lib/schemas/race";

export type LapData = {
  lap: 1 | 2 | 3;
  lapTimeMs: number;
  sector1Ms: number;
  sector2Ms: number;
  sector3Ms: number;
};

export type RaceResult = z.infer<typeof raceResultSchema>;

export type RaceSaveRecord = {
  id: string;
  total_time_ms: number;
  best_lap_ms: number;
  best_sector1_ms: number;
  best_sector2_ms: number;
  best_sector3_ms: number;
  created_at: string;
};

export type RaceSaveError =
  | "INVALID_PAYLOAD"
  | "UNAUTHORIZED"
  | "PROFILE_REQUIRED"
  | "TOTAL_MISMATCH"
  | "NEGATIVE_TIME"
  | "LAP_TOO_FAST"
  | "LAP_TOO_SLOW"
  | "SECTOR_TOO_FAST"
  | "SECTOR_SUM_MISMATCH"
  | "INVALID_CAR_COLOR"
  | "SERVER_ERROR";

export type RaceSaveResponse =
  | {
      success: true;
      duplicate: boolean;
      record: RaceSaveRecord;
    }
  | {
      success: false;
      error: RaceSaveError;
    };
