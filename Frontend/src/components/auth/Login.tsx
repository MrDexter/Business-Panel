import { useState, useEffect } from 'react'
import { Input } from "@/components/ui/input"
import { Link, useNavigate } from 'react-router-dom';
import { Button } from '@/components/ui/button'
import { apiFetch } from "@/lib/api"
import { useAuth } from "@/lib/authContext"
import {
    ArrowRight,
} from "lucide-react";

export default function Login() {
    const {isAuthenticated, refreshUser} = useAuth();
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    // const DEMO_ACCOUNTS = [
    //     { id: "admin", user: "Sam", pass: "Sp!cnawqLYvC" },
    //     { id: "policeCommand", user: "Lewis", pass: "VChQ@@x^iUsi" },
    //     { id: "police", user: "Frank", pass: "cULzPUPo4iDm" },
    //     { id: "medic", user: "Sydney", pass: "RC$vpTqyWrrY" },
    //     { id: "ionCommand", user: "Mark", pass: "g%Yq8t5U3@Kh" },
    //     { id: "ion", user: "Harry", pass: "NJWhbY@we#JR" },
    //     { id: "nobody", user: "Chris", pass: "2mJe!5nB&ACp" }
    // ];

    // const quickLogin = async (account: { id: string; user: string; pass: string }) => {

    // }

    useEffect(() => {
        if (isAuthenticated) {
            navigate("/", { replace: true });
        }
    }, [isAuthenticated, navigate]);


    const handleLogin = async (e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError(null);

        if (isLoading) return;

        const formData = new FormData(e.currentTarget);

        const request = {
            username: String(formData.get("email") ?? "").trim(),
            password: String(formData.get("password") ?? "")
        };

        if (!request.username || !request.password) {
            setError("Email and password are required.");
            return;
        }

        setIsLoading(true);

        try {
            const res = await apiFetch("POST", "/auth/Login", {
                body: JSON.stringify(request),
            });
            const data = await res.json();
            
            if (!res.ok) {
                if (Array.isArray(data.errors)) {
                    setError(
                        data.errors
                            .map((e: { description: string }) => e.description)
                            .join("\n")
                    );
                } else if (data.errors) {
                    setError(Object.values(data.errors).flat().join("\n"));
                } else {
                    setError(data.message ?? "Login failed.");
                }
                return;
            }

            await refreshUser();

        } catch {
            setError("Unable to complete login. Please try again.");
        } finally {
            setIsLoading(false);
        }
    };

    return (
            <form onSubmit={handleLogin} className="space-y-5">

                {/* Email */}
                <div className="grid gap-2">
                    <label
                        htmlFor="email"
                        className="text-sm font-medium"
                    >
                        Email address
                    </label>

                    <Input
                        id="email"
                        name="email"
                        type="email"
                        autoComplete="username"
                        placeholder="you@company.com"
                        className="h-11 rounded-xl"
                        required
                    />
                </div>

                {/* Password */}
                <div className="grid gap-2">
                    <label
                        htmlFor="password"
                        className="text-sm font-medium"
                    >
                        Password
                    </label>

                    <Input
                        id="password"
                        name="password"
                        type="password"
                        autoComplete="new-password"
                        placeholder="Create a password"
                        className="h-11 rounded-xl"
                        minLength={12}
                        maxLength={128}
                        required
                    />

                    <Link
                        to="/forgot-password"
                        className="text-xs text-primary
                                    hover:underline text-right"
                    >
                        Forgot password?
                    </Link>
                </div>
                {/* Error Message */}
                {error && (
                    <div
                        role="alert"
                        className="rounded-xl border border-destructive/20
                            bg-destructive/10 p-3 text-sm text-destructive"
                    >
                        {error}
                    </div>
                )}

                <Button
                    type="submit"
                    disabled={isLoading}
                    className="w-full h-11 rounded-xl
                                font-semibold gap-2"
                >
                    {isLoading ? "Signing in..." : "Sign in"}

                    {!isLoading && (
                        <ArrowRight className="size-4" />
                    )}
                </Button>

            </form>
    )
}