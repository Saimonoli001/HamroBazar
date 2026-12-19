// JavaScript source code

import { Leaf, Search, ShoppingBag, Menu } from "lucide-react";

function Navbar() {
    return (
        <header className="navbar">
            <a href="/" className="brand">
                <span className="brand-icon"><Leaf size={25} /></span>
                <span>hamro<span className="brand-highlight">bazar.</span></span>
            </a>
            
            <nav className="nav-links">
                <a href="/">Home</a>
                <a href="#categories">Categories</a>
                <a href="#products">Marketplace</a>
                <a href="#about">About Us</a>
            </nav>

            <div className="nav-actions">
                <button className="nav-search" aria-label="Search">
                    <Search size={20} />
                </button>
                <a href="/login" className="nav-login">Login</a>
                <a href="/login" className="nav-register">
                    Get Started <ShoppingBag size={16} />
                </a>
            </div>

            <button className="mobile-menu" aria-label="Menu">
                <Menu size={24} />
            </button>
        </header>
    );
}

export default Navbar;
