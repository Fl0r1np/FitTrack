export interface LoginRequest {
  email: string;
  password?: string;
}

export interface AuthResponse {
  token: string;
  user: UserInfo;
}

export enum FitnessLevel {
  Beginner = 1,
  Novice = 2,
  Intermediate = 3,
  Advanced = 4,
  Expert = 5
}

export interface RegisterRequest {
  email: string;
  password?: string;
  fullName: string;
  birthDay: string;
  gender: string;
  weightKg: number;
  fitnessLevel: FitnessLevel;
}

export interface UserInfo {
  id: string;
  email: string;
  fullName: string;
  birthDay: string;
  gender: string;
  weightKg: number;
  fitnessLevel: FitnessLevel;
  profilePictureUrl?: string;
  emailConfirmed: boolean;
}

export interface ApiError {
  message: string;
  errors: string[];
}
