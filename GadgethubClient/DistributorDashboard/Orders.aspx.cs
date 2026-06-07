using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;

namespace GadgethubClient
{
    public partial class DistributorOrders : System.Web.UI.Page
    {
        private string currentFilter = "Pending";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if distributor is logged in
                if (Session["DistributorID"] == null)
                {
                    Response.Redirect("~/Login/Default.aspx");
                    return;
                }

                LoadDistributorInfo();
                
                // Register async task for loading orders data
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadOrdersDataAsync();
                }));
            }
        }

        private void LoadDistributorInfo()
        {
            distributorName.Text = Session["DistributorName"]?.ToString() ?? "Distributor";
            currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }

        private async Task LoadOrdersDataAsync()
        {
            try
            {
                int distributorId = Convert.ToInt32(Session["DistributorID"]);
                
                // Get orders for this distributor
                var response = await ApiHelper.GetAsync<dynamic>($"order/distributor/{distributorId}");

                if (response != null && response.success == true && response.orders != null)
                {
                    // Better handling of response data
                    var orders = response.orders as List<dynamic>;
                    if (orders == null && response.orders is Newtonsoft.Json.Linq.JArray jArray)
                    {
                        // Handle JSON response format
                        var jsonString = jArray.ToString();
                        orders = Newtonsoft.Json.JsonConvert.DeserializeObject<List<dynamic>>(jsonString);
                    }
                    
                    if (orders != null && orders.Count > 0)
                    {
                        // Filter orders based on current filter
                        var filteredOrders = FilterOrders(orders, currentFilter);
                        
                        if (filteredOrders.Count > 0)
                        {
                            ordersRepeater.DataSource = filteredOrders;
                            ordersRepeater.DataBind();
                            noOrdersPanel.Visible = false;
                        }
                        else
                        {
                            noOrdersPanel.Visible = true;
                        }
                    }
                    else
                    {
                        noOrdersPanel.Visible = true;
                    }
                }
                else
                {
                    noOrdersPanel.Visible = true;
                }

                // Update quotation count
                await UpdateQuotationCount();
            }
            catch (Exception ex)
            {
                noOrdersPanel.Visible = true;
                ShowAlert($"Unable to load orders data. Please check if the API server is running. Error: {ex.Message}", "warning");
            }
        }

        private async Task UpdateQuotationCount()
        {
            try
            {
                int distributorId = Convert.ToInt32(Session["DistributorID"]);
                var response = await ApiHelper.GetAsync<dynamic>($"quotation/pending/{distributorId}");
                
                if (response != null && response.success == true && response.quotations != null)
                {
                    var quotations = response.quotations as List<dynamic>;
                    if (quotations == null && response.quotations is Newtonsoft.Json.Linq.JArray jArray)
                    {
                        var jsonString = jArray.ToString();
                        quotations = Newtonsoft.Json.JsonConvert.DeserializeObject<List<dynamic>>(jsonString);
                    }
                    
                    quotationCount.InnerText = quotations?.Count.ToString() ?? "0";
                }
                else
                {
                    quotationCount.InnerText = "0";
                }
            }
            catch
            {
                quotationCount.InnerText = "0";
            }
        }

        private List<dynamic> FilterOrders(List<dynamic> orders, string filter)
        {
            if (filter == "All")
                return orders;

            var filteredOrders = new List<dynamic>();
            foreach (var order in orders)
            {
                var status = order.GetType().GetProperty("Status").GetValue(order).ToString();
                
                if (filter == "Pending" && status == "Pending")
                    filteredOrders.Add(order);
                else if (filter == "Confirmed" && (status == "Confirmed" || status == "Delivered"))
                    filteredOrders.Add(order);
            }
            
            return filteredOrders;
        }

        protected async void ordersRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var order = e.Item.DataItem;
                var orderItemsRepeater = (Repeater)e.Item.FindControl("orderItemsRepeater");
                
                if (orderItemsRepeater != null && order != null)
                {
                    try
                    {
                        // Get order ID
                        int orderId = Convert.ToInt32(order.GetType().GetProperty("OrderID").GetValue(order));
                        
                        // Get order items
                        var itemsResponse = await ApiHelper.GetAsync<dynamic>($"order/{orderId}/items");
                        
                        if (itemsResponse != null && itemsResponse.success == true && itemsResponse.items != null)
                        {
                            var items = itemsResponse.items as List<dynamic>;
                            if (items == null && itemsResponse.items is Newtonsoft.Json.Linq.JArray jArray)
                            {
                                var jsonString = jArray.ToString();
                                items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<dynamic>>(jsonString);
                            }
                            
                            if (items != null)
                            {
                                orderItemsRepeater.DataSource = items;
                                orderItemsRepeater.DataBind();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't break the page
                        System.Diagnostics.Debug.WriteLine($"Error loading order items: {ex.Message}");
                    }
                }
            }
        }

        protected async void ordersRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int orderId = Convert.ToInt32(e.CommandArgument);
                string command = e.CommandName;

                switch (command)
                {
                    case "Confirm":
                        await UpdateOrderStatus(orderId, "Confirmed");
                        ShowAlert("Order confirmed successfully!", "success");
                        break;
                    case "Cancel":
                        await UpdateOrderStatus(orderId, "Cancelled");
                        ShowAlert("Order cancelled successfully!", "warning");
                        break;
                    case "ViewDetails":
                        // Redirect to order details page or show modal
                        Response.Redirect($"OrderDetails.aspx?orderId={orderId}");
                        return;
                }

                // Reload page to show updated data
                await Task.Delay(1500); // Give user time to see the message
                Response.Redirect(Request.RawUrl);
            }
            catch (Exception ex)
            {
                ShowAlert($"Error updating order: {ex.Message}", "danger");
            }
        }

        private async Task UpdateOrderStatus(int orderId, string status)
        {
            var request = new { OrderID = orderId, Status = status };
            var response = await ApiHelper.PutAsync<dynamic>("order/status", request);
            
            if (response == null || response.success != true)
            {
                throw new Exception("Failed to update order status");
            }
        }

        protected async void pendingTab_Click(object sender, EventArgs e)
        {
            currentFilter = "Pending";
            UpdateTabStyles("pending");
            await LoadOrdersDataAsync();
        }

        protected async void confirmedTab_Click(object sender, EventArgs e)
        {
            currentFilter = "Confirmed";
            UpdateTabStyles("confirmed");
            await LoadOrdersDataAsync();
        }

        protected async void allTab_Click(object sender, EventArgs e)
        {
            currentFilter = "All";
            UpdateTabStyles("all");
            await LoadOrdersDataAsync();
        }

        private void UpdateTabStyles(string activeTab)
        {
            // Reset all tabs
            pendingTab.CssClass = "nav-link";
            confirmedTab.CssClass = "nav-link";
            allTab.CssClass = "nav-link";

            // Set active tab
            switch (activeTab)
            {
                case "pending":
                    pendingTab.CssClass = "nav-link active";
                    break;
                case "confirmed":
                    confirmedTab.CssClass = "nav-link active";
                    break;
                case "all":
                    allTab.CssClass = "nav-link active";
                    break;
            }
        }

        protected void logoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Default.aspx");
        }

        protected string GetStatusColor(string status)
        {
            switch (status.ToLower())
            {
                case "pending":
                    return "warning";
                case "confirmed":
                    return "success";
                case "cancelled":
                    return "danger";
                case "delivered":
                    return "info";
                default:
                    return "secondary";
            }
        }

        protected string GetOrderCardClass(string status)
        {
            switch (status.ToLower())
            {
                case "confirmed":
                case "delivered":
                    return "confirmed";
                case "cancelled":
                    return "cancelled";
                default:
                    return "";
            }
        }

        private void ShowAlert(string message, string type)
        {
            alertMessage.Text = message;
            alertPanel.CssClass = $"alert alert-{type} mb-4";
            alertPanel.Visible = true;
        }
    }
}
