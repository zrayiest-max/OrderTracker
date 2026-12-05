
-- =========================================
-- MIGRATION 003
-- Update Order Arrival Rules
-- =========================================

-- Hapus trigger lama yang akan diperbarui
DROP TRIGGER IF EXISTS TR_OrderArrivals_Validate;

DROP TRIGGER IF EXISTS TR_OrderArrivals_UpdateReceived;

DROP TRIGGER IF EXISTS TR_OrderArrivals_LockCompleted;

DROP TRIGGER IF EXISTS TR_OrderArrivals_ValidateItemStatus;

DROP TRIGGER IF EXISTS TR_OrderItems_LockCompleted_Insert;

DROP TRIGGER IF EXISTS TR_OrderItems_LockCompleted_Update;

DROP TRIGGER IF EXISTS TR_OrderItems_LockCompleted_Delete;


-- =========================================
-- VALIDATE ORDER ARRIVALS
-- =========================================

-- Total penerimaan tidak boleh negatif

CREATE TRIGGER TR_OrderArrivals_Validate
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


-- Total penerimaan tidak boleh melebihi pesanan

CREATE TRIGGER TR_OrderArrivals_ValidateMaxQuantity
BEFORE INSERT ON OrderArrivals
WHEN
    COALESCE(
        (
            SELECT SUM(QuantityReceived)
            FROM OrderArrivals
            WHERE OrderItemId = NEW.OrderItemId
        ),
        0
    ) + NEW.QuantityReceived
    >
    (
        SELECT Quantity
        FROM OrderItems
        WHERE Id = NEW.OrderItemId
    )
BEGIN
    SELECT RAISE(
        ABORT,
        'Received quantity cannot exceed order quantity.'
    );
END;

-- =========================================
-- UPDATE RECEIVED QUANTITY AND STATUS
-- =========================================

CREATE TRIGGER TR_OrderArrivals_UpdateReceived
AFTER INSERT ON OrderArrivals
BEGIN
    UPDATE OrderItems
    SET
        ReceivedQuantity = (
            SELECT COALESCE(SUM(QuantityReceived), 0)
            FROM OrderArrivals
            WHERE OrderItemId = NEW.OrderItemId
        ),

        Status = CASE
            WHEN (
                SELECT COALESCE(SUM(QuantityReceived), 0)
                FROM OrderArrivals
                WHERE OrderItemId = NEW.OrderItemId
            ) = Quantity
            THEN 'Beres'
            ELSE 'Proses'
        END,

        UpdatedAt = NEW.CreatedAt

    WHERE Id = NEW.OrderItemId;
END;

-- =========================================
-- VALIDATE ARRIVAL ITEM STATUS
-- =========================================

CREATE TRIGGER TR_OrderArrivals_ValidateItemStatus
BEFORE INSERT ON OrderArrivals
WHEN NOT EXISTS (
    SELECT 1
    FROM OrderItems AS I
    INNER JOIN Orders AS O ON O.Id = I.OrderId
    WHERE I.Id = NEW.OrderItemId
      AND I.IsDeleted = 0
      AND O.IsDeleted = 0
      AND (
          (NEW.QuantityReceived > 0 AND I.Status = 'Proses')
          OR
          (NEW.QuantityReceived < 0 AND I.Status IN ('Proses', 'Beres'))
      )
)
BEGIN
    SELECT RAISE(
        ABORT,
        'Invalid arrival transaction for this item status.'
    );
END;


-- =========================================
-- LOCK COMPLETED ITEMS
-- Item Beres tetap terkunci
-- meskipun order kembali Aktif
-- =========================================

CREATE TRIGGER TR_OrderItems_LockCompleted_Update
BEFORE UPDATE OF
    ItemName,
    Description,
    Quantity,
    UnitPrice,
    IsDeleted
ON OrderItems
WHEN OLD.Status = 'Beres'
BEGIN
    SELECT RAISE(
        ABORT,
        'Completed order items cannot be modified.'
    );
END;


-- =========================================
-- LOCK COMPLETED ITEM DELETE
-- Item Beres tidak boleh dihapus
-- =========================================

CREATE TRIGGER TR_OrderItems_LockCompleted_Delete
BEFORE DELETE ON OrderItems
WHEN OLD.Status = 'Beres'
BEGIN
    SELECT RAISE(
        ABORT,
        'Completed order items cannot be deleted.'
    );
END;
