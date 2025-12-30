import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getRecipe, commentRecipe, likeRecipe } from "../api";

export default function RecipeDetail() {
    const { id } = useParams();
    const [recipe, setRecipe] = useState(null);
    const [text, setText] = useState("");

    useEffect(() => {
        let ignore = false;

        async function fetchRecipe() {
            const data = await getRecipe(id);
            if (!ignore) {
                setRecipe(data);
            }
        }

        fetchRecipe();

        return () => {
            ignore = true;
        };
    }, [id]);

    async function sendComment() {
        await commentRecipe(id, text);
        setText("");
        const data = await getRecipe(id);
        setRecipe(data);
    }

    async function like() {
        await likeRecipe(id);
        setRecipe(prev => ({ ...prev, likes: prev.likes + 1 }));
    }

    if (!recipe) return <p>Loading...</p>;

    return (
        <div style={{ maxWidth: 900, margin: "auto" }}>
            <img
                src={recipe.imageUrl}
                alt={recipe.title}
                style={{ width: "100%", borderRadius: 10 }}
            />

            <h1>{recipe.title}</h1>
            <p>{recipe.description}</p>

            <button onClick={like}>❤️ {recipe.likes}</button>

            <h2>Ingredients</h2>
            <ul>
                {recipe.ingredients?.map(i => (
                    <li key={i.id}>{i.name}</li>
                ))}
            </ul>

            <h2>Instructions</h2>
            <p>{recipe.instructions}</p>

            <h2>Comments</h2>

            {recipe.comments?.map(c => (
                <div key={c.id} style={{ marginBottom: 12 }}>
                    <b>{c.username}</b>{" "}
                    <small style={{ color: "#777" }}>
                        ({new Date(c.createdAt).toLocaleDateString()})
                    </small>
                    <p>{c.text}</p>
                </div>
            ))}

            <textarea
                value={text}
                onChange={e => setText(e.target.value)}
                placeholder="Write a comment..."
            />
            <button onClick={sendComment}>Send</button>
        </div>
    );
}
