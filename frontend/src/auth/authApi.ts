import { httpClient } from '../shared/api/httpClient';

export type LoginResponse = {
  accessToken: string;
  userId: string;
  userName: string;
  expiresAt: string;
};

export function login(userName: string) {
  return httpClient<LoginResponse>('/auth/login', {
    method: 'POST',
    body: JSON.stringify({ userName }),
  });
}
