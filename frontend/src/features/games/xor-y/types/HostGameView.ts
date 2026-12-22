export interface HostGameView {
    question: string;
    optionX: string;
    optionY: string;
    isRevealed: boolean;
    answeredCount: number;
    totalPlayers: number;
    correctAnswer: string | null;
    explanation: string | null;
    answerCountX: number | null;
    answerCountY: number | null;
    myAnswer?: string | null;
}
