
using Microsoft.Data.Sqlite;
using OrderTracker.Data;
using OrderTracker.Models;
using System.Collections.Generic;

namespace OrderTracker.Services
{
    public class OrderItemService
    {
        public int AddOrderItem(OrderItem item)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                using var command = connection.CreateCommand();
                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO OrderItems
                    (
                        OrderId,
                        ItemName,
                        Description,
                        Quantity,
                        UnitPrice,
                        ReceivedQuantity,
                        Status,
                        CreatedAt,
                        UpdatedAt
                    )
                    VALUES
                    (
                        @OrderId,
                        @ItemName,
                        @Description,
                        @Quantity,
                        @UnitPrice,
                        0,
                        'Proses',
                        @CreatedAt,
                        @UpdatedAt
                    );

                    SELECT last_insert_rowid();
                ";

                command.Parameters.AddWithValue(
                    "@OrderId", item.OrderId);

                command.Parameters.AddWithValue(
                    "@ItemName", item.ItemName);

                command.Parameters.AddWithValue(
                    "@Description",
                    (object?)item.Description ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@Quantity", item.Quantity);

                command.Parameters.AddWithValue(
                    "@UnitPrice",
                    (object?)item.UnitPrice ?? DBNull.Value);

                string now = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

                command.Parameters.AddWithValue("@CreatedAt", now);
                command.Parameters.AddWithValue("@UpdatedAt", now);

                int itemId = Convert.ToInt32(
                    command.ExecuteScalar());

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

                    logCommand.Parameters.AddWithValue("@OrderId", item.OrderId);
                    logCommand.Parameters.AddWithValue(
                        "@Description", $"Item {item.ItemName} ditambahkan.");

                    logCommand.Parameters.AddWithValue("@OccurredAt", now);
                    logCommand.Parameters.AddWithValue("@CreatedAt", now);

                    logCommand.ExecuteNonQuery();
                }
                transaction.Commit();

                return itemId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var items = new List<OrderItem>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Id,
                    OrderId,
                    ItemName,
                    Description,
                    Quantity,
                    UnitPrice,
                    ReceivedQuantity,
                    Status,
                    IsDeleted,
                    CreatedAt,
                    UpdatedAt
                FROM OrderItems
                WHERE OrderId = @OrderId
                  AND IsDeleted = 0
                ORDER BY Id ASC;
            ";

