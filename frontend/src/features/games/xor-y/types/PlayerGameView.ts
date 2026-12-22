export interface PlayerGameView {
    optionX: string;
    optionY: string;
    isRevealed: boolean;
    myAnswer: string | null;
    correctAnswer: string | null;
    explanation: string | null;
}