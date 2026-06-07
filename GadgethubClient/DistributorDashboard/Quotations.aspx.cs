using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading.Tasks;

namespace GadgethubClient
{
    public partial class DistributorQuotations : System.Web.UI.Page
    {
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
                
                // Register async task for loading quotations data
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await LoadQuotationsDataAsync();
                }));
            }
        }

        private void LoadDistributorInfo()
        {
            distributorName.Text = Session["DistributorName"]?.ToString() ?? "Distributor";
            currentDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }

        private async Task LoadQuotationsDataAsync()
        {
            try
            {
                int distributorId = Convert.ToInt32(Session["DistributorID"]);
                
                // Get pending quotations for this distributor
                var response = await ApiHelper.GetAsync<dynamic>($"quotation/pending/{distributorId}");

                if (response != null && response.success == true && response.quotations != null)
                {
                    // Better handling of response data
                    var quotations = response.quotations as List<dynamic>;
                    if (quotations == null && response.quotations is Newtonsoft.Json.Linq.JArray jArray)
                    {
                        // Handle JSON response format
                        var jsonString = jArray.ToString();
                        quotations = Newtonsoft.Json.JsonConvert.DeserializeObject<List<dynamic>>(jsonString);
                    }
                    
                    if (quotations != null && quotations.Count > 0)
                    {
                        quotationsRepeater.DataSource = quotations;
                        quotationsRepeater.DataBind();
                        
                        quotationCount.InnerText = quotations.Count.ToString();
                        noQuotationsPanel.Visible = false;
                    }
                    else
                    {
                        noQuotationsPanel.Visible = true;
                        quotationCount.InnerText = "0";
                    }
                }
                else
                {
                    noQuotationsPanel.Visible = true;
                    quotationCount.InnerText = "0";
                }
            }
            catch (Exception ex)
            {
                noQuotationsPanel.Visible = true;
                quotationCount.InnerText = "0";
                ShowAlert($"Unable to load quotations data. Please check if the API server is running. Error: {ex.Message}", "warning");
            }
        }

        protected async void quotationsRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var quotation = e.Item.DataItem;
                var productsRepeater = (Repeater)e.Item.FindControl("productsRepeater");
                
                if (productsRepeater != null && quotation != null)
                {
                    try
                    {
                        // Get quotation ID
                        int quotationId = Convert.ToInt32(quotation.GetType().GetProperty("QuotationID").GetValue(quotation));
                        
                        // Get quotation items
                        var itemsResponse = await ApiHelper.GetAsync<dynamic>($"quotation/items/{quotationId}");
                        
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
                                productsRepeater.DataSource = items;
                                productsRepeater.DataBind();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't break the page
                        System.Diagnostics.Debug.WriteLine($"Error loading quotation items: {ex.Message}");
                    }
                }
            }
        }

        protected async void submitQuotationBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var button = (Button)sender;
                int quotationId = Convert.ToInt32(button.CommandArgument);
                int distributorId = Convert.ToInt32(Session["DistributorID"]);

                // Find the repeater item containing this button
                var repeaterItem = (RepeaterItem)button.NamingContainer;
                var productsRepeater = (Repeater)repeaterItem.FindControl("productsRepeater");

                if (productsRepeater != null)
                {
                    bool allSubmitted = true;
                    var submissions = new List<object>();

                    foreach (RepeaterItem productItem in productsRepeater.Items)
                    {
                        var priceInput = (TextBox)productItem.FindControl("priceInput");
                        var availabilityInput = (TextBox)productItem.FindControl("availabilityInput");
                        var deliveryTimeInput = (TextBox)productItem.FindControl("deliveryTimeInput");
                        var deliveryDateInput = (TextBox)productItem.FindControl("deliveryDateInput");
                        var productIDHidden = (HiddenField)productItem.FindControl("productIDHidden");

                        if (priceInput != null && availabilityInput != null && deliveryTimeInput != null && 
                            deliveryDateInput != null && productIDHidden != null)
                        {
                            // Validate inputs
                            if (string.IsNullOrEmpty(priceInput.Text) || 
                                string.IsNullOrEmpty(availabilityInput.Text) || 
                                string.IsNullOrEmpty(deliveryTimeInput.Text) || 
                                string.IsNullOrEmpty(deliveryDateInput.Text))
                            {
                                allSubmitted = false;
                                ShowAlert("Please fill in all fields for all products before submitting.", "warning");
                                break;
                            }

                            var submission = new
                            {
                                QuotationID = quotationId,
                                DistributorID = distributorId,
                                ProductID = Convert.ToInt32(productIDHidden.Value),
                                Price = Convert.ToDecimal(priceInput.Text),
                                Availability = Convert.ToInt32(availabilityInput.Text),
                                DeliveryDate = Convert.ToDateTime(deliveryDateInput.Text),
                                DeliveryTime = Convert.ToInt32(deliveryTimeInput.Text)
                            };

                            submissions.Add(submission);
                        }
                    }

                    if (allSubmitted && submissions.Count > 0)
                    {
                        // Submit each product quotation
                        bool success = true;
                        foreach (var submission in submissions)
                        {
                            var response = await ApiHelper.PostAsync<dynamic>("quotation/distributor/submit", submission);
                            if (response == null || response.success != true)
                            {
                                success = false;
                                break;
                            }
                        }

                        if (success)
                        {
                            ShowAlert("Quotation submitted successfully! Thank you for your response.", "success");
                            // Reload the page to refresh data
                            await Task.Delay(2000); // Give user time to see the message
                            Response.Redirect(Request.RawUrl);
                        }
                        else
                        {
                            ShowAlert("Failed to submit quotation. Please try again.", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert($"Error submitting quotation: {ex.Message}", "danger");
            }
        }

        protected void productsRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // Handle any product-specific commands if needed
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
    }
}
