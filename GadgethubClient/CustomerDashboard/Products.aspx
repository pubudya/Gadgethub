<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="GadgethubClient.Products" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Products</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <style>
        .sidebar {
            min-height: 100vh;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        }
        .sidebar .nav-link {
            color: white;
            padding: 12px 20px;
            margin: 5px 0;
            border-radius: 8px;
            transition: all 0.3s;
        }
        .sidebar .nav-link:hover {
            background: rgba(255,255,255,0.1);
            transform: translateX(5px);
        }
        .sidebar .nav-link.active {
            background: rgba(255,255,255,0.2);
            font-weight: bold;
        }
        .main-content {
            background: #f8f9fa;
            min-height: 100vh;
        }
        .card {
            border: none;
            border-radius: 15px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
            transition: transform 0.3s;
        }
        .card:hover {
            transform: translateY(-5px);
        }
        .product-card {
            height: 100%;
        }
        .product-image {
            height: 200px;
            object-fit: cover;
            border-radius: 10px 10px 0 0;
        }
        .btn-add-to-cart {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            border-radius: 25px;
            padding: 8px 20px;
            transition: all 0.3s;
        }
        .btn-add-to-cart:hover {
            transform: scale(1.05);
            box-shadow: 0 4px 8px rgba(0,0,0,0.2);
        }
        .category-filter {
            background: white;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 20px;
        }
        .notification-badge {
            position: absolute;
            top: -5px;
            right: -5px;
            background: #dc3545;
            color: white;
            border-radius: 50%;
            padding: 2px 6px;
            font-size: 12px;
        }
        
        /* Toast animations */
        @keyframes slideInRight {
            from {
                transform: translateX(100%);
                opacity: 0;
            }
            to {
                transform: translateX(0);
                opacity: 1;
            }
        }
        
        @keyframes bounce {
            0%, 20%, 60%, 100% {
                transform: translateY(0);
            }
            40% {
                transform: translateY(-10px);
            }
            80% {
                transform: translateY(-5px);
            }
        }
        
        .toast {
            box-shadow: 0 4px 8px rgba(0,0,0,0.2);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        
        <div class="container-fluid">
            <div class="row">
                <!-- Sidebar -->
                <div class="col-md-3 col-lg-2 sidebar p-0">
                    <div class="p-4">
                        <h4 class="text-white mb-4">
                            <i class="fas fa-mobile-alt me-2"></i>
                            The Gadget Hub
                        </h4>
                        
                        <nav class="nav flex-column">
                            <a class="nav-link" href="Default.aspx">
                                <i class="fas fa-tachometer-alt me-2"></i>
                                Dashboard
                            </a>
                            <a class="nav-link active" href="Products.aspx">
                                <i class="fas fa-box me-2"></i>
                                Products
                            </a>
                            <a class="nav-link" href="Cart.aspx">
                                <i class="fas fa-shopping-cart me-2"></i>
                                Cart
                                <span class="notification-badge" id="cartCount" runat="server">0</span>
                            </a>
                            <a class="nav-link" href="MyOrders.aspx">
                                <i class="fas fa-list-alt me-2"></i>
                                My Orders
                            </a>
                            <a class="nav-link" href="Notifications.aspx">
                                <i class="fas fa-bell me-2"></i>
                                Notifications
                                <span class="notification-badge" id="notificationCount" runat="server">0</span>
                            </a>
                        </nav>
                        
                        <hr class="text-white" />
                        
                        <div class="text-white">
                            <small>Welcome, <asp:Literal ID="customerName" runat="server" /></small>
                            <br />
                            <asp:LinkButton ID="logoutBtn" runat="server" CssClass="btn btn-outline-light btn-sm mt-2" OnClick="logoutBtn_Click">
                                <i class="fas fa-sign-out-alt me-1"></i>
                                Logout
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>

                <!-- Main Content -->
                <div class="col-md-9 col-lg-10 main-content">
                    <div class="p-4">
                        <div class="d-flex justify-content-between align-items-center mb-4">
                            <h2>Products</h2>
                            <div class="text-muted">
                                <i class="fas fa-box me-1"></i>
                                Browse our latest gadgets
                            </div>
                        </div>

                        <!-- Category Filter -->
                        <div class="category-filter">
                            <div class="row align-items-center">
                                <div class="col-md-6">
                                    <label class="form-label">Filter by Category:</label>
                                    <asp:DropDownList ID="categoryFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="categoryFilter_SelectedIndexChanged">
                                        <asp:ListItem Text="All Categories" Value="" />
                                        <asp:ListItem Text="Smartphones" Value="Smartphones" />
                                        <asp:ListItem Text="Laptops" Value="Laptops" />
                                        <asp:ListItem Text="Tablets" Value="Tablets" />
                                        <asp:ListItem Text="Audio" Value="Audio" />
                                        <asp:ListItem Text="Wearables" Value="Wearables" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-6">
                                    <label class="form-label">Search Products:</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="searchBox" runat="server" CssClass="form-control" placeholder="Search products..." />
                                        <asp:Button ID="searchBtn" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="searchBtn_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Authentication Check -->
                        <asp:Panel ID="loginRequiredPanel" runat="server" Visible="false" CssClass="text-center py-5">
                            <div class="card mx-auto" style="max-width: 500px;">
                                <div class="card-body p-5">
                                    <i class="fas fa-lock fa-3x text-warning mb-4"></i>
                                    <h3 class="card-title mb-3">Login Required</h3>
                                    <p class="card-text text-muted mb-4">
                                        You need to be logged in to view and purchase products. Please login or register to continue.
                                    </p>
                                    <div class="d-flex gap-3 justify-content-center">
                                        <asp:Button ID="btnGoToLogin" runat="server" Text="Login" CssClass="btn btn-primary" OnClick="btnGoToLogin_Click" />
                                        <asp:Button ID="btnGoToRegister" runat="server" Text="Register" CssClass="btn btn-outline-primary" OnClick="btnGoToRegister_Click" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <!-- Products Grid -->
                        <asp:Panel ID="productsPanel" runat="server" Visible="false">
                            <div class="row">
                                <asp:Repeater ID="productsRepeater" runat="server" OnItemCommand="productsRepeater_ItemCommand">
                                <ItemTemplate>
                                    <div class="col-md-4 col-lg-3 mb-4">
                                        <div class="card product-card">
                                            <img src='<%# GadgethubClient.ApiHelper.GetImageUrlFromObject(Eval("ImageURL")) %>' 
                                                 class="card-img-top product-image" alt='<%# Eval("ProductName") %>' />
                                            <div class="card-body d-flex flex-column">
                                                <h5 class="card-title"><%# Eval("ProductName") %></h5>
                                                <p class="card-text text-muted small"><%# Eval("Description") %></p>
                                                <div class="mt-auto">
                                                    <div class="d-flex justify-content-between align-items-center mb-3">
                                                        <span class="badge bg-secondary"><%# Eval("Category") %></span>
                                                        <span class="badge bg-info"><%# Eval("Brand") %></span>
                                                    </div>
                                                    <div class="d-flex justify-content-between align-items-center mb-3">
                                                        <h6 class="text-primary mb-0">$<%# Eval("BasePrice", "{0:F2}") %></h6>
                                                        <small class="text-muted">Model: <%# Eval("Model") %></small>
                                                    </div>
                                                    <div class="d-flex align-items-center">
                                                        <asp:TextBox ID="quantityBox" runat="server" CssClass="form-control me-2" 
                                                                   Text="1" TextMode="Number" Min="1" Max="10" Width="60" />
                                                        <asp:Button ID="addToCartBtn" runat="server" Text="Add to Cart" 
                                                                  CssClass="btn btn-add-to-cart text-white flex-grow-1"
                                                                  CommandName="AddToCart" 
                                                                  CommandArgument='<%# Eval("ProductID") %>'
                                                                  UseSubmitBehavior="false" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>

                        <!-- No Products Message -->
                        <asp:Panel ID="noProductsPanel" runat="server" Visible="false" CssClass="text-center py-5">
                            <i class="fas fa-box-open fa-3x text-muted mb-3"></i>
                            <h4 class="text-muted">No products found</h4>
                            <p class="text-muted">Try adjusting your search criteria or category filter.</p>
                        </asp:Panel>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

        <!-- Success Modal -->
        <div class="modal fade" id="successModal" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content border-0 shadow-lg">
                    <div class="modal-header bg-success text-white border-0">
                        <h5 class="modal-title">
                            <i class="fas fa-check-circle me-2"></i>
                            Added to Cart!
                        </h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body text-center py-4">
                        <div class="mb-3">
                            <i class="fas fa-shopping-cart fa-3x text-success mb-3"></i>
                        </div>
                        <p class="mb-0">Product has been added to your cart successfully!</p>
                        <small class="text-muted">Cart count has been updated</small>
                    </div>
                    <div class="modal-footer border-0 justify-content-center">
                        <button type="button" class="btn btn-outline-secondary me-2" data-bs-dismiss="modal">
                            <i class="fas fa-shopping-bag me-1"></i>
                            Continue Shopping
                        </button>
                        <a href="Cart.aspx" class="btn btn-primary">
                            <i class="fas fa-shopping-cart me-1"></i>
                            View Cart
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Toast Container -->
        <div class="toast-container position-fixed top-0 end-0 p-3" style="z-index: 9999;">
            <div id="successToast" class="toast align-items-center text-white bg-success border-0" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="d-flex">
                    <div class="toast-body fs-6 fw-bold">
                        <i class="fas fa-check-circle me-2 text-white"></i>
                        <span id="toastMessage">✅ Product added to cart successfully!</span>
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        function showSuccessModal() {
            var modal = new bootstrap.Modal(document.getElementById('successModal'));
            modal.show();
            animateCartIcon();
        }

        function showSuccessToast(message) {
            try {
                // Update toast message safely
                var toastMessageElement = document.getElementById('toastMessage');
                if (toastMessageElement) {
                    toastMessageElement.innerHTML = message || '✅ Product added to cart successfully!';
                }
                
                // Show toast
                var toastElement = document.getElementById('successToast');
                if (toastElement) {
                    var toast = new bootstrap.Toast(toastElement, {
                        delay: 5000 // Show for 5 seconds
                    });
                    toast.show();
                    
                    // Add a subtle animation to the toast
                    toastElement.style.animation = 'slideInRight 0.5s ease-out';
                }
                
                animateCartIcon();
                animateCartCount();
            } catch (error) {
                console.log('Toast error:', error);
                // Fallback to alert if toast fails
                alert('Product added to cart successfully!');
            }
        }

        function animateCartIcon() {
            // Add animation to cart icon
            var cartIcon = document.querySelector('.sidebar .nav-link[href="Cart.aspx"] i');
            if (cartIcon) {
                cartIcon.style.transform = 'scale(1.2)';
                cartIcon.style.color = '#28a745';
                setTimeout(() => {
                    cartIcon.style.transform = 'scale(1)';
                    cartIcon.style.color = '';
                }, 600);
            }
        }

        function animateCartCount() {
            var cartCountElement = document.getElementById('<%= cartCount.ClientID %>');
            if (cartCountElement) {
                // Add highlight animation
                cartCountElement.style.background = '#28a745';
                cartCountElement.style.transform = 'scale(1.3)';
                cartCountElement.style.transition = 'all 0.3s ease';
                setTimeout(() => {
                    cartCountElement.style.background = '#dc3545';
                    cartCountElement.style.transform = 'scale(1)';
                }, 600);
            }
        }

        function updateCartCount(count) {
            var cartCountElement = document.getElementById('<%= cartCount.ClientID %>');
            if (cartCountElement) {
                cartCountElement.textContent = count;
                animateCartCount();
            }
        }

        // Add to cart button enhancement - simplified
        document.addEventListener('DOMContentLoaded', function() {
            console.log('DOM loaded, setting up cart buttons...');
            const addToCartButtons = document.querySelectorAll('[id*="addToCartBtn"]');
            console.log('Found cart buttons:', addToCartButtons.length);
            
            addToCartButtons.forEach((button, index) => {
                console.log('Setting up button', index, button.id);
                
                // Use form submit event instead of click to avoid conflicts
                button.form.addEventListener('submit', function(e) {
                    // Only handle if this specific button was clicked
                    if (document.activeElement === button) {
                        console.log('Cart form submitting via button:', button.id);
                        
                        // Show loading state immediately
                        const originalText = button.innerHTML;
                        button.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Adding...';
                        button.disabled = true;
                        
                        // Store original text for later reset
                        button.setAttribute('data-original-text', originalText);
                        
                        // Reset after 8 seconds
                        setTimeout(() => {
                            if (button.innerHTML.includes('Adding...')) {
                                console.log('Resetting button after timeout');
                                button.innerHTML = originalText;
                                button.disabled = false;
                            }
                        }, 8000);
                    }
                });
            });
        });

        // Function to reset button manually (called from server-side)
        function resetAddToCartButton() {
            try {
                var buttons = document.querySelectorAll('[id*="addToCartBtn"]');
                buttons.forEach(function(btn) {
                    if (btn.innerHTML.includes('Adding...')) {
                        var originalText = btn.getAttribute('data-original-text') || 'Add to Cart';
                        btn.innerHTML = originalText;
                        btn.disabled = false;
                    }
                });
            } catch(e) {
                console.log('Button reset error:', e);
            }
        }
        
        // Enhanced function to reset all add to cart buttons
        function resetAllAddToCartButtons() {
            try {
                var buttons = document.querySelectorAll('[id*="addToCartBtn"]');
                buttons.forEach(function(btn) {
                    var originalText = btn.getAttribute('data-original-text') || 'Add to Cart';
                    btn.innerHTML = originalText;
                    btn.disabled = false;
                });
            } catch(e) {
                console.log('Button reset all error:', e);
            }
        }
        
        // Simple test function
        function testAlert(message) {
            console.log('Test Alert Function Called:', message);
            alert('TEST: ' + message);
        }
        
        // Test cart functionality
        function testCartFunction() {
            alert('Cart function test - if you see this, JavaScript is working!');
            console.log('Cart function test executed');
        }
    </script>
</body>
</html> 