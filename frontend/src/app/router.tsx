import { createBrowserRouter } from "react-router";
import { HomePage } from "../features/home/pages/HomePage";
import { GamesPage } from "../features/games/pages/GamesPage";
import { LobbyPage } from "../features/sessions/pages/LobbyPage";
import { XorYGamePage } from "../features/games/xor-y/pages/XorYGamePage";

export const router = createBrowserRouter([
    {
        path: "/",
        element: <HomePage />,
    },
    {
        path: "/games",
        element: <GamesPage />,
    },
    {
        path: "/sessions/:sessionCode",
        element: <LobbyPage />,
    },
    {
        path: "/sessions/:sessionCode/xor-y",
        element: <XorYGamePage />,
    },
]);