using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Linq;

namespace GadgethubClient
{
    public partial class MyOrders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["CustomerID"] == null || Session["UserType"]?.ToString() != "Customer")
                {
                    Response.Redirect("~/Login/Default.aspx");
                    return;
                }

                // Load customer info
                LoadCustomerInfo();
                
                // Register the async task for loading orders
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadOrders();
                }));
            }
        }

        private async Task LoadOrders()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                var response = await ApiHelper.GetAsync<dynamic>($"order/customer/{customerId}");
                var orders = response?.orders;
                
                if (orders != null && orders.Count > 0)
                {
                    // Apply filters if any
                    var filteredOrders = ApplyFilters(orders);
                    
                    if (filteredOrders.Any())
                    {
                        ordersRepeater.DataSource = filteredOrders;
                        ordersRepeater.DataBind();
                        
                        ordersPanel.Visible = true;
                        noOrdersPanel.Visible = false;
                    }
                    else
                    {
                        ShowNoOrders();
                    }
                }
                else
                {
                    ShowNoOrders();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load orders: {ex.Message}");
                ShowNoOrders();
            }
        }

        private dynamic ApplyFilters(dynamic orders)
        {
            var filteredOrders = orders as IEnumerable<dynamic>;
            
            // Apply status filter
            string selectedStatus = statusFilter.SelectedValue;
            if (!string.IsNullOrEmpty(selectedStatus))
            {
                filteredOrders = filteredOrders.Where(o => o.Status.ToString() == selectedStatus);
            }
            
            // Apply date filter
            string selectedDays = dateFilter.SelectedValue;
            if (!string.IsNullOrEmpty(selectedDays))
            {
                int days = Convert.ToInt32(selectedDays);
                DateTime cutoffDate = DateTime.Now.AddDays(-days);
                filteredOrders = filteredOrders.Where(o => Convert.ToDateTime(o.OrderDate) >= cutoffDate);
            }
            
            return filteredOrders.OrderByDescending(o => Convert.ToDateTime(o.OrderDate)).ToList();
        }

        private void ShowNoOrders()
        {
            ordersPanel.Visible = false;
            noOrdersPanel.Visible = true;
        }

        protected void statusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadOrders();
            }));
        }

        protected void dateFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadOrders();
            }));
        }

        protected void refreshBtn_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadOrders();
            }));
        }

        protected void logoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login/Default.aspx");
        }

        private void LoadCustomerInfo()
        {
            customerName.Text = Session["CustomerName"]?.ToString() ?? "Customer";
            
            // Update cart and notification counts
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await UpdateCounts();
            }));
        }

        private async Task UpdateCounts()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                // Get cart items count
                var cartItems = await ApiHelper.GetAsync<dynamic>($"cart/{customerId}");
                int totalQuantity = 0;
                
                if (cartItems is List<dynamic> items)
                {
                    foreach (var item in items)
                    {
                        totalQuantity += Convert.ToInt32(item.Quantity);
                    }
                }
                
                // Get notifications count
                var notificationResponse = await ApiHelper.GetAsync<dynamic>($"notification/customer/{customerId}");
                var notifications = notificationResponse?.notifications;
                int unreadNotifications = 0;
                
                if (notifications != null)
                {
                    foreach (var notification in notifications)
                    {
                        if (!notification.IsRead)
                            unreadNotifications++;
                    }
                }
                
                // Update UI
                cartCount.InnerText = totalQuantity.ToString();
                notificationCount.InnerText = unreadNotifications.ToString();
            }
            catch
            {
                // If error, keep current counts or set to 0
                cartCount.InnerText = "0";
                notificationCount.InnerText = "0";
            }
        }

        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"alert('{message}');", true);
        }
    }
}
