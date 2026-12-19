
import { Routes, Route, useLocation } from "react-router-dom";

import Home from "./Pages/Home";
import Login from "./Pages/Login";
import Navbar from "./Components/Navbar";
import Footer from "./Components/Footer";

import "./App.css";

function App() {
    const location = useLocation();
    const isAuthPage = location.pathname === "/login";

    return (
        <>
            {!isAuthPage && <Navbar />}

            <Routes>
                <Route
                    path="/"
                    element={
                        <>
                            <Home />
                            <Footer />
                        </>
                    }
                />

                <Route path="/login" element={<Login />} />
            </Routes>
        </>
    );
}

export default App;
