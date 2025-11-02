import { Profile } from "./profile"
import { loginInput, passwordInput } from "./options"

export function login() {
  return fetch("http://localhost:5138/api/auth/login?setCookies=false", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      login: loginInput.value,
      password: passwordInput.value,
    }),
  }).then((res) => res.json())
}

export function getProfile(): Promise<Profile> {
  return fetch("http://localhost:5138/api/profile").then((res) => res.json())
}

export function getProfileResponse() {
  return fetch("http://localhost:5138/api/profile")
}

export function refreshTokens() {
  return fetch("http://localhost:5138/api/auth/refresh?setCookies=false").then((res) => res.json())
}

// export type DownloadLog = {
//   id: string;
//   user: User;
//   result: DownloadResult;
//   createdAt: string; // ISO date string
//   source: 'chrome_extension' | 'web';
//   telegramDialog: string; // channel username / id
//   telegramMessageId: number;
//   mediaType: 'video' | 'audio' | 'unknown';
//   fileName: string;
//   fileSizeBytes: number;
//   telegramPageUrl?: string;
// }

export enum DownloadResult {
  Allowed = "Allowed",
  DeniedLimit = "DeniedLimit",
  DeniedNoSub = "DeniedNoSub",
  Error = "Error",
}

export type CreateDownloadLogDto = {
  source: "chrome_extension" | "web"
  telegramDialog: string
  telegramMessageId: number
  mediaType: "video" | "audio" | "unknown"
  fileName: string
  fileSizeBytes: number
  telegramPageUrl?: string
}
