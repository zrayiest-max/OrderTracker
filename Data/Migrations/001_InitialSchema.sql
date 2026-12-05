-- =========================================
-- OrderTracker Database Schema
-- Version: 1.0
-- Database: SQLite
-- =========================================

-- Tabel database akan dibuat di sini.

-- =========================================
-- TABLE: Orders
-- Menyimpan data utama pesanan
-- =========================================

CREATE TABLE IF NOT EXISTS Orders
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,

    OrderNumber TEXT NOT NULL UNIQUE,

    SchoolName TEXT NOT NULL,
    TeacherName TEXT,
    Phone TEXT,
    PIC TEXT NOT NULL,

    OrderDate TEXT NOT NULL,

    IsDeleted INTEGER NOT NULL DEFAULT 0
        CHECK (IsDeleted IN (0, 1)),

    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL
);

-- =========================================
-- TABLE: OrderItems
-- Menyimpan daftar barang dalam pesanan
-- =========================================

CREATE TABLE IF NOT EXISTS OrderItems
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,

    OrderId INTEGER NOT NULL,

    ItemName TEXT NOT NULL,
    Description TEXT,

    Quantity INTEGER NOT NULL
        CHECK (Quantity >= 1),

    UnitPrice INTEGER
        CHECK (UnitPrice IS NULL OR UnitPrice >= 0),

    ReceivedQuantity INTEGER NOT NULL DEFAULT 0
        CHECK (ReceivedQuantity >= 0),

    Status TEXT NOT NULL DEFAULT 'Proses'
        CHECK (Status IN ('Proses', 'Beres', 'Batal')),

    IsDeleted INTEGER NOT NULL DEFAULT 0
        CHECK (IsDeleted IN (0, 1)),

    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,

    FOREIGN KEY (OrderId)
        REFERENCES Orders(Id)
        ON DELETE RESTRICT
);

-- =========================================
-- TABLE: OrderArrivals
-- Mencatat riwayat barang datang
-- =========================================

CREATE TABLE IF NOT EXISTS OrderArrivals
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,

    OrderItemId INTEGER NOT NULL,

    QuantityReceived INTEGER NOT NULL
        CHECK (QuantityReceived <> 0),

    ArrivalDate TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,

    FOREIGN KEY (OrderItemId)
        REFERENCES OrderItems(Id)
        ON DELETE RESTRICT
);

-- =========================================
-- TABLE: ActivityLogs
-- Menyimpan seluruh riwayat aktivitas
-- =========================================

CREATE TABLE IF NOT EXISTS ActivityLogs
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,

    OrderId INTEGER NOT NULL,

    Description TEXT NOT NULL,

    LogType TEXT NOT NULL
        CHECK (LogType IN ('Automatic', 'Manual')),

    OccurredAt TEXT NOT NULL,
    CreatedAt TEXT NOT NULL,

    FOREIGN KEY (OrderId)
        REFERENCES Orders(Id)
        ON DELETE RESTRICT
);

-- =========================================
-- TRIGGER: ActivityLogs Protection
-- Mencegah perubahan dan penghapusan log
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_ActivityLogs_PreventUpdate
BEFORE UPDATE ON ActivityLogs
BEGIN
    SELECT RAISE(ABORT, 'Activity logs cannot be modified.');
END;

CREATE TRIGGER IF NOT EXISTS TR_ActivityLogs_PreventDelete
BEFORE DELETE ON ActivityLogs
BEGIN
    SELECT RAISE(ABORT, 'Activity logs cannot be deleted.');
END;

-- =========================================
-- TABLE: OrderNumberSequences
-- Mengatur urutan nomor pesanan harian
-- =========================================

CREATE TABLE IF NOT EXISTS OrderNumberSequences
(
    DateKey TEXT PRIMARY KEY,

    LastNumber INTEGER NOT NULL
        CHECK (LastNumber BETWEEN 1 AND 999),

    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL
);

-- =========================================
-- TRIGGER: Validate Order Arrival
-- Total barang diterima tidak boleh negatif
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderArrivals_Validate
BEFORE INSERT ON OrderArrivals
WHEN
    COALESCE(
        (
            SELECT SUM(QuantityReceived)
            FROM OrderArrivals
            WHERE OrderItemId = NEW.OrderItemId
        ),
        0
    ) + NEW.QuantityReceived < 0
