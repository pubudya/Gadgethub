using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GadgethubClient
{
    public partial class HomePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is already logged in
            if (Session["UserID"] != null && Session["UserType"] != null)
            {
                // Redirect to appropriate dashboard if already logged in
                string userType = Session["UserType"].ToString();
                if (userType == "Customer")
                {
                    Response.Redirect("~/CustomerDashboard/Default.aspx");
                }
                else if (userType == "Distributor")
                {
                    Response.Redirect("~/DistributorDashboard/Default.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Redirect to login page
            Response.Redirect("~/Login/Default.aspx");
        }

        protected void btnShopNow_Click(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserID"] != null && Session["UserType"] != null)
            {
                // If logged in as customer, redirect to products page
                if (Session["UserType"].ToString() == "Customer")
                {
                    Response.Redirect("~/CustomerDashboard/Products.aspx");
                }
                else
                {
                    // If logged in as distributor, redirect to distributor dashboard
                    Response.Redirect("~/DistributorDashboard/Default.aspx");
                }
            }
            else
            {
                // If not logged in, redirect to products page but show login requirement
                Response.Redirect("~/CustomerDashboard/Products.aspx?requireLogin=true");
            }
        }

        protected void btnLearnMore_Click(object sender, EventArgs e)
        {
            // Scroll to the "How It Works" section using JavaScript
            ScriptManager.RegisterStartupScript(this, this.GetType(), "scrollToHowItWorks", 
                "document.querySelector('.how-it-works').scrollIntoView({behavior: 'smooth'});", true);
        }
    }
} 