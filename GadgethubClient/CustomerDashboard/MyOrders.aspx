<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="GadgethubClient.MyOrders" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - My Orders</title>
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
            transform: translateY(-2px);
        }
        .order-card {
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
        .order-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 15px 15px 0 0;
            padding: 15px 20px;
        }
        .order-item {
            border-bottom: 1px solid #eee;
            padding: 15px;
        }
        .order-item:last-child {
            border-bottom: none;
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
                            <a class="nav-link" href="Cart.aspx">
                                <i class="fas fa-shopping-cart me-2"></i>
                                Cart
                                <span class="notification-badge" id="cartCount" runat="server">0</span>
                            </a>
                            <a class="nav-link active" href="MyOrders.aspx">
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
                            <h2>My Orders</h2>
                            <div class="text-muted">
                                <i class="fas fa-list-alt me-1"></i>
                                Track your order history
                            </div>
                        </div>

                        <!-- Order Filter -->
                        <div class="card mb-4">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-4">
                                        <label class="form-label">Filter by Status:</label>
                                        <asp:DropDownList ID="statusFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="statusFilter_SelectedIndexChanged">
                                            <asp:ListItem Text="All Orders" Value="" />
                                            <asp:ListItem Text="Pending" Value="Pending" />
                                            <asp:ListItem Text="Processing" Value="Processing" />
                                            <asp:ListItem Text="Shipped" Value="Shipped" />
                                            <asp:ListItem Text="Delivered" Value="Delivered" />
                                            <asp:ListItem Text="Cancelled" Value="Cancelled" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label">Date Range:</label>
                                        <asp:DropDownList ID="dateFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="dateFilter_SelectedIndexChanged">
                                            <asp:ListItem Text="All Time" Value="" />
                                            <asp:ListItem Text="Last 30 Days" Value="30" />
                                            <asp:ListItem Text="Last 3 Months" Value="90" />
                                            <asp:ListItem Text="Last 6 Months" Value="180" />
                                            <asp:ListItem Text="Last Year" Value="365" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4 d-flex align-items-end">
                                        <asp:Button ID="refreshBtn" runat="server" Text="Refresh" CssClass="btn btn-primary" OnClick="refreshBtn_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Orders List -->
                        <asp:Panel ID="ordersPanel" runat="server" Visible="true">
                            <asp:Repeater ID="ordersRepeater" runat="server">
                                <ItemTemplate>
                                    <div class="card order-card">
                                        <div class="order-header">
                                            <div class="row align-items-center">
                                                <div class="col-md-6">
                                                    <h5 class="mb-1">Order #<%# Eval("OrderNumber") %></h5>
                                                    <small>Placed on <%# Eval("OrderDate", "{0:MMMM dd, yyyy}") %></small>
                                                </div>
                                                <div class="col-md-6 text-end">
                                                    <span class="badge bg-light text-dark me-2"><%# Eval("Status") %></span>
                                                    <h5 class="mb-0">$<%# Eval("TotalAmount", "{0:F2}") %></h5>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="card-body p-0">
                                            <asp:Repeater ID="orderItemsRepeater" runat="server" DataSource='<%# Eval("Items") %>'>
                                                <ItemTemplate>
                                                    <div class="order-item">
                                                        <div class="row align-items-center">
                                                            <div class="col-md-2">
                                                                <img src='<%# GadgethubClient.ApiHelper.GetImageUrlFromObject(Eval("ProductImage")) %>' 
                                                                     class="img-fluid rounded" style="max-height: 60px;" alt="Product" />
                                                            </div>
                                                            <div class="col-md-5">
                                                                <h6 class="mb-1"><%# Eval("ProductName") %></h6>
                                                                <small class="text-muted">Quantity: <%# Eval("Quantity") %></small>
                                                            </div>
                                                            <div class="col-md-3">
                                                                <span class="text-muted">Unit Price: $<%# Eval("UnitPrice", "{0:F2}") %></span>
                                                            </div>
                                                            <div class="col-md-2 text-end">
                                                                <h6 class="mb-0">$<%# Eval("TotalPrice", "{0:F2}") %></h6>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:Repeater>
                                        </div>
                                        <div class="card-footer bg-light">
                                            <div class="row align-items-center">
                                                <div class="col-md-6">
                                                    <small class="text-muted">
                                                        <i class="fas fa-truck me-1"></i>
                                                        Distributor: <%# Eval("DistributorName") %>
                                                    </small>
                                                </div>
                                                <div class="col-md-6 text-end">
                                                    <asp:Button ID="viewDetailsBtn" runat="server" Text="View Details" 
                                                              CssClass="btn btn-outline-primary btn-sm me-2"
                                                              CommandName="ViewDetails" 
                                                              CommandArgument='<%# Eval("OrderID") %>' />
                                                    <asp:Button ID="trackOrderBtn" runat="server" Text="Track Order" 
                                                              CssClass="btn btn-primary btn-sm"
                                                              CommandName="TrackOrder" 
                                                              CommandArgument='<%# Eval("OrderID") %>'
                                                              Visible='<%# Eval("Status").ToString() != "Delivered" && Eval("Status").ToString() != "Cancelled" %>' />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>

                        <!-- No Orders Message -->
                        <asp:Panel ID="noOrdersPanel" runat="server" Visible="false" CssClass="text-center py-5">
                            <div class="card">
                                <div class="card-body p-5">
                                    <i class="fas fa-shopping-bag fa-3x text-muted mb-3"></i>
                                    <h4 class="text-muted">No orders found</h4>
                                    <p class="text-muted">You haven't placed any orders yet or no orders match your filter criteria.</p>
                                    <a href="Products.aspx" class="btn btn-primary">
                                        <i class="fas fa-shopping-cart me-1"></i>
                                        Start Shopping
                                    </a>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
