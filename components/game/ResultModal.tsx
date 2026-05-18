"use client";

import { formatMs } from "@/lib/utils/formatTime";
import type { RaceSaveError, RaceSaveResponse } from "@/types/race";

function getSaveErrorMessage(error: RaceSaveError | "LOGIN_REQUIRED") {
  switch (error) {
    case "LOGIN_REQUIRED":
      return "기록을 저장하려면 로그인한 뒤 드라이버 설정을 마쳐 주세요.";
    case "UNAUTHORIZED":
      return "로그인이 필요합니다. 다시 로그인한 뒤 기록 저장을 시도해 주세요.";
    case "PROFILE_REQUIRED":
      return "닉네임과 차량 색상을 먼저 설정해 주세요.";
    case "INVALID_PAYLOAD":
      return "레이스 기록 형식이 올바르지 않습니다. 다시 완주해 주세요.";
    case "TOTAL_MISMATCH":
      return "총 기록과 랩 기록의 합이 맞지 않아 저장할 수 없습니다.";
    case "NEGATIVE_TIME":
      return "기록 시간이 올바르지 않아 저장할 수 없습니다.";
    case "LAP_TOO_FAST":
      return "랩 기록이 비정상적으로 빨라 저장할 수 없습니다.";
    case "LAP_TOO_SLOW":
      return "랩 기록이 제한 시간을 초과해 저장할 수 없습니다.";
    case "SECTOR_TOO_FAST":
      return "섹터 기록이 비정상적으로 빨라 저장할 수 없습니다.";
    case "SECTOR_SUM_MISMATCH":
      return "섹터 기록의 합이 랩 기록과 맞지 않아 저장할 수 없습니다.";
    case "INVALID_CAR_COLOR":
      return "선택한 차량 색상을 확인해 주세요.";
    case "SERVER_ERROR":
    default:
      return "기록을 저장하는 중 문제가 생겼습니다. 잠시 후 다시 시도해 주세요.";
  }
}

export function ResultModal({
  response,
  onClose
}: {
  response: RaceSaveResponse | { success: false; error: "LOGIN_REQUIRED" } | null;
  onClose: () => void;
}) {
  if (!response) {
    return null;
  }

  return (
    <div className="fixed inset-0 z-50 grid place-items-center bg-black/70">
      <section className="w-[520px] border border-border bg-surface p-8 shadow-2xl">
        <p className="text-sm font-black uppercase tracking-[0.3em] text-primary">레이스 결과</p>
        {response.success ? (
          <>
            <h2 className="mt-4 text-3xl font-black uppercase">
              {response.duplicate ? "이미 저장된 기록입니다" : "기록을 저장했습니다"}
            </h2>
            <div className="mt-6 grid gap-3 text-sm">
              <div className="flex justify-between border-b border-border pb-2">
                <span className="text-muted">총 기록</span>
                <span className="tabular font-mono">{formatMs(response.record.total_time_ms)}</span>
              </div>
              <div className="flex justify-between border-b border-border pb-2">
                <span className="text-muted">베스트 랩</span>
                <span className="tabular font-mono">{formatMs(response.record.best_lap_ms)}</span>
              </div>
              <div className="flex justify-between border-b border-border pb-2">
                <span className="text-muted">최고 섹터</span>
                <span className="tabular font-mono">
                  {formatMs(response.record.best_sector1_ms)} / {formatMs(response.record.best_sector2_ms)} /{" "}
                  {formatMs(response.record.best_sector3_ms)}
                </span>
              </div>
            </div>
          </>
        ) : (
          <>
            <h2 className="mt-4 text-3xl font-black uppercase">
              {response.error === "LOGIN_REQUIRED" ? "로그인이 필요합니다" : "저장하지 못했습니다"}
            </h2>
            <p className="mt-4 text-muted">{getSaveErrorMessage(response.error)}</p>
          </>
        )}
        <button onClick={onClose} className="mt-8 bg-primary px-6 py-3 text-sm font-black uppercase">
          닫기
        </button>
      </section>
    </div>
  );
}
