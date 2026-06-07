<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="GadgethubClient.CustomerCart" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Shopping Cart</title>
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
        .product-image {
            width: 80px;
            height: 80px;
            object-fit: cover;
            border-radius: 8px;
        }
        .quantity-control {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        .quantity-btn {
            width: 35px;
            height: 35px;
            border: 1px solid #dee2e6;
            background: white;
            border-radius: 5px;
            display: flex;
            align-items: center;
            justify-content: center;
            cursor: pointer;
            transition: all 0.3s;
        }
        .quantity-btn:hover {
            background: #e9ecef;
        }
        .quantity-input {
            width: 60px;
            text-align: center;
            border: 1px solid #dee2e6;
            border-radius: 5px;
            padding: 5px;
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
                            <a class="nav-link" href="Products.aspx">
                                <i class="fas fa-box me-2"></i>
                                Products
                            </a>
                            <a class="nav-link active" href="Cart.aspx">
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
                            <h2>
                                <i class="fas fa-shopping-cart me-2"></i>
                                Shopping Cart
                            </h2>
                            <div class="text-muted">
                                <i class="fas fa-calendar me-1"></i>
                                <asp:Literal ID="currentDate" runat="server" />
                            </div>
                        </div>

                        <!-- Alert Messages -->
                        <asp:Panel ID="alertPanel" runat="server" Visible="false" CssClass="alert alert-info mb-4">
                            <asp:Literal ID="alertMessage" runat="server" />
                        </asp:Panel>

                        <!-- Cart Items -->
                        <div class="card">
                            <div class="card-header">
                                <h5 class="mb-0">
                                    <i class="fas fa-box me-2"></i>
                                    Cart Items (<asp:Literal ID="itemCount" runat="server" />)
                                </h5>
                            </div>
                            <div class="card-body">
                                <asp:Repeater ID="cartRepeater" runat="server" OnItemCommand="cartRepeater_ItemCommand">
                                    <ItemTemplate>
                                        <div class="row align-items-center p-3 border-bottom">
                                            <div class="col-md-2">
                                                <img src='<%# GadgethubClient.ApiHelper.GetImageUrlFromObject(Eval("Product.ImageURL")) %>' 
                                                     alt='<%# Eval("Product.ProductName") %>' class="product-image" />
                                            </div>
                                            <div class="col-md-4">
                                                <h6 class="mb-1"><%# Eval("Product.ProductName") %></h6>
                                                <small class="text-muted"><%# Eval("Product.Description") %></small>
                                                <br />
                                                <small class="text-muted">
                                                    <i class="fas fa-tag me-1"></i>
                                                    <%# Eval("Product.Category") %> - <%# Eval("Product.Brand") %>
                                                </small>
                                            </div>
                                            <div class="col-md-2">
                                                <div class="quantity-control">
                                                    <asp:LinkButton ID="decreaseBtn" runat="server" CssClass="quantity-btn" 
                                                                   CommandName="DecreaseQuantity" CommandArgument='<%# Eval("CartID") %>'>
                                                        <i class="fas fa-minus"></i>
                                                    </asp:LinkButton>
                                                    <asp:TextBox ID="quantityInput" runat="server" CssClass="quantity-input" 
                                                               Text='<%# Eval("Quantity") %>' ReadOnly="true" />
                                                    <asp:LinkButton ID="increaseBtn" runat="server" CssClass="quantity-btn" 
                                                                   CommandName="IncreaseQuantity" CommandArgument='<%# Eval("CartID") %>'>
                                                        <i class="fas fa-plus"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                            <div class="col-md-2 text-center">
                                                <h6 class="mb-0">$<%# Eval("Product.BasePrice", "{0:F2}") %></h6>
                                                <small class="text-muted">per unit</small>
                                            </div>
                                            <div class="col-md-2 text-center">
                                                <h6 class="mb-0 text-primary">$<%# String.Format("{0:F2}", GetSafeTotal(Eval("Product.BasePrice"), Eval("Quantity"))) %></h6>
                                                <small class="text-muted">total</small>
                                            </div>
                                            <div class="col-md-1 text-end">
                                                <asp:LinkButton ID="removeBtn" runat="server" CssClass="btn btn-outline-danger btn-sm" 
                                                               CommandName="RemoveItem" CommandArgument='<%# Eval("CartID") %>'
                                                               OnClientClick="return confirm('Are you sure you want to remove this item?');">
                                                    <i class="fas fa-trash"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                                
                                <!-- Empty Cart Message -->
                                <asp:Panel ID="emptyCartPanel" runat="server" Visible="false" CssClass="text-center py-5">
                                    <i class="fas fa-shopping-cart fa-3x text-muted mb-3"></i>
                                    <h5 class="text-muted">Your cart is empty</h5>
                                    <p class="text-muted">Add some products to get started!</p>
                                    <asp:LinkButton ID="continueShoppingBtn" runat="server" CssClass="btn btn-primary" 
                                                   OnClick="continueShoppingBtn_Click">
                                        <i class="fas fa-shopping-bag me-2"></i>
                                        Continue Shopping
                                    </asp:LinkButton>
                                </asp:Panel>
                            </div>
                        </div>

                        <!-- Cart Summary -->
                        <asp:Panel ID="cartSummaryPanel" runat="server" Visible="false" CssClass="mt-4">
                            <div class="row">
                                <div class="col-md-8">
                                    <div class="card">
                                        <div class="card-header">
                                            <h5 class="mb-0">
                                                <i class="fas fa-info-circle me-2"></i>
                                                Order Summary
                                            </h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="row">
                                                <div class="col-md-6">
                                                    <h6>How it works:</h6>
                                                    <ol class="small text-muted">
                                                        <li>Review your cart items</li>
                                                        <li>Click "Request Quotations" to get prices from distributors</li>
                                                        <li>Compare quotes and select the best offer</li>
                                                        <li>Complete your order</li>
                                                    </ol>
                                                </div>
                                                <div class="col-md-6">
                                                    <h6>Benefits:</h6>
                                                    <ul class="small text-muted">
                                                        <li>Best price guarantee</li>
                                                        <li>Fast delivery options</li>
                                                        <li>Secure payment processing</li>
                                                        <li>Customer protection</li>
                                                    </ul>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="card">
                                        <div class="card-header">
                                            <h5 class="mb-0">
                                                <i class="fas fa-calculator me-2"></i>
                                                Cart Total
                                            </h5>
                                        </div>
                                        <div class="card-body">
                                            <div class="d-flex justify-content-between mb-2">
                                                <span>Subtotal:</span>
                                                <span>$<asp:Literal ID="subtotal" runat="server" /></span>
                                            </div>
                                            <div class="d-flex justify-content-between mb-2">
                                                <span>Items:</span>
                                                <span><asp:Literal ID="totalItems" runat="server" /></span>
                                            </div>
                                            <hr />
                                            <div class="d-flex justify-content-between mb-3">
                                                <strong>Total:</strong>
                                                <strong class="text-primary">$<asp:Literal ID="total" runat="server" /></strong>
                                            </div>
                                            <div class="d-grid gap-2">
                                                <asp:Button ID="requestQuotationsBtn" runat="server" Text="Request Quotations" 
                                                           CssClass="btn btn-primary" OnClick="requestQuotationsBtn_Click" />
                                                <asp:Button ID="clearCartBtn" runat="server" Text="Clear Cart" 
                                                           CssClass="btn btn-outline-secondary" OnClick="clearCartBtn_Click"
                                                           OnClientClick="return confirm('Are you sure you want to clear your cart?');" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        // Add loading states to buttons
        function showLoadingState(button) {
            button.innerHTML = '<i class="fas fa-spinner fa-spin"></i>';
            button.disabled = true;
        }
        
        // Add click handlers to quantity buttons for visual feedback
        document.addEventListener('DOMContentLoaded', function() {
            const quantityButtons = document.querySelectorAll('.quantity-btn');
            quantityButtons.forEach(button => {
                button.addEventListener('click', function() {
                    showLoadingState(this);
                });
            });
            
            const removeButtons = document.querySelectorAll('a[id*="removeBtn"]');
            removeButtons.forEach(button => {
                button.addEventListener('click', function() {
                    if (confirm('Are you sure you want to remove this item?')) {
                        showLoadingState(this);
                    }
                });
            });
        });
        
        // Animation for cart updates
        function animateCartUpdate() {
            const cartIcon = document.querySelector('.fas.fa-shopping-cart');
            if (cartIcon) {
                cartIcon.style.transform = 'scale(1.2)';
                cartIcon.style.color = '#28a745';
                setTimeout(() => {
                    cartIcon.style.transform = 'scale(1)';
                    cartIcon.style.color = '';
                }, 300);
            }
        }
    </script>
</body>
</html> 