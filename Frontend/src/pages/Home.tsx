import { useState, useEffect } from 'react'
import { useNavigate } from "react-router-dom"

export default function Home() {
    const [authenticated, setAuthenticated] = useState(true);
    const navigate = useNavigate();
    useEffect(() => {
        if (!authenticated) {
            navigate("/login");
        }
    }, [authenticated, navigate]);

    return (
        <>

        </>
    );
};