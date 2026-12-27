import { useState, useEffect } from 'react'

// Components
// import { toast } from "sonner";
// import { jwtDecode } from "jwt-decode"
import { Input } from "@/components/ui/input"
import { Badge } from "@/components/ui/badge"
import { Button } from '@/components/ui/button'
// import { apiFetch } from "@/lib/api"
// import { useAuth } from "@/lib/AuthContext"
import { Card, CardTitle, CardHeader, CardContent } from '@/components/ui/card';
import { useNavigate } from 'react-router-dom';
      
export default function Login() {
    const [isLoading, setIsLoading] = useState(false);
    const navigate = useNavigate();
    const [user, setUser] = useState(null);
    const DEMO_ACCOUNTS = [
        { id: "admin", user: "Sam",  pass: "Sp!cnawqLYvC" },
        { id: "policeCommand", user: "Lewis", pass: "VChQ@@x^iUsi" },
        { id: "police", user: "Frank", pass: "cULzPUPo4iDm" },
        { id: "medic", user: "Sydney",  pass: "RC$vpTqyWrrY" },
        { id: "ionCommand", user: "Mark",    pass: "g%Yq8t5U3@Kh" },
        { id: "ion", user: "Harry",    pass: "NJWhbY@we#JR" },
        { id: "nobody", user: "Chris",    pass: "2mJe!5nB&ACp" }
    ];

    const quickLogin = async (account: { id: string; user: string; pass: string }) => {
    
    }

    const handleLogin = async (e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();
        setIsLoading(true);
    };

    useEffect(() => {
        if (user) {
            navigate("/");
        }
    }, [user, navigate]);

    return ( 
        <div className="min-h-screen flex items-center justify-center p-6 bg-background">
        <div className="w-full max-w-5xl grid lg:grid-cols-2 gap-8 items-center">

            {/* Left Side */}
            <div className="hidden lg:block space-y-6">
            <Badge variant="outline">
                Operations Management Platform
            </Badge>

            <div>
                <h1 className="text-5xl font-black tracking-tight">
                Manage your business from a single platform.
                </h1>

                <p className="mt-4 text-muted-foreground max-w-md">
                Centralised operations, reporting, workflows, permissions and
                business management tools built for modern organisations.
                </p>
            </div>

            <div className="grid grid-cols-2 gap-4">
                <Card>
                <CardContent className="p-4">
                    <p className="text-xs uppercase tracking-widest text-muted-foreground">
                    Security
                    </p>
                    <p className="font-semibold">
                    JWT + Role Based Access
                    </p>
                </CardContent>
                </Card>

                <Card>
                <CardContent className="p-4">
                    <p className="text-xs uppercase tracking-widest text-muted-foreground">
                    Platform
                    </p>
                    <p className="font-semibold">
                    Multi Organisation Ready
                    </p>
                </CardContent>
                </Card>
            </div>
            </div>

            {/* Login */}
            <Card className="w-full max-w-md mx-auto shadow-xl">
            <CardHeader>
                <CardTitle className="text-2xl font-black">
                Sign In
                </CardTitle>

                <p className="text-sm text-muted-foreground">
                Enter your credentials to continue.
                </p>
            </CardHeader>

            <CardContent className="space-y-3">
                <div className="mt-1 pt-1 border-t border-white/5 space-y-2">
                    <label className="text-[10px] font-black uppercase tracking-widest text-muted-foreground">
                        Testing Quick-Access
                    </label>
                    <select 
                        className="w-full bg-card border border-border text-xs p-2 rounded-sm outline-none focus:border-blue-600 transition-colors cursor-pointer"
                        onChange={(e) => {
                            const account = DEMO_ACCOUNTS[e.target.value as keyof typeof DEMO_ACCOUNTS];
                            if (account) {
                                // quickLogin(account); 
                            }
                        }}>
                        {DEMO_ACCOUNTS.map((account : any) => (
                            <option key={account.id} value={account.id}>
                                {account.user}
                            </option>
                        ))}
                    </select>
                </div>

                <form onSubmit={handleLogin} className="space-y-6 pt-4">

                <div className="grid gap-2">
                    <label htmlFor="email" className="text-[10px] uppercase font-black text-muted-foreground">
                    Email
                    </label>
                    <Input 
                    id="email" 
                    name="email"
                    placeholder="Email" 
                    className="bg-card border-border font-mono focus-visible:ring-primary" 
                    />
                </div>

                <div className="grid gap-2">
                    <label htmlFor="password" className="text-[10px] uppercase font-black text-muted-foreground">
                    Password
                    </label>
                    <Input 
                    id="password" 
                    name="password"
                    type="password" 
                    placeholder="••••••••" 
                    className="bg-card border-border font-mono focus-visible:ring-primary" 
                    />
                </div>

                <Button type="submit" className="w-full bg-primary hover:bg-primary/90 text-primary-foreground font-bold uppercase tracking-widest text-[11px] h-10">
                    {isLoading ? "Verifying..." : "Login"}
                </Button>
                </form>
            </CardContent>
            </Card>

        </div>
        </div>
    )
}