import { useEffect, useState } from "react";
import { Clock, LoaderCircle, LogOut } from "lucide-react";

import { Button } from "@/components/ui/button";
import {
    Dialog,
    DialogContent,
    DialogTitle,
    DialogDescription,
} from "@/components/ui/dialog";

interface SessionExpiryModalProps {
    open: boolean;
    expiresAt: string;
    onExtend: () => Promise<void>;
    onLogout: () => Promise<void>;
}

export function SessionExpiryModal({
    open,
    expiresAt,
    onExtend,
    onLogout,
}: SessionExpiryModalProps) {
    const [remaining, setRemaining] = useState(0);
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!open) return;

        const updateCountdown = () => {
            setRemaining(
                Math.max(
                    0,
                    Math.ceil(
                        (new Date(expiresAt).getTime() - Date.now()) / 1000
                    )
                )
            );
        };

        updateCountdown();

        const timer = setInterval(updateCountdown, 1000);

        return () => clearInterval(timer);
    }, [open, expiresAt]);

    const minutes = Math.floor(remaining / 60);
    const seconds = remaining % 60;

    const countdown =
        `${String(minutes).padStart(2, "0")}:` +
        `${String(seconds).padStart(2, "0")}`;

    const progress = Math.min(100, (remaining / 120) * 100);

    const handleExtend = async () => {
        setIsLoading(true);
        setError(null);

        try {
            await onExtend();
        } catch {
            setError("Unable to extend your session. Please try again.");
        } finally {
            setIsLoading(false);
        }
    };

    const handleLogout = async () => {
        setIsLoading(true);
        setError(null);

        try {
            await onLogout();
        } catch {
            setError("Unable to log out. Please try again.");
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <Dialog open={open}>
            <DialogContent
                className="sm:max-w-md rounded-2xl p-6 shadow-xl"
                overlayClassName="backdrop-blur-lg"
                showCloseButton={false}
                onEscapeKeyDown={(e) => e.preventDefault()}
                onInteractOutside={(e) => e.preventDefault()}
            >
                <div className="flex flex-col items-center text-center gap-4">
                    <div className="size-12 rounded-xl bg-amber-500/10 flex items-center justify-center">
                        <Clock className="size-6 text-amber-500" />
                    </div>

                    <DialogTitle className="text-xl font-semibold">
                        Session expiring
                    </DialogTitle>

                    <DialogDescription>
                        For your security, your session is about to expire.
                        Extend your session to continue working.
                    </DialogDescription>

                    <div className="space-y-1 py-2">
                        <div className="text-5xl font-semibold tabular-nums tracking-tight text-amber-500">
                            {countdown}
                        </div>

                        <p className="text-xs text-muted-foreground">
                            Time remaining
                        </p>
                    </div>

                    <div
                        className="h-1.5 w-full rounded-full bg-muted overflow-hidden"
                        role="progressbar"
                        aria-label="Session time remaining"
                        aria-valuenow={Math.round(progress)}
                        aria-valuemin={0}
                        aria-valuemax={100}
                    >
                        <div
                            className="h-full rounded-full bg-amber-500 transition-all duration-1000 ease-linear"
                            style={{ width: `${progress}%` }}
                        />
                    </div>
                </div>

                {error && (
                    <p className="text-sm text-destructive text-center">
                        {error}
                    </p>
                )}

                <div className="flex gap-3 border-t border-border pt-5 mt-2">
                    <Button
                        variant="outline"
                        className="flex-1 h-11 rounded-xl"
                        onClick={handleLogout}
                        disabled={isLoading}
                    >
                        <LogOut className="size-4" />
                        Log out
                    </Button>

                    <Button
                        className="flex-2 h-11 rounded-xl"
                        onClick={handleExtend}
                        disabled={isLoading || remaining === 0}
                    >
                        {isLoading && (
                            <LoaderCircle className="size-4 animate-spin" />
                        )}
                        Extend session
                    </Button>
                </div>
            </DialogContent>
        </Dialog>
    );
}