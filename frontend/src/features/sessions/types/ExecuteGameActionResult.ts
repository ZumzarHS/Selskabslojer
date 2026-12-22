import type { HostGameView } from "../../games/xor-y/types/HostGameView";
import type { PlayerGameView } from "../../games/xor-y/types/PlayerGameView";

export interface ExecuteGameActionResult {
    gameView: HostGameView | PlayerGameView;
    sessionStatus: string;
}