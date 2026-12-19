import { useState } from "react";
import {
    Leaf, Mail, Lock, Eye, EyeOff, ArrowRight, User, Phone
} from "lucide-react";
import { Link, useNavigate } from "react-router-dom";
import "../App.css";

function Login() {
    const [isRegister, setIsRegister] = useState(false);
    const [role, setRole] = useState("Buyer");
    const [showPassword, setShowPassword] = useState(false);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    const [form, setForm] = useState({
        fullName: "", email: "", password: "", phoneNumber: "",
        farmName: "", farmAddress: "", district: "", province: "",
        buyerType: "", businessName: ""
    });

    const navigate = useNavigate();

    const change = (e) =>
        setForm({ ...form, [e.target.name]: e.target.value });

    const submit = async (e) => {
        e.preventDefault();
        setLoading(true);
        setError("");

        try {
            const response = await fetch(
                `http://localhost:5090/api/Auth/${isRegister ? "register" : "login"}`,
                {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(
                        isRegister
                            ? { ...form, role }
                            : { email: form.email, password: form.password }
                    )
                }
            );

            const data = await response.json().catch(() => ({}));

            if (!response.ok)
                throw new Error(data.message || "Something went wrong.");

            if (isRegister) {
                alert("Registration successful! Please login.");
                setIsRegister(false);
                return;
            }

            const token = data.token || data.accessToken || data.jwtToken;
            const userRoles = data.user?.roles ?? data.roles ?? [];
            if (!token) throw new Error("Authentication token missing.");

            // Dropdown मा छानेको role user को roles array मा छ कि छैन
            const matchedRole = userRoles.find(
                (r) => r.toLowerCase() === role.toLowerCase()
            );

            if (!matchedRole)
                throw new Error("Please select the correct account role.");

            localStorage.setItem("token", token);
            localStorage.setItem("userRole", matchedRole);
            localStorage.setItem("userEmail", form.email);
            localStorage.setItem("user", JSON.stringify(data.user));

            navigate(
                matchedRole.toLowerCase() === "farmer"
                    ? "/farmer-dashboard"
                    : "/buyer-dashboard"
            );
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    };

    return (
        <main className="modern-auth">
            <div className="auth-top-brand">
                <Link to="/" className="auth-logo">
                    <Leaf size={27} />
                    <span>hamro<span>bazar.</span></span>
                </Link>
            </div>

            <section className="modern-auth-card">
                <div className="auth-card-header">
                    <div className="auth-logo-icon"><Leaf size={28} /></div>
                    <span className="auth-eyebrow">
                        {isRegister ? "JOIN HAMRO BAZAR" : "WELCOME BACK"}
                    </span>
                    <h1>{isRegister ? "Create your account" : "Sign in to your account"}</h1>
                    <p>{isRegister ? "Enter your details to get started." : "Welcome back! Please enter your details."}</p>
                </div>

                <form onSubmit={submit}>
                    <label className="auth-label">
                        {isRegister ? "Register As" : "Login As"}
                    </label>
                    <select
                        className="auth-input"
                        value={role}
                        onChange={(e) => setRole(e.target.value)}
                    >
                        <option value="Farmer">Farmer</option>
                        <option value="Buyer">Buyer</option>
                    </select>

                    {isRegister && (
                        <>
                            <label className="auth-label">Full Name</label>
                            <div className="modern-input">
                                <User size={19} />
                                <input
                                    name="fullName"
                                    placeholder="Enter your full name"
                                    value={form.fullName}
                                    onChange={change}
                                    required
                                />
                            </div>
                        </>
                    )}

                    <label className="auth-label">Email address</label>
                    <div className="modern-input">
                        <Mail size={19} />
                        <input
                            type="email"
                            name="email"
                            placeholder="Enter your email"
                            value={form.email}
                            onChange={change}
                            required
                        />
                    </div>

                    {isRegister && (
                        <>
                            <label className="auth-label">Phone Number</label>
                            <div className="modern-input">
                                <Phone size={19} />
                                <input
                                    name="phoneNumber"
                                    placeholder="Enter phone number"
                                    value={form.phoneNumber}
                                    onChange={change}
                                    required
                                />
                            </div>
                        </>
                    )}

                    <label className="auth-label">Password</label>
                    <div className="modern-input">
                        <Lock size={19} />
                        <input
                            type={showPassword ? "text" : "password"}
                            name="password"
                            placeholder="Minimum 8 characters"
                            value={form.password}
                            onChange={change}
                            minLength={8}
                            required
                        />
                        <button
                            type="button"
                            className="modern-eye"
                            onClick={() => setShowPassword(!showPassword)}
                        >
                            {showPassword ? <EyeOff size={19} /> : <Eye size={19} />}
                        </button>
                    </div>

                    {isRegister && role === "Farmer" && (
                        <>
                            {["farmName", "farmAddress", "district", "province"].map((field) => (
                                <div key={field}>
                                    <label className="auth-label">
                                        {field === "farmName"
                                            ? "Farm Name"
                                            : field === "farmAddress"
                                                ? "Farm Address"
                                                : field.charAt(0).toUpperCase() + field.slice(1)}
                                    </label>
                                    <div className="modern-input">
                                        <input
                                            name={field}
                                            placeholder={`Enter ${field}`}
                                            value={form[field]}
                                            onChange={change}
                                            required
                                        />
                                    </div>
                                </div>
                            ))}
                        </>
                    )}

                    {isRegister && role === "Buyer" && (
                        <>
                            <label className="auth-label">Buyer Type</label>
                            <div className="modern-input">
                                <input
                                    name="buyerType"
                                    placeholder="Retailer / Wholesaler"
                                    value={form.buyerType}
                                    onChange={change}
                                    required
                                />
                            </div>
                            <label className="auth-label">Business Name</label>
                            <div className="modern-input">
                                <input
                                    name="businessName"
                                    placeholder="Enter business name"
                                    value={form.businessName}
                                    onChange={change}
                                />
                            </div>
                        </>
                    )}

                    {!isRegister && (
                        <div className="modern-auth-options">
                            <label><input type="checkbox" /> Remember me</label>
                            <a href="#forgot-password">Forgot password?</a>
                        </div>
                    )}

                    {error && (
                        <p style={{ color: "#d93025", fontSize: "13px" }}>{error}</p>
                    )}

                    <button type="submit" className="modern-submit" disabled={loading}>
                        {loading
                            ? "Please wait..."
                            : isRegister
                                ? "Create Account"
                                : "Sign In"}
                        {!loading && <ArrowRight size={18} />}
                    </button>
                </form>

                <p className="modern-auth-footer">
                    {isRegister ? "Already have an account?" : "Don't have an account?"}
                    <button
                        type="button"
                        onClick={() => {
                            setIsRegister(!isRegister);
                            setError("");
                        }}
                    >
                        {isRegister ? " Login" : " Create account"}
                    </button>
                </p>
            </section>

            <p className="modern-copyright">
                © 2026 Hamro Bazar. All rights reserved.
            </p>
        </main>
    );
}

export default Login;