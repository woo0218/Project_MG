import { RACE_CONSTANTS } from "@/lib/constants/race";
import type { LapData, RaceSaveError } from "@/types/race";

export type RaceValidationResult =
  | {
      valid: true;
    }
  | {
      valid: false;
      error: RaceSaveError;
    };

export function validateRaceRecord({
  totalTimeMs,
  laps
}: {
  totalTimeMs: number;
  laps: LapData[];
}): RaceValidationResult {
  for (const lap of laps) {
    const { lapTimeMs, sector1Ms, sector2Ms, sector3Ms } = lap;

    if (lapTimeMs <= 0 || sector1Ms <= 0 || sector2Ms <= 0 || sector3Ms <= 0) {
      return { valid: false, error: "NEGATIVE_TIME" };
    }

    if (lapTimeMs < RACE_CONSTANTS.MIN_LAP_TIME_MS) {
      return { valid: false, error: "LAP_TOO_FAST" };
    }

    if (lapTimeMs > RACE_CONSTANTS.MAX_LAP_TIME_MS) {
      return { valid: false, error: "LAP_TOO_SLOW" };
    }

    if ([sector1Ms, sector2Ms, sector3Ms].some((sectorMs) => sectorMs < RACE_CONSTANTS.MIN_SECTOR_MS)) {
      return { valid: false, error: "SECTOR_TOO_FAST" };
    }

    const sectorSum = sector1Ms + sector2Ms + sector3Ms;
    if (Math.abs(sectorSum - lapTimeMs) > RACE_CONSTANTS.SECTOR_SUM_TOLERANCE) {
      return { valid: false, error: "SECTOR_SUM_MISMATCH" };
    }
  }

  const serverTotal = laps.reduce((acc, lap) => acc + lap.lapTimeMs, 0);
  if (Math.abs(serverTotal - totalTimeMs) > RACE_CONSTANTS.SECTOR_SUM_TOLERANCE) {
    return { valid: false, error: "TOTAL_MISMATCH" };
  }

  return { valid: true };
}