BEGIN
    SELECT RAISE(
        ABORT,
        'Total received quantity cannot be negative.'
    );
END;

-- =========================================
-- TRIGGER: Update ReceivedQuantity
-- Memperbarui total barang diterima otomatis
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderArrivals_UpdateReceived
AFTER INSERT ON OrderArrivals
BEGIN
    UPDATE OrderItems
    SET
        ReceivedQuantity = (
            SELECT COALESCE(SUM(QuantityReceived), 0)
            FROM OrderArrivals
            WHERE OrderItemId = NEW.OrderItemId
        ),
        UpdatedAt = NEW.CreatedAt
    WHERE Id = NEW.OrderItemId;
END;

-- =========================================
-- TRIGGER: OrderArrivals Protection
-- Mencegah perubahan dan penghapusan riwayat
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderArrivals_PreventUpdate
BEFORE UPDATE ON OrderArrivals
BEGIN
    SELECT RAISE(
        ABORT,
        'Order arrival records cannot be modified.'
    );
END;

CREATE TRIGGER IF NOT EXISTS TR_OrderArrivals_PreventDelete
BEFORE DELETE ON OrderArrivals
BEGIN
    SELECT RAISE(
        ABORT,
        'Order arrival records cannot be deleted.'
    );
END;

-- =========================================
-- TRIGGER: Lock Completed Orders
-- Pesanan selesai tidak boleh diubah
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_Orders_LockCompleted
BEFORE UPDATE ON Orders
WHEN
    EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.Id
          AND IsDeleted = 0
          AND Status = 'Beres'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.Id
          AND IsDeleted = 0
          AND Status = 'Proses'
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Completed orders cannot be modified.'
    );
END;

-- =========================================
-- TRIGGER: Lock Completed OrderItems
-- Barang pesanan selesai tidak boleh diubah
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_LockCompleted_Insert
BEFORE INSERT ON OrderItems
WHEN
    EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = NEW.OrderId
          AND IsDeleted = 0
          AND Status = 'Beres'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = NEW.OrderId
          AND IsDeleted = 0
          AND Status = 'Proses'
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Cannot add items to a completed order.'
    );
END;

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_LockCompleted_Update
BEFORE UPDATE ON OrderItems
WHEN
    EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.OrderId
          AND IsDeleted = 0
          AND Status = 'Beres'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.OrderId
          AND IsDeleted = 0
          AND Status = 'Proses'
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Completed order items cannot be modified.'
    );
END;

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_LockCompleted_Delete
BEFORE DELETE ON OrderItems
WHEN
    EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.OrderId
          AND IsDeleted = 0
          AND Status = 'Beres'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.OrderId
          AND IsDeleted = 0
          AND Status = 'Proses'
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Completed order items cannot be deleted.'
    );
END;

-- =========================================
-- TRIGGER: Lock Completed OrderArrivals
-- Tidak boleh mencatat kedatangan baru
-- pada pesanan yang sudah selesai
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderArrivals_LockCompleted
BEFORE INSERT ON OrderArrivals
WHEN
    EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE Id = NEW.OrderItemId
          AND IsDeleted = 0
          AND Status = 'Beres'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = (
            SELECT OrderId
            FROM OrderItems
            WHERE Id = NEW.OrderItemId
        )
          AND IsDeleted = 0
          AND Status = 'Proses'
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Cannot add arrivals to a completed order.'
    );
END;

-- =========================================
-- TRIGGER: OrderNumberSequences Protection
-- Nomor urut tidak boleh dimundurkan
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderNumberSequences_PreventDecrease
BEFORE UPDATE ON OrderNumberSequences
WHEN NEW.LastNumber < OLD.LastNumber
BEGIN
    SELECT RAISE(
        ABORT,
        'Order number sequence cannot be decreased.'
    );
END;

CREATE TRIGGER IF NOT EXISTS TR_OrderNumberSequences_PreventDelete
BEFORE DELETE ON OrderNumberSequences
BEGIN
    SELECT RAISE(
        ABORT,
        'Order number sequences cannot be deleted.'
    );
END;

-- =========================================
-- TRIGGER: Prevent deleting items with arrivals
-- Barang yang pernah datang tidak boleh dihapus
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_PreventDeleteWithArrivals
BEFORE UPDATE OF IsDeleted ON OrderItems
WHEN
    OLD.IsDeleted = 0
    AND NEW.IsDeleted = 1
    AND EXISTS (
        SELECT 1
        FROM OrderArrivals
        WHERE OrderItemId = OLD.Id
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Items with arrival history cannot be deleted.'
    );
