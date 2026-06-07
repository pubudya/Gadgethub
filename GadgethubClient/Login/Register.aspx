<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="GadgethubClient.LoginRegister" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register - The Gadget Hub</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <style>
        body {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px 0;
        }
        .register-card {
            background: white;
            border-radius: 20px;
            box-shadow: 0 15px 35px rgba(0,0,0,0.1);
            padding: 40px;
            max-width: 500px;
            width: 100%;
        }
        .register-header {
            text-align: center;
            margin-bottom: 30px;
        }
        .register-header i {
            font-size: 3rem;
            color: #667eea;
            margin-bottom: 15px;
        }
        .form-control {
            border-radius: 10px;
            border: 2px solid #e9ecef;
            padding: 12px 15px;
            transition: all 0.3s;
        }
        .form-control:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 0.2rem rgba(102, 126, 234, 0.25);
        }
        .btn-register {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            border-radius: 10px;
            padding: 12px;
            font-weight: 600;
            transition: all 0.3s;
        }
        .btn-register:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }
        .login-link {
            text-align: center;
            margin-top: 20px;
        }
        .login-link a {
            color: #667eea;
            text-decoration: none;
            font-weight: 600;
        }
        .login-link a:hover {
            text-decoration: underline;
        }
        .row {
            margin-left: -10px;
            margin-right: -10px;
        }
        .col-md-6 {
            padding-left: 10px;
            padding-right: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-card">
            <div class="register-header">
                <i class="fas fa-user-plus"></i>
                <h2>Create Account</h2>
                <p class="text-muted">Join The Gadget Hub today</p>
            </div>
            
            <div class="row">
                <div class="col-md-6">
                    <div class="mb-3">
                        <label for="firstNameBox" class="form-label">First Name</label>
                        <asp:TextBox ID="firstNameBox" runat="server" CssClass="form-control" placeholder="Enter first name" required />
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="mb-3">
                        <label for="lastNameBox" class="form-label">Last Name</label>
                        <asp:TextBox ID="lastNameBox" runat="server" CssClass="form-control" placeholder="Enter last name" required />
                    </div>
                </div>
            </div>
            
            <div class="mb-3">
                <label for="emailBox" class="form-label">Email</label>
                <asp:TextBox ID="emailBox" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter your email" required />
            </div>
            
            <div class="mb-3">
                <label for="phoneBox" class="form-label">Phone</label>
                <asp:TextBox ID="phoneBox" runat="server" CssClass="form-control" placeholder="Enter phone number" required />
            </div>
            
            <div class="mb-3">
                <label for="addressBox" class="form-label">Address</label>
                <asp:TextBox ID="addressBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter your address" required />
            </div>
            
            <div class="mb-3">
                <label for="passwordBox" class="form-label">Password</label>
                <asp:TextBox ID="passwordBox" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter password" required />
            </div>
            
            <div class="mb-3">
                <label for="confirmPasswordBox" class="form-label">Confirm Password</label>
                <asp:TextBox ID="confirmPasswordBox" runat="server" CssClass="form-control" TextMode="Password" placeholder="Confirm password" required />
            </div>
            
            <div class="mb-3">
                <asp:Button ID="registerBtn" runat="server" Text="Create Account" CssClass="btn btn-register text-white w-100" OnClick="registerBtn_Click" />
            </div>
            
            <div class="mb-3">
                <asp:Label ID="messageLabel" runat="server" Visible="false" />
            </div>
            
            <div class="login-link">
                <p>Already have an account? <a href="Default.aspx">Sign in here</a></p>
            </div>
            
            <div class="text-center mt-3">
                <a href="../Default.aspx" class="text-muted">
                    <i class="fas fa-arrow-left me-1"></i>Back to Home
                </a>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html> 