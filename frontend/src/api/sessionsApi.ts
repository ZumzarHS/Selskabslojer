import type { CreateSessionRequest } from "../features/sessions/types/CreateSessionRequest";
import type { CreateSessionResult } from "../features/sessions/types/CreateSessionResult";
import type { GetSessionResult } from "../features/sessions/types/GetSessionResult";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export async function createSession(
  request: CreateSessionRequest,
): Promise<CreateSessionResult> {
  const response = await fetch(`${API_BASE_URL}/sessions`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(request),
  });

  if (!response.ok) {
    throw new Error("Kunne ikke oprette session.");
  }

  return response.json();
}

export async function getSession(
  sessionCode: string,
): Promise<GetSessionResult> {
  const response = await fetch(`${API_BASE_URL}/sessions/${encodeURIComponent(sessionCode)}`, 
);

  if (!response.ok) {
    throw new Error("Kunne ikke hente session.");
  }

  return response.json();
}