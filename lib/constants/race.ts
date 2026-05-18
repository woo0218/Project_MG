export const CAR_COLORS = ["red", "orange", "yellow", "green", "blue", "navy", "purple"] as const;

export type CarColor = (typeof CAR_COLORS)[number];

export const CAR_COLOR_MAP: Record<CarColor, { label: string; hex: string }> = {
  red: { label: "레드", hex: "#E10600" },
  orange: { label: "오렌지", hex: "#FF8700" },
  yellow: { label: "옐로우", hex: "#FFD700" },
  green: { label: "그린", hex: "#00D2BE" },
  blue: { label: "블루", hex: "#1E90FF" },
  navy: { label: "네이비", hex: "#003082" },
  purple: { label: "퍼플", hex: "#9B59B6" }
};

export const RACE_CONSTANTS = {
  LAP_COUNT: 3,
  MIN_LAP_TIME_MS: 30_000,
  MAX_LAP_TIME_MS: 600_000,
  MIN_SECTOR_MS: 5_000,
  SECTOR_SUM_TOLERANCE: 10,
  FINISH_COOLDOWN_MS: 5_000
} as const;

export const CLIENT_VERSION = "mvp";
