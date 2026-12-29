import type { Game } from "../features/games/types/Game";
import { API_URL } from "../api/apiConfig";

export async function getGames(): Promise<Game[]> {
  const response = await fetch(`${API_URL}/games`);

  if (!response.ok) {
    throw new Error("Kunne ikke hente spillene.");
  }

  return response.json();
}