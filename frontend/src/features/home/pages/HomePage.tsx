
import { useState } from "react";
import { useNavigate } from "react-router";
import {
  Box,
  Button,
  Card,
  CardContent,
  Container,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import SportsEsportsIcon from "@mui/icons-material/SportsEsports";
import GroupIcon from "@mui/icons-material/Group";

export function HomePage() {
  const navigate = useNavigate();
  const [sessionCode, setSessionCode] = useState("");

  function handleJoinSession(event: React.SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    const code = sessionCode.trim().toUpperCase();

    if (!code) return;

    navigate(`/sessions/${encodeURIComponent(code)}`);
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

          <Typography variant="h6" color="text.secondary" sx={{ textAlign: "center" }}>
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

                    <Button
                      type="submit"
                      variant="contained"
                      size="large"
                    >
                      Fortsæt
                    </Button>
                  </Stack>
                </Box>
              </Stack>
            </CardContent>
          </Card>
        </Box>
      </Container>
    </Box>
  );
}
