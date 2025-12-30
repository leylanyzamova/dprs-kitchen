import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { likeRecipe, commentRecipe } from "../api";
import { isLoggedIn } from "../auth";

export default function RecipeCard({ recipe }) {
  const [likes, setLikes] = useState(recipe.likes || 0);
  const [comment, setComment] = useState("");
  const loggedIn = isLoggedIn();

  const navigate = useNavigate(); // ✅ DOĞRU YER

  async function handleLike() {
    if (!loggedIn) return alert("Login required");
    await likeRecipe(recipe.id);
    setLikes(likes + 1);
  }

  async function handleComment() {
    if (!loggedIn) return alert("Login required");
    if (!comment.trim()) return;

    await commentRecipe(recipe.id, comment);
    setComment("");
  }

  return (
    <div style={{ background: "white", padding: 16 }}>
      <img
        src={recipe.imageUrl}
        alt={recipe.title}
        style={{ width: "100%", height: 200, cursor: "pointer" }}
        onClick={() => navigate(`/recipes/${recipe.id}`)} // 
      />

      <h3>{recipe.title}</h3>
      <p>{recipe.description}</p>

      <button onClick={handleLike}>❤️ {likes}</button>

      {loggedIn && (
        <>
          <textarea
            placeholder="Comment..."
            value={comment}
            onChange={e => setComment(e.target.value)}
          />
          <button onClick={handleComment}>Send</button>
        </>
      )}
    </div>
  );
}
