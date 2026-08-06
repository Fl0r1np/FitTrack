import { FitnessLevel } from './fitness-level.model';

export interface UserInfo {
  id: string;
  email: string;
  fullName: string;
  birthDay: string;
  gender: string;
  weightKg: number;
  heightCm: number;
  fitnessLevel: FitnessLevel;
  profilePictureUrl?: string;
  emailConfirmed: boolean;
}
