using Microsoft.Data.Sqlite;
using OrderTracker.Data;
using OrderTracker.Models;
using System.Collections.Generic;

namespace OrderTracker.Services
{
    public class OrderArrivalService
    {
        public void AddArrival(OrderArrival arrival)
        {
            if (arrival == null)
                throw new ArgumentNullException(nameof(arrival));

            if (arrival.OrderItemId <= 0)
                throw new ArgumentException("OrderItemId tidak valid.");

            if (arrival.QuantityReceived == 0)
                throw new ArgumentException("Jumlah penerimaan tidak boleh nol.");

            if (arrival.ArrivalDate == DateTime.MinValue)
                throw new ArgumentException("Tanggal kedatangan tidak valid.");

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Ambil OrderId berdasarkan OrderItemId
                int orderId;

                using (var readCommand = connection.CreateCommand())
                {
                    readCommand.Transaction = transaction;

                    readCommand.CommandText = @"
                        SELECT OrderId
                        FROM OrderItems
                        WHERE Id = @OrderItemId
                          AND IsDeleted = 0;
                    ";

                    readCommand.Parameters.AddWithValue(
                        "@OrderItemId", arrival.OrderItemId);

                    object? result = readCommand.ExecuteScalar();

                    if (result == null)
                        throw new Exception("Item pesanan tidak ditemukan.");

                    orderId = Convert.ToInt32(result);
                }

                string now = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

                // Simpan riwayat kedatangan barang
                using (var insertCommand = connection.CreateCommand())
                {
                    insertCommand.Transaction = transaction;

                    insertCommand.CommandText = @"
                        INSERT INTO OrderArrivals
                        (
                            OrderItemId,
                            QuantityReceived,
                            ArrivalDate,
                            CreatedAt
                        )
                        VALUES
                        (
                            @OrderItemId,
                            @QuantityReceived,
                            @ArrivalDate,
                            @CreatedAt
                        );
                    ";

                    insertCommand.Parameters.AddWithValue(
                        "@OrderItemId", arrival.OrderItemId);

                    insertCommand.Parameters.AddWithValue(
                        "@QuantityReceived", arrival.QuantityReceived);

                    insertCommand.Parameters.AddWithValue(
                        "@ArrivalDate",
                        arrival.ArrivalDate.ToString("yyyy-MM-dd"));

                    insertCommand.Parameters.AddWithValue(
                        "@CreatedAt", now);

                    insertCommand.ExecuteNonQuery();
                }

                // Tentukan deskripsi ActivityLog
                string description = arrival.QuantityReceived > 0
                    ? $"Barang diterima sebanyak {arrival.QuantityReceived} unit."
                    : $"Koreksi penerimaan barang sebanyak {Math.Abs((long)arrival.QuantityReceived)} unit.";

                // Simpan ActivityLog
                using (var logCommand = connection.CreateCommand())
                {
                    logCommand.Transaction = transaction;

                    logCommand.CommandText = @"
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

                    logCommand.Parameters.AddWithValue(
                        "@OrderId", orderId);

                    logCommand.Parameters.AddWithValue(
                        "@Description", description);

                    logCommand.Parameters.AddWithValue(
                        "@OccurredAt", now);

                    logCommand.Parameters.AddWithValue(
                        "@CreatedAt", now);

                    logCommand.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<OrderArrival> GetArrivalsByItemId(int itemId)
        {
            if (itemId <= 0)
                throw new ArgumentException("Item ID tidak valid.");

            var arrivals = new List<OrderArrival>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Id,
                    OrderItemId,
                    QuantityReceived,
                    ArrivalDate,
                    CreatedAt
                FROM OrderArrivals
                WHERE OrderItemId = @OrderItemId
                ORDER BY ArrivalDate DESC, Id DESC;
            ";

            command.Parameters.AddWithValue(
                "@OrderItemId", itemId);
                        
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                arrivals.Add(new OrderArrival
                {
                    Id = reader.GetInt32(0),
                    OrderItemId = reader.GetInt32(1),
                    QuantityReceived = reader.GetInt32(2),
                    ArrivalDate = DateTime.Parse(reader.GetString(3)),
                    CreatedAt = DateTime.Parse(reader.GetString(4))
                });
            }

            return arrivals;
        }

    }
}
