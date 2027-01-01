import { useState } from 'react'

// Components
import { toast } from "sonner"
import { Input } from "@/components/ui/input"
import { Button } from '@/components/ui/button';
import { apiFetch } from "@/lib/api";
// import LoadingOverlay from "@/components/modals/Loading"
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription } from '@/components/ui/dialog';
import { LockKeyhole } from 'lucide-react';


export default function ChangePasswordModal({
  open,
  setOpen
}: {
  open: boolean;
  setOpen: (val: boolean) => void;
}) {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleOpenChange = (value: boolean) => {
    if (loading) return;

    setError(null);
    setOpen(value);
  };

  const handlePasswordChange = async (
    e: React.SubmitEvent<HTMLFormElement>
  ) => {
    e.preventDefault();

    if (loading) return;

    setError(null);

    const formData = new FormData(e.currentTarget);

    const currentPassword = String(
      formData.get("oldPassword") ?? ""
    );

    const newPassword = String(
      formData.get("password") ?? ""
    );

    const confirmPassword = String(
      formData.get("confirmPassword") ?? ""
    );

    if (!currentPassword || !newPassword || !confirmPassword) {
      setError("Please complete all password fields.");
      toast.success("Please complete all password fields.");
      return;
    }

    if (newPassword !== confirmPassword) {
      setError("New passwords do not match.");
      return;
    }

    if (currentPassword === newPassword) {
      setError("Your new password must be different.");
      return;
    }

    setLoading(true);

    try {
      const res = await apiFetch(
        "POST",
        "/auth/change-password",
        {
          body: JSON.stringify({
            currentPassword,
            newPassword
          })
        }
      );

      const data = await res.json().catch(() => null);

      if (!res.ok) {
        setError(
          data?.message ?? "Unable to change password."
        );
        return;
      }

      setOpen(false);
      toast.success(
        data?.message ?? "Password has been changed!"
      );
    } catch {
      setError("Something went wrong. Please try again.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={handleOpenChange}>
      <DialogContent
        className="sm:max-w-md rounded-2xl bg-card
                           border-border shadow-xl p-6"
      >
        <DialogHeader className="space-y-3">
          <div className="flex size-11 items-center
                                    justify-center rounded-xl
                                    bg-primary/10 text-primary">
            <LockKeyhole className="size-5" />
          </div>

          <DialogTitle className="text-xl font-semibold
                                            tracking-tight">
            Change password
          </DialogTitle>

          <DialogDescription>
            Update your password to keep your account secure.
          </DialogDescription>
        </DialogHeader>

        <form
          onSubmit={handlePasswordChange}
          className="space-y-5 pt-2"
        >
          <div className="grid gap-2">
            <label
              htmlFor="oldPassword"
              className="text-sm font-medium"
            >
              Current password
            </label>

            <Input
              id="oldPassword"
              name="oldPassword"
              type="password"
              autoComplete="current-password"
              required
              disabled={loading}
              className="h-11 rounded-xl"
            />
          </div>

          <div className="border-t border-border" />

          <div className="grid gap-2">
            <label
              htmlFor="password"
              className="text-sm font-medium"
            >
              New password
            </label>

            <Input
              id="password"
              name="password"
              type="password"
              autoComplete="new-password"
              minLength={12}
              maxLength={128}
              required
              disabled={loading}
              className="h-11 rounded-xl"
            />

            <p className="text-xs text-muted-foreground">
              Use at least 12 characters, including
              uppercase, lowercase, a number and a
              special character.
            </p>
          </div>

          <div className="grid gap-2">
            <label
              htmlFor="confirmPassword"
              className="text-sm font-medium"
            >
              Confirm new password
            </label>

            <Input
              id="confirmPassword"
              name="confirmPassword"
              type="password"
              autoComplete="new-password"
              required
              disabled={loading}
              className="h-11 rounded-xl"
            />
          </div>

          {error && (
            <div
              role="alert"
              className="rounded-xl border
                                       border-destructive/20
                                       bg-destructive/10 p-3
                                       text-sm text-destructive"
            >
              {error}
            </div>
          )}

          <div className="flex justify-end gap-3
                                    border-t border-border pt-4">
            <Button
              type="button"
              variant="outline"
              disabled={loading}
              onClick={() => handleOpenChange(false)}
              className="rounded-xl"
            >
              Cancel
            </Button>

            <Button
              type="submit"
              disabled={loading}
              className="rounded-xl"
            >
              {loading
                ? "Updating..."
                : "Change password"}
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  );
}
