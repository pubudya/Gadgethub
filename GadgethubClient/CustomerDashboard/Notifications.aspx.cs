using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Linq;

namespace GadgethubClient
{
    public partial class Notifications : System.Web.UI.Page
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
                
                // Register the async task for loading notifications
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadNotifications();
                }));
            }
        }

        private async Task LoadNotifications()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                var response = await ApiHelper.GetAsync<dynamic>($"notification/customer/{customerId}");
                var notifications = response?.notifications;
                
                if (notifications != null && notifications.Count > 0)
                {
                    // Apply filters and sorting
                    var filteredNotifications = ApplyFiltersAndSorting(notifications);
                    
                    if (filteredNotifications.Any())
                    {
                        notificationsRepeater.DataSource = filteredNotifications;
                        notificationsRepeater.DataBind();
                        
                        notificationsPanel.Visible = true;
                        noNotificationsPanel.Visible = false;
                    }
                    else
                    {
                        ShowNoNotifications();
                    }
                }
                else
                {
                    ShowNoNotifications();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Failed to load notifications: {ex.Message}");
                ShowNoNotifications();
            }
        }

        private dynamic ApplyFiltersAndSorting(dynamic notifications)
        {
            var filteredNotifications = notifications as IEnumerable<dynamic>;
            
            // Apply type filter
            string selectedType = typeFilter.SelectedValue;
            if (!string.IsNullOrEmpty(selectedType))
            {
                filteredNotifications = filteredNotifications.Where(n => n.Type.ToString() == selectedType);
            }
            
            // Apply status filter
            string selectedStatus = statusFilter.SelectedValue;
            if (!string.IsNullOrEmpty(selectedStatus))
            {
                if (selectedStatus == "Unread")
                {
                    filteredNotifications = filteredNotifications.Where(n => !Convert.ToBoolean(n.IsRead));
                }
                else if (selectedStatus == "Read")
                {
                    filteredNotifications = filteredNotifications.Where(n => Convert.ToBoolean(n.IsRead));
                }
            }
            
            // Apply sorting
            string selectedSort = sortFilter.SelectedValue;
            switch (selectedSort)
            {
                case "Newest":
                    filteredNotifications = filteredNotifications.OrderByDescending(n => Convert.ToDateTime(n.CreatedDate));
                    break;
                case "Oldest":
                    filteredNotifications = filteredNotifications.OrderBy(n => Convert.ToDateTime(n.CreatedDate));
                    break;
                case "Unread":
                    filteredNotifications = filteredNotifications.OrderBy(n => Convert.ToBoolean(n.IsRead))
                                                               .ThenByDescending(n => Convert.ToDateTime(n.CreatedDate));
                    break;
                default:
                    filteredNotifications = filteredNotifications.OrderByDescending(n => Convert.ToDateTime(n.CreatedDate));
                    break;
            }
            
            return filteredNotifications.ToList();
        }

        private void ShowNoNotifications()
        {
            notificationsPanel.Visible = false;
            noNotificationsPanel.Visible = true;
        }

        protected void typeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadNotifications();
            }));
        }

        protected void statusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadNotifications();
            }));
        }

        protected void sortFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadNotifications();
            }));
        }

        protected void refreshBtn_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await LoadNotifications();
                await UpdateCounts();
            }));
        }

        protected void markAllReadBtn_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await MarkAllNotificationsAsRead();
            }));
        }

        protected void notificationsRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "MarkAsRead")
            {
                int notificationId = Convert.ToInt32(e.CommandArgument);
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await MarkNotificationAsRead(notificationId);
                }));
            }
        }

        private async Task MarkNotificationAsRead(int notificationId)
        {
            try
            {
                await ApiHelper.PutAsync<dynamic>($"notification/{notificationId}/read", new { IsRead = true });
                
                // Reload notifications to reflect the change
                await LoadNotifications();
                await UpdateCounts();
                
                ShowSuccess("Notification marked as read.");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to mark notification as read: {ex.Message}");
            }
        }

        private async Task MarkAllNotificationsAsRead()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                await ApiHelper.PutAsync<dynamic>($"customer/{customerId}/notifications/read-all", new { });
                
                // Reload notifications to reflect the change
                await LoadNotifications();
                await UpdateCounts();
                
                ShowSuccess("All notifications marked as read.");
            }
            catch (Exception ex)
            {
                ShowError($"Failed to mark all notifications as read: {ex.Message}");
            }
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

        protected string GetNotificationIcon(string type)
        {
            switch (type?.ToLower())
            {
                case "order":
                    return "fa-box";
                case "system":
                    return "fa-info-circle";
                case "promotion":
                    return "fa-tag";
                case "warning":
                    return "fa-exclamation-triangle";
                default:
                    return "fa-bell";
            }
        }

        protected string GetNotificationIconClass(string type)
        {
            switch (type?.ToLower())
            {
                case "order":
                    return "order";
                case "system":
                    return "system";
                case "promotion":
                    return "promotion";
                case "warning":
                    return "warning";
                default:
                    return "system";
            }
        }

        protected string GetNotificationBadgeColor(string type)
        {
            switch (type?.ToLower())
            {
                case "order":
                    return "success";
                case "system":
                    return "primary";
                case "promotion":
                    return "warning";
                case "warning":
                    return "danger";
                default:
                    return "secondary";
            }
        }

        protected string GetTimeAgo(DateTime date)
        {
            var timeSpan = DateTime.Now - date;
            
            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            else if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes}m ago";
            else if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours}h ago";
            else if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays}d ago";
            else
                return date.ToString("MMM dd");
        }

        private void ShowSuccess(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Success", $"alert('{message}');", true);
        }

        private void ShowError(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "Error", $"alert('{message}');", true);
        }
    }
}
