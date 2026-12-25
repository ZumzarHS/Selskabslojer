import { Button, Card, CardContent, Typography } from "@mui/material";

interface HostRevealViewProps {
    optionX: string;
    optionY: string;
    correctAnswer: string | null;
    explanation: string | null;
    answerCountX: number | null;
    answerCountY: number | null;
    onNextQuestion: () => void;
}

export function HostRevealView({
    optionX,
    optionY,
    correctAnswer,
    explanation,
    answerCountX,
    answerCountY,
    onNextQuestion,
}: HostRevealViewProps) {
    const correctAnswerText = correctAnswer === "X"
        ? optionX
        : correctAnswer === "Y"
            ? optionY
            : null;

    return (
        <Card>
            <CardContent>
                <Typography variant="h4" sx={{ textAlign: "center" }}>
                    Det rigtige svar er: {correctAnswerText}
                </Typography>

                {explanation && (
                    <Typography variant="body1">
                        {explanation}
                    </Typography>
                )}

                <Typography variant="body1">
                    {optionX}: {answerCountX}
                </Typography>

                <Typography variant="body1">
                    {optionY}: {answerCountY}
                </Typography>

                <Button
                    variant="contained"
                    fullWidth
                    onClick={onNextQuestion}
                >
                    Næste spørgsmål
                </Button>
            </CardContent>
        </Card>
    );
}