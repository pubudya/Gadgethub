using GadgetHubAPI.Data;
using GadgetHubAPI.Models;
using System.Data;

namespace GadgetHubAPI.Services
{
    public class NotificationService
    {
        private readonly DatabaseService _databaseService;

        public NotificationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<bool> CreateNotificationAsync(CreateNotificationRequest request)
        {
            var query = @"
                INSERT INTO Notifications (CustomerID, DistributorID, Title, Message, Type, IsRead, CreatedDate)
                VALUES (@CustomerID, @DistributorID, @Title, @Message, @Type, 0, GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@CustomerID", request.CustomerID ?? (object)DBNull.Value },
                { "@DistributorID", request.DistributorID ?? (object)DBNull.Value },
                { "@Title", request.Title },
                { "@Message", request.Message },
                { "@Type", request.Type }
            };

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }

        public async Task<List<NotificationSummary>> GetCustomerNotificationsAsync(int customerID)
        {
            var query = @"
                SELECT NotificationID, Title, Message, Type, IsRead, CreatedDate
                FROM Notifications
                WHERE CustomerID = @CustomerID
                ORDER BY CreatedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@CustomerID", customerID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var notifications = new List<NotificationSummary>();

            foreach (DataRow row in result.Rows)
            {
                notifications.Add(new NotificationSummary
                {
                    NotificationID = Convert.ToInt32(row["NotificationID"]),
                    Title = row["Title"].ToString()!,
                    Message = row["Message"].ToString()!,
                    Type = row["Type"].ToString()!,
                    IsRead = Convert.ToBoolean(row["IsRead"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }

            return notifications;
        }

        public async Task<List<NotificationSummary>> GetDistributorNotificationsAsync(int distributorID)
        {
            var query = @"
                SELECT NotificationID, Title, Message, Type, IsRead, CreatedDate
                FROM Notifications
                WHERE DistributorID = @DistributorID
                ORDER BY CreatedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var notifications = new List<NotificationSummary>();

            foreach (DataRow row in result.Rows)
            {
                notifications.Add(new NotificationSummary
                {
                    NotificationID = Convert.ToInt32(row["NotificationID"]),
                    Title = row["Title"].ToString()!,
                    Message = row["Message"].ToString()!,
                    Type = row["Type"].ToString()!,
                    IsRead = Convert.ToBoolean(row["IsRead"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }

            return notifications;
        }

        public async Task<bool> MarkNotificationAsReadAsync(int notificationID)
        {
            var query = "UPDATE Notifications SET IsRead = 1 WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
            {
                { "@NotificationID", notificationID }
            };

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }

        public async Task<bool> MarkAllNotificationsAsReadAsync(int? customerID = null, int? distributorID = null)
        {
            var query = "UPDATE Notifications SET IsRead = 1 WHERE 1=1";
            var parameters = new Dictionary<string, object>();

            if (customerID.HasValue)
            {
                query += " AND CustomerID = @CustomerID";
                parameters.Add("@CustomerID", customerID.Value);
            }

            if (distributorID.HasValue)
            {
                query += " AND DistributorID = @DistributorID";
                parameters.Add("@DistributorID", distributorID.Value);
            }

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }

        public async Task<int> GetUnreadNotificationCountAsync(int? customerID = null, int? distributorID = null)
        {
            var query = "SELECT COUNT(*) FROM Notifications WHERE IsRead = 0";
            var parameters = new Dictionary<string, object>();

            if (customerID.HasValue)
            {
                query += " AND CustomerID = @CustomerID";
                parameters.Add("@CustomerID", customerID.Value);
            }

            if (distributorID.HasValue)
            {
                query += " AND DistributorID = @DistributorID";
                parameters.Add("@DistributorID", distributorID.Value);
            }

            var result = await _databaseService.ExecuteScalarAsync(query, parameters);
            return Convert.ToInt32(result);
        }

        public async Task<bool> DeleteNotificationAsync(int notificationID)
        {
            var query = "DELETE FROM Notifications WHERE NotificationID = @NotificationID";
            var parameters = new Dictionary<string, object>
            {
                { "@NotificationID", notificationID }
            };

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }

        public async Task<List<NotificationSummary>> GetUnreadCustomerNotificationsAsync(int customerID)
        {
            var query = @"
                SELECT NotificationID, Title, Message, Type, IsRead, CreatedDate
                FROM Notifications
                WHERE CustomerID = @CustomerID AND IsRead = 0
                ORDER BY CreatedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@CustomerID", customerID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var notifications = new List<NotificationSummary>();

            foreach (DataRow row in result.Rows)
            {
                notifications.Add(new NotificationSummary
                {
                    NotificationID = Convert.ToInt32(row["NotificationID"]),
                    Title = row["Title"].ToString()!,
                    Message = row["Message"].ToString()!,
                    Type = row["Type"].ToString()!,
                    IsRead = Convert.ToBoolean(row["IsRead"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }

            return notifications;
        }

        public async Task<List<NotificationSummary>> GetUnreadDistributorNotificationsAsync(int distributorID)
        {
            var query = @"
                SELECT NotificationID, Title, Message, Type, IsRead, CreatedDate
                FROM Notifications
                WHERE DistributorID = @DistributorID AND IsRead = 0
                ORDER BY CreatedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var notifications = new List<NotificationSummary>();

            foreach (DataRow row in result.Rows)
            {
                notifications.Add(new NotificationSummary
                {
                    NotificationID = Convert.ToInt32(row["NotificationID"]),
                    Title = row["Title"].ToString()!,
                    Message = row["Message"].ToString()!,
                    Type = row["Type"].ToString()!,
                    IsRead = Convert.ToBoolean(row["IsRead"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                });
            }

            return notifications;
        }

        public async Task<bool> MarkAsReadAsync(int notificationID)
        {
            return await MarkNotificationAsReadAsync(notificationID);
        }
    }
} 