import { createBrowserRouter } from "react-router";
import { HomePage } from "../features/home/pages/HomePage";
import { JoinSessionPage } from "../features/sessions/pages/JoinSessionPage";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <HomePage />,
  },
  {
    path: "/join",
    element: <JoinSessionPage />,
  },
]);