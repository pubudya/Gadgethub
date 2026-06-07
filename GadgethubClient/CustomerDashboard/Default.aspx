<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GadgethubClient.CustomerDashboard" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Customer Dashboard</title>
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
        .stats-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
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
                            <a class="nav-link active" href="Default.aspx">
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
                            <h2>Dashboard</h2>
                            <div class="text-muted">
                                <i class="fas fa-calendar me-1"></i>
                                <asp:Literal ID="currentDate" runat="server" />
                            </div>
                        </div>

                        <!-- Stats Cards -->
                        <div class="row mb-4">
                            <div class="col-md-3">
                                <div class="card stats-card">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between">
                                            <div>
                                                <h6 class="card-title">Cart Items</h6>
                                                <h3 class="mb-0">
                                                    <asp:Literal ID="cartItemsCount" runat="server" />
                                                </h3>
                                            </div>
                                            <div class="align-self-center">
                                                <i class="fas fa-shopping-cart fa-2x"></i>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card stats-card">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between">
                                            <div>
                                                <h6 class="card-title">Active Orders</h6>
                                                <h3 class="mb-0">
                                                    <asp:Literal ID="activeOrdersCount" runat="server" />
                                                </h3>
                                            </div>
                                            <div class="align-self-center">
                                                <i class="fas fa-box fa-2x"></i>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card stats-card">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between">
                                            <div>
                                                <h6 class="card-title">Total Orders</h6>
                                                <h3 class="mb-0">
                                                    <asp:Literal ID="totalOrdersCount" runat="server" />
                                                </h3>
                                            </div>
                                            <div class="align-self-center">
                                                <i class="fas fa-list fa-2x"></i>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="card stats-card">
                                    <div class="card-body">
                                        <div class="d-flex justify-content-between">
                                            <div>
                                                <h6 class="card-title">Unread Notifications</h6>
                                                <h3 class="mb-0">
                                                    <asp:Literal ID="unreadNotificationsCount" runat="server" />
                                                </h3>
                                            </div>
                                            <div class="align-self-center">
                                                <i class="fas fa-bell fa-2x"></i>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Recent Orders -->
                        <div class="row">
                            <div class="col-md-8">
                                <div class="card">
                                    <div class="card-header">
                                        <h5 class="mb-0">
                                            <i class="fas fa-clock me-2"></i>
                                            Recent Orders
                                        </h5>
                                    </div>
                                    <div class="card-body">
                                        <asp:Repeater ID="recentOrdersRepeater" runat="server">
                                            <ItemTemplate>
                                                <div class="d-flex justify-content-between align-items-center p-3 border-bottom">
                                                    <div>
                                                        <h6 class="mb-1">Order #<%# Eval("OrderNumber") %></h6>
                                                        <small class="text-muted">
                                                            <i class="fas fa-calendar me-1"></i>
                                                            <%# Eval("OrderDate", "{0:MMM dd, yyyy}") %>
                                                        </small>
                                                    </div>
                                                    <div class="text-end">
                                                        <span class="badge bg-<%# GetStatusColor(Eval("Status").ToString()) %>">
                                                            <%# Eval("Status") %>
                                                        </span>
                                                        <br />
                                                        <small class="text-muted">$<%# Eval("TotalAmount", "{0:F2}") %></small>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="card">
                                    <div class="card-header">
                                        <h5 class="mb-0">
                                            <i class="fas fa-bell me-2"></i>
                                            Recent Notifications
                                        </h5>
                                    </div>
                                    <div class="card-body">
                                        <asp:Repeater ID="recentNotificationsRepeater" runat="server">
                                            <ItemTemplate>
                                                <div class="p-3 border-bottom">
                                                    <h6 class="mb-1"><%# Eval("Title") %></h6>
                                                    <p class="mb-1 small"><%# Eval("Message") %></p>
                                                    <small class="text-muted">
                                                        <i class="fas fa-clock me-1"></i>
                                                        <%# Eval("CreatedDate", "{0:MMM dd, yyyy HH:mm}") %>
                                                    </small>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html> 