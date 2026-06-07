using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Web.UI.HtmlControls;
using System.Linq;

namespace GadgethubClient
{
    public partial class CustomerDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["CustomerID"] == null)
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
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                // Load customer name and current date
                await LoadCustomerInfo(customerId);
                
                // Load customer stats
                await LoadCustomerStats(customerId);
                
                // Load recent orders
                await LoadRecentOrders(customerId);
                
                // Load recent notifications
                await LoadRecentNotifications(customerId);
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load dashboard data: {0}", ex.Message));
            }
        }

        private async Task LoadCustomerInfo(int customerId)
        {
            try
            {
                // Set current date
                currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                
                // First try to get customer name from session
                if (Session["CustomerName"] != null)
                {
                    customerName.Text = Session["CustomerName"].ToString();
                }
                else
                {
                    // Fallback to API call if session data is not available
                    var customer = await ApiHelper.GetAsync<dynamic>(string.Format("customer/{0}", customerId));
                    if (customer != null)
                    {
                        customerName.Text = customer.Name ?? "Customer";
                    }
                    else
                    {
                        customerName.Text = "Customer";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load customer info: {0}", ex.Message));
                customerName.Text = "Customer";
                currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
            }
        }

        private async Task LoadCustomerStats(int customerId)
        {
            try
            {
                // Get cart items count
                var cartItems = await ApiHelper.GetAsync<dynamic>($"cart/{customerId}");
                int cartTotalItems = 0;
                
                if (cartItems is List<dynamic> items)
                {
                    // Count total items (sum of quantities)
                    foreach (var item in items)
                    {
                        cartTotalItems += Convert.ToInt32(item.Quantity);
                    }
                }

                // Get orders count
                var orders = await ApiHelper.GetAsync<dynamic>(string.Format("customer/{0}/orders", customerId));
                int totalOrders = orders?.Count ?? 0;
                int activeOrders = 0;
                int completedOrders = 0;

                if (orders != null)
                {
                    foreach (var order in orders)
                    {
                        if (order.Status == "Active")
                            activeOrders++;
                        else if (order.Status == "Completed")
                            completedOrders++;
                    }
                }

                // Get notifications count
                var notifications = await ApiHelper.GetAsync<dynamic>(string.Format("customer/{0}/notifications", customerId));
                int unreadNotifications = 0;

                if (notifications != null)
                {
                    foreach (var notification in notifications)
                    {
                        if (!notification.IsRead)
                            unreadNotifications++;
                    }
                }

                // Update UI with stats
                cartItemsCount.Text = cartTotalItems.ToString();
                cartCount.InnerText = cartTotalItems.ToString();
                activeOrdersCount.Text = activeOrders.ToString();
                totalOrdersCount.Text = totalOrders.ToString();
                unreadNotificationsCount.Text = unreadNotifications.ToString();
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load customer stats: {0}", ex.Message));
            }
        }

        private async Task LoadRecentOrders(int customerId)
        {
            try
            {
                var orders = await ApiHelper.GetAsync<dynamic>(string.Format("customer/{0}/orders", customerId));
                
                if (orders != null && orders.Count > 0)
                {
                    // Take only the most recent 5 orders
                    var recentOrders = orders.Take(5);
                    
                    // Bind to repeater
                    recentOrdersRepeater.DataSource = recentOrders;
                    recentOrdersRepeater.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load recent orders: {0}", ex.Message));
            }
        }

        private async Task LoadRecentNotifications(int customerId)
        {
            try
            {
                var notifications = await ApiHelper.GetAsync<dynamic>(string.Format("customer/{0}/notifications", customerId));
                
                if (notifications != null && notifications.Count > 0)
                {
                    // Take only the most recent 5 notifications
                    var recentNotifications = notifications.Take(5);
                    
                    // Bind to repeater
                    recentNotificationsRepeater.DataSource = recentNotifications;
                    recentNotificationsRepeater.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load recent notifications: {0}", ex.Message));
            }
        }

        protected void logoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login/Default.aspx");
        }

        private void ShowError(string message)
        {
            // You can implement this to show error messages in the UI
            // For now, we'll use JavaScript alert
            ScriptManager.RegisterStartupScript(this, GetType(), "Error", string.Format("alert('{0}');", message), true);
        }

        protected string GetStatusColor(string status)
        {
            switch (status?.ToLower())
            {
                case "active":
                    return "primary";
                case "completed":
                    return "success";
                case "cancelled":
                    return "danger";
                case "pending":
                    return "warning";
                default:
                    return "secondary";
            }
        }
    }
} 