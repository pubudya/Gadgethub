using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace GadgethubClient
{
    public static class ApiHelper
    {
        public static readonly string ApiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
        
        public static string GetImageUrl(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return "https://via.placeholder.com/300x200?text=Product+Image";
            }

            // If it's already a full URL, return as is
            if (imageUrl.StartsWith("http://") || imageUrl.StartsWith("https://"))
            {
                return imageUrl;
            }
            
            // Construct full URL using the API base URL without the /api part
            string baseUrl = ApiBaseUrl.Replace("/api", "");
            return baseUrl + imageUrl;
        }

        public static string GetImageUrlFromObject(object imageUrl)
        {
            string imageUrlString = imageUrl != null ? imageUrl.ToString() : null;
            return GetImageUrl(imageUrlString);
        }

        public static async Task<T> GetAsync<T>(string endpoint)
        {
            try
            {
                var url = string.Format("{0}/{1}", ApiBaseUrl, endpoint);
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Timeout = 10000; // 10 seconds

                using (var response = (HttpWebResponse)await Task.Factory.FromAsync<WebResponse>(request.BeginGetResponse, request.EndGetResponse, null))
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        var content = await reader.ReadToEndAsync();
                        return JsonConvert.DeserializeObject<T>(content);
                    }
                }
            }
            catch (WebException webEx)
            {
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        var errorResponse = reader.ReadToEnd();
                        throw new Exception(string.Format("API GET request failed: {0}. Response: {1}", webEx.Message, errorResponse));
                    }
                }
                else
                {
                    throw new Exception(string.Format("API GET request failed: {0}. URL: {1}", webEx.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("API GET request failed: {0}. URL: {1}", ex.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
            }
        }

        public static async Task<T> PostAsync<T>(string endpoint, object data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var url = string.Format("{0}/{1}", ApiBaseUrl, endpoint);
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Timeout = 10000; // 10 seconds

                var jsonBytes = Encoding.UTF8.GetBytes(json);
                request.ContentLength = jsonBytes.Length;

                using (var requestStream = await Task.Factory.FromAsync<Stream>(request.BeginGetRequestStream, request.EndGetRequestStream, null))
                {
                    await requestStream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
                }

                using (var response = (HttpWebResponse)await Task.Factory.FromAsync<WebResponse>(request.BeginGetResponse, request.EndGetResponse, null))
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        var content = await reader.ReadToEndAsync();
                        return JsonConvert.DeserializeObject<T>(content);
                    }
                }
            }
            catch (WebException webEx)
            {
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        var errorResponse = reader.ReadToEnd();
                        throw new Exception(string.Format("API POST request failed: {0}. Response: {1}", webEx.Message, errorResponse));
                    }
                }
                else
                {
                    throw new Exception(string.Format("API POST request failed: {0}. URL: {1}", webEx.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("API POST request failed: {0}. URL: {1}", ex.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
            }
        }

        public static async Task<T> PutAsync<T>(string endpoint, object data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var url = string.Format("{0}/{1}", ApiBaseUrl, endpoint);
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "PUT";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Timeout = 10000; // 10 seconds

                var jsonBytes = Encoding.UTF8.GetBytes(json);
                request.ContentLength = jsonBytes.Length;

                using (var requestStream = await Task.Factory.FromAsync<Stream>(request.BeginGetRequestStream, request.EndGetRequestStream, null))
                {
                    await requestStream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
                }

                using (var response = (HttpWebResponse)await Task.Factory.FromAsync<WebResponse>(request.BeginGetResponse, request.EndGetResponse, null))
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        var content = await reader.ReadToEndAsync();
                        return JsonConvert.DeserializeObject<T>(content);
                    }
                }
            }
            catch (WebException webEx)
            {
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        var errorResponse = reader.ReadToEnd();
                        throw new Exception(string.Format("API PUT request failed: {0}. Response: {1}", webEx.Message, errorResponse));
                    }
                }
                else
                {
                    throw new Exception(string.Format("API PUT request failed: {0}. URL: {1}", webEx.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("API PUT request failed: {0}. URL: {1}", ex.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
            }
        }

        public static async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                var url = string.Format("{0}/{1}", ApiBaseUrl, endpoint);
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "DELETE";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.Timeout = 10000; // 10 seconds

                using (var response = (HttpWebResponse)await Task.Factory.FromAsync<WebResponse>(request.BeginGetResponse, request.EndGetResponse, null))
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        var content = await reader.ReadToEndAsync();
                        return !string.IsNullOrEmpty(content);
                    }
                }
            }
            catch (WebException webEx)
            {
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        var errorResponse = reader.ReadToEnd();
                        throw new Exception(string.Format("API DELETE request failed: {0}. Response: {1}", webEx.Message, errorResponse));
                    }
                }
                else
                {
                    throw new Exception(string.Format("API DELETE request failed: {0}. URL: {1}", webEx.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("API DELETE request failed: {0}. URL: {1}", ex.Message, string.Format("{0}/{1}", ApiBaseUrl, endpoint)));
            }
        }
    }

    // Data models for API communication
    public class CustomerLoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class CustomerRegistrationRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

    public class DistributorLoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class AddToCartRequest
    {
        public int CustomerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }

    public class QuotationRequest
    {
        public int CustomerID { get; set; }
    }

    public class DistributorQuotationRequest
    {
        public int QuotationID { get; set; }
        public int DistributorID { get; set; }
        public int ProductID { get; set; }
        public decimal Price { get; set; }
        public int Availability { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int DeliveryTime { get; set; }
    }

    public class OrderConfirmationRequest
    {
        public int OrderID { get; set; }
        public string Status { get; set; }
    }

    public class CartItemDto
    {
        public int CartID { get; set; }
        public int CustomerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
        public ProductDto Product { get; set; }
    }

    public class ProductDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal BasePrice { get; set; }
        public string ImageURL { get; set; }
    }
}
