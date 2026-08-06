import { FitnessLevel } from './fitness-level.model';

export interface RegisterRequest {
  email: string;
  password?: string;
  fullName: string;
  birthDay: string;
  gender: string;
  weightKg: number;
  heightCm: number;
  fitnessLevel: FitnessLevel;
}
