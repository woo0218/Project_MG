"use client";

import { useEffect, useRef, useState } from "react";
import { raceResultSchema } from "@/lib/schemas/race";
import type { RaceSaveResponse } from "@/types/race";
import { ResultModal } from "@/components/game/ResultModal";

type UnityInstance = {
  Quit?: () => Promise<void>;
};

declare global {
  interface Window {
    createUnityInstance?: (
      canvas: HTMLCanvasElement,
      config: {
        arguments?: string[];
        dataUrl: string;
        frameworkUrl: string;
        codeUrl: string;
        streamingAssetsUrl: string;
        companyName: string;
        productName: string;
        productVersion: string;
        showBanner?: (message: string, type: "error" | "warning" | string) => void;
        errorHandler?: (error: unknown) => boolean;
      },
      onProgress?: (progress: number) => void
    ) => Promise<UnityInstance>;
  }
}

const ALLOWED_ORIGINS = [
  process.env.NEXT_PUBLIC_APP_ORIGIN,
  process.env.NEXT_PUBLIC_UNITY_ORIGIN,
  ...(process.env.NODE_ENV === "development" ? ["http://localhost:3000"] : [])
].filter(Boolean) as string[];

const UNITY_BUILD_FILE_BASENAME = "unity-build";

function debugUnityMessage(message: string, data?: unknown) {
  if (process.env.NODE_ENV !== "development") {
    return;
  }

  console.debug(`[GameCanvas:UnityDebug] ${message}`, data ?? "");
}

function getErrorMessage(error: unknown) {
  if (error instanceof Error) {
    return error.message;
  }

  if (typeof error === "string") {
    return error;
  }

  return "알 수 없는 이유로 게임을 불러오지 못했습니다.";
}

function loadUnityLoader(loaderUrl: string) {
  if (window.createUnityInstance) {
    return Promise.resolve();
  }

  return new Promise<void>((resolve, reject) => {
    const existingLoader = document.querySelector<HTMLScriptElement>(`script[data-unity-loader="${loaderUrl}"]`);
    if (existingLoader) {
      if (existingLoader.dataset.unityLoaded === "true") {
        resolve();
        return;
      }

      existingLoader.addEventListener("load", () => resolve(), { once: true });
      existingLoader.addEventListener("error", () => reject(new Error("게임 로더를 불러오지 못했습니다.")), {
        once: true
      });
      return;
    }

    const loader = document.createElement("script");
    loader.src = loaderUrl;
    loader.async = true;
    loader.dataset.unityLoader = loaderUrl;
    loader.onload = () => {
      loader.dataset.unityLoaded = "true";
      resolve();
    };
    loader.onerror = () => reject(new Error("게임 로더를 불러오지 못했습니다."));

    document.body.appendChild(loader);
  });
}

