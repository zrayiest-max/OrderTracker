DROP TRIGGER IF EXISTS TR_OrderItems_LockDeleted;

CREATE TRIGGER TR_OrderItems_LockDeleted
BEFORE UPDATE ON OrderItems
WHEN OLD.IsDeleted = 1
     AND NEW.IsDeleted = 1
BEGIN
    SELECT RAISE(
        ABORT,
        'Deleted order items cannot be modified.'
    );
END;