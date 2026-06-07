<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="GadgethubClient.Notifications" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Notifications</title>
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
        .notification-card {
            margin-bottom: 15px;
            transition: all 0.3s;
        }
        .notification-card.unread {
            border-left: 4px solid #667eea;
            background: #f8f9ff;
        }
        .notification-card.read {
            background: #fff;
            opacity: 0.8;
        }
        .notification-icon {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
        }
        .notification-icon.order {
            background: #28a745;
        }
        .notification-icon.system {
            background: #007bff;
        }
        .notification-icon.promotion {
            background: #ffc107;
        }
        .notification-icon.warning {
            background: #dc3545;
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
                            <a class="nav-link" href="Cart.aspx">
                                <i class="fas fa-shopping-cart me-2"></i>
                                Cart
                                <span class="notification-badge" id="cartCount" runat="server">0</span>
                            </a>
                            <a class="nav-link" href="MyOrders.aspx">
                                <i class="fas fa-list-alt me-2"></i>
                                My Orders
                            </a>
                            <a class="nav-link active" href="Notifications.aspx">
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
                            <h2>Notifications</h2>
                            <div>
                                <asp:Button ID="markAllReadBtn" runat="server" Text="Mark All as Read" 
                                          CssClass="btn btn-outline-primary me-2" OnClick="markAllReadBtn_Click" />
                                <asp:Button ID="refreshBtn" runat="server" Text="Refresh" 
                                          CssClass="btn btn-primary" OnClick="refreshBtn_Click" />
                            </div>
                        </div>

                        <!-- Filter Options -->
                        <div class="card mb-4">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-4">
                                        <label class="form-label">Filter by Type:</label>
                                        <asp:DropDownList ID="typeFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="typeFilter_SelectedIndexChanged">
                                            <asp:ListItem Text="All Notifications" Value="" />
                                            <asp:ListItem Text="Order Updates" Value="Order" />
                                            <asp:ListItem Text="System Notifications" Value="System" />
                                            <asp:ListItem Text="Promotions" Value="Promotion" />
                                            <asp:ListItem Text="Warnings" Value="Warning" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label">Filter by Status:</label>
                                        <asp:DropDownList ID="statusFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="statusFilter_SelectedIndexChanged">
                                            <asp:ListItem Text="All" Value="" />
                                            <asp:ListItem Text="Unread" Value="Unread" />
                                            <asp:ListItem Text="Read" Value="Read" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label">Sort by:</label>
                                        <asp:DropDownList ID="sortFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="sortFilter_SelectedIndexChanged">
                                            <asp:ListItem Text="Newest First" Value="Newest" />
                                            <asp:ListItem Text="Oldest First" Value="Oldest" />
                                            <asp:ListItem Text="Unread First" Value="Unread" />
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Notifications List -->
                        <asp:Panel ID="notificationsPanel" runat="server" Visible="true">
                            <asp:Repeater ID="notificationsRepeater" runat="server" OnItemCommand="notificationsRepeater_ItemCommand">
                                <ItemTemplate>
                                    <div class="card notification-card <%# Convert.ToBoolean(Eval("IsRead")) ? "read" : "unread" %>">
                                        <div class="card-body">
                                            <div class="row align-items-start">
                                                <div class="col-auto">
                                                    <div class="notification-icon <%# GetNotificationIconClass(Eval("Type").ToString()) %>">
                                                        <i class="fas <%# GetNotificationIcon(Eval("Type").ToString()) %>"></i>
                                                    </div>
                                                </div>
                                                <div class="col">
                                                    <div class="d-flex justify-content-between align-items-start mb-2">
                                                        <h6 class="mb-0 <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "fw-bold" %>">
                                                            <%# Eval("Title") %>
                                                        </h6>
                                                        <div class="d-flex align-items-center">
                                                            <small class="text-muted me-3">
                                                                <i class="fas fa-clock me-1"></i>
                                                                <%# GetTimeAgo(Convert.ToDateTime(Eval("CreatedDate"))) %>
                                                            </small>
                                                            <asp:LinkButton ID="markReadBtn" runat="server" 
                                                                          CssClass="btn btn-sm btn-outline-secondary"
                                                                          CommandName="MarkAsRead" 
                                                                          CommandArgument='<%# Eval("NotificationID") %>'
                                                                          Visible='<%# !Convert.ToBoolean(Eval("IsRead")) %>'
                                                                          ToolTip="Mark as read">
                                                                <i class="fas fa-check"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <p class="mb-2 <%# Convert.ToBoolean(Eval("IsRead")) ? "text-muted" : "" %>">
                                                        <%# Eval("Message") %>
                                                    </p>
                                                    <div class="d-flex justify-content-between align-items-center">
                                                        <span class="badge bg-<%# GetNotificationBadgeColor(Eval("Type").ToString()) %>">
                                                            <%# Eval("Type") %>
                                                        </span>
                                                        <small class="text-muted">
                                                            <%# Eval("CreatedDate", "{0:MMM dd, yyyy hh:mm tt}") %>
                                                        </small>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>

                        <!-- No Notifications Message -->
                        <asp:Panel ID="noNotificationsPanel" runat="server" Visible="false" CssClass="text-center py-5">
                            <div class="card">
                                <div class="card-body p-5">
                                    <i class="fas fa-bell-slash fa-3x text-muted mb-3"></i>
                                    <h4 class="text-muted">No notifications found</h4>
                                    <p class="text-muted">You don't have any notifications at the moment or no notifications match your filter criteria.</p>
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
