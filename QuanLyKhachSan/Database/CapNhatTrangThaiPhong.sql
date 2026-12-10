USE QuanLyKhachSan;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.CK_Phong_TrangThai', N'C') IS NULL
    BEGIN
        DECLARE @TenRangBuoc sysname;

        SELECT @TenRangBuoc = name
        FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.Phong', N'U')
          AND parent_column_id = COLUMNPROPERTY(OBJECT_ID(N'dbo.Phong', N'U'), N'TrangThai', 'ColumnId')
          AND is_system_named = 1
          AND definition LIKE N'%N''Trống''%'
          AND definition LIKE N'%N''Đã đặt''%'
          AND definition LIKE N'%N''Đang ở''%'
          AND definition LIKE N'%N''Đang dọn''%';

        IF @@ROWCOUNT <> 1
            THROW 50001, N'Không tìm thấy đúng ràng buộc trạng thái phòng của bản cũ.', 1;

        DECLARE @Lenh nvarchar(max) =
            N'ALTER TABLE dbo.Phong DROP CONSTRAINT ' + QUOTENAME(@TenRangBuoc);
        EXEC sys.sp_executesql @Lenh;

        ALTER TABLE dbo.Phong WITH CHECK ADD CONSTRAINT CK_Phong_TrangThai
            CHECK (TrangThai IN (N'Trống', N'Đã đặt', N'Đang ở', N'Đang dọn', N'Bảo trì'));
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
