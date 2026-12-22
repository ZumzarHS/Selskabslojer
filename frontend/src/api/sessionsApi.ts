import type { CreateSessionRequest } from "../features/sessions/types/CreateSessionRequest";
import type { CreateSessionResult } from "../features/sessions/types/CreateSessionResult";
import type { GetSessionResult } from "../features/sessions/types/GetSessionResult";
import type { JoinSessionRequest } from "../features/sessions/types/JoinSessionRequest";
import type { JoinSessionResult } from "../features/sessions/types/JoinSessionResult";
import type { HostGameView } from "../features/games/xor-y/types/HostGameView";
import type { PlayerGameView } from "../features/games/xor-y/types/PlayerGameView";
import type { ExecuteGameActionResult } from "../features/sessions/types/ExecuteGameActionResult";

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

export async function joinSession(
    sessionCode: string,
    request: JoinSessionRequest,
): Promise<JoinSessionResult> {
    const response = await fetch(
        `${API_BASE_URL}/sessions/${encodeURIComponent(sessionCode)}/join`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(request),
        },
    );

    if (!response.ok) {
        throw new Error("Kunne ikke deltage i spillet.");
    }

    return response.json();
}

export async function startSession(
    sessionCode: string,
    accessToken: string,
): Promise<void> {
    const response = await fetch(
        `${API_BASE_URL}/sessions/${encodeURIComponent(sessionCode)}/start`,
        {
            method: "POST",
            headers: {
                Authorization: `Bearer ${accessToken}`,
            },
        },
    );

    if (!response.ok) {
        throw new Error("Kunne ikke starte sessionen.");
    }
}


export async function getGameState(
    sessionCode: string,
    accessToken: string,
): Promise<HostGameView | PlayerGameView> {
    const response = await fetch(
        `${API_BASE_URL}/sessions/${encodeURIComponent(sessionCode)}/game-state`,
        {
            method: "GET",
            headers: {
                Authorization: `Bearer ${accessToken}`,
            },
        },
    );

    if (!response.ok) {
        throw new Error("Kunne ikke hente spillets state.");
    }

    return response.json();
}

export async function executeGameAction(
    sessionCode: string,
    accessToken: string,
    action: string,
): Promise<ExecuteGameActionResult> {
    const response = await fetch(
        `${API_BASE_URL}/sessions/${encodeURIComponent(sessionCode)}/game-actions`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${accessToken}`,
            },
            body: JSON.stringify({
                action,
                payload: {},
            }),
        },
    );

    if (!response.ok) {
        throw new Error("Kunne ikke udføre spilhandlingen.");
    }

    return response.json();
}