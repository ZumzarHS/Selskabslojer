import type { Game } from "../features/games/types/Game";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export async function getGames(): Promise<Game[]> {
  const response = await fetch(`${API_BASE_URL}/games`);

  if (!response.ok) {
    throw new Error("Kunne ikke hente spillene.");
  }

  return response.json();
}