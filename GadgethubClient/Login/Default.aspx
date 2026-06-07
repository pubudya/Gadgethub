<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GadgethubClient.LoginDefault" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - The Gadget Hub</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css" rel="stylesheet" />
    <style>
        body {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .login-card {
            background: white;
            border-radius: 20px;
            box-shadow: 0 15px 35px rgba(0,0,0,0.1);
            padding: 40px;
            max-width: 400px;
            width: 100%;
        }
        .login-header {
            text-align: center;
            margin-bottom: 30px;
        }
        .login-header i {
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
        .btn-login {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border: none;
            border-radius: 10px;
            padding: 12px;
            font-weight: 600;
            transition: all 0.3s;
        }
        .btn-login:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }
        .register-link {
            text-align: center;
            margin-top: 20px;
        }
        .register-link a {
            color: #667eea;
            text-decoration: none;
            font-weight: 600;
        }
        .register-link a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <div class="login-header">
                <i class="fas fa-mobile-alt"></i>
                <h2>The Gadget Hub</h2>
                <p class="text-muted">Sign in to your account</p>
            </div>
            
            <div class="mb-3">
                <label for="emailBox" class="form-label">Email</label>
                <asp:TextBox ID="emailBox" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter your email" required />
            </div>
            
            <div class="mb-3">
                <label for="passwordBox" class="form-label">Password</label>
                <asp:TextBox ID="passwordBox" runat="server" CssClass="form-control" TextMode="Password" placeholder="Enter your password" required />
            </div>
            
            <div class="mb-3">
                <asp:Button ID="loginBtn" runat="server" Text="Sign In" CssClass="btn btn-login text-white w-100" OnClick="loginBtn_Click" />
            </div>
            
            <div class="mb-3">
                <asp:Label ID="errorLabel" runat="server" CssClass="text-danger" Visible="false" />
            </div>
            
            <div class="register-link">
                <p>Don't have an account? <a href="Register.aspx">Register here</a></p>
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