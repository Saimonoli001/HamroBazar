
import {
    ArrowRight,
    Search,
    Leaf,
    Truck,
    ShieldCheck,
    Sprout,
    ShoppingBasket,
    TrendingUp,
} from "lucide-react";

const categories = [
    { name: "Vegetables", icon: "🥬", count: "Fresh from farms" },
    { name: "Fruits", icon: "🍎", count: "Seasonal harvest" },
    { name: "Grains", icon: "🌾", count: "Quality produce" },
];

const products = [
    {
        name: "Fresh Organic Tomatoes",
        category: "Vegetables",
        price: "Rs. 90",
        unit: "/ kg",
        location: "Morang, Nepal",
        grade: "Grade A",
        image:
            "https://images.unsplash.com/photo-1546094096-0df4bcaaa337?w=700",
    },
    {
        name: "Fresh Green Cauliflower",
        category: "Vegetables",
        price: "Rs. 65",
        unit: "/ kg",
        location: "Jhapa, Nepal",
        grade: "Grade A",
        image:
            "https://images.unsplash.com/photo-1568584711075-3d021a7c3ca3?w=700",
    },
    {
        name: "Farm Fresh Potatoes",
        category: "Vegetables",
        price: "Rs. 55",
        unit: "/ kg",
        location: "Ilam, Nepal",
        grade: "Grade B",
        image:
            "https://images.unsplash.com/photo-1518977676601-b53f82aba655?w=700",
    },
];

function Home() {
    return (
        <main>
            <section className="hero">
                <div className="hero-content">
                    <span className="eyebrow">
                        <Leaf size={16} /> FROM NEPALI FARMS TO YOUR MARKET
                    </span>

                    <h1>
                        Fresh from the farm.
                        <br />
                        <span>Fair for everyone.</span>
                    </h1>

                    <p>
                        Connecting Nepal's farmers and buyers through smarter
                        agricultural trading, AI-powered quality insights and
                        transparent marketplace experiences.
                    </p>

                    <div className="hero-actions">
                        <a href="#products" className="btn-primary">
                            Explore Products <ArrowRight size={18} />
                        </a>
                        <a href="#about" className="btn-secondary">
                            Discover Hamro Bazar
                        </a>
                    </div>

                    <div className="hero-stats">
                        <div>
                            <strong>100%</strong>
                            <span>Farm focused</span>
                        </div>
                        <div>
                            <strong>AI</strong>
                            <span>Quality insights</span>
                        </div>
                        <div>
                            <strong>Local</strong>
                            <span>Nepal marketplace</span>
                        </div>
                    </div>
                </div>

                <div className="hero-image">
                    <img
                        src="https://images.unsplash.com/photo-1542838132-92c53300491e?w=1100"
                        alt="Fresh agricultural produce"
                    />
                    <div className="floating-card">
                        <span className="floating-icon">🌱</span>
                        <div>
                            <strong>Better farming connections</strong>
                            <small>Growing together, naturally.</small>
                        </div>
                    </div>
                </div>
            </section>

            <section className="trust-strip">
                <div><ShieldCheck /> Quality-focused marketplace</div>
                <div><Truck /> Farmer-to-buyer connection</div>
                <div><TrendingUp /> Smarter market insights</div>
            </section>

            <section className="section categories-section">
                <div className="section-heading">
                    <div>
                        <span className="eyebrow">EXPLORE THE MARKET</span>
                        <h2>What are you looking for?</h2>
                        <p>Discover fresh agricultural products from local farmers.</p>
                    </div>
                    <a href="#products" className="text-link">
                        View all products <ArrowRight size={17} />
                    </a>
                </div>

                <div className="category-grid">
                    {categories.map((category) => (
                        <article className="category-card" key={category.name}>
                            <span className="category-icon">{category.icon}</span>
                            <h3>{category.name}</h3>
                            <p>{category.count}</p>
                            <ArrowRight className="category-arrow" size={20} />
                        </article>
                    ))}
                </div>
            </section>

            <section className="section products-section" id="products">
                <div className="section-heading">
                    <div>
                        <span className="eyebrow">FRESHLY LISTED</span>
                        <h2>Featured products</h2>
                        <p>Explore selected products from our farming community.</p>
                    </div>
                    <div className="search-box">
                        <Search size={18} />
                        <input placeholder="Search fresh products..." />
                    </div>
                </div>

                <div className="product-grid">
                    {products.map((product) => (
                        <article className="product-card" key={product.name}>
                            <div className="product-image">
                                <img src={product.image} alt={product.name} />
                                <span className="grade-badge">{product.grade}</span>
                            </div>
                            <div className="product-info">
                                <span className="product-category">{product.category}</span>
                                <h3>{product.name}</h3>
                                <p className="product-location">📍 {product.location}</p>
                                <div className="product-bottom">
                                    <div>
                                        <strong>{product.price}</strong>
                                        <span>{product.unit}</span>
                                    </div>
                                    <button aria-label={`View ${product.name}`}>
                                        <ArrowRight size={19} />
                                    </button>
                                </div>
                            </div>
                        </article>
                    ))}
                </div>
            </section>

            <section className="about-section" id="about">
                <div className="about-icon"><Sprout size={42} /></div>
                <div>
                    <span className="eyebrow">A SMARTER AGRICULTURAL FUTURE</span>
                    <h2>Technology that brings farmers and buyers closer.</h2>
                    <p>
                        Hamro Bazar combines an agricultural marketplace with
                        AI-powered product identification, visual quality grading,
                        shelf-life insights and seasonal market intelligence.
                    </p>
                </div>
                <a href="#products" className="btn-light">
                    Explore marketplace <ArrowRight size={18} />
                </a>
            </section>

            <section className="seller-banner">
                <div>
                    <ShoppingBasket size={30} />
                    <h2>Are you a farmer?</h2>
                    <p>Bring your harvest to a wider marketplace with Hamro Bazar.</p>
                </div>
                <a href="/register" className="btn-primary">
                    Join the marketplace <ArrowRight size={18} />
                </a>
            </section>
        </main>
    );
}

export default Home;
