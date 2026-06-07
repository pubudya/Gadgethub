using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Web.UI.HtmlControls;
using System.Linq;
using Newtonsoft.Json;

namespace GadgethubClient
{
    public partial class Products : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if user is logged in
                if (Session["CustomerID"] == null || Session["UserType"]?.ToString() != "Customer")
                {
                    // Show login required panel
                    loginRequiredPanel.Visible = true;
                    productsPanel.Visible = false;
                    
                    // Check if redirected from home page with requireLogin parameter
                    if (Request.QueryString["requireLogin"] == "true")
                    {
                        // Show a message that login is required
                        ShowError("Please login to view and purchase products.");
                    }
                    return;
                }

                // User is logged in, show products
                loginRequiredPanel.Visible = false;
                productsPanel.Visible = true;
                
                // Load customer info
                LoadCustomerInfo();
                
                // Register the async task for loading products
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadProducts();
                }));
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Show debug info if available
            if (ViewState["DebugInfo"] != null)
            {
                string debugInfo = ViewState["DebugInfo"].ToString();
                string debugScript = $"console.log('DEBUG: {debugInfo}'); alert('DEBUG: {debugInfo}');";
                ClientScript.RegisterStartupScript(this.GetType(), "Debug", debugScript, true);
                ViewState["DebugInfo"] = null;
            }
            
            // Update cart count if it was updated
            if (ViewState["UpdatedCartCount"] != null)
            {
                int count = (int)ViewState["UpdatedCartCount"];
                cartCount.InnerText = count.ToString();
                
                // Update the JavaScript cart count display
                string countScript = $"updateCartCount({count});";
                ClientScript.RegisterStartupScript(this.GetType(), "UpdateCartCount", countScript, true);
                
                ViewState["UpdatedCartCount"] = null;
            }
            
            // Handle cart add results after async operations complete
            if (ViewState["CartAddSuccess"] != null && (bool)ViewState["CartAddSuccess"])
            {
                string productName = ViewState["SuccessProductName"]?.ToString() ?? "Product";
                int quantity = ViewState["SuccessQuantity"] != null ? (int)ViewState["SuccessQuantity"] : 1;
                ShowSuccessWithProductInfo(productName, quantity);
                
                // Clear the ViewState
                ViewState["CartAddSuccess"] = null;
                ViewState["SuccessProductName"] = null;
                ViewState["SuccessQuantity"] = null;
            }
            else if (ViewState["CartAddError"] != null)
            {
                string errorMessage = ViewState["CartAddError"].ToString();
                ShowError(errorMessage);
                
                // Clear the ViewState
                ViewState["CartAddError"] = null;
            }
        }

        private async Task LoadProducts()
        {
            try
            {
                var products = await ApiHelper.GetAsync<dynamic>("products");
                
                if (products != null)
                {
                    // Bind products to repeater
                    productsRepeater.DataSource = products;
                    productsRepeater.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load products: {0}", ex.Message));
            }
        }

        protected void searchBtn_Click(object sender, EventArgs e)
        {
            // Implement search functionality
            string searchTerm = searchBox.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                // Filter products based on search term
                // You can implement this by calling the API with search parameters
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadProductsWithSearch(searchTerm);
                }));
            }
            else
            {
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadProducts();
                }));
            }
        }

        protected void categoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Implement category filter
            string selectedCategory = categoryFilter.SelectedValue;
            if (!string.IsNullOrEmpty(selectedCategory))
            {
                // Filter products based on category
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadProductsWithCategory(selectedCategory);
                }));
            }
            else
            {
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadProducts();
                }));
            }
        }

        private async Task LoadProductsWithSearch(string searchTerm)
        {
            try
            {
                var products = await ApiHelper.GetAsync<dynamic>(string.Format("products/search?query={0}", searchTerm));
                
                if (products != null)
                {
                    productsRepeater.DataSource = products;
                    productsRepeater.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load products: {0}", ex.Message));
            }
        }

        private async Task LoadProductsWithCategory(string category)
        {
            try
            {
                var products = await ApiHelper.GetAsync<dynamic>(string.Format("products/category/{0}", category));
                
                if (products != null)
                {
                    productsRepeater.DataSource = products;
                    productsRepeater.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError(string.Format("Failed to load products: {0}", ex.Message));
            }
        }

        protected void logoutBtn_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("~/Login/Default.aspx");
        }

        protected void btnGoToLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login/Default.aspx");
        }

        protected void btnGoToRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login/Register.aspx");
        }

        protected void testBtn_Click(object sender, EventArgs e)
        {
            ViewState["DebugInfo"] = "Test button clicked - postback is working!";
        }

        protected void productsRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // Debug: Always show when this method is called
            ViewState["DebugInfo"] = $"ItemCommand triggered! CommandName: {e.CommandName}";
            
            if (e.CommandName == "AddToCart")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                TextBox quantityBox = (TextBox)e.Item.FindControl("quantityBox");
                int quantity = 1;
                if (quantityBox != null && !string.IsNullOrEmpty(quantityBox.Text))
                {
                    int.TryParse(quantityBox.Text, out quantity);
                }
                
                // Store values in ViewState for the async operation
                ViewState["LastProductId"] = productId;
                ViewState["LastQuantity"] = quantity;
                
                // Update debug info
                ViewState["DebugInfo"] = $"AddToCart command received! ProductID: {productId}, Quantity: {quantity}";
                
                Page.RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await AddToCart(productId, quantity);
                }));
            }
        }

        private async Task AddToCart(int productId, int quantity)
        {
            try
            {
                // Debug: Method called
                ViewState["DebugInfo"] = $"AddToCart method called! ProductID: {productId}, Quantity: {quantity}";
                
                // Check if customer is logged in
                if (Session["CustomerID"] == null)
                {
                    ViewState["CartAddError"] = "Please log in to add products to cart.";
                    return;
                }
                
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                if (customerId <= 0)
                {
                    ViewState["CartAddError"] = "Invalid customer session. Please log in again.";
                    return;
                }

                // Debug logging
                ViewState["DebugInfo"] = $"Processing: ProductID: {productId}, Quantity: {quantity}, CustomerID: {customerId}";

                var request = new GadgethubClient.AddToCartRequest
                {
                    CustomerID = customerId,
                    ProductID = productId,
                    Quantity = quantity
                };

                var response = await ApiHelper.PostAsync<dynamic>("cart/add", request);
                
                if (response != null)
                {
                    // Check if response indicates success
                    bool isSuccess = true;
                    string productName = "Product";
                    
                    try
                    {
                        isSuccess = response.success == true || response.Success == true;
                        if (response.productName != null)
                        {
                            productName = response.productName.ToString();
                        }
                    }
                    catch
                    {
                        // If response doesn't have success property but exists, assume success
                        isSuccess = true;
                    }
                    
                    if (isSuccess)
                    {
                        // Store success state for Page_PreRender
                        ViewState["CartAddSuccess"] = true;
                        ViewState["SuccessProductName"] = productName;
                        ViewState["SuccessQuantity"] = quantity;
                        
                        // Update cart count
                        await UpdateCartCount();
                    }
                    else
                    {
                        ViewState["CartAddError"] = "Failed to add product to cart.";
                    }
                }
                else
                {
                    ViewState["CartAddError"] = "Failed to add product to cart - no response from server.";
                }
            }
            catch (Exception ex)
            {
                ViewState["CartAddError"] = $"Failed to add to cart: {ex.Message}";
            }
        }

        private async Task<string> GetProductName(int productId)
        {
            try
            {
                var products = await ApiHelper.GetAsync<dynamic>("products");
                if (products is List<dynamic> productList)
                {
                    var product = productList.FirstOrDefault(p => Convert.ToInt32(p.ProductID) == productId);
                    return product?.ProductName?.ToString() ?? "Product";
                }
                return "Product";
            }
            catch
            {
                return "Product";
            }
        }

        private void ShowSuccessWithProductInfo(string productName, int quantity)
        {
            // Clean product name for safe display
            string cleanProductName = productName.Replace("'", "").Replace("\"", "").Replace("\\", "").Replace("\n", "").Replace("\r", "");
            if (string.IsNullOrEmpty(cleanProductName)) cleanProductName = "Product";
            
            string toastMessage = $"✅ {cleanProductName} (Qty: {quantity}) added to cart!";
            
            string script = $@"
                resetAllAddToCartButtons();
                showSuccessToast('{toastMessage.Replace("'", "\\'")}');
                console.log('Cart success: {cleanProductName} added');
            ";
            
            ClientScript.RegisterStartupScript(this.GetType(), "CartSuccess_" + DateTime.Now.Ticks, script, true);
        }

        private void ShowSuccess(string message)
        {
            // Show success modal
            string script = "showSuccessModal();";
            ScriptManager.RegisterStartupScript(this, GetType(), "Success", script, true);
        }

        private void ShowError(string message)
        {
            // Show error message using JavaScript and reset button state
            string cleanMessage = message.Replace("'", "\\'").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "");
            
            string script = $@"
                // Reset all add to cart buttons first
                resetAllAddToCartButtons();
                
                // Show error message
                console.log('Cart error: {cleanMessage}');
                alert('ERROR: {cleanMessage}');
            ";
            ClientScript.RegisterStartupScript(this.GetType(), "Error_" + DateTime.Now.Ticks, script, true);
        }

        private void LoadCustomerInfo()
        {
            customerName.Text = Session["CustomerName"]?.ToString() ?? "Customer";
            
            // Update cart count
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                await UpdateCartCount();
            }));
        }

        private async Task UpdateCartCount()
        {
            try
            {
                int customerId = Convert.ToInt32(Session["CustomerID"]);
                
                // Use the dedicated cart count API endpoint
                var countResponse = await ApiHelper.GetAsync<dynamic>($"cart/count/{customerId}");
                int count = 0;
                
                if (countResponse != null && countResponse.count != null)
                {
                    count = Convert.ToInt32(countResponse.count);
                }
                else
                {
                    // Fallback to getting all cart items and counting
                    var cartItems = await ApiHelper.GetAsync<dynamic>($"cart/{customerId}");
                    if (cartItems is List<dynamic> items)
                    {
                        count = items.Count;
                    }
                }
                
                // Store cart count for UI update in PreRender
                ViewState["UpdatedCartCount"] = count;
            }
            catch (Exception ex)
            {
                // If error, set count to 0
                ViewState["UpdatedCartCount"] = 0;
            }
        }

    }
}