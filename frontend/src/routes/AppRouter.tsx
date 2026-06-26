import { BrowserRouter, Routes, Route } from "react-router-dom";
import { GnomeListPage } from "../pages/GnomeListPage";
import { GnomeDetailPage } from "../pages/GnomeDetailPage";
import { InfoPage } from "../pages/InfoPage";
export default function AppRouter() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/" element={<GnomeListPage />} />
                <Route path="/gnomes/:id" element={<GnomeDetailPage />} />
                <Route path="/info" element={<InfoPage />} />
            </Routes>
        </BrowserRouter>
    );
}