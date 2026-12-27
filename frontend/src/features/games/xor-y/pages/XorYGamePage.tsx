import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router";
import { executeGameAction, getGameState } from "../../../../api/sessionsApi";
import type { ExecuteGameActionResult } from "../../../sessions/types/ExecuteGameActionResult";
import { HostQuestionView } from "../components/HostQuestionView";
import { HostRevealView } from "../components/HostRevealView";
import { PlayerQuestionView } from "../components/PlayerQuestionView";
import { PlayerRevealView } from "../components/PlayerRevealView";
import { Button } from "@mui/material";
import { connectToSession } from "../../../../api/signalR";
import type { HubConnection } from "@microsoft/signalr";


export function XorYGamePage() {
    const { sessionCode } = useParams();
    const accessToken = sessionStorage.getItem("sessionAccessToken");
    const [result, setResult] = useState<ExecuteGameActionResult | null>(null);
    const navigate = useNavigate();


    useEffect(() => {
        if (!sessionCode || !accessToken) return;

        const code = sessionCode;
        const token = accessToken;

        async function fetchGameState() {
            const gameState = await getGameState(code, token);
            setResult(gameState);
        }

        fetchGameState();
    }, [sessionCode, accessToken]);

    useEffect(() => {
        if (!sessionCode || !accessToken) return;

        let connection: HubConnection | null = null;
        let cancelled = false;

        async function connect() {
            try {
                const newConnection = await connectToSession(
                    sessionCode!,
                    accessToken!,
                );

                if (cancelled) {
                    await newConnection.stop();
                    return;
                }

                newConnection.on("GameUpdated", async () => {
                    const updatedState = await getGameState(
                        sessionCode!,
                        accessToken!,
                    );

                    setResult(updatedState);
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
    }, [sessionCode, accessToken]);

    async function handleRevealAnswer() {
        if (!sessionCode || !accessToken) return;

        const result = await executeGameAction(
            sessionCode,
            accessToken,
            "RevealAnswer",
        );

        setResult(result);
    }

    async function handleNextQuestion() {
        if (!sessionCode || !accessToken) return;

        const result = await executeGameAction(
            sessionCode,
            accessToken,
            "NextQuestion",
        );

        setResult(result);
    }

    async function handleSubmitAnswer(answer: "X" | "Y") {
        if (!sessionCode || !accessToken) return;

        const result = await executeGameAction(
            sessionCode,
            accessToken,
            "SubmitAnswer",
            { answer }
        );

        setResult(result);
    }

    if (!result) {
        return <div>Indlæser spillet...</div>;
    }

    if (result.sessionStatus === "Completed") {
        return (
            <div>
                <h2>Spillet er slut!</h2>

                <Button onClick={() => navigate("/")}>
                    Til forsiden
                </Button>

                <Button onClick={() => navigate("/games")}>
                    Nyt spil
                </Button>
            </div>
        );
    }

    const gameView = result.gameView;

    if ("question" in gameView) {
        if (gameView.isRevealed) {
            return (
                <HostRevealView
                    optionX={gameView.optionX}
                    optionY={gameView.optionY}
                    correctAnswer={gameView.correctAnswer}
                    explanation={gameView.explanation}
                    answerCountX={gameView.answerCountX}
                    answerCountY={gameView.answerCountY}
                    onNextQuestion={handleNextQuestion}
                />
            );
        }

        return (
            <HostQuestionView
                question={gameView.question}
                answeredCount={gameView.answeredCount}
                totalPlayers={gameView.totalPlayers}
                onRevealAnswer={handleRevealAnswer}
            />
        );
    }
    if (gameView.isRevealed) {
        return (
            <PlayerRevealView
                optionX={gameView.optionX}
                optionY={gameView.optionY}
                myAnswer={gameView.myAnswer}
                correctAnswer={gameView.correctAnswer}
                explanation={gameView.explanation}
            />
        );
    }

    return (
        <PlayerQuestionView
            optionX={gameView.optionX}
            optionY={gameView.optionY}
            myAnswer={gameView.myAnswer}
            onSubmitAnswer={handleSubmitAnswer}
        />
    );
}