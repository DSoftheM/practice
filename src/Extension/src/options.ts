import { getProfile, getProfileResponse, login, refreshTokens } from "./api-provider"
import { Profile } from "./profile"

export const loginInput = document.querySelector(".login-input") as HTMLInputElement
export const passwordInput = document.querySelector(".password-input") as HTMLInputElement
const errorMessage = document.querySelector(".error-message") as HTMLElement
const profileSection = document.querySelector(".profile-section") as HTMLElement
const pre = document.querySelector("pre")!

const loginButton = document.querySelector(".login-button") as HTMLButtonElement
const logoutButton = document.querySelector(".logout-button") as HTMLButtonElement
const signinForm = document.querySelector(".signin-form") as HTMLButtonElement

checkAuth()

async function checkAuth() {
  const accessToken = (await chrome.storage.local.get("accessToken"))["accessToken"]
  const refreshToken = (await chrome.storage.local.get("refreshToken"))["refreshToken"]

  if (!accessToken && !refreshToken) return

  try {
    let response = await getProfileResponse()
    if (response.status === 401) await refreshTokens()

    response = await getProfileResponse()
    if (response.ok) {
      const profile = (await response.json()) as Profile
      renderProfile(profile)
    } else {
      renderLogin()
    }
  } catch (error) {
    console.log(error)
  }
}

function renderProfile(profile: Profile) {
  signinForm.hidden = true
  profileSection.hidden = false

  pre.textContent = JSON.stringify(profile, null, 2)
}

function renderLogin() {
  signinForm.hidden = false
  profileSection.hidden = true
  pre.textContent = ""
}

logoutButton.addEventListener("click", (e) => {
  e.preventDefault()

  fetch("http://localhost:5138/api/auth/logout")
    .then(() => {
      signinForm.hidden = false
      profileSection.hidden = true
    })
    .catch((err) => {
      errorMessage.hidden = false
      errorMessage.textContent = err.message
      throw err
    })
})

loginButton.addEventListener("click", async (e) => {
  e.preventDefault()
  try {
    const tokens = await login()
    chrome.storage.local.set(tokens)

    const profile = await getProfile()
    renderProfile(profile)
  } catch (_err) {
    const err = _err as Error
    errorMessage.hidden = false
    errorMessage.textContent = err.message
    throw err
  }
})

export enum Role {
  User = "User",
  Admin = "Admin",
}

export type Subscription = {}
