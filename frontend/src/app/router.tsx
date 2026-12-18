import { createBrowserRouter } from "react-router";
import { HomePage } from "../features/home/pages/HomePage";
import { JoinSessionPage } from "../features/sessions/pages/JoinSessionPage";
import { GamesPage } from "../features/games/pages/GamesPage";
import { LobbyPage } from "../features/sessions/pages/LobbyPage";

export const router = createBrowserRouter([
    {
        path: "/",
        element: <HomePage />,
    },
    {
        path: "/join",
        element: <JoinSessionPage />,
    },
    {
        path: "/games",
        element: <GamesPage />,
    },
    {
        path: "/sessions/:sessionCode",
        element: <LobbyPage />,
    },
]);