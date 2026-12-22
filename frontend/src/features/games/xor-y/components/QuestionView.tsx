import { Button, Card, CardContent, LinearProgress, Typography } from "@mui/material";

interface QuestionViewProps {
    question: string;
    answeredCount: number;
    totalPlayers: number;
    onRevealAnswer: () => void;
}

export function QuestionView({
    question,
    answeredCount,
    totalPlayers,
    onRevealAnswer,
}: QuestionViewProps) {
    const progress = totalPlayers > 0
        ? (answeredCount / totalPlayers) * 100
        : 0;

    return (
        <Card>
            <CardContent>
                <Typography variant="h4" sx={{ textAlign: "center" }} gutterBottom>
                    {question}
                </Typography>

                <Typography variant="body1" sx={{ textAlign: "center" }} >
                    {answeredCount} ud af {totalPlayers} har svaret
                </Typography>

                <LinearProgress
                    variant="determinate"
                    value={progress}
                />
                <Button
                    variant="contained"
                    fullWidth
                    onClick={onRevealAnswer}
                >
                    Afslør svar
                </Button>
            </CardContent>
        </Card>
    );
}