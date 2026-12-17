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
import { getGames } from "../../../api/gamesApi";
import type { Game } from "../types/Game";

export function GamesPage() {
  const [games, setGames] = useState<Game[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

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

                  <Button variant="contained" fullWidth>
                    Vælg spil
                  </Button>
                </Stack>
              </CardContent>
            </Card>
          ))}
        </Box>
      )}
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