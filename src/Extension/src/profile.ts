import { Role, Subscription } from "./options"

export type Profile = {
  id: string
  email: string
  login: string
  role: Role
  emailConfirmed: boolean
  createdAt: string
  lastLoginAt: string
  subscription: Subscription | null
}
