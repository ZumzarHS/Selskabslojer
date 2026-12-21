
import { useState } from "react";
import { useNavigate } from "react-router";
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Container,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import type { FormEvent } from "react";
import SportsEsportsIcon from "@mui/icons-material/SportsEsports";
import GroupIcon from "@mui/icons-material/Group";
import { joinSession } from "../../../api/sessionsApi";

export function HomePage() {
  const navigate = useNavigate();

  const [sessionCode, setSessionCode] = useState("");
  const [displayName, setDisplayName] = useState("");
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [isJoining, setIsJoining] = useState(false);
  const [error, setError] = useState<string | null>(null);

  function handleJoinSession(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const code = sessionCode.trim().toUpperCase();

    if (!code) return;

    setSessionCode(code);
    setDisplayName("");
    setError(null);
    setIsDialogOpen(true);
  }

  async function handleConfirmJoin(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const code = sessionCode.trim().toUpperCase();
    const name = displayName.trim();

    if (!code || !name) return;

    setIsJoining(true);
    setError(null);

    try {
      const result = await joinSession(code, {
        displayName: name,
      });

      sessionStorage.setItem("sessionAccessToken", result.accessToken);
      sessionStorage.setItem("sessionMemberId", result.memberId);

      navigate(`/sessions/${encodeURIComponent(code)}`);
    } catch {
      setError("Kunne ikke deltage i spillet. Kontrollér sessionskoden og prøv igen.");
    } finally {
      setIsJoining(false);
    }
  }

  function handleCloseDialog() {
    if (isJoining) return;

    setIsDialogOpen(false);
    setError(null);
  }

  return (
    <Box
      sx={{
        minHeight: "100vh",
        display: "flex",
        alignItems: "center",
        py: 4,
      }}
    >
      <Container maxWidth="md">
        <Stack spacing={2} sx={{ mb: 5, alignItems: "center" }}>
          <Typography
            variant="h2"
            component="h1"
            sx={{
              fontWeight: "bold",
              fontSize: { xs: "2.5rem", md: "3.75rem" },
            }}
          >
            Selskabsløjer
          </Typography>

          <Typography
            variant="h6"
            color="text.secondary"
            sx={{ textAlign: "center" }}
          >
            Sjove spil og gode stunder med vennerne.
          </Typography>
        </Stack>

        <Box
          sx={{
            display: "grid",
            gridTemplateColumns: { xs: "1fr", md: "1fr 1fr" },
            gap: 3,
          }}
        >
          <Card variant="outlined">
            <CardContent>
              <Stack spacing={2}>
                <SportsEsportsIcon fontSize="large" color="primary" />

                <Typography variant="h5" component="h2">
                  Find et spil
                </Typography>

                <Typography color="text.secondary">
                  Find et spil, saml vennerne, og start en ny session.
                </Typography>

                <Button
                  variant="contained"
                  size="large"
                  onClick={() => navigate("/games")}
                >
                  Se spil
                </Button>
              </Stack>
            </CardContent>
          </Card>

          <Card variant="outlined">
            <CardContent>
              <Stack spacing={2}>
                <GroupIcon fontSize="large" color="primary" />

                <Typography variant="h5" component="h2">
                  Deltag i et spil
                </Typography>

                <Typography color="text.secondary">
                  Har du fået en sessionskode? Indtast den her.
                </Typography>

                <Box component="form" onSubmit={handleJoinSession}>
                  <Stack spacing={2}>
                    <TextField
                      label="Sessionskode"
                      value={sessionCode}
                      onChange={(event) => setSessionCode(event.target.value)}
                      fullWidth
                      required
                      autoComplete="off"
                      slotProps={{
                        htmlInput: {
                          autoCapitalize: "characters",
                        },
                      }}
                    />

                    <Button type="submit" variant="contained" size="large">
                      Fortsæt
                    </Button>
                  </Stack>
                </Box>
              </Stack>
            </CardContent>
          </Card>
        </Box>

        <Dialog
          open={isDialogOpen}
          onClose={handleCloseDialog}
          fullWidth
          maxWidth="xs"
        >
          <Box component="form" onSubmit={handleConfirmJoin}>
            <DialogTitle>Deltag i spillet</DialogTitle>

            <DialogContent>
              <Stack spacing={2} sx={{ pt: 1 }}>
                <Typography color="text.secondary">
                  Du er ved at deltage i session {sessionCode}.
                  Hvad skal de andre spillere kalde dig?
                </Typography>

                {error && <Alert severity="error">{error}</Alert>}

                <TextField
                  label="Dit navn"
                  value={displayName}
                  onChange={(event) => setDisplayName(event.target.value)}
                  fullWidth
                  required
                  autoFocus
                  disabled={isJoining}
                />
              </Stack>
            </DialogContent>

            <DialogActions sx={{ px: 3, pb: 2 }}>
              <Button onClick={handleCloseDialog} disabled={isJoining}>
                Annuller
              </Button>

              <Button
                type="submit"
                variant="contained"
                disabled={isJoining || !displayName.trim()}
              >
                {isJoining ? "Deltager..." : "Deltag i spil"}
              </Button>
            </DialogActions>
          </Box>
        </Dialog>
      </Container>
    </Box>
  );
}
