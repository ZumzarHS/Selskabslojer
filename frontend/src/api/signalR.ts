import {
    HubConnectionBuilder,
    type HubConnection,
} from "@microsoft/signalr";

export async function connectToSession(
    sessionCode: string,
    accessToken: string,
): Promise<HubConnection> {
    const hubUrl = new URL("/hubs/games", window.location.origin).toString();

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