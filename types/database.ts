export type Json = string | number | boolean | null | { [key: string]: Json | undefined } | Json[];

export type Profile = {
  id: string;
  nickname: string;
  selected_car_color: string;
  created_at: string;
  updated_at: string;
};

export type LeaderboardRecord = {
  rank: number;
  id: string;
  user_id: string;
  nickname: string;
  car_color: string;
  total_time_ms: number;
  lap1_time_ms: number;
  lap1_sector1_ms: number;
  lap1_sector2_ms: number;
  lap1_sector3_ms: number;
  lap2_time_ms: number;
  lap2_sector1_ms: number;
  lap2_sector2_ms: number;
  lap2_sector3_ms: number;
  lap3_time_ms: number;
  lap3_sector1_ms: number;
  lap3_sector2_ms: number;
  lap3_sector3_ms: number;
  best_lap_ms: number;
  best_sector1_ms: number;
  best_sector2_ms: number;
  best_sector3_ms: number;
  created_at: string;
};

export type RaceHistoryRecord = Omit<LeaderboardRecord, "rank" | "nickname">;
