<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GadgethubClient.HomePage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Your Ultimate Gadget Marketplace</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <style>
        .hero-section {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 100px 0;
            min-height: 100vh;
            display: flex;
            align-items: center;
        }
        
        .feature-card {
            background: white;
            border-radius: 15px;
            padding: 30px;
            margin: 20px 0;
            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
            transition: transform 0.3s ease;
        }
        
        .feature-card:hover {
            transform: translateY(-5px);
        }
        
        .feature-icon {
            font-size: 3rem;
            color: #667eea;
            margin-bottom: 20px;
        }
        
        .btn-custom {
            padding: 12px 30px;
            border-radius: 25px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 1px;
            transition: all 0.3s ease;
        }
        
        .btn-primary-custom {
            background: linear-gradient(45deg, #667eea, #764ba2);
            border: none;
            color: white;
        }
        
        .btn-primary-custom:hover {
            background: linear-gradient(45deg, #764ba2, #667eea);
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }
        
        .btn-outline-custom {
            border: 2px solid #667eea;
            color: #667eea;
            background: transparent;
        }
        
        .btn-outline-custom:hover {
            background: #667eea;
            color: white;
            transform: translateY(-2px);
        }
        
        .stats-section {
            background: #f8f9fa;
            padding: 80px 0;
        }
        
        .stat-item {
            text-align: center;
            padding: 20px;
        }
        
        .stat-number {
            font-size: 3rem;
            font-weight: bold;
            color: #667eea;
        }
        
        .stat-label {
            font-size: 1.1rem;
            color: #6c757d;
            margin-top: 10px;
        }
        
        .how-it-works {
            padding: 80px 0;
        }
        
        .step-item {
            text-align: center;
            padding: 30px;
        }
        
        .step-number {
            width: 60px;
            height: 60px;
            background: #667eea;
            color: white;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.5rem;
            font-weight: bold;
            margin: 0 auto 20px;
        }
        
        .footer {
            background: #2c3e50;
            color: white;
            padding: 40px 0;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Navigation -->
        <nav class="navbar navbar-expand-lg navbar-dark" style="background: rgba(0,0,0,0.1);">
            <div class="container">
                <a class="navbar-brand" href="#">
                    <i class="fas fa-mobile-alt me-2"></i>
                    The Gadget Hub
                </a>
                <div class="navbar-nav ms-auto">
                    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-outline-light me-2" OnClick="btnLogin_Click" />
                    <asp:Button ID="btnShopNow" runat="server" Text="Shop Now" CssClass="btn btn-primary-custom btn-custom" OnClick="btnShopNow_Click" />
                </div>
            </div>
        </nav>

        <!-- Hero Section -->
        <section class="hero-section">
            <div class="container">
                <div class="row align-items-center">
                    <div class="col-lg-6">
                        <h1 class="display-4 fw-bold mb-4">
                            Your Ultimate Gadget Marketplace
                        </h1>
                        <p class="lead mb-4">
                            Discover the latest gadgets from top distributors. We connect you with the best prices, 
                            fastest delivery, and highest quality products from TechWorld, ElectroCom, and Gadget Central.
                        </p>
                        <div class="d-flex gap-3">
                            <asp:Button ID="btnShopNowHero" runat="server" Text="Shop Now" CssClass="btn btn-primary-custom btn-custom" OnClick="btnShopNow_Click" />
                            <asp:Button ID="btnLearnMore" runat="server" Text="Learn More" CssClass="btn btn-outline-custom btn-custom" OnClick="btnLearnMore_Click" />
                        </div>
                    </div>
                    <div class="col-lg-6 text-center">
                        <i class="fas fa-shopping-cart" style="font-size: 15rem; opacity: 0.3;"></i>
                    </div>
                </div>
            </div>
        </section>

        <!-- Features Section -->
        <section class="py-5">
            <div class="container">
                <div class="text-center mb-5">
                    <h2 class="display-5 fw-bold">Why Choose The Gadget Hub?</h2>
                    <p class="lead text-muted">We make gadget shopping simple, smart, and secure</p>
                </div>
                <div class="row">
                    <div class="col-lg-4">
                        <div class="feature-card">
                            <div class="feature-icon">
                                <i class="fas fa-balance-scale"></i>
                            </div>
                            <h4>Best Price Comparison</h4>
                            <p class="text-muted">
                                Get quotes from three top distributors and we automatically select the best option 
                                based on price, availability, and delivery time.
                            </p>
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <div class="feature-card">
                            <div class="feature-icon">
                                <i class="fas fa-shipping-fast"></i>
                            </div>
                            <h4>Fast & Reliable Delivery</h4>
                            <p class="text-muted">
                                Choose from multiple delivery options with real-time tracking and guaranteed 
                                delivery times from our trusted distributors.
                            </p>
                        </div>
                    </div>
                    <div class="col-lg-4">
                        <div class="feature-card">
                            <div class="feature-icon">
                                <i class="fas fa-shield-alt"></i>
                            </div>
                            <h4>Secure Shopping</h4>
                            <p class="text-muted">
                                Shop with confidence knowing your orders are handled by verified distributors 
                                with secure payment processing and customer protection.
                            </p>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- Stats Section -->
        <section class="stats-section">
            <div class="container">
                <div class="row">
                    <div class="col-md-3">
                        <div class="stat-item">
                            <div class="stat-number">3</div>
                            <div class="stat-label">Top Distributors</div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="stat-item">
                            <div class="stat-number">100+</div>
                            <div class="stat-label">Products Available</div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="stat-item">
                            <div class="stat-number">24/7</div>
                            <div class="stat-label">Customer Support</div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="stat-item">
                            <div class="stat-number">100%</div>
                            <div class="stat-label">Satisfaction Guaranteed</div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- How It Works -->
        <section class="how-it-works">
            <div class="container">
                <div class="text-center mb-5">
                    <h2 class="display-5 fw-bold">How It Works</h2>
                    <p class="lead text-muted">Simple steps to get your gadgets</p>
                </div>
                <div class="row">
                    <div class="col-lg-3">
                        <div class="step-item">
                            <div class="step-number">1</div>
                            <h5>Browse Products</h5>
                            <p class="text-muted">Explore our wide selection of gadgets from smartphones to smart home devices.</p>
                        </div>
                    </div>
                    <div class="col-lg-3">
                        <div class="step-item">
                            <div class="step-number">2</div>
                            <h5>Add to Cart</h5>
                            <p class="text-muted">Select your desired products and add them to your shopping cart.</p>
                        </div>
                    </div>
                    <div class="col-lg-3">
                        <div class="step-item">
                            <div class="step-number">3</div>
                            <h5>Get Quotes</h5>
                            <p class="text-muted">We automatically request quotes from all three distributors for the best deal.</p>
                        </div>
                    </div>
                    <div class="col-lg-3">
                        <div class="step-item">
                            <div class="step-number">4</div>
                            <h5>Receive Order</h5>
                            <p class="text-muted">Get your order confirmed and delivered by the best distributor.</p>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- Call to Action -->
        <section class="py-5" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white;">
            <div class="container text-center">
                <h2 class="display-5 fw-bold mb-4">Ready to Start Shopping?</h2>
                <p class="lead mb-4">Join thousands of satisfied customers who trust The Gadget Hub for their gadget needs.</p>
                <div class="d-flex gap-3 justify-content-center">
                    <asp:Button ID="btnShopNowCTA" runat="server" Text="Shop Now" CssClass="btn btn-light btn-custom" OnClick="btnShopNow_Click" />
                    <asp:Button ID="btnLoginCTA" runat="server" Text="Login" CssClass="btn btn-outline-light btn-custom" OnClick="btnLogin_Click" />
                </div>
            </div>
        </section>

        <!-- Footer -->
        <footer class="footer">
            <div class="container">
                <div class="row">
                    <div class="col-lg-4">
                        <h5><i class="fas fa-mobile-alt me-2"></i>The Gadget Hub</h5>
                        <p class="text-muted">
                            Your trusted marketplace for the latest gadgets. Connecting customers with top distributors 
                            for the best shopping experience.
                        </p>
                    </div>
                    <div class="col-lg-4">
                        <h5>Quick Links</h5>
                        <ul class="list-unstyled">
                            <li><a href="#" class="text-muted text-decoration-none">About Us</a></li>
                            <li><a href="#" class="text-muted text-decoration-none">Contact</a></li>
                            <li><a href="#" class="text-muted text-decoration-none">Privacy Policy</a></li>
                            <li><a href="#" class="text-muted text-decoration-none">Terms of Service</a></li>
                        </ul>
                    </div>
                    <div class="col-lg-4">
                        <h5>Contact Info</h5>
                        <ul class="list-unstyled text-muted">
                            <li><i class="fas fa-envelope me-2"></i>info@gadgethub.com</li>
                            <li><i class="fas fa-phone me-2"></i>+1 (555) 123-4567</li>
                            <li><i class="fas fa-map-marker-alt me-2"></i>123 Tech Street, Digital City</li>
                        </ul>
                    </div>
                </div>
                <hr class="my-4" />
                <div class="text-center text-muted">
                    <p>&copy; 2024 The Gadget Hub. All rights reserved.</p>
                </div>
            </div>
        </footer>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html> 