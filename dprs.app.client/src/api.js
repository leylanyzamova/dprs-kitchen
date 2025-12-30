const API_URL = "/api";

// ================= AUTH =================

export async function register(data) {
    const res = await fetch(`${API_URL}/auth/register`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(data)
    });

    if (!res.ok) {
        throw new Error("Register failed");
    }

    return res.json();
}

export async function login(data) {
    const res = await fetch(`${API_URL}/auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(data)
    });

    if (!res.ok) {
        throw new Error("Login failed");
    }

    return res.json();
}

// ================= RECIPES =================

export async function getRecipes() {
    const res = await fetch(`${API_URL}/recipes`);
    return res.json();
}

export async function getRecipe(id) {
    const res = await fetch(`${API_URL}/recipes/${id}`);
    return res.json();
}

export async function likeRecipe(id) {
    await fetch(`${API_URL}/recipes/${id}/like`, {
        method: "POST"
    });
}

export async function commentRecipe(id, text) {
    await fetch(`${API_URL}/recipes/${id}/comments`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ text })
    });
}
