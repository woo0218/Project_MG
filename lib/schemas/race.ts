import { z } from "zod";
import { CAR_COLORS } from "@/lib/constants/race";

const lapDataSchema = z.object({
  lap: z.union([z.literal(1), z.literal(2), z.literal(3)]),
  lapTimeMs: z.number().int().positive(),
  sector1Ms: z.number().int().positive(),
  sector2Ms: z.number().int().positive(),
  sector3Ms: z.number().int().positive()
});

export const raceResultSchema = z.object({
  clientRaceId: z.string().min(1).max(100),
  carColor: z.enum(CAR_COLORS),
  totalTimeMs: z.number().int().positive(),
  laps: z.array(lapDataSchema).length(3),
  clientVersion: z.string().max(50).optional()
});
