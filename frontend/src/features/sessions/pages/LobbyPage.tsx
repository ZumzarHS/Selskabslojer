
import { useEffect, useState } from "react";
import {
    Alert,
    Box,
    Card,
    CardContent,
    Chip,
    CircularProgress,
    Container,
    Stack,
    Typography,
} from "@mui/material";
import { useParams } from "react-router";
import { getSession } from "../../../api/sessionsApi";
import type { GetSessionResult } from "../types/GetSessionResult";

export function LobbyPage() {
    const { sessionCode } = useParams();

    const [session, setSession] = useState<GetSessionResult | null>(null);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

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
                            <Card key={member.id} variant="outlined">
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
            </Stack>
        </Container>
    );
}
