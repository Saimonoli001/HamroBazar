
import { Leaf, Mail, MapPin } from "lucide-react";

function Footer() {
    return (
        <footer className="footer">
            <div className="footer-main">
                <div className="footer-brand">
                    <a href="/" className="brand footer-logo">
                        <span className="brand-icon">
                            <Leaf size={25} />
                        </span>
                        <span>
                            hamro<span className="brand-highlight">bazar.</span>
                        </span>
                    </a>

                    <p>
                        Connecting Nepal's farmers and buyers through
                        smarter agricultural technology and a trusted
                        digital marketplace.
                    </p>

                    <div className="footer-socials">
                        <a href="#facebook">Facebook</a>
                        <a href="#instagram">Instagram</a>
                        <a href="mailto:info@hamrobazar.com">
                            <Mail size={18} />
                        </a>
                    </div>
                </div>

                <div className="footer-column">
                    <h3>Marketplace</h3>
                    <a href="#products">Browse Products</a>
                    <a href="#categories">Categories</a>
                    <a href="/register">Become a Seller</a>
                    <a href="/login">Buyer Login</a>
                </div>

                <div className="footer-column">
                    <h3>Our Platform</h3>
                    <a href="#about">About Hamro Bazar</a>
                    <a href="#about">AI Quality Insights</a>
                    <a href="#about">Market Intelligence</a>
                    <a href="#about">How It Works</a>
                </div>

                <div className="footer-column footer-contact">
                    <h3>Get in Touch</h3>
                    <p><MapPin size={16} /> Nepal</p>
                    <p><Mail size={16} /> info@hamrobazar.com</p>
                </div>
            </div>

            <div className="footer-bottom">
                <p>© 2026 Hamro Bazar. All rights reserved.</p>
                <p>Made for Nepal's agricultural community 🌱</p>
            </div>
        </footer>
    );
}

export default Footer;