            command.Parameters.AddWithValue("@OrderId", orderId);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                items.Add(new OrderItem
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ItemName = reader.GetString(2),
                    Description = reader.IsDBNull(3)
                        ? null
                        : reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.IsDBNull(5)
                        ? null
                        : reader.GetInt32(5),
                    ReceivedQuantity = reader.GetInt32(6),
                    Status = reader.GetString(7),
                    IsDeleted = reader.GetBoolean(8),
                    CreatedAt = DateTime.Parse(reader.GetString(9)),
                    UpdatedAt = DateTime.Parse(reader.GetString(10))
                });
            }

            return items;
        }

        public OrderItem? GetOrderItemById(int itemId)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    I.Id,
                    I.OrderId,
                    I.ItemName,
                    I.Description,
                    I.Quantity,
                    I.UnitPrice,
                    I.ReceivedQuantity,
                    I.Status,
                    I.IsDeleted,
                    I.CreatedAt,
                    I.UpdatedAt
                FROM OrderItems I
                INNER JOIN Orders O
                    ON O.Id = I.OrderId
                WHERE I.Id = @Id
                  AND I.IsDeleted = 0
                  AND O.IsDeleted = 0;
            ";

            command.Parameters.AddWithValue("@Id", itemId);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new OrderItem
            {
                Id = reader.GetInt32(0),
                OrderId = reader.GetInt32(1),
                ItemName = reader.GetString(2),
                Description = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3),
                Quantity = reader.GetInt32(4),
                UnitPrice = reader.IsDBNull(5)
                    ? null
                    : reader.GetInt32(5),
                ReceivedQuantity = reader.GetInt32(6),
                Status = reader.GetString(7),
                IsDeleted = reader.GetBoolean(8),
                CreatedAt = DateTime.Parse(reader.GetString(9)),
                UpdatedAt = DateTime.Parse(reader.GetString(10))
            };
        }

        public void UpdateOrderItem(OrderItem item)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Ambil data item lama
                OrderItem? oldItem = null;

                using (var readCommand = connection.CreateCommand())
                {
                    readCommand.Transaction = transaction;

                    readCommand.CommandText = @"                        
                        SELECT
                            Id,
                            OrderId,
                            ItemName,
                            Description,
                            Quantity,
                            ReceivedQuantity,
                            UnitPrice,
                            IsDeleted
                        FROM OrderItems
                        WHERE Id = @Id
                          AND IsDeleted = 0;
                    ";

                    readCommand.Parameters.AddWithValue("@Id", item.Id);

                    using var reader = readCommand.ExecuteReader();

                    if (reader.Read())
                    {

                        oldItem = new OrderItem
                        {
                            Id = reader.GetInt32(0),
                            OrderId = reader.GetInt32(1),
                            ItemName = reader.GetString(2),
                            Description = reader.IsDBNull(3)
                                ? null
                                : reader.GetString(3),
                            Quantity = reader.GetInt32(4),
                            ReceivedQuantity = reader.GetInt32(5),
                            UnitPrice = reader.IsDBNull(6)
                                ? null
                                : reader.GetInt32(6),
                            IsDeleted = reader.GetBoolean(7)
                        };

                    }
                }

                if (oldItem == null)
                    throw new Exception("Item tidak ditemukan.");

                if (item.Quantity < oldItem.ReceivedQuantity)
                {
                    throw new Exception(
                        "Jumlah pesanan tidak boleh lebih kecil dari jumlah yang sudah diterima.");
                }


                // Bandingkan data lama dan baru
                var changes = new List<string>();

                if (oldItem.ItemName != item.ItemName)
                    changes.Add(
                        $"Nama barang diubah dari {oldItem.ItemName} menjadi {item.ItemName}");

                if (oldItem.Description != item.Description)
                    changes.Add(
                        $"Deskripsi {item.ItemName} diubah dari {oldItem.Description ?? "(kosong)"} menjadi {item.Description ?? "(kosong)"}");

                if (oldItem.Quantity != item.Quantity)
                    changes.Add(
                        $"Jumlah {item.ItemName} diubah dari {oldItem.Quantity} menjadi {item.Quantity}");

                if (oldItem.UnitPrice != item.UnitPrice)
                    changes.Add(
                        $"Harga satuan {item.ItemName} diubah dari {oldItem.UnitPrice?.ToString("N0") ?? "(kosong)"} menjadi {item.UnitPrice?.ToString("N0") ?? "(kosong)"}");


                // Tidak ada perubahan
                if (changes.Count == 0)
                {
                    transaction.Commit();
                    return;
                }

                string now = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

                // Update data item
                using (var updateCommand = connection.CreateCommand())
                {
                    updateCommand.Transaction = transaction;

                    updateCommand.CommandText = @"
                        UPDATE OrderItems
                        SET
                            ItemName = @ItemName,
                            Description = @Description,
                            Quantity = @Quantity,
                            UnitPrice = @UnitPrice,
                            UpdatedAt = @UpdatedAt
                        WHERE Id = @Id
                          AND IsDeleted = 0;
                    ";

                    updateCommand.Parameters.AddWithValue("@Id", item.Id);
                    updateCommand.Parameters.AddWithValue(
                        "@ItemName", item.ItemName);

                    updateCommand.Parameters.AddWithValue(
                        "@Description",
                        (object?)item.Description ?? DBNull.Value);

                    updateCommand.Parameters.AddWithValue(
                        "@Quantity", item.Quantity);

                    updateCommand.Parameters.AddWithValue(
                        "@UnitPrice",
                        (object?)item.UnitPrice ?? DBNull.Value);

                    updateCommand.Parameters.AddWithValue("@UpdatedAt", now);

                    updateCommand.ExecuteNonQuery();
                }

                // Simpan Activity Log
                foreach (string description in changes)
                {
                    using var logCommand = connection.CreateCommand();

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
                        "@OrderId", oldItem.OrderId);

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

        public void SoftDeleteOrderItem(int itemId)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Ambil OrderId dan ItemName dari item
                int orderId;
                string itemName;

                using (var readCommand = connection.CreateCommand())
                {
                    readCommand.Transaction = transaction;

                    readCommand.CommandText = @"
                SELECT OrderId, ItemName
                FROM OrderItems
                WHERE Id = @Id
                  AND IsDeleted = 0;
            ";

                    readCommand.Parameters.AddWithValue("@Id", itemId);

                    using var reader = readCommand.ExecuteReader();

                    if (!reader.Read())
                        throw new Exception("Item tidak ditemukan.");

                    orderId = reader.GetInt32(0);
                    itemName = reader.GetString(1);
                }

                string now = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

                // Soft delete item
                using (var updateCommand = connection.CreateCommand())
                {
                    updateCommand.Transaction = transaction;

                    updateCommand.CommandText = @"
                UPDATE OrderItems
                SET
                    IsDeleted = 1,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id
                  AND IsDeleted = 0;
            ";

                    updateCommand.Parameters.AddWithValue("@Id", itemId);
                    updateCommand.Parameters.AddWithValue("@UpdatedAt", now);

                    int affectedRows = updateCommand.ExecuteNonQuery();

                    if (affectedRows == 0)
                        throw new Exception("Item tidak ditemukan.");
                }

                // Simpan Activity Log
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

                    logCommand.Parameters.AddWithValue("@OrderId", orderId);

                    logCommand.Parameters.AddWithValue(
                        "@Description",
                        $"Item {itemName} dihapus sementara.");

                    logCommand.Parameters.AddWithValue("@OccurredAt", now);
                    logCommand.Parameters.AddWithValue("@CreatedAt", now);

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

        public void RestoreOrderItem(int itemId)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Ambil OrderId dari item
                int orderId;

                using (var readCommand = connection.CreateCommand())
                {
                    readCommand.Transaction = transaction;

                    readCommand.CommandText = @"
                        SELECT OrderId
                        FROM OrderItems
                        WHERE Id = @Id
                          AND IsDeleted = 1;
                    ";

                    readCommand.Parameters.AddWithValue("@Id", itemId);

                    object? result = readCommand.ExecuteScalar();

                    if (result == null)
                        throw new Exception("Item tidak ditemukan atau belum dihapus.");

                    orderId = Convert.ToInt32(result);
                }

                string now = DateTime.Now.ToString(
                    "yyyy-MM-dd HH:mm:ss");

                // Restore item
                using (var updateCommand = connection.CreateCommand())
                {
                    updateCommand.Transaction = transaction;

                    updateCommand.CommandText = @"
                        UPDATE OrderItems
                        SET
                            IsDeleted = 0,
                            UpdatedAt = @UpdatedAt
                        WHERE Id = @Id
                          AND IsDeleted = 1;
                    ";

                    updateCommand.Parameters.AddWithValue("@Id", itemId);
                    updateCommand.Parameters.AddWithValue("@UpdatedAt", now);

                    updateCommand.ExecuteNonQuery();
                }

                // Simpan Activity Log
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

                    logCommand.Parameters.AddWithValue("@OrderId", orderId);

                    logCommand.Parameters.AddWithValue(
                        "@Description", "Item pesanan dipulihkan.");

                    logCommand.Parameters.AddWithValue("@OccurredAt", now);
                    logCommand.Parameters.AddWithValue("@CreatedAt", now);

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

        public List<UnfinishedItemSearchResult> SearchUnfinishedItems(string keyword, string orderStatus)
        {
            var items = new List<UnfinishedItemSearchResult>();

            if (string.IsNullOrWhiteSpace(keyword))
                return items;

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    I.Id,
                    I.OrderId,
                    I.ItemName,
                    I.Status,
                    O.OrderNumber,
                    O.SchoolName,
                    O.OrderDate
                FROM OrderItems I
                INNER JOIN Orders O
                    ON O.Id = I.OrderId
                INNER JOIN OrderStatusView V
                    ON V.OrderId = O.Id
                WHERE (
                    I.ItemName LIKE @Keyword
                    OR O.SchoolName LIKE @Keyword
                  )
                  AND I.Status = 'Proses'
                  AND I.IsDeleted = 0
                  AND O.IsDeleted = 0
                  AND (@OrderStatus = 'Semua Status'
                       OR V.OrderStatus = @OrderStatus)
                ORDER BY O.OrderDate DESC;
            ";

            command.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
            command.Parameters.AddWithValue("@OrderStatus", orderStatus);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                items.Add(new UnfinishedItemSearchResult
                {
                    OrderItemId = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ItemName = reader.GetString(2),
                    Status = reader.GetString(3),
                    OrderNumber = reader.GetString(4),
                    SchoolName = reader.GetString(5),
                    OrderDate = DateTime.Parse(reader.GetString(6))
                });
            }

            return items;
        }

    }
}
