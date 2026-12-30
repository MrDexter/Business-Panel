import {
    createContext,
    useContext,
    useState,
    useEffect,
    useCallback,
    type ReactNode
} from "react";
import { useNavigate } from 'react-router-dom'

import { apiFetch } from "@/lib/api";

export interface AuthUser {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    companyId: string;
    companyName: string;
    isOwner: boolean;
    permissions: string[];
}

interface AuthContextType {
    user: AuthUser | null;
    isAuthenticated: boolean;
    isLoading: boolean;
    refreshUser: () => Promise<void>;
    logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(
    undefined
);

export function AuthProvider({ children }: { children: ReactNode }) {

    const [user, setUser] = useState<AuthUser | null>(null);
    const [isLoading, setIsLoading] = useState(true);
    const navigate = useNavigate();

    const refreshUser = useCallback(async () => {
        const res = await apiFetch("GET", "/auth/me");
        if (res.status === 401) {
            setUser(null)
            navigate("/login");
            return;
        }

        if (!res.ok) {
            navigate("/login");
            throw new Error("Unable to retrieve user context");
        }

        const data: AuthUser = await res.json();

        setUser(data);
    }, []);

    const logout = async () => {
        const res = await apiFetch("POST", "/auth/logout");

        if (!res.ok && res.status === 401) {
            throw new Error("Unable to Sign Out");
        }

        setUser(null);
        navigate("/login");
    };

    useEffect(() => {
        refreshUser()
            .catch(console.error)
            .finally(() => setIsLoading(false));
    }, [refreshUser]);

    return (
        <AuthContext.Provider
            value={{
                user,
                isAuthenticated: user !== null,
                isLoading,
                refreshUser,
                logout
            }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const context = useContext(AuthContext);

    if (!context) {
        throw new Error("useAuth must be used within an Auth Provider");
    }
    return context
}