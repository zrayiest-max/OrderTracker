using Microsoft.Data.Sqlite;
using OrderTracker.Data;
using OrderTracker.Models;

namespace OrderTracker.Services
{
    public class ActivityLogService
    {
        public List<ActivityLog> GetActivityLogsByOrderId(int orderId)
        {
            var logs = new List<ActivityLog>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Id,
                    OrderId,
                    Description,
                    LogType,
                    OccurredAt,
                    CreatedAt
                FROM ActivityLogs
                WHERE OrderId = @OrderId
                ORDER BY OccurredAt DESC, Id DESC;
            ";

            command.Parameters.AddWithValue("@OrderId", orderId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                logs.Add(new ActivityLog
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Description = reader.GetString(2),
                    LogType = reader.GetString(3),
                    OccurredAt = DateTime.Parse(reader.GetString(4)),
                    CreatedAt = DateTime.Parse(reader.GetString(5))
                });
            }

            return logs;
        }

        public void AddManualNote(int orderId, string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new Exception("Catatan tidak boleh kosong.");

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string now = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

                using var command = connection.CreateCommand();
                command.Transaction = transaction;

                command.CommandText = @"
            INSERT INTO ActivityLogs
            (
                OrderId,
                Description,
                LogType,
                OccurredAt,
                CreatedAt
            )
            VALUES
            (
                @OrderId,
                @Description,
                'Automatic',
                @OccurredAt,
                @CreatedAt
            );
        ";

                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@Description", description.Trim());
                command.Parameters.AddWithValue("@OccurredAt", now);
                command.Parameters.AddWithValue("@CreatedAt", now);

                command.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

    }
}
