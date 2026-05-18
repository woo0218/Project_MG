import { CAR_COLOR_MAP, type CarColor } from "@/lib/constants/race";
import { formatMs } from "@/lib/utils/formatTime";
import type { LeaderboardRecord } from "@/types/database";

function rankClass(rank: number) {
  if (rank === 1) return "text-gold";
  if (rank === 2) return "text-silver";
  if (rank === 3) return "text-bronze";
  return "text-white";
}

export function LeaderboardRow({ record }: { record: LeaderboardRecord }) {
  const color = record.car_color as CarColor;

  return (
    <tr className="border-b border-border align-top last:border-b-0">
      <td className={`px-5 py-4 font-mono text-xl font-black ${rankClass(record.rank)}`}>#{record.rank}</td>
      <td className="px-5 py-4">
        <div className="font-bold">{record.nickname}</div>
        <div className="mt-2 flex items-center gap-2 text-xs uppercase text-muted">
          <span
            className="h-3 w-3 border border-white/20"
            style={{ backgroundColor: CAR_COLOR_MAP[color]?.hex || "#E10600" }}
          />
          {CAR_COLOR_MAP[color]?.label || record.car_color}
        </div>
      </td>
      <td className="tabular px-5 py-4 font-mono font-black">{formatMs(record.total_time_ms)}</td>
      <td className="tabular px-5 py-4 font-mono">{formatMs(record.best_lap_ms)}</td>
      <td className="px-5 py-4 text-sm text-muted">
        <div className="tabular font-mono">
          섹터 1 {formatMs(record.best_sector1_ms)} / 섹터 2 {formatMs(record.best_sector2_ms)} / 섹터 3{" "}
          {formatMs(record.best_sector3_ms)}
        </div>
        <div className="mt-2">
          랩 기록: {formatMs(record.lap1_time_ms)}, {formatMs(record.lap2_time_ms)}, {formatMs(record.lap3_time_ms)}
        </div>
      </td>
      <td className="px-5 py-4 text-sm text-muted">{new Date(record.created_at).toLocaleDateString("ko-KR")}</td>
    </tr>
  );
}
