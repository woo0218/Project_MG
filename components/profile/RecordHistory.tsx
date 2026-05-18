import { formatMs } from "@/lib/utils/formatTime";
import { CAR_COLOR_MAP, type CarColor } from "@/lib/constants/race";
import type { RaceHistoryRecord } from "@/types/database";

export function RecordHistory({ records }: { records: RaceHistoryRecord[] }) {
  if (records.length === 0) {
    return <div className="mt-8 border border-border bg-surface p-8 text-muted">아직 저장한 레이스 기록이 없습니다.</div>;
  }

  return (
    <div className="mt-8 grid gap-4">
      {records.map((record) => (
        <article key={record.id} className="border border-border bg-surface p-5">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-xs font-black uppercase tracking-[0.25em] text-primary">
                {CAR_COLOR_MAP[record.car_color as CarColor]?.label || record.car_color}
              </p>
              <h2 className="mt-2 font-mono text-2xl font-black tabular">{formatMs(record.total_time_ms)}</h2>
            </div>
            <p className="text-sm text-muted">{new Date(record.created_at).toLocaleString("ko-KR")}</p>
          </div>
          <div className="mt-4 grid grid-cols-3 gap-3 text-sm">
            <div className="border border-border p-3">
              <p className="text-muted">1랩</p>
              <p className="font-mono tabular">{formatMs(record.lap1_time_ms)}</p>
              <p className="mt-2 font-mono text-xs tabular text-muted">
                섹터 1 {formatMs(record.lap1_sector1_ms)}
                <br />
                섹터 2 {formatMs(record.lap1_sector2_ms)}
                <br />
                섹터 3 {formatMs(record.lap1_sector3_ms)}
              </p>
            </div>
            <div className="border border-border p-3">
              <p className="text-muted">2랩</p>
              <p className="font-mono tabular">{formatMs(record.lap2_time_ms)}</p>
              <p className="mt-2 font-mono text-xs tabular text-muted">
                섹터 1 {formatMs(record.lap2_sector1_ms)}
                <br />
                섹터 2 {formatMs(record.lap2_sector2_ms)}
                <br />
                섹터 3 {formatMs(record.lap2_sector3_ms)}
              </p>
            </div>
            <div className="border border-border p-3">
              <p className="text-muted">3랩</p>
              <p className="font-mono tabular">{formatMs(record.lap3_time_ms)}</p>
              <p className="mt-2 font-mono text-xs tabular text-muted">
                섹터 1 {formatMs(record.lap3_sector1_ms)}
                <br />
                섹터 2 {formatMs(record.lap3_sector2_ms)}
                <br />
                섹터 3 {formatMs(record.lap3_sector3_ms)}
              </p>
            </div>
          </div>
          <div className="mt-3 grid grid-cols-4 gap-3 text-xs text-muted">
            <div className="border border-border p-3">
              <p>베스트 랩</p>
              <p className="font-mono tabular text-white">{formatMs(record.best_lap_ms)}</p>
            </div>
            <div className="border border-border p-3">
              <p>최고 섹터 1</p>
              <p className="font-mono tabular text-white">{formatMs(record.best_sector1_ms)}</p>
            </div>
            <div className="border border-border p-3">
              <p>최고 섹터 2</p>
              <p className="font-mono tabular text-white">{formatMs(record.best_sector2_ms)}</p>
            </div>
            <div className="border border-border p-3">
              <p>최고 섹터 3</p>
              <p className="font-mono tabular text-white">{formatMs(record.best_sector3_ms)}</p>
            </div>
          </div>
        </article>
      ))}
    </div>
  );
}
