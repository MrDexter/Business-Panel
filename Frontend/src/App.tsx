import { useEffect, useState } from 'react'
import { Routes, Route, Link, useLocation, useNavigate } from 'react-router-dom'
import Home from '@/pages/Home'
import Auth from "@/pages/Auth"
import { Button } from "@/components/ui/button";
import LoadingScreen from "@/components/modals/Loading"
import { applyTheme, getStoredTheme, setTheme } from "@/lib/theme"
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuLabel, DropdownMenuSeparator, DropdownMenuTrigger } from "@/components/ui/dropdown-menu"
import { AnimatePresence, motion } from "motion/react";
import {
    LayoutDashboard,
    Building2,
    Users,
    Receipt,
    Settings,
    Menu,
    Bell,
    User,
    PanelLeftClose,
    ChevronDown,
    ChevronsUpDown,
    FileJson
} from "lucide-react";
import { useAuth } from '@/lib/authContext';
import ChangePasswordModal from './components/modals/ChangePassword';
import { Toaster } from "@/components/ui/sonner"
import { toast } from "sonner";
import { ResetPasswordModal } from './components/modals/ResetPassword';

export default function App() {
    applyTheme(getStoredTheme());
    const navItems = [
        { label: "Dashboard", to: "/", icon: LayoutDashboard, desc: "Business Overview" },
        { label: "Companies", to: "/companies", icon: Building2, desc: "Manage Companies" },
        { label: "Users", to: "/users", icon: Users, desc: "Manage Users" },
        { label: "Transactions", to: "/transactions", icon: Receipt, desc: "View Transactions" },
        { label: "Settings", to: "/settings", icon: Settings, desc: "System Configuration" },
    ];
    const [collapsed, setCollapsed] = useState(false);
    const location = useLocation();
    const navigate = useNavigate();

    const pageName = location.pathname === "/" ? "Dashboard" : location.pathname.substring(1).charAt(0).toUpperCase() + location.pathname.substring(2);
    const pageDesc = navItems.find(item => item.to === location.pathname)?.desc || "";
    const { user, isAuthenticated, logout, isLoading } = useAuth();

    // const [isConfirmOpen, setIsConfirmOpen] = useState(false);
    const [isChangePasswordOpen, setisChangePasswordOpen] = useState(false);

    const [passwordReset, setPasswordReset] = useState<{
        email: string;
        token: string;
    } | null>(null);

    useEffect(() => {
        if (location.pathname !== "/reset-password") return;

        const params = new URLSearchParams(location.search);

        const email = params.get("email");
        const token = params.get("token");

        if (email && token) {
            setPasswordReset({ email, token });
        } else {
            toast.error("Invalid password reset link.");
        }

        navigate("/", { replace: true });

    }, [location.pathname, location.search, navigate]);

    const handleThemeToggle = () => {
        setTheme(getStoredTheme() === "dark" ? "light" : "dark");
    };

    const handleLogout = async () => {
        await logout();
    };

    if (isLoading) {
        return <LoadingScreen />
    };

    return (
        <div className="min-h-screen bg-background text-foreground">
            {isAuthenticated && (
                <>
                    {/* Top Bar */}
                    <header className="fixed inset-x-0 top-0 z-40 h-16">
                        <div className="flex h-full">

                            {/* Brand Area */}
                            <div
                                className={`flex shrink-0 items-center border-b border-sidebar-border bg-sidebar px-4 text-white transition-all duration-300 ${collapsed ? "w-16 justify-center" : "w-64 gap-3"
                                    }`}
                            >
                                <Link
                                    to="/"
                                    className="flex shrink-0 items-center justify-center rounded-lg bg-primary h-9 w-9"
                                >
                                    <Building2 className="h-5 w-5" />
                                </Link>

                                {!collapsed && (
                                    <div className="min-w-0">
                                        <Link
                                            to="/"
                                            className="text-sm font-semibold tracking-tight"
                                        >
                                            Business Panel
                                        </Link>
                                        <p className="text-[11px] text-muted-foreground">
                                            Workspace
                                        </p>
                                    </div>
                                )}
                            </div>

                            {/* Main Topbar */}
                            <div className="flex min-w-0 flex-1 items-center justify-between border-b border-border bg-topbar/95 text-topbar-foreground px-6 backdrop-blur-md">

                                <div className="flex items-center gap-4">

                                    {/* Sidebar Toggle */}
                                    <Button
                                        variant="ghost"
                                        size="icon"
                                        onClick={() => setCollapsed(!collapsed)}
                                        className="h-8 w-8 text-muted-foreground hover:text-foreground"
                                    >
                                        {collapsed ? (
                                            <Menu className="h-5 w-5" />
                                        ) : (
                                            <PanelLeftClose className="h-5 w-5" />
                                        )}
                                    </Button>

                                    <div className="h-7 w-px bg-slate-200" />

                                    {/* Page Information */}
                                    <div>
                                        <p className="text-xs text-muted-foreground">
                                            {pageDesc}
                                        </p>
                                        <p className="text-sm font-semibold">
                                            {pageName}
                                        </p>
                                    </div>
                                </div>

                                {/* Topbar Actions */}
                                <div className="flex items-center gap-4">

                                    {/* Notifications */}
                                    <Button
                                        variant="ghost"
                                        size="icon"
                                        className="relative h-9 w-9 text-muted-foreground"
                                    >
                                        <Bell className="h-5 w-5" />
                                    </Button>

                                    <div className="h-8 w-px bg-slate-200" />

                                    {/* User Profile */}
                                    <DropdownMenu>
                                        <DropdownMenuTrigger asChild>
                                            <button className="flex items-center gap-3 rounded-lg p-1.5 transition-colors hover:bg-muted">

                                                <div className="flex h-9 w-9 items-center justify-center rounded-full bg-accent text-xs font-semibold text-accent-foreground">
                                                    DP
                                                </div>

                                                <div className="hidden text-left sm:block">
                                                    <p className="text-sm font-medium">
                                                        {user?.firstName} {user?.lastName}
                                                    </p>
                                                    <p className="text-[11px] text-muted-foreground">
                                                        Administrator
                                                    </p>
                                                </div>

                                                <ChevronDown className="hidden h-4 w-4 text-slate-400 sm:block" />
                                            </button>
                                        </DropdownMenuTrigger>

                                        <DropdownMenuContent align="end" className="bg-card border-border text-foreground overflow-visible">
                                            <DropdownMenuLabel className="text-[10px] uppercase tracking-widest text-muted-foreground">
                                                User Actions
                                            </DropdownMenuLabel>

                                            <DropdownMenuSeparator className="bg-background" />

                                            <DropdownMenuItem className="text-xs gap-2 cursor-pointer focus:bg-background focus:text-foreground" onClick={() => handleThemeToggle()}>
                                                <FileJson className="h-3.5 w-3.5 text-muted-foreground" />
                                                Toggle Theme
                                            </DropdownMenuItem>

                                            <DropdownMenuItem className="text-xs gap-2 cursor-pointer focus:bg-background focus:text-foreground" onClick={() => setisChangePasswordOpen(true)}>
                                                <FileJson className="h-3.5 w-3.5 text-muted-foreground" />
                                                Change Password
                                            </DropdownMenuItem>

                                            <DropdownMenuSeparator className="bg-background" />

                                            <DropdownMenuItem className="text-xs gap-2 cursor-pointer text-red-500 focus:bg-red-500/10 focus:text-red-400" onClick={() => handleLogout()}>
                                                <User className="h-3.5 w-3.5" />
                                                Log Out
                                            </DropdownMenuItem>
                                        </DropdownMenuContent>
                                    </DropdownMenu>
                                </div>
                            </div>
                        </div>
                    </header>

                    {/* Sidebar */}
                    <aside
                        className={`fixed bottom-0 left-0 top-16 z-30 flex flex-col bg-sidebar text-slate-300 transition-all duration-300 ${collapsed ? "w-16" : "w-64"}`}>
                        <nav className="flex-1 space-y-1 overflow-y-auto p-3">

                            {!collapsed && (
                                <p className="mb-3 mt-3 px-3 text-[10px]font-semibold uppercase tracking-widest text-muted-foreground">
                                    Workspace
                                </p>
                            )}

                            {navItems.map((item) => {
                                const Icon = item.icon;
                                const active = location.pathname === item.to;

                                return (
                                    <Link
                                        key={item.to}
                                        to={item.to}
                                        title={collapsed ? item.label : undefined}
                                        aria-current={active ? "page" : undefined}
                                        className={`relative flex h-10 items-center gap-3 rounded-md text-sm transition-colors ${collapsed ? "justify-center" : "px-3"
                                            } ${active
                                                ? "bg-sidebar-primary/15 font-medium text-sidebar-primary"
                                                : "text-sidebar-foreground hover:bg-sidebar-accent hover:text-sidebar-accent-foreground"
                                            }`}
                                    >
                                        {active && (
                                            <span className="absolute bottom-2 left-0 top-2 w-0.75 rounded-r-full bg-sidebar-primary" />
                                        )}

                                        <Icon className="h-4.5 w-4.5 shrink-0" />

                                        {!collapsed && (
                                            <span className="truncate">
                                                {item.label}
                                            </span>
                                        )}
                                    </Link>
                                );
                            })}
                        </nav>

                        {/* Company Selector */}
                        <div className="border-t border-sidebar-border p-3">
                            <DropdownMenu>
                                <DropdownMenuTrigger asChild>
                                    <button
                                        className={`flex w-full items-center rounded-lg py-2 transition-colors hover:bg-white/5 ${collapsed ? "justify-center" : "gap-3 px-2"
                                            }`}
                                    >
                                        <div className="flex h-8 w-8 shrink-0 items-center justify-center rounded-lg bg-slate-700 text-xs font-semibold text-white">
                                            BP
                                        </div>

                                        {!collapsed && (
                                            <>
                                                <div className="min-w-0 flex-1 text-left">
                                                    <p className="truncate text-xs font-medium text-white">
                                                        {user?.companyName}
                                                    </p>
                                                    <p className="text-[10px] text-slate-400">
                                                        Switch workspace
                                                    </p>
                                                </div>

                                                <ChevronsUpDown className="h-4 w-4 shrink-0 text-muted-foreground" />
                                            </>
                                        )}
                                    </button>
                                </DropdownMenuTrigger>

                                <DropdownMenuContent align="end" className="bg-background border-border text-foreground overflow-visible">
                                    <DropdownMenuLabel className="text-[10px] uppercase tracking-widest text-muted-foreground">
                                        Company Actions
                                    </DropdownMenuLabel>

                                    <DropdownMenuSeparator className="bg-background" />

                                    <DropdownMenuItem className="text-xs gap-2 cursor-pointer focus:bg-background focus:text-foreground" onClick={() => handleThemeToggle()}>
                                        <FileJson className="h-3.5 w-3.5 text-muted-foreground" />
                                        User Management
                                    </DropdownMenuItem>

                                    <DropdownMenuItem className="text-xs gap-2 cursor-pointer focus:bg-background focus:text-foreground" onClick={() => setisChangePasswordOpen(true)}>
                                        <FileJson className="h-3.5 w-3.5 text-muted-foreground" />
                                        Company Management
                                    </DropdownMenuItem>
                                </DropdownMenuContent>
                            </DropdownMenu>
                        </div>
                    </aside>
                </>
            )}
            <AnimatePresence>
                {!isAuthenticated && (
                    <motion.div
                        key="auth"
                        className="fixed inset-0 z-50 bg-background overflow-y-auto"
                        initial={{
                            y: "-100%",
                            opacity: 0
                        }}
                        animate={{
                            y: 0,
                            opacity: 1
                        }}
                        exit={{
                            y: "-100%",
                            opacity: 0.8
                        }}
                        transition={{
                            duration: 1.5,
                            ease: [0.65, 0, 0.2, 1]
                        }}
                    >
                        <Auth />
                    </motion.div>
                )}
            </AnimatePresence>

            {/* Page Content */}
            <main
                className={`min-h-screen pt-16
          transition-all duration-300 ${collapsed ? "pl-16" : "pl-64"
                    }`}
            >
                <div className="p-6">
                    <ChangePasswordModal open={isChangePasswordOpen} setOpen={setisChangePasswordOpen} />
                    {passwordReset && (
                        <ResetPasswordModal email={passwordReset.email} token={passwordReset.token} onClose={() => setPasswordReset(null)} />
                    )}
                    <Routes>
                        <Route path="/" element={<Home />} />
                        {/* <Route path="/login" element={<Auth />} /> */}
                    </Routes>
                </div>
            </main>
            <Toaster
                position="top-center"
                toastOptions={{
                    // className: '!bg-background !border-border !text-foreground !shadow-2xl !p-4',
                    // descriptionClassName: '',
                }}
            />
        </div>

    )

};
