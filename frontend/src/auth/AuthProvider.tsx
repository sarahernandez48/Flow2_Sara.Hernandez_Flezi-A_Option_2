import { createContext, useCallback, useMemo, useState, type ReactNode } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import { login, type LoginResponse } from './authApi';

type AuthContextValue = {
  user: LoginResponse | null;
  signIn: (userName: string) => Promise<void>;
  signOut: () => void;
};

export const AuthContext = createContext<AuthContextValue | undefined>(undefined);

const storageKey = 'tasktodo.auth';

function readStoredUser(): LoginResponse | null {
  const stored = localStorage.getItem(storageKey);
  if (!stored) return null;

  try {
    return JSON.parse(stored) as LoginResponse;
  } catch {
    localStorage.removeItem(storageKey);
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<LoginResponse | null>(readStoredUser);
  const queryClient = useQueryClient();

  const signIn = useCallback(async (userName: string) => {
    const response = await login(userName);
    localStorage.setItem(storageKey, JSON.stringify(response));
    setUser(response);
  }, []);

  const signOut = useCallback(() => {
    localStorage.removeItem(storageKey);
    queryClient.removeQueries({ queryKey: ['tasks'] });
    setUser(null);
  }, [queryClient]);

  const value = useMemo(() => ({ user, signIn, signOut }), [user, signIn, signOut]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
