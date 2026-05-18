import { z } from "zod";
import { CAR_COLORS } from "@/lib/constants/race";

export const updateProfileSchema = z.object({
  nickname: z
    .string()
    .trim()
    .min(2, "닉네임은 2자 이상으로 입력해 주세요.")
    .max(20, "닉네임은 20자 이하로 입력해 주세요.")
    .regex(/^[가-힣a-zA-Z0-9_]+$/, "닉네임에는 한글, 영문, 숫자, 밑줄만 사용할 수 있습니다."),
  selected_car_color: z.enum(CAR_COLORS)
});
