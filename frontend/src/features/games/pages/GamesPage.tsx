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
    Dialog,
    DialogTitle,
    DialogContent,
    DialogContentText,
    DialogActions,
    TextField,
} from "@mui/material";
import { useNavigate } from "react-router";
import { getGames } from "../../../api/gamesApi";
import type { Game } from "../types/Game";
import { createSession } from "../../../api/sessionsApi";

export function GamesPage() {
    const navigate = useNavigate();
    const [games, setGames] = useState<Game[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [selectedGame, setSelectedGame] = useState<Game | null>(null);
    const [hostDisplayName, setHostDisplayName] = useState("");
    const [isCreatingSession, setIsCreatingSession] = useState(false);
    const [createSessionError, setCreateSessionError] = useState<string | null>(null);

    useEffect(() => {
        async function loadGames() {
            try {
                const games = await getGames();
                setGames(games);
            } catch {
                setError("Kunne ikke hente spillene. Prøv igen senere.");
            } finally {
                setIsLoading(false);
            }
        }
        loadGames();
    }, []);

    async function handleCreateSession() {
        if (!selectedGame || !hostDisplayName.trim()) {
            return;
        }
        setIsCreatingSession(true);
        setCreateSessionError(null);

        try {
            const session = await createSession({
                gameId: selectedGame.id,
                hostDisplayName: hostDisplayName.trim(),
            });
            sessionStorage.setItem("sessionAccessToken", session.accessToken);
            sessionStorage.setItem("sessionMemberId", session.memberId);
            navigate(`/sessions/${session.sessionCode}`);
        } catch {
            setCreateSessionError("Kunne ikke oprette spillet. Prøv igen.");
        } finally {
            setIsCreatingSession(false);
        }
    }
    function handleCloseDialog() {
        setSelectedGame(null);
        setHostDisplayName("");
        setCreateSessionError(null);
    }
    function handleSelectGame(game: Game) {
        setHostDisplayName("");
        setCreateSessionError(null);
        setSelectedGame(game);
    }
    return (
        <Container maxWidth="lg" sx={{ py: 4 }}>
            <Stack spacing={1} sx={{ mb: 4 }}>
                <Typography variant="h3" component="h1">
                    Find et spil
                </Typography>

                <Typography color="text.secondary">
                    Vælg et spil, og saml vennerne til en sjov stund.
                </Typography>
            </Stack>

            {isLoading && (
                <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
                    <CircularProgress />
                </Box>
            )}

            {error && <Alert severity="error">{error}</Alert>}

            {!isLoading && !error && games.length === 0 && (
                <Typography color="text.secondary">
                    Der er endnu ingen tilgængelige spil.
                </Typography>
            )}

            {!isLoading && !error && games.length > 0 && (
                <Box
                    sx={{
                        display: "grid",
                        gridTemplateColumns: {
                            xs: "1fr",
                            sm: "repeat(2, 1fr)",
                            md: "repeat(3, 1fr)",
                        },
                        gap: 3,
                    }}
                >
                    {games.map((game) => (
                        <Card key={game.id} variant="outlined">
                            <CardContent>
                                <Stack spacing={2}>
                                    <Box>
                                        <Chip
                                            label={getGameTypeLabel(game.templateKey)}
                                            color="primary"
                                            size="small"
                                        />
                                    </Box>

                                    <Typography variant="h5" component="h2">
                                        {game.title}
                                    </Typography>

                                    <Typography color="text.secondary">
                                        {game.description}
                                    </Typography>

                                    <Button
                                        variant="contained"
                                        fullWidth
                                        onClick={() => handleSelectGame(game)}
                                    >
                                        Vælg spil
                                    </Button>
                                </Stack>
                            </CardContent>
                        </Card>
                    ))}
                </Box>
            )}
            <Dialog
                open={selectedGame !== null}
                onClose={() => {
                    if (!isCreatingSession) {
                        handleCloseDialog();
                    }
                }}
                fullWidth
                maxWidth="xs"
            >
                <DialogTitle>Opret spil</DialogTitle>

                <DialogContent>
                    <DialogContentText sx={{ mb: 2 }}>
                        Du er ved at oprette:
                        <strong> {selectedGame?.title}</strong>
                    </DialogContentText>
                    {createSessionError && (
                        <Alert severity="error" sx={{ mb: 2 }}>
                            {createSessionError}
                        </Alert>
                    )}
                    <TextField
                        autoFocus
                        fullWidth
                        required
                        label="Dit navn"
                        value={hostDisplayName}
                        onChange={(event) => setHostDisplayName(event.target.value)}
                    />
                </DialogContent>

                <DialogActions>
                    <Button onClick={handleCloseDialog} disabled={isCreatingSession}>
                        Annuller
                    </Button>

                    <Button
                        variant="contained"
                        onClick={handleCreateSession}
                        disabled={isCreatingSession || !hostDisplayName.trim()}
                    >
                        {isCreatingSession ? "Opretter..." : "Opret spil"}
                    </Button>
                </DialogActions>
            </Dialog>
        </Container>
    );
}

function getGameTypeLabel(templateKey: string): string {
    switch (templateKey) {
        case "xor-y":
            return "X or Y";
        default:
            return "Anden spiltype";
    }
}

