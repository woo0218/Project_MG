import type { LeaderboardRecord } from "@/types/database";
import { LeaderboardRow } from "@/components/leaderboard/LeaderboardRow";

export function LeaderboardTable({ records }: { records: LeaderboardRecord[] }) {
  if (records.length === 0) {
    return <div className="border border-border bg-surface p-8 text-muted">아직 저장된 레이스 기록이 없습니다.</div>;
  }

  return (
    <table className="w-full border-collapse border border-border bg-surface text-left">
      <thead>
        <tr className="border-b border-border text-xs uppercase tracking-[0.2em] text-muted">
          <th className="px-5 py-4">순위</th>
          <th className="px-5 py-4">드라이버</th>
          <th className="px-5 py-4">총 기록</th>
          <th className="px-5 py-4">베스트 랩</th>
          <th className="px-5 py-4">섹터 기록</th>
          <th className="px-5 py-4">저장일</th>
        </tr>
      </thead>
      <tbody>
        {records.map((record) => (
          <LeaderboardRow key={record.id} record={record} />
        ))}
      </tbody>
    </table>
  );
}
