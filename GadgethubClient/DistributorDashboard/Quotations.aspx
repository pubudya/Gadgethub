<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Quotations.aspx.cs" Inherits="GadgethubClient.DistributorQuotations" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>The Gadget Hub - Distributor Quotations</title>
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
        .quotation-card {
            border-left: 4px solid #28a745;
        }
        .product-image {
            width: 60px;
            height: 60px;
            object-fit: cover;
            border-radius: 8px;
        }
        .price-input {
            width: 120px;
        }
        .availability-input {
            width: 80px;
        }
        .delivery-input {
            width: 100px;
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
                            <a class="nav-link active" href="Quotations.aspx">
                                <i class="fas fa-quote-left me-2"></i>
                                Quotations
                                <span class="notification-badge" id="quotationCount" runat="server">0</span>
                            </a>
                            <a class="nav-link" href="Orders.aspx">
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
                                <i class="fas fa-quote-left me-2"></i>
                                Quotation Requests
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

                        <!-- Quotations List -->
                        <asp:Repeater ID="quotationsRepeater" runat="server" OnItemDataBound="quotationsRepeater_ItemDataBound">
                            <ItemTemplate>
                                <div class="card quotation-card mb-4">
                                    <div class="card-header">
                                        <div class="row align-items-center">
                                            <div class="col-md-6">
                                                <h5 class="mb-0">
                                                    <i class="fas fa-file-invoice me-2"></i>
                                                    Quotation #<%# Eval("QuotationID") %>
                                                </h5>
                                                <small class="text-muted">
                                                    Customer: <%# Eval("Customer.FirstName") %> <%# Eval("Customer.LastName") %> (<%# Eval("Customer.Email") %>)
                                                </small>
                                            </div>
                                            <div class="col-md-6 text-end">
                                                <span class="badge bg-info me-2"><%# Eval("Status") %></span>
                                                <small class="text-muted">
                                                    <i class="fas fa-calendar me-1"></i>
                                                    <%# Eval("QuotationDate", "{0:MMM dd, yyyy}") %>
                                                </small>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card-body">
                                        <!-- Products in Quotation -->
                                        <asp:Repeater ID="productsRepeater" runat="server" OnItemCommand="productsRepeater_ItemCommand">
                                            <ItemTemplate>
                                                <div class="row align-items-center p-3 border-bottom">
                                                    <div class="col-md-1">
                                                        <img src='<%# GadgethubClient.ApiHelper.GetImageUrlFromObject(Eval("Product.ImageURL")) %>' 
                                                             alt='<%# Eval("Product.ProductName") %>' class="product-image" />
                                                    </div>
                                                    <div class="col-md-3">
                                                        <h6 class="mb-1"><%# Eval("Product.ProductName") %></h6>
                                                        <small class="text-muted"><%# Eval("Product.Description") %></small>
                                                        <br />
                                                        <span class="badge bg-secondary">Qty: <%# Eval("Quantity") %></span>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label small">Your Price ($)</label>
                                                        <asp:TextBox ID="priceInput" runat="server" CssClass="form-control price-input" 
                                                                   placeholder="0.00" TextMode="Number" step="0.01" />
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label small">Available Units</label>
                                                        <asp:TextBox ID="availabilityInput" runat="server" CssClass="form-control availability-input" 
                                                                   placeholder="0" TextMode="Number" Min="0" />
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label small">Delivery Days</label>
                                                        <asp:TextBox ID="deliveryTimeInput" runat="server" CssClass="form-control delivery-input" 
                                                                   placeholder="0" TextMode="Number" Min="1" />
                                                    </div>
                                                    <div class="col-md-2">
                                                        <label class="form-label small">Delivery Date</label>
                                                        <asp:TextBox ID="deliveryDateInput" runat="server" CssClass="form-control" 
                                                                   TextMode="Date" />
                                                    </div>
                                                </div>
                                                <asp:HiddenField ID="quotationIDHidden" runat="server" Value='<%# Eval("QuotationID") %>' />
                                                <asp:HiddenField ID="productIDHidden" runat="server" Value='<%# Eval("ProductID") %>' />
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        
                                        <div class="text-end mt-3">
                                            <asp:Button ID="submitQuotationBtn" runat="server" Text="Submit Quotation" 
                                                      CssClass="btn btn-success" OnClick="submitQuotationBtn_Click" 
                                                      CommandArgument='<%# Eval("QuotationID") %>' />
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <!-- No Quotations Message -->
                        <asp:Panel ID="noQuotationsPanel" runat="server" Visible="false" CssClass="text-center py-5">
                            <i class="fas fa-quote-left fa-3x text-muted mb-3"></i>
                            <h5 class="text-muted">No pending quotations</h5>
                            <p class="text-muted">You have no pending quotation requests at the moment.</p>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        // Auto-calculate delivery date based on delivery days
        function calculateDeliveryDate(deliveryTimeInput, deliveryDateInput) {
            const days = parseInt(deliveryTimeInput.value);
            if (days > 0) {
                const deliveryDate = new Date();
                deliveryDate.setDate(deliveryDate.getDate() + days);
                deliveryDateInput.value = deliveryDate.toISOString().split('T')[0];
            }
        }

        // Add event listeners for delivery time inputs
        document.addEventListener('DOMContentLoaded', function() {
            const deliveryTimeInputs = document.querySelectorAll('input[id*="deliveryTimeInput"]');
            deliveryTimeInputs.forEach(input => {
                input.addEventListener('change', function() {
                    const deliveryDateInput = this.parentElement.parentElement.querySelector('input[id*="deliveryDateInput"]');
                    if (deliveryDateInput) {
                        calculateDeliveryDate(this, deliveryDateInput);
                    }
                });
            });

            // Add loading state to submit buttons
            const submitButtons = document.querySelectorAll('input[id*="submitQuotationBtn"]');
            submitButtons.forEach(button => {
                button.addEventListener('click', function() {
                    this.value = 'Submitting...';
                    this.disabled = true;
                });
            });
        });
    </script>
</body>
</html>
