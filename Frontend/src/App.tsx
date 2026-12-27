import { useState } from 'react'
import { Routes, Route, Link, useLocation } from 'react-router-dom'
import Home from '@/pages/Home'
import Login from "@/pages/Login"
import {
  LayoutDashboard,
  Building2,
  Users,
  Receipt,
  Settings,
  Menu,
  Bell,
  ChevronLeft,
  User,
} from "lucide-react";
import { Button } from "@/components/ui/button";

export default function App() {
  const navItems = [
    { label: "Dashboard", to: "/", icon: LayoutDashboard, desc: "Business Overview" },
    { label: "Companies", to: "/companies", icon: Building2, desc: "Manage Companies" },
    { label: "Users", to: "/users", icon: Users, desc: "Manage Users" },
    { label: "Transactions", to: "/transactions", icon: Receipt, desc: "View Transactions" },
    { label: "Settings", to: "/settings", icon: Settings, desc: "System Configuration" },
  ];
  const [collapsed, setCollapsed] = useState(false);
  const location = useLocation();

  const pageName = location.pathname === "/" ? "Dashboard" : location.pathname.substring(1).charAt(0).toUpperCase() + location.pathname.substring(2);
  const pageDesc = navItems.find(item => item.to === location.pathname)?.desc || "";
  const isAuthPage = location.pathname === "/login";

  if (isAuthPage) return <Login />;

  return (
    <div className="min-h-screen bg-background text-foreground">
      {/* Top Bar */}
      <header className="fixed top-0 left-0 right-0 z-40 h-14 border-b border-border bg-background">
        <div className="flex h-full">
          {/* Brand area */}
          <div
            className={`flex items-center gap-3 border-r border-sidebar-border bg-sidebar-primary px-4 text-sidebar-primary-foreground transition-all duration-300 ${
              collapsed ? "w-16 justify-center" : "w-64"
            }`}
          >
            <Button
              variant="ghost"
              size="icon"
              onClick={() => setCollapsed(!collapsed)}
              className="h-8 w-8 text-sidebar-primary-foreground hover:bg-sidebar-accent hover:text-sidebar-accent-foreground"
            >
              {collapsed ? <Menu className="h-4 w-4" /> : <ChevronLeft className="h-4 w-4" />}
            </Button>

            {!collapsed && (
              <Link to="/" className="font-black tracking-tight">
                Business Panel
              </Link>
            )}
          </div>

          {/* Main topbar */}
          <div className="flex flex-1 items-center justify-between px-4 bg-sidebar-accent backdrop-blur">
            <div>
              <p className="text-sm font-semibold">{pageName}</p>
              <p className="text-[10px] uppercase tracking-widest text-muted-foreground">
                {pageDesc}
              </p>
            </div>

            <div className="flex items-center gap-2">
              <Button variant="ghost" size="icon" className="h-8 w-8">
                <Bell className="h-4 w-4" />
              </Button>

              <Button variant="outline" className="h-8 gap-2">
                <User className="h-4 w-4" />
                <span className="hidden sm:inline text-xs font-medium">Declan</span>
              </Button>
            </div>
          </div>
        </div>
      </header>

      {/* Sidebar */}
      <aside
        className={`fixed left-0 top-14 bottom-0 z-30 border-r border-sidebar-border bg-sidebar-primary transition-all duration-300 ${
          collapsed ? "w-16" : "w-64"
        }`}
      >
        <nav className="p-3 space-y-1">
          {navItems.map((item) => {
            const Icon = item.icon;
            const active = location.pathname === item.to;

            return (
              <Link
                key={item.to}
                to={item.to}
                className={`flex items-center gap-3 rounded-lg px-3 py-2 text-sm transition-colors ${
                  active
                    ? "bg-primary text-primary-foreground"
                    : "text-sidebar-primary-foreground/70 hover:bg-primary/70 hover:text-primary-foreground"
                }`}
              >
                <Icon className="h-4 w-4 shrink-0" />

                {!collapsed && (
                  <span className="font-medium">
                    {item.label}
                  </span>
                )}
              </Link>
            );
          })}
        </nav>
      </aside>

      {/* Content */}
      <main
        className={`pt-14 transition-all duration-300 ${
          collapsed ? "pl-16" : "pl-64"
        }`}
      >
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/login" element={<Login />} />
        </Routes>
      </main>
    </div>

  )
};
