import type { Config } from "tailwindcss";

const config: Config = {
  content: [
    "./app/**/*.{js,ts,jsx,tsx,mdx}",
    "./components/**/*.{js,ts,jsx,tsx,mdx}"
  ],
  theme: {
    extend: {
      colors: {
        bg: "#0A0A0A",
        surface: "#141414",
        border: "#2A2A2A",
        primary: "#E10600",
        muted: "#888888",
        gold: "#FFD700",
        silver: "#C0C0C0",
        bronze: "#CD7F32",
        accent: "#00D2BE"
      }
    }
  },
  plugins: []
};

export default config;
