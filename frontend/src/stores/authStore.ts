import { create } from 'zustand';
import { authService } from '@/services/authService';
import { LoginRequest, LoginResponse } from '@/types';

interface AuthState {
  user: LoginResponse | null;
  isAuthenticated: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => void;
  initialize: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  isAuthenticated: false,

  initialize: () => {
    const user = authService.getCurrentUser();
    set({ user, isAuthenticated: !!user });
  },

  login: async (credentials: LoginRequest) => {
    const user = await authService.login(credentials);
    set({ user, isAuthenticated: true });
  },

  logout: () => {
    authService.logout();
    set({ user: null, isAuthenticated: false });
  },
}));
