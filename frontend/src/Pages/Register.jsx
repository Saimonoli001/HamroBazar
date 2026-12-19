
import { useState } from "react";
import {
    Leaf, Mail, Lock, Eye, EyeOff, ArrowRight, User, Phone
} from "lucide-react";
import { Link, useNavigate } from "react-router-dom";
import "../App.css";

function Register() {
    const navigate = useNavigate();

    const [showPassword, setShowPassword] = useState(false);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    const [form, setForm] = useState({
        fullName: "",
        email: "",
        password: "",
        phoneNumber: "",
        role: "Farmer",
        farmName: "",
        farmAddress: "",
        district: "",
        province: "",
        buyerType: "",
        businessName: ""
    });

    const handleChange = (e) => {
        setForm({
            ...form,
            [e.target.name]: e.target.value
        });
    };

    const handleRegister = async (e) => {
        e.preventDefault();
        setError("");
        setLoading(true);

        try {
            const response = await fetch(
                "http://localhost:5090/api/Auth/register",
                {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(form)
                }
            );

            const data = await response.json().catch(() => ({}));

            if (!response.ok) {
                throw new Error(data.message || "Registration failed.");
            }

            alert("Account created successfully!");
            navigate("/login");

        } catch (err) {
            setError(err.message || "Unable to connect to server.");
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
                    <div className="auth-logo-icon">
                        <Leaf size={28} />
                    </div>

                    <span className="auth-eyebrow">
                        JOIN HAMRO BAZAR
                    </span>

                    <h1>Create your account</h1>

                    <p>Enter your details to get started.</p>
                </div>

                <form onSubmit={handleRegister}>

                    <label className="auth-label">Register As</label>
                    <select
                        className="auth-input"
                        name="role"
                        value={form.role}
                        onChange={handleChange}
                    >
                        <option value="Farmer">Farmer</option>
                        <option value="Buyer">Buyer</option>
                    </select>

                    <label className="auth-label">Full Name</label>
                    <div className="modern-input">
                        <User size={19} />
                        <input
                            name="fullName"
                            placeholder="Enter your full name"
                            value={form.fullName}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    <label className="auth-label">Email address</label>
                    <div className="modern-input">
                        <Mail size={19} />
                        <input
                            type="email"
                            name="email"
                            placeholder="Enter your email"
                            value={form.email}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    <label className="auth-label">Phone Number</label>
                    <div className="modern-input">
                        <Phone size={19} />
                        <input
                            name="phoneNumber"
                            placeholder="Enter your phone number"
                            value={form.phoneNumber}
                            onChange={handleChange}
                            required
                        />
                    </div>

                    <label className="auth-label">Password</label>
                    <div className="modern-input">
                        <Lock size={19} />
                        <input
                            type={showPassword ? "text" : "password"}
                            name="password"
                            placeholder="Create your password"
                            value={form.password}
                            onChange={handleChange}
                            required
                        />

                        <button
                            type="button"
                            className="modern-eye"
                            onClick={() => setShowPassword(!showPassword)}
                        >
                            {showPassword
                                ? <EyeOff size={19} />
                                : <Eye size={19} />
                            }
                        </button>
                    </div>

                    {form.role === "Farmer" && (
                        <>
                            <label className="auth-label">Farm Name</label>
                            <div className="modern-input">
                                <Leaf size={19} />
                                <input
                                    name="farmName"
                                    placeholder="Enter farm name"
                                    value={form.farmName}
                                    onChange={handleChange}
                                    required
                                />
                            </div>

                            <label className="auth-label">Farm Address</label>
                            <div className="modern-input">
                                <input
                                    name="farmAddress"
                                    placeholder="Enter farm address"
                                    value={form.farmAddress}
                                    onChange={handleChange}
                                    required
                                />
                            </div>

                            <label className="auth-label">District</label>
                            <div className="modern-input">
                                <input
                                    name="district"
                                    placeholder="Enter district"
                                    value={form.district}
                                    onChange={handleChange}
                                    required
                                />
                            </div>

                            <label className="auth-label">Province</label>
                            <div className="modern-input">
                                <input
                                    name="province"
                                    placeholder="Enter province"
                                    value={form.province}
                                    onChange={handleChange}
                                    required
                                />
                            </div>
                        </>
                    )}

                    {form.role === "Buyer" && (
                        <>
                            <label className="auth-label">Buyer Type</label>
                            <div className="modern-input">
                                <input
                                    name="buyerType"
                                    placeholder="Retailer / Wholesaler"
                                    value={form.buyerType}
                                    onChange={handleChange}
                                    required
                                />
                            </div>

                            <label className="auth-label">Business Name</label>
                            <div className="modern-input">
                                <input
                                    name="businessName"
                                    placeholder="Enter business name"
                                    value={form.businessName}
                                    onChange={handleChange}
                                />
                            </div>
                        </>
                    )}

                    {error && (
                        <p style={{
                            color: "#d93025",
                            fontSize: "13px",
                            marginBottom: "15px"
                        }}>
                            {error}
                        </p>
                    )}

                    <button
                        type="submit"
                        className="modern-submit"
                        disabled={loading}
                    >
                        {loading ? "Creating account..." : "Create Account"}
                        {!loading && <ArrowRight size={18} />}
                    </button>

                </form>

                <p className="modern-auth-footer">
                    Already have an account?
                    <Link to="/login"> Login</Link>
                </p>

            </section>

            <p className="modern-copyright">
                © 2026 Hamro Bazar. All rights reserved.
            </p>

        </main>
    );
}

export default Register;