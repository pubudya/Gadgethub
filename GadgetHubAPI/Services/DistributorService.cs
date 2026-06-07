using GadgetHubAPI.Data;
using GadgetHubAPI.Models;
using System.Data;

namespace GadgetHubAPI.Services
{
    public class DistributorService
    {
        private readonly DatabaseService _databaseService;

        public DistributorService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<Distributor?> AuthenticateDistributorAsync(DistributorLoginRequest request)
        {
            var query = @"
                SELECT DistributorID, DistributorName, Email, Phone, Address, ContactPerson, CreatedDate, IsActive
                FROM Distributors 
                WHERE Email = @Email AND Password = @Password AND IsActive = 1";

            var parameters = new Dictionary<string, object>
            {
                { "@Email", request.Email },
                { "@Password", request.Password }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                return new Distributor
                {
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    DistributorName = row["DistributorName"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Phone = row["Phone"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    ContactPerson = row["ContactPerson"]?.ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };
            }

            return null;
        }

        public async Task<Distributor?> GetDistributorByIdAsync(int distributorID)
        {
            var query = @"
                SELECT DistributorID, DistributorName, Email, Phone, Address, ContactPerson, CreatedDate, IsActive
                FROM Distributors 
                WHERE DistributorID = @DistributorID AND IsActive = 1";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                return new Distributor
                {
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    DistributorName = row["DistributorName"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Phone = row["Phone"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    ContactPerson = row["ContactPerson"]?.ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };
            }

            return null;
        }

        public async Task<List<Distributor>> GetAllDistributorsAsync()
        {
            var query = @"
                SELECT DistributorID, DistributorName, Email, Phone, Address, ContactPerson, CreatedDate, IsActive
                FROM Distributors 
                WHERE IsActive = 1
                ORDER BY DistributorName";

            var result = await _databaseService.ExecuteQueryAsync(query);
            var distributors = new List<Distributor>();

            foreach (DataRow row in result.Rows)
            {
                distributors.Add(new Distributor
                {
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    DistributorName = row["DistributorName"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Phone = row["Phone"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    ContactPerson = row["ContactPerson"]?.ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }

            return distributors;
        }

        public async Task<List<Quotation>> GetPendingQuotationsForDistributorAsync(int distributorID)
        {
            var query = @"
                SELECT DISTINCT q.QuotationID, q.CustomerID, q.QuotationDate, q.Status, q.TotalAmount,
                       c.FirstName + ' ' + c.LastName as CustomerName, c.Email as CustomerEmail
                FROM Quotations q
                INNER JOIN Customers c ON q.CustomerID = c.CustomerID
                WHERE q.Status = 'Pending'
                AND q.QuotationID NOT IN (
                    SELECT DISTINCT QuotationID 
                    FROM DistributorQuotations 
                    WHERE DistributorID = @DistributorID
                )
                ORDER BY q.QuotationDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var quotations = new List<Quotation>();

            foreach (DataRow row in result.Rows)
            {
                quotations.Add(new Quotation
                {
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    QuotationDate = Convert.ToDateTime(row["QuotationDate"]),
                    Status = row["Status"].ToString()!,
                    TotalAmount = row["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAmount"]) : null,
                    Customer = new Customer
                    {
                        CustomerID = Convert.ToInt32(row["CustomerID"]),
                        FirstName = row["CustomerName"].ToString()!.Split(' ')[0],
                        LastName = row["CustomerName"].ToString()!.Split(' ').Length > 1 ? row["CustomerName"].ToString()!.Split(' ')[1] : "",
                        Email = row["CustomerEmail"].ToString()!
                    }
                });
            }

            return quotations;
        }

        public async Task<List<DistributorQuotation>> GetDistributorQuotationsAsync(int distributorID)
        {
            var query = @"
                SELECT dq.DistributorQuotationID, dq.QuotationID, dq.DistributorID, dq.ProductID,
                       dq.Price, dq.Availability, dq.DeliveryDate, dq.DeliveryTime, dq.Status, dq.SubmittedDate,
                       p.ProductName, p.Description,
                       c.FirstName + ' ' + c.LastName as CustomerName
                FROM DistributorQuotations dq
                INNER JOIN Products p ON dq.ProductID = p.ProductID
                INNER JOIN Quotations q ON dq.QuotationID = q.QuotationID
                INNER JOIN Customers c ON q.CustomerID = c.CustomerID
                WHERE dq.DistributorID = @DistributorID
                ORDER BY dq.SubmittedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var quotations = new List<DistributorQuotation>();

            foreach (DataRow row in result.Rows)
            {
                quotations.Add(new DistributorQuotation
                {
                    DistributorQuotationID = Convert.ToInt32(row["DistributorQuotationID"]),
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Price = Convert.ToDecimal(row["Price"]),
                    Availability = Convert.ToInt32(row["Availability"]),
                    DeliveryDate = Convert.ToDateTime(row["DeliveryDate"]),
                    DeliveryTime = Convert.ToInt32(row["DeliveryTime"]),
                    Status = row["Status"].ToString()!,
                    SubmittedDate = row["SubmittedDate"] != DBNull.Value ? Convert.ToDateTime(row["SubmittedDate"]) : null,
                    Product = new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString()!,
                        Description = row["Description"]?.ToString()
                    }
                });
            }

            return quotations;
        }

        public async Task<List<DistributorQuotation>> GetSelectedQuotationsAsync(int distributorID)
        {
            var query = @"
                SELECT dq.DistributorQuotationID, dq.QuotationID, dq.DistributorID, dq.ProductID,
                       dq.Price, dq.Availability, dq.DeliveryDate, dq.DeliveryTime, dq.Status, dq.SubmittedDate,
                       p.ProductName, p.Description,
                       c.FirstName + ' ' + c.LastName as CustomerName, c.Email as CustomerEmail
                FROM DistributorQuotations dq
                INNER JOIN Products p ON dq.ProductID = p.ProductID
                INNER JOIN Quotations q ON dq.QuotationID = q.QuotationID
                INNER JOIN Customers c ON q.CustomerID = c.CustomerID
                WHERE dq.DistributorID = @DistributorID AND dq.Status = 'Selected'
                ORDER BY dq.SubmittedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var quotations = new List<DistributorQuotation>();

            foreach (DataRow row in result.Rows)
            {
                quotations.Add(new DistributorQuotation
                {
                    DistributorQuotationID = Convert.ToInt32(row["DistributorQuotationID"]),
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Price = Convert.ToDecimal(row["Price"]),
                    Availability = Convert.ToInt32(row["Availability"]),
                    DeliveryDate = Convert.ToDateTime(row["DeliveryDate"]),
                    DeliveryTime = Convert.ToInt32(row["DeliveryTime"]),
                    Status = row["Status"].ToString()!,
                    SubmittedDate = row["SubmittedDate"] != DBNull.Value ? Convert.ToDateTime(row["SubmittedDate"]) : null,
                    Product = new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString()!,
                        Description = row["Description"]?.ToString()
                    }
                });
            }

            return quotations;
        }
    }
} 