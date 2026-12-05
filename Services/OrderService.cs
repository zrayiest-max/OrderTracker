using Microsoft.Data.Sqlite;
using OrderTracker.Data;
using OrderTracker.Models;
using System.Collections.Generic;
using System.Linq;

namespace OrderTracker.Services
{
    public class OrderService
    {
        public int CreateOrder(Order order)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                using var command = connection.CreateCommand();
                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Orders
                    (
                        OrderNumber,
                        SchoolName,
                        TeacherName,
                        Phone,
                        PIC,
                        OrderDate,
                        CreatedAt,
                        UpdatedAt
                    )
                    VALUES
                    (
                        @OrderNumber,
                        @SchoolName,
                        @TeacherName,
                        @Phone,
                        @PIC,
                        @OrderDate,
                        @CreatedAt,
                        @UpdatedAt
                    );

                    SELECT last_insert_rowid();
                ";

                command.Parameters.AddWithValue(
                    "@OrderNumber", order.OrderNumber);

                command.Parameters.AddWithValue(
                    "@SchoolName", order.SchoolName);

                command.Parameters.AddWithValue(
                    "@TeacherName", (object?)order.TeacherName ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@Phone", (object?)order.Phone ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@PIC", order.PIC);

                command.Parameters.AddWithValue(
                    "@OrderDate", order.OrderDate.ToString("yyyy-MM-dd"));

                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                command.Parameters.AddWithValue("@CreatedAt", now);
                command.Parameters.AddWithValue("@UpdatedAt", now);

                int orderId = Convert.ToInt32(command.ExecuteScalar());

                transaction.Commit();

                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public int CreateOrderWithItems(Order order, List<OrderItem> items)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (items == null || items.Count == 0)
                throw new Exception("Pesanan harus memiliki minimal satu item.");

            if (string.IsNullOrWhiteSpace(order.SchoolName))
                throw new Exception("Nama sekolah wajib diisi.");

            if (string.IsNullOrWhiteSpace(order.PIC))
                throw new Exception("PIC wajib diisi.");

            foreach (var item in items)
            {
                if (string.IsNullOrWhiteSpace(item.ItemName))
                    throw new Exception("Nama barang wajib diisi.");

                if (item.Quantity < 1)
                    throw new Exception("Jumlah barang minimal 1.");

                if (item.UnitPrice.HasValue && item.UnitPrice.Value < 0)
                    throw new Exception("Harga satuan tidak boleh negatif.");
            }

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Alokasikan nomor Order di dalam transaksi penyimpanan.
                var orderNumberService = new OrderNumberService();

                order.OrderNumber = orderNumberService.AllocateNextOrderNumber(
                    connection,
                    transaction,
                    order.OrderDate);
                // 1. Simpan Order
                int orderId;

                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                INSERT INTO Orders
                (
                    OrderNumber,
                    SchoolName,
                    TeacherName,
                    Phone,
                    PIC,
                    OrderDate,
                    CreatedAt,
                    UpdatedAt
                )
                VALUES
                (
                    @OrderNumber,
                    @SchoolName,
                    @TeacherName,
                    @Phone,
                    @PIC,
                    @OrderDate,
                    @CreatedAt,
                    @UpdatedAt
                );

                SELECT last_insert_rowid();
            ";

                    command.Parameters.AddWithValue(
                        "@OrderNumber", order.OrderNumber);

                    command.Parameters.AddWithValue(
                        "@SchoolName", order.SchoolName);

                    command.Parameters.AddWithValue(
                        "@TeacherName",
                        (object?)order.TeacherName ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Phone",
                        (object?)order.Phone ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@PIC", order.PIC);

                    command.Parameters.AddWithValue(
                        "@OrderDate",
                        order.OrderDate.ToString("yyyy-MM-dd"));

                    command.Parameters.AddWithValue("@CreatedAt", now);
                    command.Parameters.AddWithValue("@UpdatedAt", now);

                    orderId = Convert.ToInt32(command.ExecuteScalar());
                }

