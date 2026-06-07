<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="GadgethubClient.DistributorOrders" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Distributor Orders</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <style>
        .sidebar {
            min-height: 100vh;
            background: linear-gradient(135deg, #28a745 0%, #20c997 100%);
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
        .order-card {
            border-left: 4px solid #007bff;
        }
        .order-card.confirmed {
            border-left-color: #28a745;
        }
        .order-card.cancelled {
            border-left-color: #dc3545;
        }
        .product-image {
            width: 60px;
            height: 60px;
            object-fit: cover;
            border-radius: 8px;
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
                            <i class="fas fa-truck me-2"></i>
                            Distributor Portal
                        </h4>
                        
                        <nav class="nav flex-column">
                            <a class="nav-link" href="Default.aspx">
                                <i class="fas fa-tachometer-alt me-2"></i>
                                Dashboard
                            </a>
                            <a class="nav-link" href="Quotations.aspx">
                                <i class="fas fa-quote-left me-2"></i>
                                Quotations
                                <span class="notification-badge" id="quotationCount" runat="server">0</span>
                            </a>
                            <a class="nav-link active" href="Orders.aspx">
                                <i class="fas fa-box me-2"></i>
                                Orders
                            </a>
                            <a class="nav-link" href="Products.aspx">
                                <i class="fas fa-list me-2"></i>
                                Product Catalog
                            </a>
                            <a class="nav-link" href="Reports.aspx">
                                <i class="fas fa-chart-line me-2"></i>
                                Reports
                            </a>
                        </nav>
                        
                        <hr class="text-white" />
                        
                        <div class="text-white">
                            <small>Welcome, <asp:Literal ID="distributorName" runat="server" /></small>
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
                                <i class="fas fa-box me-2"></i>
                                Orders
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

                        <!-- Filter Tabs -->
                        <ul class="nav nav-tabs mb-4">
                            <li class="nav-item">
                                <asp:LinkButton ID="pendingTab" runat="server" CssClass="nav-link active" OnClick="pendingTab_Click">
                                    <i class="fas fa-clock me-1"></i>
                                    Pending Orders
                                </asp:LinkButton>
                            </li>
                            <li class="nav-item">
                                <asp:LinkButton ID="confirmedTab" runat="server" CssClass="nav-link" OnClick="confirmedTab_Click">
                                    <i class="fas fa-check me-1"></i>
                                    Confirmed Orders
                                </asp:LinkButton>
                            </li>
                            <li class="nav-item">
                                <asp:LinkButton ID="allTab" runat="server" CssClass="nav-link" OnClick="allTab_Click">
                                    <i class="fas fa-list me-1"></i>
                                    All Orders
                                </asp:LinkButton>
                            </li>
                        </ul>

                        <!-- Orders List -->
                        <asp:Repeater ID="ordersRepeater" runat="server" OnItemDataBound="ordersRepeater_ItemDataBound" OnItemCommand="ordersRepeater_ItemCommand">
                            <ItemTemplate>
                                <div class="card order-card mb-4 <%# GetOrderCardClass(Eval("Status").ToString()) %>">
                                    <div class="card-header">
                                        <div class="row align-items-center">
                                            <div class="col-md-4">
                                                <h5 class="mb-0">
                                                    <i class="fas fa-receipt me-2"></i>
                                                    Order #<%# Eval("OrderNumber") %>
                                                </h5>
                                                <small class="text-muted">
                                                    Customer: <%# Eval("CustomerName") %> (<%# Eval("CustomerEmail") %>)
                                                </small>
                                            </div>
                                            <div class="col-md-4 text-center">
                                                <span class="badge bg-<%# GetStatusColor(Eval("Status").ToString()) %> fs-6"><%# Eval("Status") %></span>
                                                <br />
                                                <small class="text-muted">Total: $<%# Eval("TotalAmount", "{0:F2}") %></small>
                                            </div>
                                            <div class="col-md-4 text-end">
                                                <small class="text-muted">
                                                    <i class="fas fa-calendar me-1"></i>
                                                    <%# Eval("OrderDate", "{0:MMM dd, yyyy}") %>
                                                    <br />
                                                    <i class="fas fa-truck me-1"></i>
                                                    Delivery: <%# Eval("EstimatedDeliveryDate", "{0:MMM dd, yyyy}") %>
                                                </small>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card-body">
                                        <!-- Order Items -->
                                        <asp:Repeater ID="orderItemsRepeater" runat="server">
                                            <ItemTemplate>
                                                <div class="row align-items-center p-2 border-bottom">
                                                    <div class="col-md-1">
                                                        <img src='<%# GadgethubClient.ApiHelper.GetImageUrlFromObject(Eval("Product.ImageURL")) %>' 
                                                             alt='<%# Eval("Product.ProductName") %>' class="product-image" />
                                                    </div>
                                                    <div class="col-md-4">
                                                        <h6 class="mb-1"><%# Eval("Product.ProductName") %></h6>
                                                        <small class="text-muted"><%# Eval("Product.Description") %></small>
                                                    </div>
                                                    <div class="col-md-2 text-center">
                                                        <span class="badge bg-secondary">Qty: <%# Eval("Quantity") %></span>
                                                    </div>
                                                    <div class="col-md-2 text-center">
                                                        <strong>$<%# Eval("UnitPrice", "{0:F2}") %></strong>
                                                        <br />
                                                        <small class="text-muted">per unit</small>
                                                    </div>
                                                    <div class="col-md-3 text-end">
                                                        <h6 class="text-primary mb-0">$<%# Eval("TotalPrice", "{0:F2}") %></h6>
                                                        <small class="text-muted">total</small>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        
                                        <!-- Order Actions -->
                                        <div class="d-flex justify-content-end mt-3 gap-2">
                                            <asp:Button ID="confirmBtn" runat="server" Text="Confirm Order" 
                                                      CssClass="btn btn-success" 
                                                      CommandName="Confirm" CommandArgument='<%# Eval("OrderID") %>'
                                                      Visible='<%# Eval("Status").ToString() == "Pending" %>' />
                                            <asp:Button ID="cancelBtn" runat="server" Text="Cancel Order" 
                                                      CssClass="btn btn-danger" 
                                                      CommandName="Cancel" CommandArgument='<%# Eval("OrderID") %>'
                                                      Visible='<%# Eval("Status").ToString() == "Pending" %>'
                                                      OnClientClick="return confirm('Are you sure you want to cancel this order?');" />
                                            <asp:Button ID="viewDetailsBtn" runat="server" Text="View Details" 
                                                      CssClass="btn btn-outline-primary" 
                                                      CommandName="ViewDetails" CommandArgument='<%# Eval("OrderID") %>' />
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <!-- No Orders Message -->
                        <asp:Panel ID="noOrdersPanel" runat="server" Visible="false" CssClass="text-center py-5">
                            <i class="fas fa-box-open fa-3x text-muted mb-3"></i>
                            <h5 class="text-muted">No orders found</h5>
                            <p class="text-muted">You have no orders matching the current filter.</p>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        // Add loading state to action buttons
        document.addEventListener('DOMContentLoaded', function() {
            const actionButtons = document.querySelectorAll('input[id*="confirmBtn"], input[id*="cancelBtn"]');
            actionButtons.forEach(button => {
                button.addEventListener('click', function() {
                    const originalValue = this.value;
                    this.value = 'Processing...';
                    this.disabled = true;
                    
                    // Reset after 5 seconds (failsafe)
                    setTimeout(() => {
                        this.value = originalValue;
                        this.disabled = false;
                    }, 5000);
                });
            });
        });
    </script>
</body>
</html>
