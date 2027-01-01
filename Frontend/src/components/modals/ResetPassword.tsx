import { useState } from "react";
import { LockKeyhole, LoaderCircle } from "lucide-react";
import { toast } from "sonner";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";

import {
    Dialog,
    DialogContent,
    DialogTitle,
    DialogDescription,
} from "@/components/ui/dialog";

import { apiFetch } from "@/lib/api";

interface ResetPasswordModalProps {
    email: string;
    token: string;
    onClose: () => void;
}

export function ResetPasswordModal({
    email,
    token,
    onClose,
}: ResetPasswordModalProps) {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handleResetPassword = async (
        e: React.SubmitEvent<HTMLFormElement>
    ) => {
        e.preventDefault();

        if (isLoading) return;

        setError(null);

        const formData = new FormData(e.currentTarget);

        const newPassword = String(
            formData.get("newPassword") ?? ""
        );

        const confirmPassword = String(
            formData.get("confirmPassword") ?? ""
        );

        if (newPassword !== confirmPassword) {
            setError("Passwords do not match.");
            return;
        }

        setIsLoading(true);

        try {
            const res = await apiFetch("POST", "/auth/reset-password",
                {
                    body: JSON.stringify({
                        email,
                        token,
                        newPassword,
                    }),
                }
            );

            const data = await res.json().catch(() => null);

            if (!res.ok) {
                setError(
                    data?.message ??
                    "Unable to reset password. Your link may have expired."
                );
                return;
            }

            toast.success("Password reset successfully.");
            onClose();

        } catch {
            setError("Something went wrong. Please try again.");
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <Dialog open>
            <DialogContent
                className="sm:max-w-md rounded-2xl p-6 shadow-xl"
                overlayClassName="backdrop-blur-md"
                showCloseButton={false}
                onEscapeKeyDown={(e) => e.preventDefault()}
                onInteractOutside={(e) => e.preventDefault()}
            >
                <div className="space-y-3">
                    <div className="size-11 rounded-xl bg-primary/10 flex items-center justify-center">
                        <LockKeyhole className="size-5 text-primary" />
                    </div>

                    <DialogTitle className="text-xl font-semibold">
                        Reset your password
                    </DialogTitle>

                    <DialogDescription>
                        Choose a new password to regain access
                        to your workspace.
                    </DialogDescription>
                </div>

                <form
                    onSubmit={handleResetPassword}
                    className="space-y-4"
                >
                    <div className="space-y-2">
                        <label htmlFor="reset-email">
                            Email address
                        </label>

                        <Input
                            id="reset-email"
                            type="email"
                            autoComplete="username"
                            value={email}
                            readOnly
                            className="h-11 rounded-xl bg-muted"
                        />
                    </div>

                    <div className="space-y-2">
                        <label htmlFor="reset-password">
                            New password
                        </label>

                        <Input
                            id="reset-password"
                            name="newPassword"
                            type="password"
                            autoComplete="new-password"
                            minLength={12}
                            maxLength={128}
                            required
                            disabled={isLoading}
                            placeholder="Enter new password"
                            className="h-11 rounded-xl"
                        />
                    </div>

                    <div className="space-y-2">
                        <label htmlFor="reset-confirm">
                            Confirm password
                        </label>

                        <Input
                            id="reset-confirm"
                            name="confirmPassword"
                            type="password"
                            autoComplete="new-password"
                            required
                            disabled={isLoading}
                            placeholder="Confirm new password"
                            className="h-11 rounded-xl"
                        />
                    </div>

                    <p className="text-xs text-muted-foreground">
                        At least 12 characters, including uppercase,
                        lowercase, a number and a special character.
                    </p>

                    {error && (
                        <p className="text-sm text-destructive">
                            {error}
                        </p>
                    )}

                    <div className="flex gap-3 border-t border-border pt-5">
                        <Button
                            type="button"
                            variant="outline"
                            className="flex-1 h-11 rounded-xl"
                            onClick={onClose}
                            disabled={isLoading}
                        >
                            Cancel
                        </Button>

                        <Button
                            type="submit"
                            className="flex-2 h-11 rounded-xl"
                            disabled={isLoading}
                        >
                            {isLoading && (
                                <LoaderCircle className="size-4 animate-spin" />
                            )}
                            Reset password
                        </Button>
                    </div>
                </form>
            </DialogContent>
        </Dialog>
    );
}