import { useEffect, useState } from "react";
import { getRecipes } from "../api";
import RecipeCard from "../components/RecipeCard";
import "../app.css";

export default function Home() {
  const [recipes, setRecipes] = useState([]);
  const [search, setSearch] = useState("");

  useEffect(() => {
    getRecipes().then(setRecipes);
  }, []);

  const filtered = recipes.filter(r =>
    r.title.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <>
      <div style={{ padding: 20 }}>
        <input
          placeholder="Search recipe..."
          value={search}
          onChange={e => setSearch(e.target.value)}
        />
      </div>

      <div className="grid">
        {filtered.map(r => (
          <RecipeCard key={r.id} recipe={r} />
        ))}
      </div>
    </>
  );
}
