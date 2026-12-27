
import { useEffect, useState } from "react";
import {
    Alert,
    Box,
    Button,
    Card,
    CardContent,
    Chip,
    CircularProgress,
    Container,
    Stack,
    Typography,
} from "@mui/material";
import { useNavigate, useParams } from "react-router";
import { getSession, startSession } from "../../../api/sessionsApi";
import type { GetSessionResult } from "../types/GetSessionResult";
import { connectToSession } from "../../../api/signalR";
import type { HubConnection } from "@microsoft/signalr";

export function LobbyPage() {
    const { sessionCode } = useParams();
    const navigate = useNavigate();
    const [session, setSession] = useState<GetSessionResult | null>(null);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isStarting, setIsStarting] = useState(false);
    const [startError, setStartError] = useState<string | null>(null);

    useEffect(() => {
        async function loadSession() {
            if (!sessionCode) {
                setError("Ugyldig sessionskode.");
                setIsLoading(false);
                return;
            }

            try {
                const session = await getSession(sessionCode);
                setSession(session);
            } catch {
                setError("Kunne ikke hente sessionen. Kontrollér sessionskoden.");
            } finally {
                setIsLoading(false);
            }
        }

        loadSession();
    }, [sessionCode]);

    useEffect(() => {
        if (!sessionCode) return;

        let connection: HubConnection | null = null;
        let cancelled = false;

        async function connect() {
            const accessToken = sessionStorage.getItem("sessionAccessToken");

            if (!accessToken) return;

            try {
                const newConnection = await connectToSession(
                    sessionCode!,
                    accessToken,
                );

                if (cancelled) {
                    await newConnection.stop();
                    return;
                }

                // Listen for changes to the session.
                newConnection.on("SessionUpdated", async () => {
                    try {
                        const updatedSession = await getSession(sessionCode!);
                        setSession(updatedSession);
                        if (updatedSession.status === "InProgress") {
                            navigate(`/sessions/${sessionCode}/${updatedSession.templateKey}`);
                        }
                    } catch (error) {
                        console.error("Kunne ikke opdatere sessionen:", error);
                    }
                });

                connection = newConnection;
            } catch (error) {
                console.error("Kunne ikke oprette SignalR-forbindelse:", error);
            }
        }

        connect();

        return () => {
            cancelled = true;

            if (connection) {
                void connection.stop();
            }
        };
    }, [sessionCode]);

    if (isLoading) {
        return (
            <Container maxWidth="md" sx={{ py: 6 }}>
                <Box sx={{ display: "flex", justifyContent: "center" }}>
                    <CircularProgress />
                </Box>
            </Container>
        );
    }

    if (error || !session) {
        return (
            <Container maxWidth="md" sx={{ py: 6 }}>
                <Alert severity="error">
                    {error ?? "Sessionen blev ikke fundet."}
                </Alert>
            </Container>
        );
    }

    async function handleStartSession() {
        if (!sessionCode || !session) return;

        const code = sessionCode.trim().toUpperCase();

        if (!code) return;

        setStartError(null);

        const accessToken = sessionStorage.getItem("sessionAccessToken");

        if (!accessToken) {
            setStartError("Du mangler adgang til sessionen.");
            return;
        }

        setIsStarting(true);

        try {
            await startSession(code, accessToken);

            navigate(`/sessions/${code}/${session.templateKey}`);
        } catch {
            setStartError("Kunne ikke starte spillet. Prøv igen.");
        } finally {
            setIsStarting(false);
        }
    }
    const currentMemberId = sessionStorage.getItem("sessionMemberId");

    const currentMember = session.members.find(
        (member) => member.memberId === currentMemberId
    );

    const isHost = currentMember?.role === "Host";

    return (
        <Container maxWidth="md" sx={{ py: 4 }}>
            <Stack spacing={4}>
                <Box>
                    <Typography variant="h3" component="h1">
                        Spillet er klar!
                    </Typography>

                    <Typography color="text.secondary">
                        Vent på, at alle deltagere er kommet ind i lobbyen.
                    </Typography>
                </Box>

                <Card variant="outlined">
                    <CardContent>
                        <Stack spacing={2}>
                            <Typography variant="h6">
                                Sessionskode
                            </Typography>

                            <Typography
                                variant="h3"
                                component="p"
                                sx={{ letterSpacing: 4, fontWeight: "bold" }}
                            >
                                {session.sessionCode}
                            </Typography>

                            <Chip
                                label={session.templateKey}
                                color="primary"
                                sx={{ alignSelf: "flex-start" }}
                            />
                        </Stack>
                    </CardContent>
                </Card>

                <Box>
                    <Typography variant="h5" component="h2" sx={{ mb: 2 }}>
                        Deltagere ({session.members.length})
                    </Typography>

                    <Stack spacing={1}>
                        {session.members.map((member) => (
                            <Card key={member.memberId} variant="outlined">
                                <CardContent>
                                    <Stack
                                        direction="row"
                                        sx={{
                                            justifyContent: "space-between",
                                            alignItems: "center"
                                        }}
                                    >
                                        <Box>
                                            <Typography variant="body1">
                                                {member.displayName}
                                            </Typography>

                                            <Typography variant="body2" color="text.secondary">
                                                {member.role === "Host" ? "Vært" : "Spiller"}
                                            </Typography>
                                        </Box>

                                        <Chip
                                            size="small"
                                            label={
                                                member.connectionStatus === "Connected"
                                                    ? "Forbundet"
                                                    : "Afbrudt"
                                            }
                                            color={
                                                member.connectionStatus === "Connected"
                                                    ? "success"
                                                    : "default"
                                            }
                                        />
                                    </Stack>
                                </CardContent>
                            </Card>
                        ))}
                    </Stack>
                </Box>
                {startError && (
                    <Alert severity="error">
                        {startError}
                    </Alert>
                )}
                <Box>
                    {isHost && (
                        <Button
                            variant="contained"
                            color="primary"
                            fullWidth
                            onClick={handleStartSession}
                            disabled={isStarting || session.status !== "Lobby"}
                        >
                            {isStarting ? "Starter spillet..." : "Start spillet"}
                        </Button>
                    )}
                </Box>
            </Stack>
        </Container>
    );
}
