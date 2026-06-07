using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Web.UI.HtmlControls;
using System.Linq;

namespace GadgethubClient
{
    public partial class DistributorDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in as distributor
                if (Session["DistributorID"] == null || Session["UserType"]?.ToString() != "Distributor")
                {
                    Response.Redirect("~/Login/Default.aspx");
                    return;
                }

                // Register the async task for loading dashboard data
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadDashboardData();
                }));
            }
        }

        private async Task LoadDashboardData()
        {
            try
            {
                int distributorId = Convert.ToInt32(Session["DistributorID"]);
                
                // Load distributor info and current date
                await LoadDistributorInfo(distributorId);
                
                // Load distributor stats
                await LoadDistributorStats(distributorId);
                
                // Load recent quotations
                await LoadRecentQuotations(distributorId);
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load dashboard data: {ex.Message}");
            }
        }

        private async Task LoadDistributorInfo(int distributorId)
        {
            try
            {
                // Set current date
                currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                
                // First try to get distributor name from session
                if (Session["DistributorName"] != null)
                {
                    distributorName.Text = Session["DistributorName"].ToString();
                }
                else
                {
                    // Fallback to API call if session data is not available
                    try
                    {
                        var distributor = await ApiHelper.GetAsync<dynamic>($"distributor/{distributorId}");
                        if (distributor != null)
                        {
                            distributorName.Text = distributor.CompanyName ?? "Distributor";
                        }
                        else
                        {
                            distributorName.Text = "Distributor";
                        }
                    }
                    catch
                    {
                        distributorName.Text = "Distributor";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load distributor info: {ex.Message}");
                distributorName.Text = "Distributor";
                currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
            }
        }

        private async Task LoadDistributorStats(int distributorId)
        {
            try
            {
                // Get quotations
                var quotations = await ApiHelper.GetAsync<dynamic>($"distributor/{distributorId}/quotations");
                int totalQuotations = quotations?.Count ?? 0;
                int pendingQuotations = 0;
                
                if (quotations != null)
                {
                    foreach (var quotation in quotations)
                    {
                        if (quotation.Status == "Pending")
                            pendingQuotations++;
                    }
                }

                // Get orders
                var orders = await ApiHelper.GetAsync<dynamic>($"distributor/{distributorId}/orders");
                int totalOrders = orders?.Count ?? 0;
                int activeOrders = 0;
                decimal monthlyRevenueAmount = 0;

                if (orders != null)
                {
                    var currentMonth = DateTime.Now.Month;
                    var currentYear = DateTime.Now.Year;
                    
                    foreach (var order in orders)
                    {
                        if (order.Status == "Active" || order.Status == "Processing")
                            activeOrders++;
                            
                        // Calculate monthly revenue
                        DateTime orderDate = Convert.ToDateTime(order.OrderDate);
                        if (orderDate.Month == currentMonth && orderDate.Year == currentYear)
                        {
                            monthlyRevenueAmount += Convert.ToDecimal(order.TotalAmount ?? 0);
                        }
                    }
                }

                // Update UI with stats
                pendingQuotationsCount.Text = pendingQuotations.ToString();
                quotationCount.InnerText = pendingQuotations.ToString();
                activeOrdersCount.Text = activeOrders.ToString();
                totalOrdersCount.Text = totalOrders.ToString();
                monthlyRevenue.Text = monthlyRevenueAmount.ToString("F2");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load distributor stats: {ex.Message}");
                // Set default values
                pendingQuotationsCount.Text = "0";
                quotationCount.InnerText = "0";
                activeOrdersCount.Text = "0";
                totalOrdersCount.Text = "0";
                monthlyRevenue.Text = "0.00";
            }
        }

        private async Task LoadRecentQuotations(int distributorId)
        {
            try
            {
                var quotations = await ApiHelper.GetAsync<dynamic>($"distributor/{distributorId}/quotations");
                
                if (quotations != null && quotations.Count > 0)
                {
                    // Take only the most recent 5 quotations
                    var recentQuotations = quotations.Take(5);
                    
                    // Bind to repeater
                    recentQuotationsRepeater.DataSource = recentQuotations;
                    recentQuotationsRepeater.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load recent quotations: {ex.Message}");
            }
        }

        protected void logoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login/Default.aspx");
        }

        private void ShowError(string message)
        {
            // Show error message using JavaScript
            ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"alert('{message}');", true);
        }

        protected string GetQuotationStatusColor(string status)
        {
            switch (status?.ToLower())
            {
                case "pending":
                    return "warning";
                case "submitted":
                    return "info";
                case "accepted":
                    return "success";
                case "rejected":
                    return "danger";
                default:
                    return "secondary";
            }
        }
    }
}