END;

-- =========================================
-- TRIGGER: Prevent canceling items with arrivals
-- Barang yang pernah datang tidak boleh dibatalkan
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_PreventCancelWithArrivals
BEFORE UPDATE OF Status ON OrderItems
WHEN
    NEW.Status = 'Batal'
    AND OLD.Status <> 'Batal'
    AND EXISTS (
        SELECT 1
        FROM OrderArrivals
        WHERE OrderItemId = OLD.Id
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Items with arrival history cannot be canceled.'
    );
END;

-- =========================================
-- TRIGGER: Prevent deleting last active item
-- Pesanan harus memiliki minimal satu item aktif
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_PreventDeleteLastActive
BEFORE UPDATE OF IsDeleted ON OrderItems
WHEN
    OLD.IsDeleted = 0
    AND NEW.IsDeleted = 1
    AND (
        SELECT COUNT(*)
        FROM OrderItems
        WHERE OrderId = OLD.OrderId
          AND IsDeleted = 0
    ) <= 1
BEGIN
    SELECT RAISE(
        ABORT,
        'An order must have at least one active item.'
    );
END;

-- =========================================
-- TRIGGER: Prevent Permanent Delete
-- Pesanan dan item tidak boleh dihapus permanen
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_Orders_PreventHardDelete
BEFORE DELETE ON Orders
BEGIN
    SELECT RAISE(
        ABORT,
        'Orders cannot be permanently deleted.'
    );
END;

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_PreventHardDelete
BEFORE DELETE ON OrderItems
BEGIN
    SELECT RAISE(
        ABORT,
        'Order items cannot be permanently deleted.'
    );
END;

-- =========================================
-- TRIGGER: Prevent OrderNumber Changes
-- Nomor pesanan tidak boleh diubah
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_Orders_PreventOrderNumberChange
BEFORE UPDATE OF OrderNumber ON Orders
WHEN NEW.OrderNumber <> OLD.OrderNumber
BEGIN
    SELECT RAISE(
        ABORT,
        'Order number cannot be changed.'
    );
END;

-- =========================================
-- TRIGGER: Validate Initial ReceivedQuantity
-- Nilai awal harus nol
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_ValidateInitialReceived
BEFORE INSERT ON OrderItems
WHEN NEW.ReceivedQuantity <> 0
BEGIN
    SELECT RAISE(
        ABORT,
        'Initial received quantity must be zero.'
    );
END;

-- =========================================
-- TRIGGER: Validate ReceivedQuantity Update
-- Nilai harus sesuai total riwayat kedatangan
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_ValidateReceivedUpdate
BEFORE UPDATE OF ReceivedQuantity ON OrderItems
WHEN NEW.ReceivedQuantity <> COALESCE(
    (
        SELECT SUM(QuantityReceived)
        FROM OrderArrivals
        WHERE OrderItemId = OLD.Id
    ),
    0
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Received quantity must match arrival history.'
    );
END;

-- =========================================
-- TRIGGER: Validate Arrival Item Status
-- Kedatangan hanya boleh untuk item Proses
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderArrivals_ValidateItemStatus
BEFORE INSERT ON OrderArrivals
WHEN NOT EXISTS (
    SELECT 1
    FROM OrderItems AS I
    INNER JOIN Orders AS O ON O.Id = I.OrderId
    WHERE I.Id = NEW.OrderItemId
      AND I.IsDeleted = 0
      AND I.Status = 'Proses'
      AND O.IsDeleted = 0
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Arrival is only allowed for active items with Proses status.'
    );
END;

-- =========================================
-- TRIGGER: Lock Soft Deleted Items
-- Item yang sudah dihapus tidak boleh diubah
-- =========================================


CREATE TRIGGER IF NOT EXISTS TR_OrderItems_LockDeleted
BEFORE UPDATE ON OrderItems
WHEN OLD.IsDeleted = 1
     AND NEW.IsDeleted = 1
BEGIN
    SELECT RAISE(
        ABORT,
        'Deleted order items cannot be modified.'
    );
END;


