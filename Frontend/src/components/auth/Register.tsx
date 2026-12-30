
import { useState } from "react";
import { ArrowRight } from "lucide-react";
import { apiFetch } from "@/lib/api"
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";

export default function RegisterForm() {

    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handleRegister = async (
        e: React.SubmitEvent<HTMLFormElement>
    ) => {
        e.preventDefault();
        setError(null);

        const formData = new FormData(e.currentTarget);

        const request = {
            companyName: String(formData.get("companyName") ?? "").trim(),
            firstName: String(formData.get("firstName") ?? "").trim(),
            lastName: String(formData.get("lastName") ?? "").trim(),
            email: String(formData.get("email") ?? "").trim(),
            password: String(formData.get("password") ?? "")
        };

        const confirmPassword = String(
            formData.get("confirmPassword") ?? ""
        );

        const passwordErrors: string[] = [];

        if (request.password.length < 12)
            passwordErrors.push("At least 12 characters required.");

        if (!/[A-Z]/.test(request.password))
            passwordErrors.push("At least one uppercase letter required.");

        if (!/[a-z]/.test(request.password))
            passwordErrors.push("At least one lowercase letter required.");

        if (!/[0-9]/.test(request.password))
            passwordErrors.push("At least one number required.");

        if (!/[^a-zA-Z0-9]/.test(request.password))
            passwordErrors.push("At least one special character required.");

        if (passwordErrors.length > 0) {
            setError(passwordErrors.join("\n"));
            return;
        }

        if (request.password !== confirmPassword) {
            setError("Passwords do not match.");
            return;
        }

        if (!request.companyName || !request.firstName || !request.lastName) {
            setError("Please complete all required fields.");
            return;
        }

        setIsLoading(true);

        try {
            const res = await apiFetch("POST", "/company/register", {
                body: JSON.stringify(request),
            });
            const data = await res.json();
            console.log(data);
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
                    setError(data.message ?? "Registration failed.");
                }
                return;
            }
        } catch {
            setError("Unable to create your workspace. Please try again.");
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <form onSubmit={handleRegister} className="space-y-5">

            {/* Company Name */}
            <div className="grid gap-2">
                <label
                    htmlFor="companyName"
                    className="text-sm font-medium"
                >
                    Company name
                </label>

                <Input
                    id="companyName"
                    name="companyName"
                    autoComplete="organization"
                    placeholder="Your company name"
                    className="h-11 rounded-xl"
                    maxLength={200}
                    required
                />
            </div>

            {/* Full Name */}
            <div className="grid grid-cols-2 gap-3">

                <div className="grid gap-2">
                    <label
                        htmlFor="firstName"
                        className="text-sm font-medium"
                    >
                        First name
                    </label>

                    <Input
                        id="firstName"
                        name="firstName"
                        autoComplete="given-name"
                        placeholder="First name"
                        className="h-11 rounded-xl"
                        required
                    />
                </div>

                <div className="grid gap-2">
                    <label
                        htmlFor="lastName"
                        className="text-sm font-medium"
                    >
                        Last name
                    </label>

                    <Input
                        id="lastName"
                        name="lastName"
                        autoComplete="family-name"
                        placeholder="Last name"
                        className="h-11 rounded-xl"
                        required
                    />
                </div>

            </div>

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
                    autoComplete="email"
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
                    pattern="(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9]).{12,}"
                    title="Password must contain uppercase, lowercase, a number and a special character."
                    required
                />

                <p className="text-xs text-muted-foreground leading-relaxed">
                    At least 12 characters, including uppercase,
                    lowercase, a number and a symbol.
                </p>
            </div>

            {/* Confirm Password */}
            <div className="grid gap-2">
                <label
                    htmlFor="confirmPassword"
                    className="text-sm font-medium"
                >
                    Confirm password
                </label>

                <Input
                    id="confirmPassword"
                    name="confirmPassword"
                    type="password"
                    autoComplete="new-password"
                    placeholder="Confirm your password"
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

            {/* Submit */}
            <Button
                type="submit"
                disabled={isLoading}
                className="w-full h-11 rounded-xl font-semibold gap-2"
            >
                {isLoading ? "Creating workspace..." : "Create workspace"}

                {!isLoading && (
                    <ArrowRight className="size-4" />
                )}
            </Button>

        </form>
    );
}