export function GameCanvas({ isLoggedIn }: { isLoggedIn: boolean }) {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const unityInstanceRef = useRef<UnityInstance | null>(null);
  const [progress, setProgress] = useState(0);
  const [isUnityLoaded, setIsUnityLoaded] = useState(false);
  const [loadError, setLoadError] = useState("");
  const [isSaving, setIsSaving] = useState(false);
  const [modalResponse, setModalResponse] = useState<RaceSaveResponse | { success: false; error: "LOGIN_REQUIRED" } | null>(
    null
  );

  const unityBuildUrl = process.env.NEXT_PUBLIC_UNITY_BUILD_URL;

  useEffect(() => {
    if (!unityBuildUrl || !canvasRef.current) {
      return;
    }

    let cancelled = false;
    setIsUnityLoaded(false);
    setLoadError("");
    setProgress(0);
    const loaderUrl = `${unityBuildUrl}/Build/${UNITY_BUILD_FILE_BASENAME}.loader.js`;

    const createInstance = async () => {
      await loadUnityLoader(loaderUrl);

      if (!window.createUnityInstance || !canvasRef.current) {
        setLoadError("게임 로더가 준비되지 않았습니다.");
        return;
      }

      try {
        const unityInstance = await window.createUnityInstance(
          canvasRef.current,
          {
            arguments: [],
            dataUrl: `${unityBuildUrl}/Build/${UNITY_BUILD_FILE_BASENAME}.data`,
            frameworkUrl: `${unityBuildUrl}/Build/${UNITY_BUILD_FILE_BASENAME}.framework.js`,
            codeUrl: `${unityBuildUrl}/Build/${UNITY_BUILD_FILE_BASENAME}.wasm`,
            streamingAssetsUrl: `${unityBuildUrl}/StreamingAssets`,
            companyName: "Project MG",
            productName: "Racing Web Platform MVP",
            productVersion: "0.1.0",
            showBanner: (message, type) => {
              if (type === "error") {
                console.error("[Unity]", message);
                setLoadError("게임을 실행하는 중 문제가 생겼습니다. 브라우저 콘솔을 확인해 주세요.");
                return;
              }

              console.warn("[Unity]", message);
            },
            errorHandler: (error) => {
              const message = getErrorMessage(error);
              console.error("[Unity] Runtime error", error);
              setLoadError(message);
              return false;
            }
          },
          setProgress
        );
        if (cancelled) {
          await unityInstance.Quit?.();
          return;
        }
        unityInstanceRef.current = unityInstance;
        setProgress(1);
        setIsUnityLoaded(true);
      } catch (error) {
        console.error("[GameCanvas] Unity WebGL build failed to load", error);
        setLoadError("게임을 불러오지 못했습니다. 잠시 후 다시 시도해 주세요.");
      }
    };

    void createInstance().catch((error) => {
      const message = getErrorMessage(error);
      console.error("[GameCanvas] Unity WebGL loader failed", error);
      setLoadError(message);
    });

    return () => {
      cancelled = true;
      void unityInstanceRef.current?.Quit?.();
      unityInstanceRef.current = null;
    };
  }, [unityBuildUrl]);

  useEffect(() => {
    const hasNoAllowedProductionOrigins = ALLOWED_ORIGINS.length === 0 && process.env.NODE_ENV === "production";
    if (hasNoAllowedProductionOrigins) {
      console.warn("[GameCanvas] No allowed postMessage origins configured.");
    }

    async function handleMessage(event: MessageEvent) {
      debugUnityMessage("received postMessage", {
        origin: event.origin,
        type: event.data?.type
      });

      if (hasNoAllowedProductionOrigins) {
        debugUnityMessage("ignored message because production origins are not configured");
        return;
      }

      if (!ALLOWED_ORIGINS.includes(event.origin)) {
        debugUnityMessage("origin validation failed", {
          origin: event.origin,
          allowedOrigins: ALLOWED_ORIGINS
        });
        return;
      }

      debugUnityMessage("origin validation passed", event.origin);

      if (event.data?.type !== "RACE_COMPLETE") {
        debugUnityMessage("ignored non-race message type", event.data?.type);
        return;
      }

      const parsed = raceResultSchema.safeParse(event.data.payload);
      if (!parsed.success) {
        debugUnityMessage("payload validation failed", parsed.error.flatten());
        console.warn("[GameCanvas] Invalid race payload", parsed.error.flatten());
        return;
      }

      debugUnityMessage("payload validation passed", parsed.data);
      debugUnityMessage("login state", { isLoggedIn });

      if (!isLoggedIn) {
        debugUnityMessage("anonymous user completed race; skipping /api/race/save");
        setModalResponse({ success: false, error: "LOGIN_REQUIRED" });
        return;
      }

      debugUnityMessage("calling /api/race/save");
      setIsSaving(true);
      try {
        const response = await fetch("/api/race/save", {
          method: "POST",
          headers: {
            "content-type": "application/json"
          },
          body: JSON.stringify(parsed.data)
        });

        const body = (await response.json().catch(() => ({
          success: false,
          error: "SERVER_ERROR"
        }))) as RaceSaveResponse;
        setModalResponse(body);
      } catch {
        setModalResponse({ success: false, error: "SERVER_ERROR" });
      } finally {
        setIsSaving(false);
      }
    }

    window.addEventListener("message", handleMessage);
    return () => window.removeEventListener("message", handleMessage);
  }, [isLoggedIn]);

  if (!unityBuildUrl) {
    return (
      <div className="grid h-[680px] place-items-center border border-border bg-surface text-muted">
        Unity WebGL 빌드 경로가 설정되지 않았습니다.
      </div>
    );
  }

  return (
    <div className="relative min-h-[680px] border border-border bg-black">
      <canvas
        id="unity-canvas"
        ref={canvasRef}
        width={960}
        height={600}
        tabIndex={-1}
        className="block h-[680px] w-full bg-black"
      />
      {!isUnityLoaded && !loadError ? (
        <div className="absolute inset-0 z-10 grid place-items-center bg-black/85 text-white">
          <div className="w-72 border border-border bg-surface p-5 text-center">
            <div className="text-sm font-black uppercase tracking-[0.18em] text-primary">게임 로딩</div>
            <div className="mt-3 text-2xl font-black tabular-nums">{Math.round(progress * 100)}%</div>
            <div className="mt-3 h-2 overflow-hidden bg-border">
              <div className="h-full bg-primary transition-all" style={{ width: `${Math.round(progress * 100)}%` }} />
            </div>
            <div className="mt-3 text-xs uppercase text-muted">
              {progress > 0 ? "게임 데이터를 불러오는 중입니다" : "게임 실행을 준비하는 중입니다"}
            </div>
          </div>
        </div>
      ) : null}
      {isSaving ? (
        <div className="absolute right-4 top-4 border border-border bg-surface px-4 py-3 text-sm font-black uppercase text-white">
          기록을 저장하는 중입니다
        </div>
      ) : null}
      {loadError ? <div className="absolute inset-0 z-20 grid place-items-center bg-black/85 p-6 text-primary">{loadError}</div> : null}
      <ResultModal response={modalResponse} onClose={() => setModalResponse(null)} />
    </div>
  );
}
