export interface LoginRequest {
  email: string;
  password?: string;
}

export interface AuthResponse {
  token: string;
  user: UserInfo;
}

export interface RegisterRequest {
  email: string;
  password?: string;
  fullName: string;
  birthDay: string;
  gender: string;
  weightKg: number;
  fitnessLevel: number;
}

export interface UserInfo {
  id: string;
  email: string;
  fullName: string;
  birthDay: string;
  gender: string;
  weightKg: number;
  fitnessLevel: number;
  profilePictureUrl?: string;
}

export interface ApiError {
  message: string;
  errors: string[];
}