-- =========================================
-- TRIGGER: Prevent Soft Delete Completed Orders
-- Pesanan selesai tidak boleh dihapus
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_Orders_PreventDeleteCompleted
BEFORE UPDATE OF IsDeleted ON Orders
WHEN
    OLD.IsDeleted = 0
    AND NEW.IsDeleted = 1
    AND EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.Id
          AND IsDeleted = 0
          AND Status = 'Beres'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM OrderItems
        WHERE OrderId = OLD.Id
          AND IsDeleted = 0
          AND Status = 'Proses'
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Completed orders cannot be deleted.'
    );
END;

-- =========================================
-- TRIGGER: Lock Items of Deleted Orders
-- Item tidak boleh diubah selama order dihapus
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_LockDeletedOrder
BEFORE UPDATE ON OrderItems
WHEN EXISTS (
    SELECT 1
    FROM Orders
    WHERE Id = OLD.OrderId
      AND IsDeleted = 1
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Items of deleted orders cannot be modified.'
    );
END;

-- =========================================
-- TRIGGER: Lock Soft Deleted Orders
-- Data pesanan yang dihapus tidak boleh diedit
-- Restore tetap diperbolehkan
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_Orders_LockDeleted
BEFORE UPDATE ON Orders
WHEN OLD.IsDeleted = 1
     AND NEW.IsDeleted = 1
BEGIN
    SELECT RAISE(
        ABORT,
        'Deleted orders cannot be modified.'
    );
END;

-- =========================================
-- TRIGGER: Prevent Insert Item into Deleted Order
-- =========================================

CREATE TRIGGER IF NOT EXISTS TR_OrderItems_PreventInsertDeletedOrder
BEFORE INSERT ON OrderItems
WHEN EXISTS (
    SELECT 1
    FROM Orders
    WHERE Id = NEW.OrderId
      AND IsDeleted = 1
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Cannot add items to a deleted order.'
    );
END;

-- =========================================
-- INDEX: Orders
-- Mempercepat daftar pesanan
-- =========================================

CREATE INDEX IF NOT EXISTS IX_Orders_IsDeleted_OrderDate
ON Orders (IsDeleted, OrderDate);


-- =========================================
-- INDEX: OrderItems
-- Mempercepat pencarian item berdasarkan order
-- =========================================

CREATE INDEX IF NOT EXISTS IX_OrderItems_OrderId_IsDeleted_Status
ON OrderItems (OrderId, IsDeleted, Status);


-- =========================================
-- INDEX: OrderArrivals
-- Mempercepat pencarian riwayat kedatangan
-- =========================================

CREATE INDEX IF NOT EXISTS IX_OrderArrivals_OrderItemId_ArrivalDate
ON OrderArrivals (OrderItemId, ArrivalDate);


-- =========================================
-- INDEX: ActivityLogs
-- Mempercepat pencarian log terbaru per order
-- =========================================

CREATE INDEX IF NOT EXISTS IX_ActivityLogs_OrderId_OccurredAt
ON ActivityLogs (OrderId, OccurredAt DESC);

-- =========================================
-- VIEW: OrderStatusView
-- Menghitung status pesanan secara otomatis
-- =========================================

CREATE VIEW IF NOT EXISTS OrderStatusView AS

SELECT
    O.Id AS OrderId,
    O.OrderNumber,
    O.SchoolName,
    O.TeacherName,
    O.PIC,
    O.OrderDate,
    O.IsDeleted,

    CASE
        WHEN COUNT(I.Id) = 0
            THEN 'Tidak Ada Item'

        WHEN SUM(
            CASE WHEN I.Status = 'Proses'
            THEN 1 ELSE 0 END
        ) > 0
            THEN 'Aktif'

        WHEN SUM(
            CASE WHEN I.Status = 'Beres'
            THEN 1 ELSE 0 END
        ) > 0
            THEN 'Selesai'

        ELSE 'Dibatalkan'
    END AS OrderStatus

FROM Orders O

LEFT JOIN OrderItems I
    ON I.OrderId = O.Id
    AND I.IsDeleted = 0

GROUP BY O.Id;

-- =========================================
-- TABLE: SchemaVersion
-- Mencatat versi struktur database
-- =========================================

CREATE TABLE IF NOT EXISTS SchemaVersion
(
    Version INTEGER PRIMARY KEY,
    AppliedAt TEXT NOT NULL
);