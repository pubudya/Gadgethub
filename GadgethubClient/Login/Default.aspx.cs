using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GadgethubClient
{
    public partial class LoginDefault : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is already logged in
                if (Session["CustomerID"] != null || Session["DistributorID"] != null)
                {
                    string userType = Session["UserType"]?.ToString();
                    if (userType == "Distributor")
                    {
                        Response.Redirect("~/DistributorDashboard/Default.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/CustomerDashboard/Default.aspx");
                    }
                }
            }
        }

        protected void loginBtn_Click(object sender, EventArgs e)
        {
            string email = emailBox.Text.Trim();
            string password = passwordBox.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both email and password.");
                return;
            }

            try
            {
                // For now, implement basic validation
                // In a real application, you would call the API to authenticate
                if (ValidateLogin(email, password))
                {
                    // Redirect based on user type (session is set in ValidateLogin)
                    string userType = Session["UserType"]?.ToString();
                    if (userType == "Distributor")
                    {
                        Response.Redirect("~/DistributorDashboard/Default.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/CustomerDashboard/Default.aspx");
                    }
                }
                else
                {
                    ShowError("Invalid email or password. Please try again.");
                }
            }
            catch (Exception ex)
            {
                ShowError("An error occurred during login. Please try again.");
                // Log the exception in a real application
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
            }
        }

        private bool ValidateLogin(string email, string password)
        {
            // This is a placeholder implementation
            // In a real application, you would call the API to authenticate
            
            // For demo purposes, simulate different user types based on email
            if (email.ToLower().Contains("distributor") || email.ToLower().Contains("dist"))
            {
                // Simulate distributor login
                Session["DistributorID"] = 1;
                Session["UserType"] = "Distributor";
                Session["DistributorName"] = "Demo Distributor";
                Session["DistributorEmail"] = email;
                return true;
            }
            else
            {
                // Simulate customer login
                Session["CustomerID"] = 1;
                Session["UserType"] = "Customer";
                Session["CustomerName"] = "Demo Customer";
                Session["CustomerEmail"] = email;
                return true;
            }
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.Visible = true;
        }
    }
} 