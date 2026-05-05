/* eslint-disable react-refresh/only-export-components */
import { createContext, useState, type ReactNode, useContext } from 'react';
import { api } from '../api/client';

interface User {
    id: string;
    email: string;
}

interface AuthResponse {
    token: string;
    userId: string;
    email: string;
}

interface Credentials {
    email: string;
    password?: string;
}

interface AuthContextData {
    user: User | null;
    isAuthenticated: boolean;
    isLoading: boolean;
    login: (credentials: Credentials) => Promise<void>;
    register: (credentials: Credentials) => Promise<void>;
    logout: () => void;
}

export const AuthContext = createContext<AuthContextData>({} as AuthContextData);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [user, setUser] = useState<User | null>(() => {
        const token = localStorage.getItem('@Sovereign:Token');
        const email = localStorage.getItem('@Sovereign:Email');
        const id = localStorage.getItem('@Sovereign:Id');

        if (token && email && id) {
            return { id, email };
        }
        return null;
    });
    const [isLoading] = useState(false);

    async function login(credentials: Credentials) {
        const response = await api.post<AuthResponse>('/auth/login', credentials);
        const { token, userId, email } = response.data;

        saveToStorage(token, userId, email);
        setUser({ id: userId, email });
    }

    async function register(credentials: Credentials) {
        const response = await api.post<AuthResponse>('/auth/register', credentials);
        const { token, userId, email } = response.data;

        saveToStorage(token, userId, email);
        setUser({ id: userId, email });
    }

    function logout() {
        localStorage.removeItem('@Sovereign:Token');
        localStorage.removeItem('@Sovereign:Email');
        localStorage.removeItem('@Sovereign:Id');
        setUser(null);
    }

    function saveToStorage(token: string, id: string, email: string) {
        localStorage.setItem('@Sovereign:Token', token);
        localStorage.setItem('@Sovereign:Email', email);
        localStorage.setItem('@Sovereign:Id', id);
    }

    return (
        <AuthContext.Provider value={{ user, isAuthenticated: !!user, isLoading, login, register, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    return useContext(AuthContext);
}