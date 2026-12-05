
using Microsoft.Data.Sqlite;
using OrderTracker.Data;

namespace OrderTracker.Services
{
    public class OrderNumberService
    {
        // Hanya membaca nomor berikutnya, tidak mengubah sequence.
        public string GenerateNextOrderNumber(DateTime orderDate)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            string dateKey = orderDate.ToString("yyyy-MM-dd");

            int lastNumber = 0;

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT LastNumber
                FROM OrderNumberSequences
                WHERE DateKey = @DateKey;
            ";

            command.Parameters.AddWithValue("@DateKey", dateKey);

            object? result = command.ExecuteScalar();

            if (result != null && result != DBNull.Value)
                lastNumber = Convert.ToInt32(result);

            if (lastNumber >= 999)
                throw new Exception(
                    "Nomor pesanan untuk tanggal tersebut sudah mencapai batas 999.");

            int nextNumber = lastNumber + 1;

            return $"ORD-{orderDate:yyyyMMdd}-{nextNumber:000}";
        }

        // Mengalokasikan nomor di dalam transaksi penyimpanan Order.
        public string AllocateNextOrderNumber(
            SqliteConnection connection,
            SqliteTransaction transaction,
            DateTime orderDate)
        {
            string dateKey = orderDate.ToString("yyyy-MM-dd");

            string now = DateTime.Now.ToString(
                "yyyy-MM-dd HH:mm:ss");

            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO OrderNumberSequences
                    (
                        DateKey,
                        LastNumber,
                        CreatedAt,
                        UpdatedAt
                    )
                    VALUES
                    (
                        @DateKey,
                        1,
                        @CreatedAt,
                        @UpdatedAt
                    )
                    ON CONFLICT(DateKey)
                    DO UPDATE SET
                        LastNumber = LastNumber + 1,
                        UpdatedAt = @UpdatedAt
                    WHERE LastNumber < 999;
                ";

                command.Parameters.AddWithValue("@DateKey", dateKey);
                command.Parameters.AddWithValue("@CreatedAt", now);
                command.Parameters.AddWithValue("@UpdatedAt", now);

                int affectedRows = command.ExecuteNonQuery();

                if (affectedRows == 0)
                {
                    throw new Exception(
                        "Nomor pesanan untuk tanggal tersebut sudah mencapai batas 999.");
                }
            }

            using var readCommand = connection.CreateCommand();
            readCommand.Transaction = transaction;

            readCommand.CommandText = @"
                SELECT LastNumber
                FROM OrderNumberSequences
                WHERE DateKey = @DateKey;
            ";

            readCommand.Parameters.AddWithValue("@DateKey", dateKey);

            int lastNumber = Convert.ToInt32(
                readCommand.ExecuteScalar());

            return $"ORD-{orderDate:yyyyMMdd}-{lastNumber:000}";
        }
    }
}
