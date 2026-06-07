using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Linq;

namespace GadgethubClient
{
    public partial class CustomerCart : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["CustomerID"] == null)
                {
                    Response.Redirect("~/Login/Default.aspx");
                    return;
                }

                LoadCustomerInfo();
                
                // Initialize cart state
                emptyCartPanel.Visible = false;
                cartSummaryPanel.Visible = false;
                
                // Load cart data directly
                await LoadCartDataAsync();
            }
        }

        private void LoadCustomerInfo()
        {
            customerName.Text = Session["CustomerName"]?.ToString() ?? "Customer";
            currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }

        private async Task LoadCartDataAsync()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                // Get cart items from API - use proper typing
                var response = await ApiHelper.GetAsync<List<CartItemDto>>($"cart/{customerId}");

                if (response != null && response.Count > 0)
                {
                    // Hide empty cart panel FIRST
                    emptyCartPanel.Visible = false;
                    
                    // Bind data directly
                    cartRepeater.DataSource = response;
                    cartRepeater.DataBind();
                    
                    itemCount.Text = response.Count.ToString();
                    cartSummaryPanel.Visible = true;
                    
                    // Ensure the repeater is visible
                    cartRepeater.Visible = true;
                    
                    // Calculate totals safely
                    decimal subtotal = 0;
                    int totalItems = 0;
                    
                    foreach (var item in response)
                    {
                        if (item?.Product?.BasePrice != null && item.Quantity > 0)
                        {
                            decimal price = item.Product.BasePrice;
                            int quantity = item.Quantity;
                            subtotal += price * quantity;
                            totalItems += quantity;
                        }
                    }
                    
                    this.subtotal.Text = subtotal.ToString("F2");
                    this.totalItems.Text = totalItems.ToString();
                    total.Text = subtotal.ToString("F2");
                    
                    // Update navigation cart count
                    cartCount.InnerText = totalItems.ToString();
                }
                else
                {
                    ShowEmptyCart();
                }

                // Update notification counts
                UpdateNotificationCounts();
            }
            catch (Exception ex)
            {
                // Show empty cart if API is unavailable
                ShowEmptyCart();
                ShowAlert($"Unable to load cart data. Please check if the API server is running. Error: {ex.Message}", "warning");
            }
        }

        private void ShowEmptyCart()
        {
            cartSummaryPanel.Visible = false;
            emptyCartPanel.Visible = true;
            cartRepeater.Visible = false;
            itemCount.Text = "0";
            cartCount.InnerText = "0";
            
            // Clear totals
            this.subtotal.Text = "0.00";
            this.totalItems.Text = "0";
            total.Text = "0.00";
            
            // Clear repeater data source
            cartRepeater.DataSource = null;
            cartRepeater.DataBind();
        }

        private async void UpdateNotificationCounts()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);

                // Get unread notifications count
                var notificationResponse = await ApiHelper.GetAsync<dynamic>($"notification/customer/{customerId}/unread");
                List<dynamic> notificationsList = new List<dynamic>();
                
                if (notificationResponse != null && notificationResponse.notifications is List<dynamic>)
                {
                    notificationsList = (List<dynamic>)notificationResponse.notifications;
                }
                
                notificationCount.InnerText = notificationsList.Count.ToString();
            }
            catch
            {
                // Ignore errors for notification counts
            }
        }

        protected async void cartRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            try
            {
                int cartId = Convert.ToInt32(e.CommandArgument);

                switch (e.CommandName)
                {
                    case "IncreaseQuantity":
                        await UpdateCartItemQuantityAsync(cartId, 1);
                        break;
                    case "DecreaseQuantity":
                        await UpdateCartItemQuantityAsync(cartId, -1);
                        break;
                    case "RemoveItem":
                        await RemoveCartItemAsync(cartId);
                        break;
                }
                
                // Reload cart data after any operation
                await LoadCartDataAsync();
            }
            catch (Exception ex)
            {
                ShowAlert($"Error updating cart: {ex.Message}", "danger");
            }
        }

        private async Task UpdateCartItemQuantityAsync(int cartId, int change)
        {
            try
            {
                // Get current cart to find the item
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                var cartItems = await ApiHelper.GetAsync<List<CartItemDto>>($"cart/{customerId}");

                if (cartItems != null)
                {
                    var cartItem = cartItems.FirstOrDefault(item => item.CartID == cartId);
                    if (cartItem != null)
                    {
                        int newQuantity = cartItem.Quantity + change;

                        if (newQuantity > 0)
                        {
                            // Update quantity
                            var updateRequest = new { CartID = cartId, Quantity = newQuantity };
                            await ApiHelper.PutAsync<dynamic>("cart/update", updateRequest);
                            ShowAlert("Cart updated successfully", "success");
                        }
                        else
                        {
                            // Remove item if quantity becomes 0 or less
                            await RemoveCartItemAsync(cartId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert($"Error updating quantity: {ex.Message}", "danger");
            }
        }

        private async Task RemoveCartItemAsync(int cartId)
        {
            try
            {
                // Remove item by setting quantity to 0
                var updateRequest = new { CartID = cartId, Quantity = 0 };
                await ApiHelper.PutAsync<dynamic>("cart/update", updateRequest);
                ShowAlert("Item removed from cart", "success");
            }
            catch (Exception ex)
            {
                ShowAlert($"Error removing item: {ex.Message}", "danger");
            }
        }

        protected async void requestQuotationsBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                // Create quotation from cart
                var response = await ApiHelper.PostAsync<dynamic>("quotation/create-from-cart", customerId);

                if (response != null && response.success == true)
                {
                    ShowAlert("Quotation request submitted successfully! Distributors will respond with their best offers.", "success");
                    // Redirect to orders page to view quotations
                    Response.Redirect("MyOrders.aspx");
                }
                else
                {
                    ShowAlert("Failed to create quotation request", "danger");
                }
            }
            catch (Exception ex)
            {
                ShowAlert($"Error creating quotation: {ex.Message}", "danger");
            }
        }

        protected async void clearCartBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                // Use the API clear cart endpoint
                await ApiHelper.DeleteAsync($"cart/clear/{customerId}");

                ShowAlert("Cart cleared successfully", "success");
                // Reload cart data
                await LoadCartDataAsync();
            }
            catch (Exception ex)
            {
                ShowAlert($"Error clearing cart: {ex.Message}", "danger");
            }
        }

        protected void continueShoppingBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("Products.aspx");
        }

        protected void logoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Default.aspx");
        }

        private void ShowAlert(string message, string type)
        {
            alertMessage.Text = message;
            alertPanel.CssClass = $"alert alert-{type} mb-4";
            alertPanel.Visible = true;
        }

        protected decimal GetSafeTotal(object basePrice, object quantity)
        {
            try
            {
                if (basePrice != null && quantity != null)
                {
                    decimal price = Convert.ToDecimal(basePrice);
                    int qty = Convert.ToInt32(quantity);
                    return price * qty;
                }
            }
            catch
            {
                // Return 0 if there's any error in conversion
            }
            return 0;
        }
    }
} 