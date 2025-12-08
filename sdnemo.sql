BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_EmployeeCTCs] (
    [AuditId] uniqueidentifier NOT NULL,
    [EmployeeCtcId] uniqueidentifier NOT NULL,
    [SerialNumber] int NULL,
    [PayHeadTemplateId] uniqueidentifier NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EffectiveDate] datetime2 NOT NULL,
    [CtcAmount] decimal(18,2) NULL,
    [MonthlyCtcAmount] decimal(18,2) NULL,
    [Status] int NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(200) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_EmployeeCTCs] PRIMARY KEY ([AuditId]),
    CONSTRAINT [FK_Audit_EmployeeCTCs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Audit_EmployeeCTCs_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId])
);
GO

CREATE INDEX [IX_Audit_EmployeeCTCs_EmployeeId] ON [dbo].[Audit_EmployeeCTCs] ([EmployeeId]);
GO

CREATE INDEX [IX_Audit_EmployeeCTCs_PayHeadTemplateId] ON [dbo].[Audit_EmployeeCTCs] ([PayHeadTemplateId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251016071936_Auditemployeectc', N'6.0.20');
GO

COMMIT;
GO

