
import { Card, CardContent, Typography } from "@mui/material";

interface PlayerRevealViewProps {
    optionX: string;
    optionY: string;
    myAnswer: string | null;
    correctAnswer: string | null;
    explanation: string | null;
}

export function PlayerRevealView({
    optionX,
    optionY,
    myAnswer,
    correctAnswer,
    explanation,
}: PlayerRevealViewProps) {
    const isCorrect = myAnswer === correctAnswer;

    function getOptionStyle(option: "X" | "Y") {
        if (option === correctAnswer) {
            return {
                backgroundColor: "#e8f5e9",
                border: "2px solid #4caf50",
            };
        }

        if (myAnswer !== null && option === myAnswer) {
            return {
                backgroundColor: "#ffebee",
                border: "2px solid #f44336",
            };
        }

        return {};
    }

    return (
        <Card>
            <CardContent>
                <Typography variant="h5" sx={{ textAlign: "center" }} gutterBottom>
                    Resultatet er afsløret!
                </Typography>

                <Card
                    sx={{ mb: 2, ...getOptionStyle("X") }}
                    elevation={0}
                >
                    <CardContent>
                        <Typography sx={{ textAlign: "center" }}>
                            {optionX}
                        </Typography>
                    </CardContent>
                </Card>

                <Card
                    sx={{ mb: 2, ...getOptionStyle("Y") }}
                    elevation={0}
                >
                    <CardContent>
                        <Typography sx={{ textAlign: "center" }}>
                            {optionY}
                        </Typography>
                    </CardContent>
                </Card>

                {myAnswer === null ? (
                    <Typography variant="h6" sx={{ textAlign: "center" }}>
                        Du nåede ikke at svare.
                    </Typography>
                ) : (
                    <Typography
                        variant="h6"
                        sx={{ textAlign: "center" }}
                        color={isCorrect ? "success.main" : "error.main"}
                    >
                        {isCorrect ? "Du svarede rigtigt!" : "Du svarede forkert!"}
                    </Typography>
                )}

                {explanation && (
                    <Typography sx={{ mt: 2, textAlign: "center" }}>
                        {explanation}
                    </Typography>
                )}
            </CardContent>
        </Card>
    );
}
