const BASE_URL = import.meta.env.VITE_API_URL;

type HttpMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
export const apiFetch = async (method: HttpMethod, path: string, options: RequestInit = {}) => {
    const token = "" //localStorage.getItem("token");
    const buildHeaders = (token?: string | null): HeadersInit => ({
        "Content-Type": "application/json",
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        ...options.headers,
    });

    let res = await fetch(`${BASE_URL}${path}`, {
        method: method,
        credentials: "include",
        ...options,
        headers: buildHeaders(token),
    });

    return res
}