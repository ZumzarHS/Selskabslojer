
import { Button, Card, CardContent, Typography } from "@mui/material";

interface PlayerQuestionViewProps {
    optionX: string;
    optionY: string;
    myAnswer: string | null;
    onSubmitAnswer: (answer: "X" | "Y") => void;
}

export function PlayerQuestionView({
    optionX,
    optionY,
    myAnswer,
    onSubmitAnswer,
}: PlayerQuestionViewProps) {
    const hasAnswered = myAnswer !== null;

    return (
        <Card>
            <CardContent>
                <Typography variant="h5" sx={{ textAlign: "center" }} gutterBottom>
                    Hvad vælger du?
                </Typography>

                <Button
                    variant={myAnswer === "X" ? "contained" : "outlined"}
                    fullWidth
                    disabled={hasAnswered}
                    onClick={() => onSubmitAnswer("X")}
                    sx={{ mb: 2 }}
                >
                    {optionX}
                </Button>

                <Button
                    variant={myAnswer === "Y" ? "contained" : "outlined"}
                    fullWidth
                    disabled={hasAnswered}
                    onClick={() => onSubmitAnswer("Y")}
                >
                    {optionY}
                </Button>

                {hasAnswered && (
                    <Typography
                        variant="body1"
                        sx={{ textAlign: "center", mt: 2 }}
                    >
                        Du har afgivet dit svar. Vent på værten.
                    </Typography>
                )}
            </CardContent>
        </Card>
    );
}
