import {
    createContext,
    useContext,
    useState,
    useEffect,
    useCallback,
    type ReactNode
} from "react";

import { apiFetch } from "@/lib/api";
import { toast } from "sonner";
import { SessionExpiryModal } from "@/components/modals/SessionExiring";

export interface AuthUser {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    companyId: string;
    companyName: string;
    isOwner: boolean;
    permissions: string[];
    expiresAt: string | null;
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
    const [showSessionWarning, setShowSessionWarning] = useState(false);

    const refreshUser = useCallback(async () => {
        const res = await apiFetch("GET", "/auth/me");

        if (res.status === 401) {
            setUser(null);
            return;
        }

        if (!res.ok) {
            throw new Error("Unable to retrieve user context");
        }

        const data: AuthUser = await res.json();

        setUser(data);
        if (data?.expiresAt) {
            const remaining = new Date(data.expiresAt).getTime() - Date.now();

            console.log("Session remaining:", Math.floor(remaining / 1000));
        }
    }, []);

    const logout = async () => {
        const res = await apiFetch("POST", "/auth/logout");

        if (!res.ok && res.status !== 401) {
            throw new Error("Unable to sign out");
        }

        setUser(null);
    };

    const extendSession = async () => {
        const res = await apiFetch("POST", "/auth/extend-session");

        if (res.status === 401) {
            setUser(null);
            return;
        }

        if (!res.ok) {
            throw new Error("Unable to extend session");
        }

        const { expiresAt } = await res.json();

        setUser(previous =>
            previous ? { ...previous, expiresAt } : null
        );
        setShowSessionWarning(false);

        toast.success("Session extended successfully.");
    }

    useEffect(() => {
        refreshUser()
            .catch(console.error)
            .finally(() => setIsLoading(false));
    }, [refreshUser]);

    useEffect(() => {
        setShowSessionWarning(false);

        if (!user?.expiresAt) return;

        const remaining =
            new Date(user.expiresAt).getTime() - Date.now();

        const warningTimer = setTimeout(() => {
            setShowSessionWarning(true);
        }, Math.max(0, remaining - 120_000));

        const expiryTimer = setTimeout(() => {
            void refreshUser().catch(console.error);
        }, Math.max(0, remaining));

        return () => {
            clearTimeout(warningTimer);
            clearTimeout(expiryTimer);
        };
    }, [user?.expiresAt, refreshUser]);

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
            {user?.expiresAt && (
                <SessionExpiryModal open={showSessionWarning} expiresAt={user.expiresAt} onExtend={extendSession} onLogout={logout} />
            )}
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