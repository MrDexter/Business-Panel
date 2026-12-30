import { useState, useEffect } from 'react'

// Components
// import { toast } from "sonner";
import { Input } from "@/components/ui/input"
import { Badge } from "@/components/ui/badge"
import { Button } from '@/components/ui/button'
// import { apiFetch } from "@/lib/api"
// import { useAuth } from "@/lib/AuthContext"
import { Card, CardTitle, CardHeader, CardContent } from '@/components/ui/card';
import { useNavigate } from 'react-router-dom';
import {
    Layers,
    ShieldCheck,
    Building2,
    ArrowRight,
    Moon,
    Sun
} from "lucide-react";
import { setTheme } from "@/lib/theme"
import LoginForm from "@/components/auth/login"
import RegisterForm from "@/components/auth/register"

export default function Auth() {
    const navigate = useNavigate();
    const [user, setUser] = useState(null);
    const [mode, setMode] = useState<"login" | "register">("login");
    const isLogin = mode === "login";

    useEffect(() => {
        if (user) {
            navigate("/");
        }
    }, [user, navigate]);

    let currentTheme = document.documentElement.classList.contains("dark") ? "dark" : "light";
    const handleThemeToggle = () => {
        currentTheme = document.documentElement.classList.contains("dark") ? "dark" : "light";
        setTheme(currentTheme === "dark" ? "light" : "dark");
    };

    return ( 

        <div className="relative min-h-screen flex flex-col bg-background">

            {/* Background */}
            <div className="pointer-events-none absolute inset-0
                bg-[radial-gradient(ellipse_at_top_left,var(--color-primary),transparent_60%)]
                opacity-[0.05]" />

            {/* Header */}
            <header className="relative flex items-center justify-between
                 px-6 py-6 sm:px-10">

                <div className="flex items-center gap-3">
                    <div className="flex size-9 items-center justify-center
                rounded-xl bg-primary text-primary-foreground">
                        <Layers className="size-5" />
                    </div>

                    <span className="font-bold tracking-tight">
                        Business Panel
                    </span>
                </div>

                <Button
                    variant="outline"
                    size="icon"
                    className="rounded-xl"
                    aria-label="Toggle theme"
                    onClick={() =>
                        handleThemeToggle()
                    }
                >
                    <Sun className="size-4 hidden dark:block" />
                    <Moon className="size-4 dark:hidden" />
                </Button>
            </header>

            {/* Main Content */}
            <main className="relative flex flex-1 items-center justify-center px-6 py-12">

                <div className="w-full max-w-6xl grid lg:grid-cols-2 gap-12 lg:gap-20 items-center">

                    {/* Left Side */}
                    <div className="hidden lg:block space-y-8">

                        <Badge
                            variant="outline"
                            className="rounded-full px-3 py-1"
                        >
                            Operations Management Platform
                        </Badge>

                        <div>
                            <h1 className="text-5xl xl:text-6xl font-bold tracking-tight leading-[1.1]">
                                Manage your business from a single platform.
                            </h1>

                            <p className="mt-5 text-muted-foreground text-base leading-relaxed max-w-md">
                                Centralised operations, reporting, workflows
                                and business management tools built for
                                modern organisations.
                            </p>
                        </div>

                        <div className="grid grid-cols-2 gap-4">

                            <Card className="rounded-2xl shadow-sm">
                                <CardContent className="p-5 space-y-3">
                                    <div className="size-10 rounded-xl bg-primary/10 text-primary flex items-center justify-center">
                                        <ShieldCheck className="size-5" />
                                    </div>

                                    <div>
                                        <p className="text-xs text-muted-foreground">
                                            Security
                                        </p>
                                        <p className="font-semibold mt-1">
                                            Secure by design
                                        </p>
                                    </div>
                                </CardContent>
                            </Card>

                            <Card className="rounded-2xl shadow-sm">
                                <CardContent className="p-5 space-y-3">
                                    <div className="size-10 rounded-xl bg-primary/10 text-primary flex items-center justify-center">
                                        <Building2 className="size-5" />
                                    </div>

                                    <div>
                                        <p className="text-xs text-muted-foreground">
                                            Platform
                                        </p>
                                        <p className="font-semibold mt-1">
                                            Multi-organisation
                                        </p>
                                    </div>
                                </CardContent>
                            </Card>

                        </div>
                    </div>

                    {/* Login Card */}
                    <Card className="w-full max-w-md mx-auto rounded-3xl shadow-xl">

                        <CardHeader className="px-8 pt-8 pb-4">
                            <CardTitle className="text-3xl font-bold tracking-tight">
                                {isLogin ? "Welcome back" : "Create your workspace"}
                            </CardTitle>

                            <p className="text-sm text-muted-foreground">
                                {isLogin
                                    ? "Sign in to your workspace."
                                    : "Get started with Business Panel."}
                            </p>
                        </CardHeader>
                        <CardContent className="px-8 pb-8">
                            {isLogin ? (
                                <LoginForm />
                            ) : (
                                <RegisterForm />
                            )}

                            <div className="mt-7 pt-6 border-t border-border text-center space-y-1">

                                <p className="text-sm text-muted-foreground">
                                    {isLogin
                                        ? "New to Business Panel?"
                                        : "Already have an account?"}
                                </p>

                                <button
                                    type="button"
                                    onClick={() => setMode(isLogin ? "register" : "login")}
                                    className="text-sm font-semibold text-primary hover:underline cursor-pointer"
                                >
                                    {isLogin ? "Join now" : "Sign in"}
                                </button>
                            </div>
                        </CardContent>
                    </Card>

                </div>
            </main>

            {/* Footer */}
            <footer className="relative py-6 text-center
        text-xs text-muted-foreground">
                © {new Date().getFullYear()} Business Panel
            </footer>

        </div>

    )
}