"use client";

import { useFormState, useFormStatus } from "react-dom";
import { CAR_COLOR_MAP, CAR_COLORS, type CarColor } from "@/lib/constants/race";
import { updateProfile, type ProfileFormState } from "@/lib/actions/profile";

const initialState: ProfileFormState = {};

function SubmitButton() {
  const { pending } = useFormStatus();

  return (
    <button
      type="submit"
      disabled={pending}
      className="bg-primary px-6 py-3 text-sm font-black uppercase text-white disabled:cursor-not-allowed disabled:opacity-50"
    >
      {pending ? "저장 중" : "프로필 저장"}
    </button>
  );
}

export function ProfileForm({
  nickname,
  selectedCarColor
}: {
  nickname?: string | null;
  selectedCarColor?: string | null;
}) {
  const [state, formAction] = useFormState(updateProfile, initialState);
  const currentColor = (selectedCarColor || "red") as CarColor;

  return (
    <form action={formAction} className="mt-8 grid gap-6">
      <label className="grid gap-2">
        <span className="text-xs font-black uppercase tracking-[0.25em] text-muted">닉네임</span>
        <input
          name="nickname"
          defaultValue={nickname || ""}
          minLength={2}
          maxLength={20}
          className="border border-border bg-bg px-4 py-3 text-white outline-none focus:border-primary"
          placeholder="사용할 닉네임"
        />
      </label>

      <fieldset className="grid gap-3">
        <legend className="text-xs font-black uppercase tracking-[0.25em] text-muted">차량 색상</legend>
        <div className="grid grid-cols-7 gap-3">
          {CAR_COLORS.map((color) => (
            <label key={color} className="cursor-pointer">
              <input
                className="peer sr-only"
                type="radio"
                name="selected_car_color"
                value={color}
                defaultChecked={color === currentColor}
              />
              <span className="grid gap-2 border border-border p-3 text-center text-xs font-bold uppercase text-muted peer-checked:border-primary peer-checked:text-white">
                <span
                  className="mx-auto h-8 w-8 border border-white/20"
                  style={{ backgroundColor: CAR_COLOR_MAP[color].hex }}
                />
                {CAR_COLOR_MAP[color].label}
              </span>
            </label>
          ))}
        </div>
      </fieldset>

      <div className="flex items-center gap-4">
        <SubmitButton />
        {state.error ? <p className="text-sm text-primary">{state.error}</p> : null}
      </div>
    </form>
  );
}
