using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GadgethubClient
{
    public partial class LoginRegister : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is already logged in
                if (Session["CustomerID"] != null)
                {
                    Response.Redirect("~/CustomerDashboard/Default.aspx");
                }
            }
        }

        protected void registerBtn_Click(object sender, EventArgs e)
        {
            string firstName = firstNameBox.Text.Trim();
            string lastName = lastNameBox.Text.Trim();
            string email = emailBox.Text.Trim();
            string phone = phoneBox.Text.Trim();
            string address = addressBox.Text.Trim();
            string password = passwordBox.Text;
            string confirmPassword = confirmPasswordBox.Text;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || 
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Please fill in all required fields.", "danger");
                return;
            }

            if (password != confirmPassword)
            {
                ShowMessage("Passwords do not match.", "danger");
                return;
            }

            if (password.Length < 6)
            {
                ShowMessage("Password must be at least 6 characters long.", "danger");
                return;
            }

            try
            {
                // For demo purposes, simulate successful registration
                // In a real application, you would call the API to register the user
                if (RegisterUser(firstName, lastName, email, phone, address, password))
                {
                    ShowMessage("Registration successful! You can now login.", "success");
                    
                    // Clear form
                    ClearForm();
                    
                    // Redirect to login page after a short delay
                    Response.AddHeader("REFRESH", "2;URL=Default.aspx");
                }
                else
                {
                    ShowMessage("Registration failed. Email might already be in use.", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("An error occurred during registration. Please try again.", "danger");
                System.Diagnostics.Debug.WriteLine($"Registration error: {ex.Message}");
            }
        }

        private bool RegisterUser(string firstName, string lastName, string email, string phone, string address, string password)
        {
            // This is a placeholder implementation
            // In a real application, you would call the API to register the user
            
            // For demo purposes, accept any valid registration data
            // You could add email format validation, duplicate email check, etc.
            return !string.IsNullOrEmpty(email) && email.Contains("@") && !string.IsNullOrEmpty(password);
        }

        private void ShowMessage(string message, string type)
        {
            messageLabel.Text = message;
            messageLabel.CssClass = $"alert alert-{type}";
            messageLabel.Visible = true;
        }

        private void ClearForm()
        {
            firstNameBox.Text = "";
            lastNameBox.Text = "";
            emailBox.Text = "";
            phoneBox.Text = "";
            addressBox.Text = "";
            passwordBox.Text = "";
            confirmPasswordBox.Text = "";
        }
    }
}