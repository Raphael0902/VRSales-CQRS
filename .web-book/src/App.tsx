import {
  createBrowserRouter,
  RouterProvider,
} from "react-router-dom";
import { RootLayout } from "@/layouts/RootLayout";
import { HomePage } from "@/pages/HomePage";
import { CodeSearchPage } from "@/pages/CodeSearchPage";
import { VersionProvider } from "@/contexts/VersionContext";

const router = createBrowserRouter([
  {
    path: "/",
    element: <RootLayout />,
    children: [
      {
        index: true,
        element: <HomePage />,
      },
      {
        path: "search",
        element: <CodeSearchPage />,
      }
    ],
  },
]);

export default function App() {
  return (
    <VersionProvider>
      <RouterProvider router={router} />
    </VersionProvider>
  );
}
