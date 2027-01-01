import { useState } from 'react'
import { Input } from "@/components/ui/input"
import { Button } from '@/components/ui/button'
import { apiFetch } from "@/lib/api"
import {
    ArrowRight,
} from "lucide-react";
import { toast } from 'sonner';

export default function ForgotPass() {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handlePasswordReset = async (e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError(null);

        if (isLoading) return;

        const formData = new FormData(e.currentTarget);

        const request = {
            email: String(formData.get("email") ?? "").trim()
        };

        if (!request.email) {
            setError("Email is required.");
            return;
        }

        setIsLoading(true);

        try {
            const res = await apiFetch("POST", "/auth/forgot-password", {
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
                    setError(data.message ?? "Password reset failed.");
                }
                return;
            }
            toast.success(data.message ?? "Password reset request sent. Please check your email!");
        } catch {
            setError("Unable to complete password reset. Please try again.");
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <form onSubmit={handlePasswordReset} className="space-y-5">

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
                {isLoading ? "Sending Request..." : "Reset Password"}

                {!isLoading && (
                    <ArrowRight className="size-4" />
                )}
            </Button>

        </form>
    )
}