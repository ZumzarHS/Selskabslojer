import {
    HubConnectionBuilder,
    type HubConnection,
} from "@microsoft/signalr";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

export async function connectToSession(
    sessionCode: string,
    accessToken: string,
): Promise<HubConnection> {
    const hubUrl = new URL("/hubs/games", API_BASE_URL).toString();

    const connection = new HubConnectionBuilder()
        .withUrl(hubUrl)
        .withAutomaticReconnect()
        .build();

    const code = sessionCode.trim().toUpperCase();

    try {
        // Start SignalR connection.
        await connection.start();

        // Join the session's SignalR group.
        await connection.invoke("JoinSession", code, accessToken);

        // Rejoin the group if SignalR reconnects.
        connection.onreconnected(async () => {
            await connection.invoke("JoinSession", code, accessToken);
        });

        return connection;
    }
    catch (error) {
        await connection.stop();
        throw error;
    }
}