                // 2. Simpan Activity Log Order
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
                        $"Order {order.OrderNumber} dibuat.");

                    logCommand.Parameters.AddWithValue("@OccurredAt", now);
                    logCommand.Parameters.AddWithValue("@CreatedAt", now);

                    logCommand.ExecuteNonQuery();
                }

                // 3. Simpan seluruh OrderItems dan Activity Log
                foreach (var item in items)
                {
                    using (var command = connection.CreateCommand())
                    {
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
                ";

                        command.Parameters.AddWithValue("@OrderId", orderId);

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

                        command.Parameters.AddWithValue("@CreatedAt", now);
                        command.Parameters.AddWithValue("@UpdatedAt", now);

                        command.ExecuteNonQuery();
                    }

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
                            $"Item {item.ItemName} ditambahkan.");

                        logCommand.Parameters.AddWithValue("@OccurredAt", now);
                        logCommand.Parameters.AddWithValue("@CreatedAt", now);

                        logCommand.ExecuteNonQuery();
                    }
                }

                // 4. Semua berhasil, simpan transaksi
                transaction.Commit();

                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Id,
                    OrderNumber,
                    SchoolName,
                    TeacherName,
                    Phone,
                    PIC,
                    OrderDate,
                    IsDeleted,
                    CreatedAt,
                    UpdatedAt
                FROM Orders
                ORDER BY OrderDate DESC, Id DESC;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderNumber = reader.GetString(1),
                    SchoolName = reader.GetString(2),
                    TeacherName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                    PIC = reader.GetString(5),
                    OrderDate = DateTime.Parse(reader.GetString(6)),
                    IsDeleted = reader.GetBoolean(7),
                    CreatedAt = DateTime.Parse(reader.GetString(8)),
                    UpdatedAt = DateTime.Parse(reader.GetString(9))
                });
            }

            return orders;
        }

        public Order? GetOrderById(int orderId)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Id,
                    OrderNumber,
                    SchoolName,
                    TeacherName,
                    Phone,
                    PIC,
                    OrderDate,
                    IsDeleted,
                    CreatedAt,
                    UpdatedAt
                FROM Orders
                WHERE Id = @Id;
            ";

            command.Parameters.AddWithValue("@Id", orderId);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Order
            {
                Id = reader.GetInt32(0),
                OrderNumber = reader.GetString(1),
                SchoolName = reader.GetString(2),
                TeacherName = reader.IsDBNull(3) ? null : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                PIC = reader.GetString(5),
                OrderDate = DateTime.Parse(reader.GetString(6)),
                IsDeleted = reader.GetBoolean(7),
                CreatedAt = DateTime.Parse(reader.GetString(8)),
                UpdatedAt = DateTime.Parse(reader.GetString(9))
            };
        }

        public void UpdateOrder(Order order)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Ambil data pesanan lama
                Order? oldOrder = null;

                using (var readCommand = connection.CreateCommand())
                {
                    readCommand.Transaction = transaction;

                    readCommand.CommandText = @"
                        SELECT
                            Id,
                            OrderNumber,
                            SchoolName,
                            TeacherName,
                            Phone,
                            PIC,
                            OrderDate,
                            IsDeleted,
                            CreatedAt,
                            UpdatedAt
                        FROM Orders
                        WHERE Id = @Id;
                    ";

                    readCommand.Parameters.AddWithValue("@Id", order.Id);

                    using var reader = readCommand.ExecuteReader();

                    if (reader.Read())
                    {
                        oldOrder = new Order
                        {
                            Id = reader.GetInt32(0),
                            OrderNumber = reader.GetString(1),
                            SchoolName = reader.GetString(2),
                            TeacherName = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                            PIC = reader.GetString(5),
                            OrderDate = DateTime.Parse(reader.GetString(6)),
                            IsDeleted = reader.GetBoolean(7),
                            CreatedAt = DateTime.Parse(reader.GetString(8)),
                            UpdatedAt = DateTime.Parse(reader.GetString(9))
                        };
                    }
                }

                if (oldOrder == null)
                    throw new Exception("Pesanan tidak ditemukan.");

                // Bandingkan data lama dan baru
                var changes = new List<string>();

                if (oldOrder.SchoolName != order.SchoolName)
                    changes.Add(
                        $"Nama sekolah diubah dari {oldOrder.SchoolName} menjadi {order.SchoolName}");

                if (oldOrder.TeacherName != order.TeacherName)
                    changes.Add(
                        $"Nama guru diubah dari {oldOrder.TeacherName ?? "(kosong)"} menjadi {order.TeacherName ?? "(kosong)"}");

                if (oldOrder.Phone != order.Phone)
                    changes.Add(
                        $"Nomor telepon diubah dari {oldOrder.Phone ?? "(kosong)"} menjadi {order.Phone ?? "(kosong)"}");

                if (oldOrder.PIC != order.PIC)
                    changes.Add(
                        $"PIC diubah dari {oldOrder.PIC} menjadi {order.PIC}");

                if (oldOrder.OrderDate.Date != order.OrderDate.Date)
                    changes.Add(
                        $"Tanggal pesanan diubah dari {oldOrder.OrderDate:dd/MM/yyyy} menjadi {order.OrderDate:dd/MM/yyyy}");


                if (changes.Count == 0)
                {
                    transaction.Commit();
                    return;
                }

                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Update data pesanan
                using (var updateCommand = connection.CreateCommand())
                {
                    updateCommand.Transaction = transaction;

                    updateCommand.CommandText = @"
                        UPDATE Orders
                        SET
                            SchoolName = @SchoolName,
                            TeacherName = @TeacherName,
                            Phone = @Phone,
                            PIC = @PIC,
                            OrderDate = @OrderDate,
                            UpdatedAt = @UpdatedAt
                        WHERE Id = @Id;
                    ";

                    updateCommand.Parameters.AddWithValue("@Id", order.Id);
                    updateCommand.Parameters.AddWithValue("@SchoolName", order.SchoolName);
                    updateCommand.Parameters.AddWithValue("@TeacherName",
                        (object?)order.TeacherName ?? DBNull.Value);
                    updateCommand.Parameters.AddWithValue("@Phone",
                        (object?)order.Phone ?? DBNull.Value);
                    updateCommand.Parameters.AddWithValue("@PIC", order.PIC);
                    updateCommand.Parameters.AddWithValue("@OrderDate",
                        order.OrderDate.ToString("yyyy-MM-dd"));
                    updateCommand.Parameters.AddWithValue("@UpdatedAt", now);

                    updateCommand.ExecuteNonQuery();
                }

                // Simpan Activity Log untuk setiap perubahan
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

                    logCommand.Parameters.AddWithValue("@OrderId", order.Id);
                    logCommand.Parameters.AddWithValue("@Description", description);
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

        public void SoftDeleteOrder(int orderId)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                using var command = connection.CreateCommand();
                command.Transaction = transaction;

                command.CommandText = @"
                    UPDATE Orders
                    SET
                        IsDeleted = 1,
                        UpdatedAt = @UpdatedAt
                    WHERE Id = @Id;
                ";

                command.Parameters.AddWithValue("@Id", orderId);
                command.Parameters.AddWithValue("@UpdatedAt", now);

                int affectedRows = command.ExecuteNonQuery();

                if (affectedRows == 0)
                    throw new Exception("Pesanan tidak ditemukan.");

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

                logCommand.Parameters.AddWithValue("@OrderId", orderId);
                logCommand.Parameters.AddWithValue(
                    "@Description", "Pesanan dihapus sementara.");
                logCommand.Parameters.AddWithValue("@OccurredAt", now);
                logCommand.Parameters.AddWithValue("@CreatedAt", now);

                logCommand.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void RestoreOrder(int orderId)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                using var command = connection.CreateCommand();
                command.Transaction = transaction;

                command.CommandText = @"
                    UPDATE Orders
                    SET
                        IsDeleted = 0,
                        UpdatedAt = @UpdatedAt
                    WHERE Id = @Id;
                ";

                command.Parameters.AddWithValue("@Id", orderId);
                command.Parameters.AddWithValue("@UpdatedAt", now);

                int affectedRows = command.ExecuteNonQuery();

                if (affectedRows == 0)
                    throw new Exception("Pesanan tidak ditemukan.");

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

                logCommand.Parameters.AddWithValue("@OrderId", orderId);
                logCommand.Parameters.AddWithValue(
                    "@Description", "Pesanan dipulihkan.");
                logCommand.Parameters.AddWithValue("@OccurredAt", now);
                logCommand.Parameters.AddWithValue("@CreatedAt", now);

                logCommand.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<Order> GetActiveOrders()
        {
            var orders = new List<Order>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    Id,
                    OrderNumber,
                    SchoolName,
                    TeacherName,
                    Phone,
                    PIC,
                    OrderDate,
                    IsDeleted,
                    CreatedAt,
                    UpdatedAt
                FROM Orders
                WHERE IsDeleted = 0
                ORDER BY OrderDate ASC, Id ASC;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderNumber = reader.GetString(1),
                    SchoolName = reader.GetString(2),
                    TeacherName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                    PIC = reader.GetString(5),
                    OrderDate = DateTime.Parse(reader.GetString(6)),
                    IsDeleted = reader.GetBoolean(7),
                    CreatedAt = DateTime.Parse(reader.GetString(8)),
                    UpdatedAt = DateTime.Parse(reader.GetString(9))
                });
            }

            return orders;
        }

        public List<Order> GetCompletedOrders()
        {
            var orders = new List<Order>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    O.Id,
                    O.OrderNumber,
                    O.SchoolName,
                    O.TeacherName,
                    O.Phone,
                    O.PIC,
                    O.OrderDate,
                    O.IsDeleted,
                    O.CreatedAt,
                    O.UpdatedAt
                FROM Orders O
                INNER JOIN OrderStatusView V
                    ON V.OrderId = O.Id
                WHERE O.IsDeleted = 0
                  AND V.OrderStatus = 'Selesai'
                ORDER BY O.OrderDate DESC, O.Id DESC;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderNumber = reader.GetString(1),
                    SchoolName = reader.GetString(2),
                    TeacherName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                    PIC = reader.GetString(5),
                    OrderDate = DateTime.Parse(reader.GetString(6)),
                    IsDeleted = reader.GetBoolean(7),
                    CreatedAt = DateTime.Parse(reader.GetString(8)),
                    UpdatedAt = DateTime.Parse(reader.GetString(9))
                });
            }

            return orders;
        }

        public List<Order> SearchOrders(string keyword)
        {
            var orders = new List<Order>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT DISTINCT
                    O.Id,
                    O.OrderNumber,
                    O.SchoolName,
                    O.TeacherName,
                    O.Phone,
                    O.PIC,
                    O.OrderDate,
                    O.IsDeleted,
                    O.CreatedAt,
                    O.UpdatedAt
                FROM Orders O
                LEFT JOIN OrderItems I
                    ON I.OrderId = O.Id
                    AND I.IsDeleted = 0
                WHERE O.IsDeleted = 0
                  AND (
                      O.SchoolName LIKE @Keyword
                      OR I.ItemName LIKE @Keyword
                  )
                ORDER BY O.OrderDate DESC, O.Id DESC;
            ";

            command.Parameters.AddWithValue(
                "@Keyword",
                $"%{keyword.Trim()}%"
            );

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderNumber = reader.GetString(1),
                    SchoolName = reader.GetString(2),
                    TeacherName = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                    PIC = reader.GetString(5),
                    OrderDate = DateTime.Parse(reader.GetString(6)),
                    IsDeleted = reader.GetBoolean(7),
                    CreatedAt = DateTime.Parse(reader.GetString(8)),
                    UpdatedAt = DateTime.Parse(reader.GetString(9))
                });
            }

            return orders;
        }

        // =========================================
        // DASHBOARD STATISTICS
        // =========================================

        public int GetTotalOrderCount()
        {
            return ExecuteCount(@"
                SELECT COUNT(*)
                FROM Orders
                WHERE IsDeleted = 0;
            ");
        }

        public int GetActiveOrderCount()
        {
            return ExecuteCount(@"
                SELECT COUNT(*)
                FROM Orders O
                INNER JOIN OrderStatusView V
                    ON V.OrderId = O.Id
                WHERE O.IsDeleted = 0
                  AND V.OrderStatus = 'Aktif';
            ");
        }

        public int GetCompletedOrderCount()
        {
            return ExecuteCount(@"
                SELECT COUNT(*)
                FROM Orders O
                INNER JOIN OrderStatusView V
                    ON V.OrderId = O.Id
                WHERE O.IsDeleted = 0
                  AND V.OrderStatus = 'Selesai';
            ");
        }

        public int GetPendingItemCount()
        {
            return ExecuteCount(@"
                SELECT COUNT(*)
                FROM OrderItems I
                INNER JOIN Orders O
                    ON O.Id = I.OrderId
                WHERE O.IsDeleted = 0
                  AND I.IsDeleted = 0
                  AND I.Status = 'Proses';
            ");
        }

        // Helper untuk menjalankan query COUNT(*)
        private int ExecuteCount(string query)
        {
            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = query;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<RecentOrder> GetRecentOrders()
        {
            var orders = new List<RecentOrder>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    O.Id,
                    O.OrderNumber,
                    O.SchoolName,
                    O.OrderDate,
                    V.OrderStatus
                FROM Orders O
                INNER JOIN OrderStatusView V
                    ON V.OrderId = O.Id
                WHERE O.IsDeleted = 0
                ORDER BY O.OrderDate DESC, O.Id DESC
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new RecentOrder
                {
                    Id = reader.GetInt32(0),
                    OrderNumber = reader.GetString(1),
                    SchoolName = reader.GetString(2),
                    OrderDate = DateTime.Parse(reader.GetString(3)),
                    Status = reader.GetString(4)
                });
            }

            return orders;
        }

        public List<RecentOrder> GetOrdersByStatus(string status)
        {
            var orders = new List<RecentOrder>();

            using var connection = DatabaseManager.GetConnection();
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT
                    O.Id,
                    O.OrderNumber,
                    O.SchoolName,
                    O.OrderDate,
                    V.OrderStatus
                FROM Orders O
                INNER JOIN OrderStatusView V
                    ON V.OrderId = O.Id
                WHERE O.IsDeleted = 0
                  AND V.OrderStatus = @Status
                ORDER BY O.OrderDate DESC, O.Id DESC;
            ";

            command.Parameters.AddWithValue("@Status", status);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new RecentOrder
                {
                    Id = reader.GetInt32(0),
                    OrderNumber = reader.GetString(1),
                    SchoolName = reader.GetString(2),
                    OrderDate = DateTime.Parse(reader.GetString(3)),
                    Status = reader.GetString(4)
                });
            }
            orders = orders
                .OrderBy(x => x.Urgency == "-" ? 1 : 0)
                .ThenByDescending(x =>
                    x.Urgency == "Sangat Urgent" ? 4 :
                    x.Urgency == "Urgent" ? 3 :
                    x.Urgency == "Perhatian" ? 2 :
                    x.Urgency == "Normal" ? 1 : 0)
                .ThenByDescending(x => x.OrderDate)
                .ToList();
            return orders;
        }
    }
}
