BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeFaceDetails] (
    [EmployeeFaceDetailId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EmployeeAttendanceSouceId] uniqueidentifier NULL,
    [ShiftId] uniqueidentifier NULL,
    [FaceDescriptor] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeFaceDetails] PRIMARY KEY ([EmployeeFaceDetailId]),
    CONSTRAINT [FK_EmployeeFaceDetails_EmployeeAttendanceSources_EmployeeAttendanceSouceId] FOREIGN KEY ([EmployeeAttendanceSouceId]) REFERENCES [dbo].[EmployeeAttendanceSources] ([EmployeeAttendanceSouceId]),
    CONSTRAINT [FK_EmployeeFaceDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeFaceDetails_Shifts_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [dbo].[Shifts] ([ShiftID])
);
GO

CREATE INDEX [IX_EmployeeFaceDetails_EmployeeAttendanceSouceId] ON [dbo].[EmployeeFaceDetails] ([EmployeeAttendanceSouceId]);
GO

CREATE INDEX [IX_EmployeeFaceDetails_EmployeeId] ON [dbo].[EmployeeFaceDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeFaceDetails_ShiftId] ON [dbo].[EmployeeFaceDetails] ([ShiftId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260101094557_addedkiosktable', N'6.0.20');
GO

COMMIT;
GO

