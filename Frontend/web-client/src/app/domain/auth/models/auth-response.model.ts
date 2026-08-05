import { UserInfo } from './user-info.model';

export interface AuthResponse {
  token: string;
  user: UserInfo;
}
