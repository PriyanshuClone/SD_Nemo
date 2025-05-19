IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240223091445_sprintdigitech')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240223091445_sprintdigitech', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[AddressDetailes] (
        [AddressId] uniqueidentifier NOT NULL,
        [AddressName] nvarchar(max) NOT NULL,
        [guidLocationId] uniqueidentifier NOT NULL,
        [AddressLine1] nvarchar(max) NOT NULL,
        [AddressLine2] nvarchar(max) NOT NULL,
        [AddressLine3] nvarchar(max) NOT NULL,
        [PinCode] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_AddressDetailes] PRIMARY KEY ([AddressId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[CompanyGroups] (
        [CompanyGroupId] uniqueidentifier NOT NULL,
        [CompanyGroupName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_CompanyGroups] PRIMARY KEY ([CompanyGroupId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Currencies] (
        [CurrencyId] uniqueidentifier NOT NULL,
        [CurrencyName] nvarchar(max) NOT NULL,
        [CurrencySymbol] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Currencies] PRIMARY KEY ([CurrencyId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[CustomFormulas] (
        [CustomFormulaId] uniqueidentifier NOT NULL,
        [CustomFormulaName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_CustomFormulas] PRIMARY KEY ([CustomFormulaId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Departments] (
        [DepartmentId] uniqueidentifier NOT NULL,
        [DepartmentName] nvarchar(max) NOT NULL,
        [DepartmentCode] int NOT NULL,
        [Description] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Designations] (
        [DesignationId] uniqueidentifier NOT NULL,
        [DesignationName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Designations] PRIMARY KEY ([DesignationId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeNomineeTypes] (
        [EmployeeNomineeTypeId] uniqueidentifier NOT NULL,
        [NomineeType] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeNomineeTypes] PRIMARY KEY ([EmployeeNomineeTypeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Employees] (
        [Id] nvarchar(450) NOT NULL,
        [FirstName] nvarchar(max) NULL,
        [LastName] nvarchar(max) NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItInvestmentSections] (
        [ItInvestmentSectionsId] uniqueidentifier NOT NULL,
        [InvestmentSectionName] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItInvestmentSections] PRIMARY KEY ([ItInvestmentSectionsId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItOtherSourcesOfIncomeHeads] (
        [ItOtherSourcesOfIncomeHeadId] uniqueidentifier NOT NULL,
        [OtherSourcesOfIncomeHeadName] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItOtherSourcesOfIncomeHeads] PRIMARY KEY ([ItOtherSourcesOfIncomeHeadId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[LeavesTypes] (
        [LeavesTypeId] uniqueidentifier NOT NULL,
        [LeaveTypeName] nvarchar(max) NOT NULL,
        [LeaveDisplayname] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_LeavesTypes] PRIMARY KEY ([LeavesTypeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Loans] (
        [LoanId] uniqueidentifier NOT NULL,
        [LoanName] nvarchar(max) NULL,
        [PerquisitesRate] decimal(18,2) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Loans] PRIMARY KEY ([LoanId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[LocationTypes] (
        [LocationTypeId] int NOT NULL IDENTITY,
        [LocationTypeName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_LocationTypes] PRIMARY KEY ([LocationTypeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[MinimumWagesCategories] (
        [MinimumWagesCategoryId] uniqueidentifier NOT NULL,
        [MinimumWagesCategoryName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_MinimumWagesCategories] PRIMARY KEY ([MinimumWagesCategoryId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeadGroups] (
        [PayHeadGroupId] uniqueidentifier NOT NULL,
        [PayHeadGroupName] nvarchar(max) NOT NULL,
        [RoundedOff] decimal(18,2) NOT NULL,
        [EffectiveDate] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PayHeadGroups] PRIMARY KEY ([PayHeadGroupId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeads] (
        [PayHeadId] uniqueidentifier NOT NULL,
        [PayHeadName] nvarchar(max) NOT NULL,
        [PayHeadDisplayName] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PayHeads] PRIMARY KEY ([PayHeadId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeadTemplates] (
        [PayHeadTemplateId] uniqueidentifier NOT NULL,
        [PayHeadTemplateName] nvarchar(max) NOT NULL,
        [PayHeadTemplateDescription] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PayHeadTemplates] PRIMARY KEY ([PayHeadTemplateId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PerquisitesHeads] (
        [PerquisitesHeadId] uniqueidentifier NOT NULL,
        [PerquisitesHeadName] nvarchar(max) NOT NULL,
        [PerquisitesDisplayName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PerquisitesHeads] PRIMARY KEY ([PerquisitesHeadId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ReimbursementsHeads] (
        [ReimbursementsHeadId] uniqueidentifier NOT NULL,
        [ReimbursementHeadName] nvarchar(max) NOT NULL,
        [ReimbursementDisplayName] nvarchar(max) NOT NULL,
        [MaximumReimbursableAmount] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ReimbursementsHeads] PRIMARY KEY ([ReimbursementsHeadId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Roles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[UtilityFinancialYears] (
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [FinancialYearStarts] nvarchar(max) NOT NULL,
        [FinancialYearEnds] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_UtilityFinancialYears] PRIMARY KEY ([UtilityFinancialYearId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Companies] (
        [CompanyId] uniqueidentifier NOT NULL,
        [CompanyName] nvarchar(max) NOT NULL,
        [CompanyCode] int NOT NULL,
        [CompanyGroupId] uniqueidentifier NOT NULL,
        [Industry] nvarchar(max) NOT NULL,
        [DateFormat] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [DateFieldSeperator] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Companies] PRIMARY KEY ([CompanyId]),
        CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [EmployeeClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_EmployeeClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmployeeClaims_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [EmployeeLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_EmployeeLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_EmployeeLogins_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItInvestmentOptions] (
        [ItInvestmentOptionsId] uniqueidentifier NOT NULL,
        [ItInvestmentSectionsId] uniqueidentifier NOT NULL,
        [InvestmentName] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItInvestmentOptions] PRIMARY KEY ([ItInvestmentOptionsId]),
        CONSTRAINT [FK_ItInvestmentOptions_ItInvestmentSections_ItInvestmentSectionsId] FOREIGN KEY ([ItInvestmentSectionsId]) REFERENCES [dbo].[ItInvestmentSections] ([ItInvestmentSectionsId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[LeavesPolicies] (
        [LeavesPolicyId] uniqueidentifier NOT NULL,
        [LeavesTypeId] uniqueidentifier NOT NULL,
        [NoOfLeavesAllowed] int NOT NULL,
        [Frequency] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_LeavesPolicies] PRIMARY KEY ([LeavesPolicyId]),
        CONSTRAINT [FK_LeavesPolicies_LeavesTypes_LeavesTypeId] FOREIGN KEY ([LeavesTypeId]) REFERENCES [dbo].[LeavesTypes] ([LeavesTypeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Locations] (
        [LocationId] uniqueidentifier NOT NULL,
        [ParentLocationId] uniqueidentifier NULL,
        [LocationName] nvarchar(max) NOT NULL,
        [PinCode] nvarchar(max) NULL,
        [LocationTypeId] int NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Locations] PRIMARY KEY ([LocationId]),
        CONSTRAINT [FK_Locations_LocationTypes_LocationTypeId] FOREIGN KEY ([LocationTypeId]) REFERENCES [dbo].[LocationTypes] ([LocationTypeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[BonusRules] (
        [BonusRuleId] uniqueidentifier NOT NULL,
        [BonusRuleLimit] decimal(18,2) NOT NULL,
        [BonusRate] decimal(18,2) NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_BonusRules] PRIMARY KEY ([BonusRuleId]),
        CONSTRAINT [FK_BonusRules_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[GratuityRules] (
        [GratuituRuleId] uniqueidentifier NOT NULL,
        [MaxGratuityAmount] decimal(18,2) NOT NULL,
        [NoOfDaysToCalculate] int NOT NULL,
        [NoOfDaysInMonth] int NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [GratuityRuleName] nvarchar(max) NOT NULL,
        [EligibilityLimitInYears] int NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_GratuityRules] PRIMARY KEY ([GratuituRuleId]),
        CONSTRAINT [FK_GratuityRules_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeadDetails] (
        [PayHeadDetailId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PayHeadDetails] PRIMARY KEY ([PayHeadDetailId]),
        CONSTRAINT [FK_PayHeadDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeadTemplateDetails] (
        [PayHeadTemplateDetailsId] uniqueidentifier NOT NULL,
        [PayHeadTemplateId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [PayHeadIdToCalculatePercentOn] uniqueidentifier NOT NULL,
        [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NOT NULL,
        [PayHeadValue] decimal(18,2) NOT NULL,
        [CustomFormulaId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PayHeadTemplateDetails] PRIMARY KEY ([PayHeadTemplateDetailsId]),
        CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [EmployeeRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_EmployeeRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_EmployeeRoles_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [RoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[CompanyBranches] (
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [AddressId] uniqueidentifier NULL,
        [CompanyBranchName] nvarchar(max) NOT NULL,
        [CurrencyId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_CompanyBranches] PRIMARY KEY ([CompanyBranchId]),
        CONSTRAINT [FK_CompanyBranches_AddressDetailes_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [dbo].[AddressDetailes] ([AddressId]),
        CONSTRAINT [FK_CompanyBranches_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currencies] ([CurrencyId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[MinimumWages] (
        [MinimumWagesId] uniqueidentifier NOT NULL,
        [MinWages] nvarchar(max) NOT NULL,
        [EffectiveDate] nvarchar(max) NOT NULL,
        [LocationId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_MinimumWages] PRIMARY KEY ([MinimumWagesId]),
        CONSTRAINT [FK_MinimumWages_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeadCalculations] (
        [PayHeadCalculationId] uniqueidentifier NOT NULL,
        [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NOT NULL,
        [PayHeadValue] nvarchar(max) NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [PayHeadDetailId] uniqueidentifier NOT NULL,
        [CustomFormulaId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PayHeadCalculations] PRIMARY KEY ([PayHeadCalculationId]),
        CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PayHeadCalculations_PayHeadDetails_PayHeadDetailId] FOREIGN KEY ([PayHeadDetailId]) REFERENCES [dbo].[PayHeadDetails] ([PayHeadDetailId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PayHeadCalculations_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[CompanyBranchContactDetailes] (
        [CompanyBranchContactDetailId] uniqueidentifier NOT NULL,
        [ContactPerson] nvarchar(max) NOT NULL,
        [PrimaryEmailId] nvarchar(max) NOT NULL,
        [SecondaryEmailId] nvarchar(max) NOT NULL,
        [PrimaryMobileNo] nvarchar(max) NOT NULL,
        [SecondaryMobileNo] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_CompanyBranchContactDetailes] PRIMARY KEY ([CompanyBranchContactDetailId]),
        CONSTRAINT [FK_CompanyBranchContactDetailes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[CompanyStatutoryIdentities] (
        [CompanyStatutoryIdentityNoId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CompanyPanNo] nvarchar(max) NOT NULL,
        [CompanyCinNo] nvarchar(max) NULL,
        [CompanyPfNo] nvarchar(max) NULL,
        [CompanyEsiNo] nvarchar(max) NULL,
        [CompanyTanNo] nvarchar(max) NULL,
        [CompanyTdsCircle] nvarchar(max) NULL,
        [CompanyAoCode] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_CompanyStatutoryIdentities] PRIMARY KEY ([CompanyStatutoryIdentityNoId]),
        CONSTRAINT [FK_CompanyStatutoryIdentities_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[CompanyTaxDeductors] (
        [CompanyTaxDeductorId] uniqueidentifier NOT NULL,
        [TaxDeductorName] nvarchar(max) NOT NULL,
        [TaxDeductorFatherName] nvarchar(max) NOT NULL,
        [TaxDeductorDesignation] nvarchar(max) NULL,
        [TaxDeductorMobileNo] nvarchar(max) NULL,
        [TaxDeductorEmailId] nvarchar(max) NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_CompanyTaxDeductors] PRIMARY KEY ([CompanyTaxDeductorId]),
        CONSTRAINT [FK_CompanyTaxDeductors_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeBasicDetailes] (
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeCode] nvarchar(max) NOT NULL,
        [DesignationId] uniqueidentifier NOT NULL,
        [EmployeeFirstName] nvarchar(max) NOT NULL,
        [EmployeeMiddleName] nvarchar(max) NULL,
        [EmployeeLastName] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeBasicDetailes] PRIMARY KEY ([EmployeeId]),
        CONSTRAINT [FK_EmployeeBasicDetailes_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EmployeeBasicDetailes_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Esirules] (
        [EsiRulesId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [EsiEffectiveDate] datetime2 NOT NULL,
        [EsiDeductionCycle] nvarchar(max) NOT NULL,
        [EsiEmployeeContributionRate] decimal(18,2) NOT NULL,
        [EsiEmployerContributionRate] decimal(18,2) NOT NULL,
        [EsiSalaryBasis] nvarchar(max) NULL,
        [EsiSalaryLimit] decimal(18,2) NULL,
        [IncludeEmployerContributionInCtc] bit NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Esirules] PRIMARY KEY ([EsiRulesId]),
        CONSTRAINT [FK_Esirules_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Esirules_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[LabourWelfares] (
        [LabourWelfareId] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [LabourWelfareEmployeeContribution] decimal(18,2) NOT NULL,
        [LabourWelfareEmployerContribution] decimal(18,2) NOT NULL,
        [LabourWelfareDeductionCycle] nvarchar(max) NOT NULL,
        [LabourWelfareStatus] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_LabourWelfares] PRIMARY KEY ([LabourWelfareId]),
        CONSTRAINT [FK_LabourWelfares_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE,
        CONSTRAINT [FK_LabourWelfares_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[PayHeadGroupMappings] (
        [PayHeadGroupMappingId] uniqueidentifier NOT NULL,
        [PayHeadGroupId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PayHeadGroupMappings] PRIMARY KEY ([PayHeadGroupMappingId]),
        CONSTRAINT [FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PayHeadGroupMappings_PayHeadGroups_PayHeadGroupId] FOREIGN KEY ([PayHeadGroupId]) REFERENCES [dbo].[PayHeadGroups] ([PayHeadGroupId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[Pfrules] (
        [PfRulesId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [PfEffectiveDate] nvarchar(max) NOT NULL,
        [PfDeductionCycle] nvarchar(max) NOT NULL,
        [PfEmployeeContributionRate] decimal(18,2) NOT NULL,
        [PfEmployerContributionRate] decimal(18,2) NOT NULL,
        [PfEmployerPensionRate] decimal(18,2) NOT NULL,
        [PfSalaryBasis] nvarchar(max) NOT NULL,
        [IncludeEmployerContributionInCtcCompanyValue] bit NOT NULL,
        [IncludeEdliInCtcCompanyValue] bit NOT NULL,
        [IncludePfAdminChargesInCtcCompanyValue] bit NOT NULL,
        [OverridePfEmployeeLevel] bit NOT NULL,
        [PfsalaryLimit] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Pfrules] PRIMARY KEY ([PfRulesId]),
        CONSTRAINT [FK_Pfrules_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Pfrules_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ProfessionalTaxes] (
        [ProfessionalTaxId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [ProfessionalTaxState] nvarchar(max) NOT NULL,
        [ProfessionalTaxDeductionCycle] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ProfessionalTaxes] PRIMARY KEY ([ProfessionalTaxId]),
        CONSTRAINT [FK_ProfessionalTaxes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeAllowedLeaves] (
        [EmployeeAllowedLeavesId] uniqueidentifier NOT NULL,
        [LeavesPolicyId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeAllowedLeaves] PRIMARY KEY ([EmployeeAllowedLeavesId]),
        CONSTRAINT [FK_EmployeeAllowedLeaves_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeAllowedLeaves_LeavesPolicies_LeavesPolicyId] FOREIGN KEY ([LeavesPolicyId]) REFERENCES [dbo].[LeavesPolicies] ([LeavesPolicyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeAttendances] (
        [EmployeeAttendanceId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [AttendanceMonth] nvarchar(max) NULL,
        [PresentDays] int NOT NULL,
        [AbsentDays] int NOT NULL,
        [Holidays] int NOT NULL,
        [WeekOffDays] int NOT NULL,
        [CompOffDays] int NOT NULL,
        [LeavesAvailed] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeAttendances] PRIMARY KEY ([EmployeeAttendanceId]),
        CONSTRAINT [FK_EmployeeAttendances_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeBankDetailes] (
        [EmployeeBankDetailId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [AccountNumber] nvarchar(max) NOT NULL,
        [Ifsccode] nvarchar(max) NOT NULL,
        [MicrCode] nvarchar(max) NULL,
        [AccountHolderName] nvarchar(max) NOT NULL,
        [BranchName] nvarchar(max) NOT NULL,
        [BranchAddress] nvarchar(max) NULL,
        [Bank] nvarchar(max) NOT NULL,
        [AccountType] nvarchar(max) NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        [PaymentType] nvarchar(max) NULL,
        [CancelledCheque] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeBankDetailes] PRIMARY KEY ([EmployeeBankDetailId]),
        CONSTRAINT [FK_EmployeeBankDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeContactDetailes] (
        [EmployeeContactDetailsId] uniqueidentifier NOT NULL,
        [AddressId] uniqueidentifier NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [WorkEmailId] nvarchar(max) NOT NULL,
        [PersonalEmailId] nvarchar(max) NULL,
        [PrimaryMobileNo] nvarchar(max) NULL,
        [SecondaryMobileNo] nvarchar(max) NOT NULL,
        [WorkPhoneNo] nvarchar(max) NULL,
        [ExtensionNo] int NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeContactDetailes] PRIMARY KEY ([EmployeeContactDetailsId]),
        CONSTRAINT [FK_EmployeeContactDetailes_AddressDetailes_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [dbo].[AddressDetailes] ([AddressId]),
        CONSTRAINT [FK_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeCtcs] (
        [EmployeeCtcId] uniqueidentifier NOT NULL,
        [PayHeadTemplateId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EffectiveDate] datetime2 NOT NULL,
        [CtcAmount] decimal(18,2) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeCtcs] PRIMARY KEY ([EmployeeCtcId]),
        CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeEducationDetails] (
        [EmployeeEducationDetailsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NULL,
        [EmployeeQualification] nvarchar(max) NULL,
        [EmployeeYearOfPassing] int NULL,
        [EmployeeBoardOrUniversity] nvarchar(max) NULL,
        [EmployeePercentageSecured] decimal(18,2) NULL,
        [EmployeeCgpasecured] decimal(18,2) NULL,
        [EmployeeCertificateImage] nvarchar(max) NULL,
        [EmployeeMarksheetImage] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeEducationDetails] PRIMARY KEY ([EmployeeEducationDetailsId]),
        CONSTRAINT [FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [EmployeeEsiDetails] (
        [EmployeeEsiDetailId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeEsiEffectiveDate] nvarchar(max) NOT NULL,
        [IncludeEsiEmployerContributionInCtcOverruleCompanyValue] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeEsiDetails] PRIMARY KEY ([EmployeeEsiDetailId]),
        CONSTRAINT [FK_EmployeeEsiDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeFamilyDetailes] (
        [EmployeeFamilyId] uniqueidentifier NOT NULL,
        [MemberName] nvarchar(max) NOT NULL,
        [MemberRelation] nvarchar(max) NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeFamilyDetailes] PRIMARY KEY ([EmployeeFamilyId]),
        CONSTRAINT [FK_EmployeeFamilyDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeGratuities] (
        [EmployeeGratuityId] uniqueidentifier NOT NULL,
        [gratuityLimit] decimal(18,2) NOT NULL,
        [gratuityAmount] decimal(18,2) NOT NULL,
        [EmployerMaxGratuityAmount] decimal(18,2) NOT NULL,
        [yearsServed] int NOT NULL,
        [monthsServed] int NOT NULL,
        [OverrideMaxGratutityAmount] bit NOT NULL,
        [Status] int NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [GratuituRuleId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeGratuities] PRIMARY KEY ([EmployeeGratuityId]),
        CONSTRAINT [FK_EmployeeGratuities_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeGratuities_GratuityRules_GratuituRuleId] FOREIGN KEY ([GratuituRuleId]) REFERENCES [dbo].[GratuityRules] ([GratuituRuleId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeIdentificationProofs] (
        [EmployeeIdentificationProofId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeIdentificationType] nvarchar(max) NOT NULL,
        [EmployeeIdentificationNo] nvarchar(max) NOT NULL,
        [EmployeeIdentificationProofImage] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeIdentificationProofs] PRIMARY KEY ([EmployeeIdentificationProofId]),
        CONSTRAINT [FK_EmployeeIdentificationProofs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeLoanPayments] (
        [EmployeeLoanPayementId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [LoanAmount] decimal(18,2) NOT NULL,
        [LoanTenure] int NOT NULL,
        [InstallmentAmount] decimal(18,2) NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeLoanPayments] PRIMARY KEY ([EmployeeLoanPayementId]),
        CONSTRAINT [FK_EmployeeLoanPayments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeLoanPayments_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeMonthlyPays] (
        [EmployeeMonthlyPayId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeAttendanceId] uniqueidentifier NOT NULL,
        [GuidEmployeeCtcdetailsId] uniqueidentifier NOT NULL,
        [PayMonth] nvarchar(max) NOT NULL,
        [Remarks] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeMonthlyPays] PRIMARY KEY ([EmployeeMonthlyPayId]),
        CONSTRAINT [FK_EmployeeMonthlyPays_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeePerquisites] (
        [EmployeePerquisiteId] uniqueidentifier NOT NULL,
        [PerquisitesHeadId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [ValueOfPerquisitesAsPerRule] decimal(18,2) NOT NULL,
        [AmountRecoveredFromEmployee] decimal(18,2) NOT NULL,
        [AmountChargableToTax] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeePerquisites] PRIMARY KEY ([EmployeePerquisiteId]),
        CONSTRAINT [FK_EmployeePerquisites_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeePerquisites_PerquisitesHeads_PerquisitesHeadId] FOREIGN KEY ([PerquisitesHeadId]) REFERENCES [dbo].[PerquisitesHeads] ([PerquisitesHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeePersonalDetails] (
        [EmployeePersonalDetailsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeDob] nvarchar(max) NULL,
        [GenderId] nvarchar(max) NOT NULL,
        [MaritalStatus] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [EmployeeNationality] nvarchar(max) NOT NULL,
        [EmployeeBloodGroup] nvarchar(max) NULL,
        [EmployeePhoto] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeePersonalDetails] PRIMARY KEY ([EmployeePersonalDetailsId]),
        CONSTRAINT [FK_EmployeePersonalDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeePfDetails] (
        [EmployeePfDetailsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeePfApplicable] bit NOT NULL,
        [EmployeePfEffectiveDate] nvarchar(max) NULL,
        [IncludeEdliInCtcOverruleCompanyValue] bit NULL,
        [IncludePfAdminChargesInCtcOverruleCompanyValue] bit NULL,
        [IncludePfEmployerContributionInCtcOverruleCompanyValue] bit NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeePfDetails] PRIMARY KEY ([EmployeePfDetailsId]),
        CONSTRAINT [FK_EmployeePfDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeReimbursements] (
        [EmployeeReimbursementId] uniqueidentifier NOT NULL,
        [ReimbursementsHeadId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [ReimbursementAmount] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [BillNo] nvarchar(max) NOT NULL,
        [ProofImage] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeReimbursements] PRIMARY KEY ([EmployeeReimbursementId]),
        CONSTRAINT [FK_EmployeeReimbursements_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeReimbursements_ReimbursementsHeads_ReimbursementsHeadId] FOREIGN KEY ([ReimbursementsHeadId]) REFERENCES [dbo].[ReimbursementsHeads] ([ReimbursementsHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeStatutoryIdentityNos] (
        [EmployeeStatutoryIdentityNoId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeePanno] nvarchar(max) NULL,
        [EmployeePfno] nvarchar(max) NULL,
        [EmployeeUanno] nvarchar(max) NULL,
        [EmployeeEsino] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeStatutoryIdentityNos] PRIMARY KEY ([EmployeeStatutoryIdentityNoId]),
        CONSTRAINT [FK_EmployeeStatutoryIdentityNos_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeVpfDetails] (
        [EmployeeVpfDetailsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeVpfEffectiveDate] nvarchar(max) NOT NULL,
        [EmployeeVpfFixedOrPercent] nvarchar(max) NOT NULL,
        [EmployeeVpfAmount] decimal(18,2) NULL,
        [EmployeeVpfPercent] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeVpfDetails] PRIMARY KEY ([EmployeeVpfDetailsId]),
        CONSTRAINT [FK_EmployeeVpfDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItHomeLoanRepayments] (
        [ItHomeLoanRepaymentId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [DeclaredPrincipalPaid] decimal(18,2) NOT NULL,
        [ActualPrincipalPaid] decimal(18,2) NOT NULL,
        [DeclaredInterestPaid] decimal(18,2) NOT NULL,
        [ActualInterestPaid] decimal(18,2) NOT NULL,
        [LenderName] nvarchar(max) NOT NULL,
        [LenderPan] nvarchar(max) NOT NULL,
        [IsPropertySelfOccupied] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItHomeLoanRepayments] PRIMARY KEY ([ItHomeLoanRepaymentId]),
        CONSTRAINT [FK_ItHomeLoanRepayments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItHomeLoanRepayments_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItHouseRents] (
        [ItHouseRentId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [RentalPeriodFrom] nvarchar(max) NOT NULL,
        [RentalPeriodTo] nvarchar(max) NOT NULL,
        [DeclaredRentPerMonth] decimal(18,2) NOT NULL,
        [ActualRentPaid] decimal(18,2) NOT NULL,
        [Address] nvarchar(max) NOT NULL,
        [LandlordName] nvarchar(max) NOT NULL,
        [LandlordPan] nvarchar(max) NOT NULL,
        [MetroOrNonMetroCity] bit NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItHouseRents] PRIMARY KEY ([ItHouseRentId]),
        CONSTRAINT [FK_ItHouseRents_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItInvestmentAmounts] (
        [ItInvestmentAmountId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NULL,
        [ItInvestmentOptionsId] uniqueidentifier NOT NULL,
        [DeclaredInvestmentAmount] decimal(18,2) NOT NULL,
        [ActualInvestmentAmount] decimal(18,2) NOT NULL,
        [DeclaredEligibleForDeduction] decimal(18,2) NOT NULL,
        [ActualEligibleForDeduction] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItInvestmentAmounts] PRIMARY KEY ([ItInvestmentAmountId]),
        CONSTRAINT [FK_ItInvestmentAmounts_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
        CONSTRAINT [FK_ItInvestmentAmounts_ItInvestmentOptions_ItInvestmentOptionsId] FOREIGN KEY ([ItInvestmentOptionsId]) REFERENCES [dbo].[ItInvestmentOptions] ([ItInvestmentOptionsId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItInvestmentAmounts_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItOtherSourcesOfIncomeAmounts] (
        [ItOtherSourcesOfIncomeAmountId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [ItOtherSourcesOfIncomeHeadId] uniqueidentifier NOT NULL,
        [OtheSourcesOfIncomeDeclaredAmount] decimal(18,2) NOT NULL,
        [OtheSourcesOfIncomeActualAmount] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItOtherSourcesOfIncomeAmounts] PRIMARY KEY ([ItOtherSourcesOfIncomeAmountId]),
        CONSTRAINT [FK_ItOtherSourcesOfIncomeAmounts_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeads_ItOtherSourcesOfIncomeHeadId] FOREIGN KEY ([ItOtherSourcesOfIncomeHeadId]) REFERENCES [dbo].[ItOtherSourcesOfIncomeHeads] ([ItOtherSourcesOfIncomeHeadId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItPreviousEmployments] (
        [ItPreviousEmploymentId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [IncomeAfterExemptions] decimal(18,2) NOT NULL,
        [IncomeTaxAmount] decimal(18,2) NOT NULL,
        [ProfessionalTaxAmount] decimal(18,2) NOT NULL,
        [EmployeePfamount] decimal(18,2) NOT NULL,
        [LeaveEncashmentAmountExemptions] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItPreviousEmployments] PRIMARY KEY ([ItPreviousEmploymentId]),
        CONSTRAINT [FK_ItPreviousEmployments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItPreviousEmployments_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ProfessionalTaxSlabs] (
        [ProfessionalTaxSlabId] uniqueidentifier NOT NULL,
        [ProfessionalTaxId] uniqueidentifier NOT NULL,
        [ProfessionalTaxSlabFrequency] nvarchar(max) NOT NULL,
        [ProfessioanlTaxGrossSalarySlab] nvarchar(max) NOT NULL,
        [ProfessionalTaxBasisFixedOrPercent] nvarchar(max) NOT NULL,
        [ProfessionalTaxAmount] decimal(18,2) NULL,
        [ProfessionalTaxPercent] decimal(18,2) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ProfessionalTaxSlabs] PRIMARY KEY ([ProfessionalTaxSlabId]),
        CONSTRAINT [FK_ProfessionalTaxSlabs_ProfessionalTaxes_ProfessionalTaxId] FOREIGN KEY ([ProfessionalTaxId]) REFERENCES [dbo].[ProfessionalTaxes] ([ProfessionalTaxId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeLeavesTakens] (
        [EmployeeLeavesTakenId] uniqueidentifier NOT NULL,
        [EmployeeAllowedLeavesId] uniqueidentifier NOT NULL,
        [NoOfLeavesTaken] int NOT NULL,
        [DateOfLeave] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeLeavesTakens] PRIMARY KEY ([EmployeeLeavesTakenId]),
        CONSTRAINT [FK_EmployeeLeavesTakens_EmployeeAllowedLeaves_EmployeeAllowedLeavesId] FOREIGN KEY ([EmployeeAllowedLeavesId]) REFERENCES [dbo].[EmployeeAllowedLeaves] ([EmployeeAllowedLeavesId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeCtcDetails] (
        [EmployeeCtcDetailId] uniqueidentifier NOT NULL,
        [EmployeeCtcId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [Value] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeCtcDetails] PRIMARY KEY ([EmployeeCtcDetailId]),
        CONSTRAINT [FK_EmployeeCtcDetails_EmployeeCtcs_EmployeeCtcId] FOREIGN KEY ([EmployeeCtcId]) REFERENCES [dbo].[EmployeeCtcs] ([EmployeeCtcId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeFamilyContactDetailes] (
        [EmployeeContactDetailsFamilyId] uniqueidentifier NOT NULL,
        [EmployeeFamilyId] uniqueidentifier NOT NULL,
        [WorkEmailId] nvarchar(max) NULL,
        [PersonalEmailId] nvarchar(max) NULL,
        [PrimaryMobileNo] nvarchar(max) NOT NULL,
        [SecondaryMobileNo] nvarchar(max) NULL,
        [WorkPhoneNo] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeFamilyContactDetailes] PRIMARY KEY ([EmployeeContactDetailsFamilyId]),
        CONSTRAINT [FK_EmployeeFamilyContactDetailes_EmployeeFamilyDetailes_EmployeeFamilyId] FOREIGN KEY ([EmployeeFamilyId]) REFERENCES [dbo].[EmployeeFamilyDetailes] ([EmployeeFamilyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeNominees] (
        [EmployeeNomineeId] uniqueidentifier NOT NULL,
        [EmployeeFamilyId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeNomineeTypeId] uniqueidentifier NOT NULL,
        [NomineePercentOfShare] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeNominees] PRIMARY KEY ([EmployeeNomineeId]),
        CONSTRAINT [FK_EmployeeNominees_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeNominees_EmployeeFamilyDetailes_EmployeeFamilyId] FOREIGN KEY ([EmployeeFamilyId]) REFERENCES [dbo].[EmployeeFamilyDetailes] ([EmployeeFamilyId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EmployeeNominees_EmployeeNomineeTypes_EmployeeNomineeTypeId] FOREIGN KEY ([EmployeeNomineeTypeId]) REFERENCES [dbo].[EmployeeNomineeTypes] ([EmployeeNomineeTypeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[EmployeeLoanRecoveries] (
        [EmployeeLoanRecoveryId] uniqueidentifier NOT NULL,
        [EmployeeLoanPayementId] uniqueidentifier NOT NULL,
        [PayHeadDeductionId] uniqueidentifier NOT NULL,
        [DateOfReceipt] nvarchar(max) NOT NULL,
        [InstallmentDue] decimal(18,2) NULL,
        [AmountRecovered] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeLoanRecoveries] PRIMARY KEY ([EmployeeLoanRecoveryId]),
        CONSTRAINT [FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId] FOREIGN KEY ([EmployeeLoanPayementId]) REFERENCES [dbo].[EmployeeLoanPayments] ([EmployeeLoanPayementId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId] FOREIGN KEY ([PayHeadDeductionId]) REFERENCES [dbo].[PayHeadDetails] ([PayHeadDetailId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE TABLE [dbo].[ItRentalIncomes] (
        [ItRentalIncomeId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [ItHomeLoanRepaymentId] uniqueidentifier NOT NULL,
        [Address] nvarchar(max) NOT NULL,
        [AnnualRentRecd] nvarchar(max) NOT NULL,
        [MunicipalTaxesPaid] decimal(18,2) NOT NULL,
        [StandardDeductionRate] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItRentalIncomes] PRIMARY KEY ([ItRentalIncomeId]),
        CONSTRAINT [FK_ItRentalIncomes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItRentalIncomes_ItHomeLoanRepayments_ItHomeLoanRepaymentId] FOREIGN KEY ([ItHomeLoanRepaymentId]) REFERENCES [dbo].[ItHomeLoanRepayments] ([ItHomeLoanRepaymentId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ItRentalIncomes_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_BonusRules_PayHeadId] ON [dbo].[BonusRules] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_Companies_CompanyGroupId] ON [dbo].[Companies] ([CompanyGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_CompanyBranchContactDetailes_CompanyBranchId] ON [dbo].[CompanyBranchContactDetailes] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_CompanyBranches_AddressId] ON [dbo].[CompanyBranches] ([AddressId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_CompanyBranches_CompanyId] ON [dbo].[CompanyBranches] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_CompanyBranches_CurrencyId] ON [dbo].[CompanyBranches] ([CurrencyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_CompanyStatutoryIdentities_CompanyBranchId] ON [dbo].[CompanyStatutoryIdentities] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_CompanyTaxDeductors_CompanyBranchId] ON [dbo].[CompanyTaxDeductors] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeAllowedLeaves_EmployeeId] ON [dbo].[EmployeeAllowedLeaves] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeAllowedLeaves_LeavesPolicyId] ON [dbo].[EmployeeAllowedLeaves] ([LeavesPolicyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeAttendances_EmployeeId] ON [dbo].[EmployeeAttendances] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeBankDetailes_EmployeeId] ON [dbo].[EmployeeBankDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_CompanyBranchId] ON [dbo].[EmployeeBasicDetailes] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_CompanyId] ON [dbo].[EmployeeBasicDetailes] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_DesignationId] ON [dbo].[EmployeeBasicDetailes] ([DesignationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeClaims_UserId] ON [EmployeeClaims] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeContactDetailes_AddressId] ON [dbo].[EmployeeContactDetailes] ([AddressId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeContactDetailes_EmployeeId] ON [dbo].[EmployeeContactDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeCtcDetails_EmployeeCtcId] ON [dbo].[EmployeeCtcDetails] ([EmployeeCtcId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeCtcs_PayHeadTemplateId] ON [dbo].[EmployeeCtcs] ([PayHeadTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeEducationDetails_EmployeeId] ON [dbo].[EmployeeEducationDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeEsiDetails_EmployeeId] ON [EmployeeEsiDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeFamilyContactDetailes_EmployeeFamilyId] ON [dbo].[EmployeeFamilyContactDetailes] ([EmployeeFamilyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeFamilyDetailes_EmployeeId] ON [dbo].[EmployeeFamilyDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeGratuities_EmployeeId] ON [dbo].[EmployeeGratuities] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeGratuities_GratuituRuleId] ON [dbo].[EmployeeGratuities] ([GratuituRuleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeIdentificationProofs_EmployeeId] ON [dbo].[EmployeeIdentificationProofs] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeLeavesTakens_EmployeeAllowedLeavesId] ON [dbo].[EmployeeLeavesTakens] ([EmployeeAllowedLeavesId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeLoanPayments_EmployeeId] ON [dbo].[EmployeeLoanPayments] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeLoanPayments_LoanId] ON [dbo].[EmployeeLoanPayments] ([LoanId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanPayementId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRecoveries_PayHeadDeductionId] ON [dbo].[EmployeeLoanRecoveries] ([PayHeadDeductionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeLogins_UserId] ON [EmployeeLogins] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeMonthlyPays_EmployeeId] ON [dbo].[EmployeeMonthlyPays] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeNominees_EmployeeFamilyId] ON [dbo].[EmployeeNominees] ([EmployeeFamilyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeNominees_EmployeeId] ON [dbo].[EmployeeNominees] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeNominees_EmployeeNomineeTypeId] ON [dbo].[EmployeeNominees] ([EmployeeNomineeTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeePerquisites_EmployeeId] ON [dbo].[EmployeePerquisites] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeePerquisites_PerquisitesHeadId] ON [dbo].[EmployeePerquisites] ([PerquisitesHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeePersonalDetails_EmployeeId] ON [dbo].[EmployeePersonalDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeePfDetails_EmployeeId] ON [dbo].[EmployeePfDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeReimbursements_EmployeeId] ON [dbo].[EmployeeReimbursements] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeReimbursements_ReimbursementsHeadId] ON [dbo].[EmployeeReimbursements] ([ReimbursementsHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeRoles_RoleId] ON [EmployeeRoles] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [EmailIndex] ON [dbo].[Employees] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[Employees] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeStatutoryIdentityNos_EmployeeId] ON [dbo].[EmployeeStatutoryIdentityNos] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_EmployeeVpfDetails_EmployeeId] ON [dbo].[EmployeeVpfDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_Esirules_CompanyBranchId] ON [dbo].[Esirules] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_Esirules_CompanyId] ON [dbo].[Esirules] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_GratuityRules_PayHeadId] ON [dbo].[GratuityRules] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItHomeLoanRepayments_EmployeeId] ON [dbo].[ItHomeLoanRepayments] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItHomeLoanRepayments_UtilityFinancialYearId] ON [dbo].[ItHomeLoanRepayments] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItHouseRents_EmployeeId] ON [dbo].[ItHouseRents] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItInvestmentAmounts_EmployeeId] ON [dbo].[ItInvestmentAmounts] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItInvestmentAmounts_ItInvestmentOptionsId] ON [dbo].[ItInvestmentAmounts] ([ItInvestmentOptionsId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItInvestmentAmounts_UtilityFinancialYearId] ON [dbo].[ItInvestmentAmounts] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItInvestmentOptions_ItInvestmentSectionsId] ON [dbo].[ItInvestmentOptions] ([ItInvestmentSectionsId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_EmployeeId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeadId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([ItOtherSourcesOfIncomeHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYearId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItPreviousEmployments_EmployeeId] ON [dbo].[ItPreviousEmployments] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItPreviousEmployments_UtilityFinancialYearId] ON [dbo].[ItPreviousEmployments] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItRentalIncomes_EmployeeId] ON [dbo].[ItRentalIncomes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItRentalIncomes_ItHomeLoanRepaymentId] ON [dbo].[ItRentalIncomes] ([ItHomeLoanRepaymentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ItRentalIncomes_UtilityFinancialYearId] ON [dbo].[ItRentalIncomes] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_LabourWelfares_CompanyBranchId] ON [dbo].[LabourWelfares] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_LabourWelfares_CompanyId] ON [dbo].[LabourWelfares] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_LeavesPolicies_LeavesTypeId] ON [dbo].[LeavesPolicies] ([LeavesTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_Locations_LocationTypeId] ON [dbo].[Locations] ([LocationTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_MinimumWages_LocationId] ON [dbo].[MinimumWages] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadCalculations_CustomFormulaId] ON [dbo].[PayHeadCalculations] ([CustomFormulaId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadCalculations_PayHeadDetailId] ON [dbo].[PayHeadCalculations] ([PayHeadDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadCalculations_PayHeadId] ON [dbo].[PayHeadCalculations] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadDetails_PayHeadId] ON [dbo].[PayHeadDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadGroupMappings_CompanyBranchId] ON [dbo].[PayHeadGroupMappings] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadGroupMappings_PayHeadGroupId] ON [dbo].[PayHeadGroupMappings] ([PayHeadGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails] ([CustomFormulaId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_Pfrules_CompanyBranchId] ON [dbo].[Pfrules] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_Pfrules_CompanyId] ON [dbo].[Pfrules] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ProfessionalTaxes_CompanyBranchId] ON [dbo].[ProfessionalTaxes] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_ProfessionalTaxSlabs_ProfessionalTaxId] ON [dbo].[ProfessionalTaxSlabs] ([ProfessionalTaxId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413142139_sprintdigitechcopyright')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240413142139_sprintdigitechcopyright', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [EligibilityMaxSalaryLimit] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [EligibilityMinSalaryLimit] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [IsIncludeInCTC] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [IsOverrideAtCompanyLevel] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [IsOverrideAtEmployeeLevel] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [MaxSalaryAmt] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [MinSalaryAmt] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [PayHeadFrequency] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [PayHeadGroupId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [PayHeadMaxAmount] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [PayHeadMaxSalaryAmountAsPerCompany] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [PayHeadMaxSalaryAmountEmployee] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [PayHeadType] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    CREATE INDEX [IX_PayHeads_PayHeadGroupId] ON [dbo].[PayHeads] ([PayHeadGroupId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD CONSTRAINT [FK_PayHeads_PayHeadGroups_PayHeadGroupId] FOREIGN KEY ([PayHeadGroupId]) REFERENCES [dbo].[PayHeadGroups] ([PayHeadGroupId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240413143702_SolvedIssu_priyanshu')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240413143702_SolvedIssu_priyanshu', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240416053659_changeFieldPayheadCalculation')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadCalculationBasedOnFixedOrPercent');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [PayHeadCalculationBasedOnFixedOrPercent];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240416053659_changeFieldPayheadCalculation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240416053659_changeFieldPayheadCalculation', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240416053822_FieldPayheadCalculationType')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD [CalculationType] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240416053822_FieldPayheadCalculationType')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240416053822_FieldPayheadCalculationType', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240421050230_FieldPayheadtempltedetail')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadIdToCalculatePercentOn');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadIdToCalculatePercentOn];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240421050230_FieldPayheadtempltedetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240421050230_FieldPayheadtempltedetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240421051458_PayheadtempltedetailChnagefield')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadCalculationId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240421051458_PayheadtempltedetailChnagefield')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadCalculationId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadCalculationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240421051458_PayheadtempltedetailChnagefield')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadCalculations_PayHeadCalculationId] FOREIGN KEY ([PayHeadCalculationId]) REFERENCES [dbo].[PayHeadCalculations] ([PayHeadCalculationId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240421051458_PayheadtempltedetailChnagefield')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240421051458_PayheadtempltedetailChnagefield', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240504064402_newattendence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD [ArrearDays] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240504064402_newattendence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD [Statu] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240504064402_newattendence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD [TotalDaysPayable] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240504064402_newattendence')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240504064402_newattendence', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240518045309_employeectc')
BEGIN
    CREATE INDEX [IX_EmployeeCtcDetails_PayHeadId] ON [dbo].[EmployeeCtcDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240518045309_employeectc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcDetails] ADD CONSTRAINT [FK_EmployeeCtcDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240518045309_employeectc')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240518045309_employeectc', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240523091746_payheadcalculationfield')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240523091746_payheadcalculationfield')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'CustomFormulaId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] ALTER COLUMN [CustomFormulaId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240523091746_payheadcalculationfield')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240523091746_payheadcalculationfield')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240523091746_payheadcalculationfield', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    DROP INDEX [IX_EmployeeLoanRecoveries_PayHeadDeductionId] ON [dbo].[EmployeeLoanRecoveries];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'PayHeadDeductionId');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [PayHeadDeductionId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    EXEC sp_rename N'[dbo].[EmployeeLoanRecoveries].[InstallmentDue]', N'InstallmentAmountDue', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[Loans] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [DueDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'InstallmentAmount');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [dbo].[EmployeeLoanPayments] ALTER COLUMN [InstallmentAmount] decimal(18,2) NOT NULL;
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD DEFAULT 0.0 FOR [InstallmentAmount];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [Balance] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [DateofPayment] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [EMIEnddate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [EMIStartdate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [Remarks] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    CREATE INDEX [IX_Loans_PayHeadId] ON [dbo].[Loans] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [FK_Loans_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240524042704_loan')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240524042704_loan', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527062817_salary')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240527062817_salary', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE TABLE [dbo].[Salaries] (
        [SalaryID] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NULL,
        [Month] nvarchar(max) NOT NULL,
        [BranchId] uniqueidentifier NOT NULL,
        [EmployeeAttendanceId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [EmployeeCtcDetailId] uniqueidentifier NOT NULL,
        [EmployeeLoanRecoveryId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Salaries] PRIMARY KEY ([SalaryID]),
        CONSTRAINT [FK_Salaries_CompanyBranches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Salaries_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Salaries_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
        CONSTRAINT [FK_Salaries_EmployeeCtcDetails_EmployeeCtcDetailId] FOREIGN KEY ([EmployeeCtcDetailId]) REFERENCES [dbo].[EmployeeCtcDetails] ([EmployeeCtcDetailId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Salaries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId] FOREIGN KEY ([EmployeeLoanRecoveryId]) REFERENCES [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanRecoveryId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Salaries_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE INDEX [IX_Salaries_BranchId] ON [dbo].[Salaries] ([BranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE INDEX [IX_Salaries_EmployeeAttendanceId] ON [dbo].[Salaries] ([EmployeeAttendanceId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE INDEX [IX_Salaries_EmployeeCtcDetailId] ON [dbo].[Salaries] ([EmployeeCtcDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE INDEX [IX_Salaries_EmployeeId] ON [dbo].[Salaries] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE INDEX [IX_Salaries_EmployeeLoanRecoveryId] ON [dbo].[Salaries] ([EmployeeLoanRecoveryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    CREATE INDEX [IX_Salaries_PayHeadId] ON [dbo].[Salaries] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240527063935_salarytabel')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240527063935_salarytabel', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529053434_removeforegnkey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529053434_removeforegnkey')
BEGIN
    DROP INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529053434_removeforegnkey')
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadId');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529053434_removeforegnkey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240529053434_removeforegnkey', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529054505_payheadtemplatemapping')
BEGIN
    CREATE TABLE [dbo].[PayHeadTemplateMappings] (
        [PayHeadTemplateMappingId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_PayHeadTemplateMappings] PRIMARY KEY ([PayHeadTemplateMappingId]),
        CONSTRAINT [FK_PayHeadTemplateMappings_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529054505_payheadtemplatemapping')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateMappings_PayHeadId] ON [dbo].[PayHeadTemplateMappings] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529054505_payheadtemplatemapping')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240529054505_payheadtemplatemapping', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529055456_addforegnkey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadTemplateMappingId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529055456_addforegnkey')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateMappingId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateMappingId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529055456_addforegnkey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplateMappings_PayHeadTemplateMappingId] FOREIGN KEY ([PayHeadTemplateMappingId]) REFERENCES [dbo].[PayHeadTemplateMappings] ([PayHeadTemplateMappingId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240529055456_addforegnkey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240529055456_addforegnkey', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530112559_changesintempaletdetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadCalculations_PayHeadCalculationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530112559_changesintempaletdetail')
BEGIN
    DROP INDEX [IX_PayHeadTemplateDetails_PayHeadCalculationId] ON [dbo].[PayHeadTemplateDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530112559_changesintempaletdetail')
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadCalculationId');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadCalculationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530112559_changesintempaletdetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240530112559_changesintempaletdetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530113843_templatedetailForegnKey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530113843_templatedetailForegnKey')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530113843_templatedetailForegnKey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240530113843_templatedetailForegnKey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240530113843_templatedetailForegnKey', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240605063254_nullpayhead')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240605063254_nullpayhead', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240606101811_chnagepayheadcalculation')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240606101811_chnagepayheadcalculation')
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadId');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] ALTER COLUMN [PayHeadId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240606101811_chnagepayheadcalculation')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD CONSTRAINT [FK_PayHeadCalculations_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240606101811_chnagepayheadcalculation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240606101811_chnagepayheadcalculation', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240610114212_EmployeeDetails')
BEGIN
    DROP INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240610114212_EmployeeDetails')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [LoansLoanId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240610114212_EmployeeDetails')
BEGIN
    CREATE INDEX [IX_EmployeeLoanPayments_LoansLoanId] ON [dbo].[EmployeeLoanPayments] ([LoansLoanId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240610114212_EmployeeDetails')
BEGIN
    CREATE UNIQUE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240610114212_EmployeeDetails')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD CONSTRAINT [FK_EmployeeLoanPayments_Loans_LoansLoanId] FOREIGN KEY ([LoansLoanId]) REFERENCES [dbo].[Loans] ([LoanId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240610114212_EmployeeDetails')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240610114212_EmployeeDetails', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240612050943_updateinEmployeloanPayment')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [FK_EmployeeLoanPayments_Loans_LoansLoanId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240612050943_updateinEmployeloanPayment')
BEGIN
    DROP INDEX [IX_EmployeeLoanPayments_LoansLoanId] ON [dbo].[EmployeeLoanPayments];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240612050943_updateinEmployeloanPayment')
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'LoansLoanId');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [dbo].[EmployeeLoanPayments] DROP COLUMN [LoansLoanId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240612050943_updateinEmployeloanPayment')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240612050943_updateinEmployeloanPayment', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    DROP INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadTemplateId');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadTemplateId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [PayHeadTemplateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateMappings_PayHeadTemplateId] ON [dbo].[PayHeadTemplateMappings] ([PayHeadTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD CONSTRAINT [FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622060515_templatemappingchnages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240622060515_templatemappingchnages', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622094707_payheadtemplatedetailForegnKey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadTemplateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622094707_payheadtemplatedetailForegnKey')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622094707_payheadtemplatedetailForegnKey')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240622094707_payheadtemplatedetailForegnKey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240622094707_payheadtemplatedetailForegnKey', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104339_removeforengkey_template')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104339_removeforengkey_template')
BEGIN
    DROP INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104339_removeforengkey_template')
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'CustomFormulaId');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104339_removeforengkey_template')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240624104339_removeforengkey_template', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104545_addforengkey_template')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [CustomFormulaId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104545_addforengkey_template')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails] ([CustomFormulaId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104545_addforengkey_template')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624104545_addforengkey_template')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240624104545_addforengkey_template', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110516_removeforegnkey_intemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110516_removeforegnkey_intemplate')
BEGIN
    DROP INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110516_removeforegnkey_intemplate')
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'CustomFormulaId');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110516_removeforegnkey_intemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240624110516_removeforegnkey_intemplate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110714_addkey_intemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [CustomFormulaId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110714_addkey_intemplate')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails] ([CustomFormulaId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110714_addkey_intemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240624110714_addkey_intemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240624110714_addkey_intemplate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130114_removepayhead_templatedetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130114_removepayhead_templatedetail')
BEGIN
    DROP INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130114_removepayhead_templatedetail')
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadId');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130114_removepayhead_templatedetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240629130114_removepayhead_templatedetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130547_addpayhead_templatedetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130547_addpayhead_templatedetail')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130547_addpayhead_templatedetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629130547_addpayhead_templatedetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240629130547_addpayhead_templatedetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629132636_nullchanges_templatedetail')
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadValue');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ALTER COLUMN [PayHeadValue] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629132636_nullchanges_templatedetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240629132636_nullchanges_templatedetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629133939_removefield_templatedetail')
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadValue');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadValue];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629133939_removefield_templatedetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240629133939_removefield_templatedetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629134047_addfield_templatedetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadValue] nvarchar(max) NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240629134047_addfield_templatedetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240629134047_addfield_templatedetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240702070058_removefield_detailtemplate')
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadCalculationBasedOnFixedOrPercent');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadCalculationBasedOnFixedOrPercent];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240702070058_removefield_detailtemplate')
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadValue');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadValue];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240702070058_removefield_detailtemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240702070058_removefield_detailtemplate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240702070318_AddNewField_MappingTemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240702070318_AddNewField_MappingTemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [PayHeadValue] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240702070318_AddNewField_MappingTemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240702070318_AddNewField_MappingTemplate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705163301_fieldremove_payheadclaculation')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705163301_fieldremove_payheadclaculation')
BEGIN
    DROP INDEX [IX_PayHeadCalculations_CustomFormulaId] ON [dbo].[PayHeadCalculations];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705163301_fieldremove_payheadclaculation')
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'CalculationType');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [CalculationType];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705163301_fieldremove_payheadclaculation')
BEGIN
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'CustomFormulaId');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705163301_fieldremove_payheadclaculation')
BEGIN
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadValue');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [PayHeadValue];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705163301_fieldremove_payheadclaculation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240705163301_fieldremove_payheadclaculation', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705164809_fieldadd_payheaddetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705164809_fieldadd_payheaddetail')
BEGIN
    DROP INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705164809_fieldadd_payheaddetail')
BEGIN
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeCtcs]') AND [c].[name] = N'EmployeeId');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [dbo].[EmployeeCtcs] DROP COLUMN [EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705164809_fieldadd_payheaddetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadDetails] ADD [CalculationType] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705164809_fieldadd_payheaddetail')
BEGIN
    ALTER TABLE [dbo].[PayHeadDetails] ADD [PayHeadValue] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705164809_fieldadd_payheaddetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240705164809_fieldadd_payheaddetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705170616_fieldadd_EmloyeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] ADD [EmployeeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705170616_fieldadd_EmloyeeCtc')
BEGIN
    CREATE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705170616_fieldadd_EmloyeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] ADD CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240705170616_fieldadd_EmloyeeCtc')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240705170616_fieldadd_EmloyeeCtc', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240708054549_removefield_department')
BEGIN
    DECLARE @var21 sysname;
    SELECT @var21 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Departments]') AND [c].[name] = N'DepartmentCode');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Departments] DROP CONSTRAINT [' + @var21 + '];');
    ALTER TABLE [dbo].[Departments] DROP COLUMN [DepartmentCode];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240708054549_removefield_department')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240708054549_removefield_department', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240708054908_addField_department')
BEGIN
    ALTER TABLE [dbo].[Departments] ADD [DepartmentCode] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240708054908_addField_department')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240708054908_addField_department', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240709065526_salarychanges')
BEGIN
    DROP INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240709065526_salarychanges')
BEGIN
    CREATE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240709065526_salarychanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240709065526_salarychanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeCtcDetails_EmployeeCtcDetailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DROP INDEX [IX_Salaries_EmployeeCtcDetailId] ON [dbo].[Salaries];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DROP INDEX [IX_Salaries_EmployeeLoanRecoveryId] ON [dbo].[Salaries];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DROP INDEX [IX_Salaries_PayHeadId] ON [dbo].[Salaries];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DECLARE @var22 sysname;
    SELECT @var22 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'Amount');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var22 + '];');
    ALTER TABLE [dbo].[Salaries] DROP COLUMN [Amount];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DECLARE @var23 sysname;
    SELECT @var23 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'EmployeeCtcDetailId');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var23 + '];');
    ALTER TABLE [dbo].[Salaries] DROP COLUMN [EmployeeCtcDetailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DECLARE @var24 sysname;
    SELECT @var24 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'EmployeeLoanRecoveryId');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var24 + '];');
    ALTER TABLE [dbo].[Salaries] DROP COLUMN [EmployeeLoanRecoveryId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    DECLARE @var25 sysname;
    SELECT @var25 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'PayHeadId');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var25 + '];');
    ALTER TABLE [dbo].[Salaries] DROP COLUMN [PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171356_RemoveFiled_SalaryTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240710171356_RemoveFiled_SalaryTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171953_Create_SalaryDetail')
BEGIN
    CREATE TABLE [dbo].[SalaryDetails] (
        [SalaryDetailId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [SalaryID] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SalaryDetails] PRIMARY KEY ([SalaryDetailId]),
        CONSTRAINT [FK_SalaryDetails_Salaries_SalaryID] FOREIGN KEY ([SalaryID]) REFERENCES [dbo].[Salaries] ([SalaryID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171953_Create_SalaryDetail')
BEGIN
    CREATE INDEX [IX_SalaryDetails_SalaryID] ON [dbo].[SalaryDetails] ([SalaryID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710171953_Create_SalaryDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240710171953_Create_SalaryDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD [EmployeeCtcDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    CREATE INDEX [IX_SalaryDetails_EmployeeCtcDetailId] ON [dbo].[SalaryDetails] ([EmployeeCtcDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    CREATE INDEX [IX_SalaryDetails_PayHeadId] ON [dbo].[SalaryDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId] FOREIGN KEY ([EmployeeCtcDetailId]) REFERENCES [dbo].[EmployeeCtcDetails] ([EmployeeCtcDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710172559_foregnkey_salarydetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240710172559_foregnkey_salarydetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173654_Create_SalaryLoanRecovery')
BEGIN
    CREATE TABLE [dbo].[SalaryLoanRecoveries] (
        [SalaryLoanRecoveryId] uniqueidentifier NOT NULL,
        [SalaryID] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_SalaryLoanRecoveries] PRIMARY KEY ([SalaryLoanRecoveryId]),
        CONSTRAINT [FK_SalaryLoanRecoveries_Salaries_SalaryID] FOREIGN KEY ([SalaryID]) REFERENCES [dbo].[Salaries] ([SalaryID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173654_Create_SalaryLoanRecovery')
BEGIN
    CREATE INDEX [IX_SalaryLoanRecoveries_SalaryID] ON [dbo].[SalaryLoanRecoveries] ([SalaryID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173654_Create_SalaryLoanRecovery')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240710173654_Create_SalaryLoanRecovery', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173834_ForegnKey_SalaryLoanRecovery')
BEGIN
    ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [EmployeeLoanRecoveryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173834_ForegnKey_SalaryLoanRecovery')
BEGIN
    CREATE INDEX [IX_SalaryLoanRecoveries_EmployeeLoanRecoveryId] ON [dbo].[SalaryLoanRecoveries] ([EmployeeLoanRecoveryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173834_ForegnKey_SalaryLoanRecovery')
BEGIN
    ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD CONSTRAINT [FK_SalaryLoanRecoveries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId] FOREIGN KEY ([EmployeeLoanRecoveryId]) REFERENCES [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanRecoveryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710173834_ForegnKey_SalaryLoanRecovery')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240710173834_ForegnKey_SalaryLoanRecovery', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712024414_RemoveField_Recovery')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712024414_RemoveField_Recovery')
BEGIN
    DROP INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanRecoveries];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712024414_RemoveField_Recovery')
BEGIN
    DECLARE @var26 sysname;
    SELECT @var26 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'DueDate');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var26 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [DueDate];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712024414_RemoveField_Recovery')
BEGIN
    DECLARE @var27 sysname;
    SELECT @var27 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'EmployeeLoanPayementId');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var27 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [EmployeeLoanPayementId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712024414_RemoveField_Recovery')
BEGIN
    DECLARE @var28 sysname;
    SELECT @var28 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'InstallmentAmountDue');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var28 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [InstallmentAmountDue];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712024414_RemoveField_Recovery')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240712024414_RemoveField_Recovery', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025354_EmoloyeeLoanDue')
BEGIN
    CREATE TABLE [dbo].[EmployeeLoanDues] (
        [EmployeeLoanDueId] uniqueidentifier NOT NULL,
        [DueDate] datetime2 NOT NULL,
        [InstallmentAmountDue] decimal(18,2) NULL,
        [EmployeeLoanPayementId] uniqueidentifier NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeLoanDues] PRIMARY KEY ([EmployeeLoanDueId]),
        CONSTRAINT [FK_EmployeeLoanDues_EmployeeLoanPayments_EmployeeLoanPayementId] FOREIGN KEY ([EmployeeLoanPayementId]) REFERENCES [dbo].[EmployeeLoanPayments] ([EmployeeLoanPayementId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025354_EmoloyeeLoanDue')
BEGIN
    CREATE INDEX [IX_EmployeeLoanDues_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanDues] ([EmployeeLoanPayementId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025354_EmoloyeeLoanDue')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240712025354_EmoloyeeLoanDue', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025819_Foregnkay_Recovery')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [EmployeeLoanDueId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025819_Foregnkay_Recovery')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanDueId] ON [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanDueId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025819_Foregnkay_Recovery')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD CONSTRAINT [FK_EmployeeLoanRecoveries_EmployeeLoanDues_EmployeeLoanDueId] FOREIGN KEY ([EmployeeLoanDueId]) REFERENCES [dbo].[EmployeeLoanDues] ([EmployeeLoanDueId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240712025819_Foregnkay_Recovery')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240712025819_Foregnkay_Recovery', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240715104107_ForegnKeyBankDetail')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD [EmployeeBankDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240715104107_ForegnKeyBankDetail')
BEGIN
    CREATE INDEX [IX_Salaries_EmployeeBankDetailId] ON [dbo].[Salaries] ([EmployeeBankDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240715104107_ForegnKeyBankDetail')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId] FOREIGN KEY ([EmployeeBankDetailId]) REFERENCES [dbo].[EmployeeBankDetailes] ([EmployeeBankDetailId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240715104107_ForegnKeyBankDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240715104107_ForegnKeyBankDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240716060826_EmployeeAttendencechanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240716060826_EmployeeAttendencechanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723030416_removefiel_company')
BEGIN
    DECLARE @var29 sysname;
    SELECT @var29 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Companies]') AND [c].[name] = N'CompanyCode');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [' + @var29 + '];');
    ALTER TABLE [dbo].[Companies] DROP COLUMN [CompanyCode];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723030416_removefiel_company')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723030416_removefiel_company', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723031046_addfield_company')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [CompanyCode] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723031046_addfield_company')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723031046_addfield_company', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723074344_deletecompany')
BEGIN
    ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723074344_deletecompany')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723074344_deletecompany')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723074344_deletecompany', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Companies_CompanyId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currencies] ([CurrencyId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080114_deletecompanyBranch')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723080114_deletecompanyBranch', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Companies_CompanyId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currencies] ([CurrencyId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723080953_deletecompanyBranch_Second')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723080953_deletecompanyBranch_Second', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_Companies_CompanyId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_Designations_DesignationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723083121_deleteEmployee')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723083121_deleteEmployee', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723091512_deleteGroup')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroupMappings] DROP CONSTRAINT [FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723091512_deleteGroup')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroupMappings] ADD CONSTRAINT [FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723091512_deleteGroup')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723091512_deleteGroup', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723092218_deletePayhead')
BEGIN
    ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [FK_PayHeads_PayHeadGroups_PayHeadGroupId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723092218_deletePayhead')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD CONSTRAINT [FK_PayHeads_PayHeadGroups_PayHeadGroupId] FOREIGN KEY ([PayHeadGroupId]) REFERENCES [dbo].[PayHeadGroups] ([PayHeadGroupId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723092218_deletePayhead')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723092218_deletePayhead', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] DROP CONSTRAINT [FK_PayHeadTemplateMappings_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD CONSTRAINT [FK_PayHeadTemplateMappings_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723093100_deletePayHeadtemplate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723093100_deletePayHeadtemplate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcDetails] DROP CONSTRAINT [FK_EmployeeCtcDetails_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcDetails] ADD CONSTRAINT [FK_EmployeeCtcDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] ADD CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] ADD CONSTRAINT [FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240723094554_deleteEmployeeCtc')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240723094554_deleteEmployeeCtc', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_CompanyBranches_BranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeAttendances_EmployeeAttendanceId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeBasicDetailes_EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] DROP CONSTRAINT [FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] DROP CONSTRAINT [FK_SalaryDetails_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_CompanyBranches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId] FOREIGN KEY ([EmployeeBankDetailId]) REFERENCES [dbo].[EmployeeBankDetailes] ([EmployeeBankDetailId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId] FOREIGN KEY ([EmployeeCtcDetailId]) REFERENCES [dbo].[EmployeeCtcDetails] ([EmployeeCtcDetailId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240724052102_deleteSalary')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240724052102_deleteSalary', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240725104924_DepartmentRelation_Employee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DepartmentId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240725104924_DepartmentRelation_Employee')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_DepartmentId] ON [dbo].[EmployeeBasicDetailes] ([DepartmentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240725104924_DepartmentRelation_Employee')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240725104924_DepartmentRelation_Employee')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240725104924_DepartmentRelation_Employee', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052130_RemoveFiled_EmployeeBasic')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_Departments_DepartmentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052130_RemoveFiled_EmployeeBasic')
BEGIN
    DROP INDEX [IX_EmployeeBasicDetailes_DepartmentId] ON [dbo].[EmployeeBasicDetailes];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052130_RemoveFiled_EmployeeBasic')
BEGIN
    DECLARE @var30 sysname;
    SELECT @var30 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'DepartmentId');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var30 + '];');
    ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP COLUMN [DepartmentId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052130_RemoveFiled_EmployeeBasic')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240726052130_RemoveFiled_EmployeeBasic', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052348_Delate_Education')
BEGIN
    ALTER TABLE [dbo].[EmployeeEducationDetails] DROP CONSTRAINT [FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052348_Delate_Education')
BEGIN
    ALTER TABLE [dbo].[EmployeeEducationDetails] ADD CONSTRAINT [FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726052348_Delate_Education')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240726052348_Delate_Education', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726055953_Add_Department')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DepartmentId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726055953_Add_Department')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_DepartmentId] ON [dbo].[EmployeeBasicDetailes] ([DepartmentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726055953_Add_Department')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726055953_Add_Department')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240726055953_Add_Department', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726084418_DataEmployeeReport')
BEGIN

              CREATE VIEW dbo.EmployeeReport AS
              SELECT
                e.EmployeeId,
                e.EmployeeCode,
                e.EmployeeFirstName,
                e.EmployeeMiddleName,
                e.EmployeeLastName,
                e.Status AS EmployeeStatus,
                e.DepartmentId,
                e.DesignationId,
                e.CompanyId,
                e.CompanyBranchId,
                ep.EmployeeDob,
                ep.GenderId,
                ep.MaritalStatus,
                ep.Status AS PersonalStatus,
                ep.EmployeeNationality,
                ep.EmployeeBloodGroup,
                ep.EmployeePhoto,
                eb.AccountNumber,
                eb.Ifsccode,
                eb.MicrCode,
                eb.AccountHolderName,
                eb.BranchName,
                eb.BranchAddress,
                eb.Bank,
                eb.AccountType,
                eb.Status AS BankStatus,
                eb.PaymentType,
                eb.CancelledCheque,
                ec.PersonalEmailId,
                ec.PrimaryMobileNo,
                ec.SecondaryMobileNo,
                ec.WorkPhoneNo,
                ec.ExtensionNo,
                ec.Status AS ContactStatus,
                ee.EmployeeQualification,
                ee.EmployeeYearOfPassing,
                ee.EmployeeBoardOrUniversity,
                ee.EmployeePercentageSecured,
                ee.EmployeeCgpasecured,
                ee.EmployeeCertificateImage,
                ee.EmployeeMarksheetImage,
                ee.Status AS EducationStatus,
                ef.MemberName,
                ef.MemberRelation,
                ef.Status AS FamilyStatus,
                ei.EmployeeIdentificationType,
                ei.EmployeeIdentificationNo,
                ei.EmployeeIdentificationProofImage,
                ei.Status AS IdentificationStatus,
                en.EmployeeNomineeId,
                en.EmployeeNomineeTypeId,
                en.NomineePercentOfShare
                FROM EmployeeBasicDetailes e
                 LEFT JOIN EmployeePersonalDetails ep ON e.EmployeeId = ep.EmployeeId
                 LEFT JOIN EmployeeBankDetailes eb ON e.EmployeeId = eb.EmployeeId
                 LEFT JOIN EmployeeContactDetailes ec ON e.EmployeeId = ec.EmployeeId
                 LEFT JOIN EmployeeEducationDetails ee ON e.EmployeeId = ee.EmployeeId
                 LEFT JOIN EmployeeFamilyDetailes ef ON e.EmployeeId = ef.EmployeeId
                 LEFT JOIN EmployeeIdentificationProofs ei ON e.EmployeeId = ei.EmployeeId
                 LEFT JOIN EmployeeNominees en ON e.EmployeeId = en.EmployeeId;
              
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240726084418_DataEmployeeReport')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240726084418_DataEmployeeReport', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240809061625_Menumaster')
BEGIN
    CREATE TABLE [dbo].[MenuMasters] (
        [MenuID] uniqueidentifier NOT NULL,
        [MenuName] nvarchar(max) NOT NULL,
        [MenuDisplayName] nvarchar(max) NOT NULL,
        [MenuType] nvarchar(max) NOT NULL,
        [MenuHeader] nvarchar(max) NOT NULL,
        [MenuSubheader] nvarchar(max) NOT NULL,
        [Remarks] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_MenuMasters] PRIMARY KEY ([MenuID])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240809061625_Menumaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240809061625_Menumaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240809065913_RoleMaster')
BEGIN
    CREATE TABLE [dbo].[RoleMasters] (
        [RoleID] uniqueidentifier NOT NULL,
        [RoleName] nvarchar(max) NOT NULL,
        [RoleDisplayName] nvarchar(max) NOT NULL,
        [Remarks] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_RoleMasters] PRIMARY KEY ([RoleID])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240809065913_RoleMaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240809065913_RoleMaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826092017_StatutoryBranchChanges')
BEGIN
    ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [PfCalculation] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826092017_StatutoryBranchChanges')
BEGIN
    ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [PfOverridableEmployee] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826092017_StatutoryBranchChanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240826092017_StatutoryBranchChanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826094956_EmployeePfDetail_NewField')
BEGIN
    ALTER TABLE [dbo].[EmployeePfDetails] ADD [EmployeeContributionCalculate] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826094956_EmployeePfDetail_NewField')
BEGIN
    ALTER TABLE [dbo].[EmployeePfDetails] ADD [EmployerContributionCalculate] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826094956_EmployeePfDetail_NewField')
BEGIN
    ALTER TABLE [dbo].[EmployeePfDetails] ADD [PfCalculationOn] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826094956_EmployeePfDetail_NewField')
BEGIN
    ALTER TABLE [dbo].[EmployeePfDetails] ADD [PfOverridableEmployee] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240826094956_EmployeePfDetail_NewField')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240826094956_EmployeePfDetail_NewField', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240828074515_PayheadSlab')
BEGIN
    CREATE TABLE [dbo].[PayHeadSlabs] (
        [PayHeadSlabId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [SlabCalculationType] nvarchar(max) NOT NULL,
        [StartRange] nvarchar(max) NOT NULL,
        [EndRange] nvarchar(max) NOT NULL,
        [SlabValue] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PayHeadSlabs] PRIMARY KEY ([PayHeadSlabId]),
        CONSTRAINT [FK_PayHeadSlabs_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240828074515_PayheadSlab')
BEGIN
    CREATE INDEX [IX_PayHeadSlabs_PayHeadId] ON [dbo].[PayHeadSlabs] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240828074515_PayheadSlab')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240828074515_PayheadSlab', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830074150_removeForegnKeyPayhead_Salb')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] DROP CONSTRAINT [FK_PayHeadSlabs_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830074150_removeForegnKeyPayhead_Salb')
BEGIN
    DROP INDEX [IX_PayHeadSlabs_PayHeadId] ON [dbo].[PayHeadSlabs];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830074150_removeForegnKeyPayhead_Salb')
BEGIN
    DECLARE @var31 sysname;
    SELECT @var31 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadSlabs]') AND [c].[name] = N'PayHeadId');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadSlabs] DROP CONSTRAINT [' + @var31 + '];');
    ALTER TABLE [dbo].[PayHeadSlabs] DROP COLUMN [PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830074150_removeForegnKeyPayhead_Salb')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830074150_removeForegnKeyPayhead_Salb', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830075359_updateinSlab')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [PayHeadDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830075359_updateinSlab')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [PayHeadSlabDisplayName] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830075359_updateinSlab')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [PayHeadSlabName] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830075359_updateinSlab')
BEGIN
    CREATE INDEX [IX_PayHeadSlabs_PayHeadDetailId] ON [dbo].[PayHeadSlabs] ([PayHeadDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830075359_updateinSlab')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD CONSTRAINT [FK_PayHeadSlabs_PayHeadDetails_PayHeadDetailId] FOREIGN KEY ([PayHeadDetailId]) REFERENCES [dbo].[PayHeadDetails] ([PayHeadDetailId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830075359_updateinSlab')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830075359_updateinSlab', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830090800_Slabkey_Calculation')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD [PayHeadSlabId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830090800_Slabkey_Calculation')
BEGIN
    CREATE INDEX [IX_PayHeadCalculations_PayHeadSlabId] ON [dbo].[PayHeadCalculations] ([PayHeadSlabId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830090800_Slabkey_Calculation')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD CONSTRAINT [FK_PayHeadCalculations_PayHeadSlabs_PayHeadSlabId] FOREIGN KEY ([PayHeadSlabId]) REFERENCES [dbo].[PayHeadSlabs] ([PayHeadSlabId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830090800_Slabkey_Calculation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830090800_Slabkey_Calculation', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830092403_Update_PayheadGroup')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroups] ADD [SerialNumber] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830092403_Update_PayheadGroup')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830092403_Update_PayheadGroup', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830092551_Update_Payhead')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [SerialNumber] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830092551_Update_Payhead')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830092551_Update_Payhead', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830092943_Update_PayheadTemplateChanges')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplates] ADD [SerialNumber] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830092943_Update_PayheadTemplateChanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830092943_Update_PayheadTemplateChanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830093142_Update_EmployeeCtcChanges')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] ADD [SerialNumber] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240830093142_Update_EmployeeCtcChanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240830093142_Update_EmployeeCtcChanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831082920_RemoveKey_SlabFromCalculation')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_PayHeadSlabs_PayHeadSlabId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831082920_RemoveKey_SlabFromCalculation')
BEGIN
    DROP INDEX [IX_PayHeadCalculations_PayHeadSlabId] ON [dbo].[PayHeadCalculations];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831082920_RemoveKey_SlabFromCalculation')
BEGIN
    DECLARE @var32 sysname;
    SELECT @var32 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadSlabId');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var32 + '];');
    ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [PayHeadSlabId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831082920_RemoveKey_SlabFromCalculation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240831082920_RemoveKey_SlabFromCalculation', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831141903_Table_PayheadSlabMapping')
BEGIN
    CREATE TABLE [dbo].[PayHeadSlabMappings] (
        [PayHeadSlabMappingId] uniqueidentifier NOT NULL,
        [PayHeadSlabId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NULL,
        CONSTRAINT [PK_PayHeadSlabMappings] PRIMARY KEY ([PayHeadSlabMappingId]),
        CONSTRAINT [FK_PayHeadSlabMappings_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]),
        CONSTRAINT [FK_PayHeadSlabMappings_PayHeadSlabs_PayHeadSlabId] FOREIGN KEY ([PayHeadSlabId]) REFERENCES [dbo].[PayHeadSlabs] ([PayHeadSlabId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831141903_Table_PayheadSlabMapping')
BEGIN
    CREATE INDEX [IX_PayHeadSlabMappings_PayHeadId] ON [dbo].[PayHeadSlabMappings] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831141903_Table_PayheadSlabMapping')
BEGIN
    CREATE INDEX [IX_PayHeadSlabMappings_PayHeadSlabId] ON [dbo].[PayHeadSlabMappings] ([PayHeadSlabId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240831141903_Table_PayheadSlabMapping')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240831141903_Table_PayheadSlabMapping', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923030357_ChnagesIn_Loan')
BEGIN
    ALTER TABLE [dbo].[Loans] ADD [InterestRate] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923030357_ChnagesIn_Loan')
BEGIN
    ALTER TABLE [dbo].[Loans] ADD [InterestType] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923030357_ChnagesIn_Loan')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240923030357_ChnagesIn_Loan', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923031955_ChnagesIn_EmployeeLoanPayment')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [DeductFromSalary] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923031955_ChnagesIn_EmployeeLoanPayment')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [InterestAmount] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923031955_ChnagesIn_EmployeeLoanPayment')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240923031955_ChnagesIn_EmployeeLoanPayment', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923032814_ChnagesIn_EmployeeLoanRecovery')
BEGIN
    DECLARE @var33 sysname;
    SELECT @var33 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'DateOfReceipt');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var33 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ALTER COLUMN [DateOfReceipt] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923032814_ChnagesIn_EmployeeLoanRecovery')
BEGIN
    DECLARE @var34 sysname;
    SELECT @var34 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'AmountRecovered');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var34 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ALTER COLUMN [AmountRecovered] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923032814_ChnagesIn_EmployeeLoanRecovery')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [ModeOfPayment] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923032814_ChnagesIn_EmployeeLoanRecovery')
BEGIN
    DECLARE @var35 sysname;
    SELECT @var35 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanDues]') AND [c].[name] = N'DueDate');
    IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanDues] DROP CONSTRAINT [' + @var35 + '];');
    ALTER TABLE [dbo].[EmployeeLoanDues] ALTER COLUMN [DueDate] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240923032814_ChnagesIn_EmployeeLoanRecovery')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240923032814_ChnagesIn_EmployeeLoanRecovery', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240930122034_Chnagesin_LoanDue')
BEGIN
    DECLARE @var36 sysname;
    SELECT @var36 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanDues]') AND [c].[name] = N'DueDate');
    IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanDues] DROP CONSTRAINT [' + @var36 + '];');
    ALTER TABLE [dbo].[EmployeeLoanDues] ALTER COLUMN [DueDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240930122034_Chnagesin_LoanDue')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240930122034_Chnagesin_LoanDue', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241001075401_salaryfrezingtable')
BEGIN
    CREATE TABLE [dbo].[SalaryFreezings] (
        [SalaryFreezingID] uniqueidentifier NOT NULL,
        [SalaryMonth] nvarchar(max) NOT NULL,
        [PayRunDate] datetime2 NULL,
        [TotalEmployees] int NOT NULL,
        [TotalCTC] decimal(18,2) NULL,
        [TotalCalculatedCTC] decimal(18,2) NULL,
        [FreezeDate] datetime2 NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [FeozenStatus] bit NOT NULL,
        CONSTRAINT [PK_SalaryFreezings] PRIMARY KEY ([SalaryFreezingID]),
        CONSTRAINT [FK_SalaryFreezings_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]),
        CONSTRAINT [FK_SalaryFreezings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241001075401_salaryfrezingtable')
BEGIN
    CREATE INDEX [IX_SalaryFreezings_CompanyBranchId] ON [dbo].[SalaryFreezings] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241001075401_salaryfrezingtable')
BEGIN
    CREATE INDEX [IX_SalaryFreezings_CompanyId] ON [dbo].[SalaryFreezings] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241001075401_salaryfrezingtable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241001075401_salaryfrezingtable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241003120218_Changes_CompanyStatutoryTable')
BEGIN
    ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [isPfExpensesIncludeInCTC] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241003120218_Changes_CompanyStatutoryTable')
BEGIN
    ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [isPfExpensesOverridableAtEmployeeLevel] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241003120218_Changes_CompanyStatutoryTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241003120218_Changes_CompanyStatutoryTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241005064024_LonDueChangesColumn')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanDues] ADD [InterestAmountDue] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241005064024_LonDueChangesColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241005064024_LonDueChangesColumn', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241005070444_EmployeLoanRecover_ChnagesTable')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [InstrumentTransactionNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241005070444_EmployeLoanRecover_ChnagesTable')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [Remarks] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241005070444_EmployeLoanRecover_ChnagesTable')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [TransactionSource] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241005070444_EmployeLoanRecover_ChnagesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241005070444_EmployeLoanRecover_ChnagesTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105110457_EmployeeFamilyDetail_Changes')
BEGIN
    ALTER TABLE [dbo].[EmployeeFamilyDetailes] ADD [MemberDob] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105110457_EmployeeFamilyDetail_Changes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241105110457_EmployeeFamilyDetail_Changes', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105112047_EmployeeFamilyIdentification')
BEGIN
    CREATE TABLE [dbo].[EmployeeFamilyIdentificationProofs] (
        [EmployeeFamilyIdentificationProofId] uniqueidentifier NOT NULL,
        [EmployeeFamilyId] uniqueidentifier NOT NULL,
        [EmployeeFamilyIdentificationType] nvarchar(max) NULL,
        [EmployeeFamilyIdentificationNo] nvarchar(max) NULL,
        [EmployeeFamilyIdentificationProofImage] nvarchar(max) NULL,
        [Status] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeFamilyIdentificationProofs] PRIMARY KEY ([EmployeeFamilyIdentificationProofId]),
        CONSTRAINT [FK_EmployeeFamilyIdentificationProofs_EmployeeFamilyDetailes_EmployeeFamilyId] FOREIGN KEY ([EmployeeFamilyId]) REFERENCES [dbo].[EmployeeFamilyDetailes] ([EmployeeFamilyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105112047_EmployeeFamilyIdentification')
BEGIN
    CREATE INDEX [IX_EmployeeFamilyIdentificationProofs_EmployeeFamilyId] ON [dbo].[EmployeeFamilyIdentificationProofs] ([EmployeeFamilyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105112047_EmployeeFamilyIdentification')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241105112047_EmployeeFamilyIdentification', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105114511_EmployeeBasicDetail_changes')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DateOfExit] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105114511_EmployeeBasicDetail_changes')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DateOfJoining] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241105114511_EmployeeBasicDetail_changes')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241105114511_EmployeeBasicDetail_changes', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241107113637_PFPreviousEmployee_newTable')
BEGIN
    CREATE TABLE [dbo].[PfPreviousEmployeeDetails] (
        [PfPreviousEmployeeDetailId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [CompanyName] nvarchar(max) NULL,
        [UANnumber] nvarchar(max) NULL,
        [DateOfJoining] datetime2 NULL,
        [DateOfExit] datetime2 NULL,
        [IsEPFapplicable] bit NULL,
        [Status] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PfPreviousEmployeeDetails] PRIMARY KEY ([PfPreviousEmployeeDetailId]),
        CONSTRAINT [FK_PfPreviousEmployeeDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241107113637_PFPreviousEmployee_newTable')
BEGIN
    CREATE INDEX [IX_PfPreviousEmployeeDetails_EmployeeId] ON [dbo].[PfPreviousEmployeeDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241107113637_PFPreviousEmployee_newTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241107113637_PFPreviousEmployee_newTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var37 sysname;
    SELECT @var37 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'WeekOffDays');
    IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var37 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [WeekOffDays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var38 sysname;
    SELECT @var38 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'TotalDaysPayable');
    IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var38 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [TotalDaysPayable] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var39 sysname;
    SELECT @var39 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'PresentDays');
    IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var39 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [PresentDays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var40 sysname;
    SELECT @var40 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'LeavesAvailed');
    IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var40 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [LeavesAvailed] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var41 sysname;
    SELECT @var41 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'Holidays');
    IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var41 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [Holidays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var42 sysname;
    SELECT @var42 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'CompOffDays');
    IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var42 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [CompOffDays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var43 sysname;
    SELECT @var43 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'ArrearDays');
    IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var43 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [ArrearDays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    DECLARE @var44 sysname;
    SELECT @var44 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'AbsentDays');
    IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var44 + '];');
    ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [AbsentDays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241114082746_EmployeAttendenceDatatypeChanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241114082746_EmployeAttendenceDatatypeChanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116050324_Table_menuRoleMapping')
BEGIN
    CREATE TABLE [dbo].[MenuRoleMappings] (
        [MenuRoleMappingId] uniqueidentifier NOT NULL,
        [MenuID] uniqueidentifier NOT NULL,
        [RoleID] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_MenuRoleMappings] PRIMARY KEY ([MenuRoleMappingId]),
        CONSTRAINT [FK_MenuRoleMappings_MenuMasters_MenuID] FOREIGN KEY ([MenuID]) REFERENCES [dbo].[MenuMasters] ([MenuID]) ON DELETE CASCADE,
        CONSTRAINT [FK_MenuRoleMappings_RoleMasters_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[RoleMasters] ([RoleID]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116050324_Table_menuRoleMapping')
BEGIN
    CREATE INDEX [IX_MenuRoleMappings_MenuID] ON [dbo].[MenuRoleMappings] ([MenuID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116050324_Table_menuRoleMapping')
BEGIN
    CREATE INDEX [IX_MenuRoleMappings_RoleID] ON [dbo].[MenuRoleMappings] ([RoleID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116050324_Table_menuRoleMapping')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241116050324_Table_menuRoleMapping', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116053549_tblAttendenceSource')
BEGIN
    CREATE TABLE [dbo].[AttendenceSources] (
        [SourceID] uniqueidentifier NOT NULL,
        [Name] nvarchar(100) NOT NULL,
        [Type] nvarchar(50) NOT NULL,
        [Location] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_AttendenceSources] PRIMARY KEY ([SourceID])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116053549_tblAttendenceSource')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241116053549_tblAttendenceSource', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116054522_tblEmployeemovement')
BEGIN
    CREATE TABLE [dbo].[EmployeeMovements] (
        [MovementID] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [SourceID] uniqueidentifier NOT NULL,
        [MovementType] nvarchar(3) NOT NULL,
        [MovementTime] datetime2 NOT NULL,
        CONSTRAINT [PK_EmployeeMovements] PRIMARY KEY ([MovementID]),
        CONSTRAINT [FK_EmployeeMovements_AttendenceSources_SourceID] FOREIGN KEY ([SourceID]) REFERENCES [dbo].[AttendenceSources] ([SourceID]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeMovements_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116054522_tblEmployeemovement')
BEGIN
    CREATE INDEX [IX_EmployeeMovements_EmployeeId] ON [dbo].[EmployeeMovements] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116054522_tblEmployeemovement')
BEGIN
    CREATE INDEX [IX_EmployeeMovements_SourceID] ON [dbo].[EmployeeMovements] ([SourceID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241116054522_tblEmployeemovement')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241116054522_tblEmployeemovement', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119052127_tblholidaymaster')
BEGIN
    CREATE TABLE [HolidayMasters] (
        [HolidayId] uniqueidentifier NOT NULL,
        [HolidayName] nvarchar(100) NOT NULL,
        [Date] datetime2 NOT NULL,
        [HolidayType] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_HolidayMasters] PRIMARY KEY ([HolidayId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119052127_tblholidaymaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241119052127_tblholidaymaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119092750_tblAttendenceRegularizationRequest')
BEGIN
    CREATE TABLE [AttendanceRegularizationRequests] (
        [RegularizationRequestId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [DateOfRegularization] datetime2 NOT NULL,
        [TypeOfRegularization] nvarchar(max) NOT NULL,
        [Time] time NOT NULL,
        [ReasonForRegularization] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_AttendanceRegularizationRequests] PRIMARY KEY ([RegularizationRequestId]),
        CONSTRAINT [FK_AttendanceRegularizationRequests_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119092750_tblAttendenceRegularizationRequest')
BEGIN
    CREATE INDEX [IX_AttendanceRegularizationRequests_EmployeeId] ON [AttendanceRegularizationRequests] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119092750_tblAttendenceRegularizationRequest')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241119092750_tblAttendenceRegularizationRequest', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119104518_changetimedatatype')
BEGIN
    DECLARE @var45 sysname;
    SELECT @var45 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceRegularizationRequests]') AND [c].[name] = N'Time');
    IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var45 + '];');
    ALTER TABLE [AttendanceRegularizationRequests] ALTER COLUMN [Time] datetime2 NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241119104518_changetimedatatype')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241119104518_changetimedatatype', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241120062527_tblRegularizationMaster')
BEGIN
    CREATE TABLE [RegularizationTypeMasters] (
        [RegularizationTypeId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [RegularizationTypeName] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [CheckType] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_RegularizationTypeMasters] PRIMARY KEY ([RegularizationTypeId]),
        CONSTRAINT [FK_RegularizationTypeMasters_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241120062527_tblRegularizationMaster')
BEGIN
    CREATE INDEX [IX_RegularizationTypeMasters_EmployeeId] ON [RegularizationTypeMasters] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241120062527_tblRegularizationMaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241120062527_tblRegularizationMaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241120110749_tblchangesdatype')
BEGIN
    EXEC sp_rename N'[AttendanceRegularizationRequests].[TypeOfRegularization]', N'RegularizationTypeName', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241120110749_tblchangesdatype')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [CheckType] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241120110749_tblchangesdatype')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241120110749_tblchangesdatype', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241122155819_foreignkeychangesin_tblRegularizationRequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [RegularizationTypeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241122155819_foreignkeychangesin_tblRegularizationRequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241122155819_foreignkeychangesin_tblRegularizationRequest')
BEGIN
    CREATE INDEX [IX_AttendanceRegularizationRequests_RegularizationTypeId] ON [AttendanceRegularizationRequests] ([RegularizationTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241122155819_foreignkeychangesin_tblRegularizationRequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId] FOREIGN KEY ([RegularizationTypeId]) REFERENCES [RegularizationTypeMasters] ([RegularizationTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241122155819_foreignkeychangesin_tblRegularizationRequest')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241122155819_foreignkeychangesin_tblRegularizationRequest', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123033253_Table_ReimburshmentMastr')
BEGIN
    CREATE TABLE [dbo].[ReimburshmentMasters] (
        [ReimburshmentMasterId] uniqueidentifier NOT NULL,
        [ReimburshmentType] nvarchar(max) NULL,
        [Description] nvarchar(max) NULL,
        [Status] int NULL,
        CONSTRAINT [PK_ReimburshmentMasters] PRIMARY KEY ([ReimburshmentMasterId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123033253_Table_ReimburshmentMastr')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241123033253_Table_ReimburshmentMastr', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123035817_Paycode_EmployeeBasicDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [PayCode] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123035817_Paycode_EmployeeBasicDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241123035817_Paycode_EmployeeBasicDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    ALTER TABLE [dbo].[ReimburshmentMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    ALTER TABLE [dbo].[ReimburshmentMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    ALTER TABLE [dbo].[ReimburshmentMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    ALTER TABLE [dbo].[ReimburshmentMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    CREATE TABLE [dbo].[ReimburshmentLimits] (
        [ReimburshmentLimitsId] uniqueidentifier NOT NULL,
        [LimitAmmount] int NULL,
        [DesignationId] uniqueidentifier NOT NULL,
        [ReimburshmentMasterId] uniqueidentifier NOT NULL,
        [Status] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ReimburshmentLimits] PRIMARY KEY ([ReimburshmentLimitsId]),
        CONSTRAINT [FK_ReimburshmentLimits_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ReimburshmentLimits_ReimburshmentMasters_ReimburshmentMasterId] FOREIGN KEY ([ReimburshmentMasterId]) REFERENCES [dbo].[ReimburshmentMasters] ([ReimburshmentMasterId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    CREATE INDEX [IX_ReimburshmentLimits_DesignationId] ON [dbo].[ReimburshmentLimits] ([DesignationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    CREATE INDEX [IX_ReimburshmentLimits_ReimburshmentMasterId] ON [dbo].[ReimburshmentLimits] ([ReimburshmentMasterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241123053915_Table_ReimburshmentLimit')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241123053915_Table_ReimburshmentLimit', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_Employees_UserId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_Roles_RoleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [RoleClaims] DROP CONSTRAINT [FK_RoleClaims_Roles_RoleId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [PK_EmployeeRoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [dbo].[Roles] DROP CONSTRAINT [PK_Roles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    EXEC sp_rename N'[dbo].[Roles]', N'AspNetRoles';
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [dbo].[AspNetRoles];');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    EXEC sp_rename N'[EmployeeRoles].[RoleId]', N'RoleID', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    EXEC sp_rename N'[EmployeeRoles].[UserId]', N'Email', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    EXEC sp_rename N'[EmployeeRoles].[IX_EmployeeRoles_RoleId]', N'IX_EmployeeRoles_RoleID', N'INDEX';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    DROP INDEX [IX_EmployeeRoles_RoleID] ON [EmployeeRoles];
    DECLARE @var46 sysname;
    SELECT @var46 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmployeeRoles]') AND [c].[name] = N'RoleID');
    IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [' + @var46 + '];');
    ALTER TABLE [EmployeeRoles] ALTER COLUMN [RoleID] uniqueidentifier NOT NULL;
    CREATE INDEX [IX_EmployeeRoles_RoleID] ON [EmployeeRoles] ([RoleID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD [Id] int NOT NULL IDENTITY;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [PK_EmployeeRoles] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [AspNetRoles] ADD CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    CREATE INDEX [IX_EmployeeRoles_Email] ON [EmployeeRoles] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_RoleMasters_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[RoleMasters] ([RoleID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    ALTER TABLE [RoleClaims] ADD CONSTRAINT [FK_RoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125174510_AddEmployeeRole')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241125174510_AddEmployeeRole', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241125175846_remove-rolemaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241125175846_remove-rolemaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_RoleMasters_RoleID];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    ALTER TABLE [dbo].[MenuRoleMappings] DROP CONSTRAINT [FK_MenuRoleMappings_RoleMasters_RoleID];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    ALTER TABLE [dbo].[RoleMasters] DROP CONSTRAINT [PK_RoleMasters];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    EXEC sp_rename N'[dbo].[RoleMasters]', N'Role';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    ALTER TABLE [dbo].[Role] ADD CONSTRAINT [PK_Role] PRIMARY KEY ([RoleID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_Role_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Role] ([RoleID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    ALTER TABLE [dbo].[MenuRoleMappings] ADD CONSTRAINT [FK_MenuRoleMappings_Role_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Role] ([RoleID]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126040257_rolemastertablerename')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241126040257_rolemastertablerename', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126060432_tblattendenceModuleandweeklyoff')
BEGIN
    CREATE TABLE [dbo].[AttendenceModuleSetups] (
        [AttendenceModuleId] int NOT NULL IDENTITY,
        [WorkWeekStart] nvarchar(max) NOT NULL,
        [WorkWeekEnd] nvarchar(max) NOT NULL,
        [FlexibleWeeklyOff] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_AttendenceModuleSetups] PRIMARY KEY ([AttendenceModuleId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126060432_tblattendenceModuleandweeklyoff')
BEGIN
    CREATE TABLE [dbo].[Weeklyoffs] (
        [weeklyoffId] int NOT NULL IDENTITY,
        [AttendenceModuleId] int NOT NULL,
        [WeeklyOffDay] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Weeklyoffs] PRIMARY KEY ([weeklyoffId]),
        CONSTRAINT [FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId] FOREIGN KEY ([AttendenceModuleId]) REFERENCES [dbo].[AttendenceModuleSetups] ([AttendenceModuleId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126060432_tblattendenceModuleandweeklyoff')
BEGIN
    CREATE INDEX [IX_Weeklyoffs_AttendenceModuleId] ON [dbo].[Weeklyoffs] ([AttendenceModuleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241126060432_tblattendenceModuleandweeklyoff')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241126060432_tblattendenceModuleandweeklyoff', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127060508_tblleavemaster')
BEGIN
    CREATE TABLE [dbo].[LeaveTypeMasters] (
        [LeavetypeId] int NOT NULL IDENTITY,
        [EmployeeId] uniqueidentifier NOT NULL,
        [LeavetypeName] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [PaidLeave] int NOT NULL,
        [Carryforward] int NOT NULL,
        CONSTRAINT [PK_LeaveTypeMasters] PRIMARY KEY ([LeavetypeId]),
        CONSTRAINT [FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127060508_tblleavemaster')
BEGIN
    CREATE INDEX [IX_LeaveTypeMasters_EmployeeId] ON [dbo].[LeaveTypeMasters] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127060508_tblleavemaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241127060508_tblleavemaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127100145_ReimbursementRequest_table')
BEGIN
    CREATE TABLE [dbo].[ReimbursementRequests] (
        [ReimbursementRequestId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [DateOfExpense] datetime2 NULL,
        [TotalAmount] decimal(18,2) NULL,
        [RequestAmount] decimal(18,2) NULL,
        [ReceiptImage] nvarchar(max) NULL,
        [Description] nvarchar(max) NULL,
        [DateOfRequest] datetime2 NULL,
        [ReimburshmentMasterId] uniqueidentifier NOT NULL,
        [ReimburshmentLimitsId] uniqueidentifier NOT NULL,
        [Status] nvarchar(max) NULL,
        CONSTRAINT [PK_ReimbursementRequests] PRIMARY KEY ([ReimbursementRequestId]),
        CONSTRAINT [FK_ReimbursementRequests_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ReimbursementRequests_ReimburshmentLimits_ReimburshmentLimitsId] FOREIGN KEY ([ReimburshmentLimitsId]) REFERENCES [dbo].[ReimburshmentLimits] ([ReimburshmentLimitsId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ReimbursementRequests_ReimburshmentMasters_ReimburshmentMasterId] FOREIGN KEY ([ReimburshmentMasterId]) REFERENCES [dbo].[ReimburshmentMasters] ([ReimburshmentMasterId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127100145_ReimbursementRequest_table')
BEGIN
    CREATE INDEX [IX_ReimbursementRequests_EmployeeId] ON [dbo].[ReimbursementRequests] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127100145_ReimbursementRequest_table')
BEGIN
    CREATE INDEX [IX_ReimbursementRequests_ReimburshmentLimitsId] ON [dbo].[ReimbursementRequests] ([ReimburshmentLimitsId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127100145_ReimbursementRequest_table')
BEGIN
    CREATE INDEX [IX_ReimbursementRequests_ReimburshmentMasterId] ON [dbo].[ReimbursementRequests] ([ReimburshmentMasterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127100145_ReimbursementRequest_table')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241127100145_ReimbursementRequest_table', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127112227_ChangecolumnStatustblRegularizationMaster')
BEGIN
    DECLARE @var47 sysname;
    SELECT @var47 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceRegularizationRequests]') AND [c].[name] = N'Status');
    IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var47 + '];');
    ALTER TABLE [AttendanceRegularizationRequests] DROP COLUMN [Status];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127112227_ChangecolumnStatustblRegularizationMaster')
BEGIN
    ALTER TABLE [RegularizationTypeMasters] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241127112227_ChangecolumnStatustblRegularizationMaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241127112227_ChangecolumnStatustblRegularizationMaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequests] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequests] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequests] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequests] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    CREATE TABLE [dbo].[ReimbursementRequestStatuses] (
        [ReimbursementRequestStatusId] uniqueidentifier NOT NULL,
        [ReimburshmentLimitsId] uniqueidentifier NOT NULL,
        [ReimbursementRequestId] uniqueidentifier NOT NULL,
        [DateOFRequestStatus] datetime2 NULL,
        [ReimbursedAmount] decimal(18,2) NULL,
        [RequestStatus] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ReimbursementRequestStatuses] PRIMARY KEY ([ReimbursementRequestStatusId]),
        CONSTRAINT [FK_ReimbursementRequestStatuses_ReimbursementRequests_ReimbursementRequestId] FOREIGN KEY ([ReimbursementRequestId]) REFERENCES [dbo].[ReimbursementRequests] ([ReimbursementRequestId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ReimbursementRequestStatuses_ReimburshmentLimits_ReimburshmentLimitsId] FOREIGN KEY ([ReimburshmentLimitsId]) REFERENCES [dbo].[ReimburshmentLimits] ([ReimburshmentLimitsId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    CREATE INDEX [IX_ReimbursementRequestStatuses_ReimbursementRequestId] ON [dbo].[ReimbursementRequestStatuses] ([ReimbursementRequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    CREATE INDEX [IX_ReimbursementRequestStatuses_ReimburshmentLimitsId] ON [dbo].[ReimbursementRequestStatuses] ([ReimburshmentLimitsId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128032608_Table_ReimbursementRequestStatus')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241128032608_Table_ReimbursementRequestStatus', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128060249_tblleavesettingmaster')
BEGIN
    CREATE TABLE [dbo].[LeaveSettingMasters] (
        [LeaveSettingMasterId] int NOT NULL IDENTITY(1001, 1),
        [ProbationPeriod] int NOT NULL,
        [RegularLeaveAccrual] decimal(18,2) NOT NULL,
        [ProbationLeaveAccrual] decimal(18,2) NOT NULL,
        [AccrualFrequency] nvarchar(max) NOT NULL,
        [AccrualDay] int NOT NULL,
        [ProRatedAccrual] int NOT NULL,
        CONSTRAINT [PK_LeaveSettingMasters] PRIMARY KEY ([LeaveSettingMasterId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241128060249_tblleavesettingmaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241128060249_tblleavesettingmaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241129122724_regularizationrequestchangestringtodatetime')
BEGIN
    DECLARE @var48 sysname;
    SELECT @var48 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceRegularizationRequests]') AND [c].[name] = N'Time');
    IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var48 + '];');
    ALTER TABLE [AttendanceRegularizationRequests] ALTER COLUMN [Time] datetime2 NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241129122724_regularizationrequestchangestringtodatetime')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241129122724_regularizationrequestchangestringtodatetime', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130090246_NewColumn_Reimbursmentrequest')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequests] ADD [GSTNumber] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130090246_NewColumn_Reimbursmentrequest')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241130090246_NewColumn_Reimbursmentrequest', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130091114_RemoveColummn_EmployeeContactDetail')
BEGIN
    DECLARE @var49 sysname;
    SELECT @var49 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'WorkEmailId');
    IF @var49 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var49 + '];');
    ALTER TABLE [dbo].[EmployeeContactDetailes] DROP COLUMN [WorkEmailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130091114_RemoveColummn_EmployeeContactDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241130091114_RemoveColummn_EmployeeContactDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130091748_addcolumn_EmployeeContactDeatil')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [Email] nvarchar(450) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130091748_addcolumn_EmployeeContactDeatil')
BEGIN
    CREATE INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130091748_addcolumn_EmployeeContactDeatil')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] ADD CONSTRAINT [FK_EmployeeContactDetailes_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241130091748_addcolumn_EmployeeContactDeatil')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241130091748_addcolumn_EmployeeContactDeatil', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_Employees_Email];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [PK_EmployeeRoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    DROP INDEX [IX_EmployeeRoles_Email] ON [EmployeeRoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    DECLARE @var50 sysname;
    SELECT @var50 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmployeeRoles]') AND [c].[name] = N'Id');
    IF @var50 IS NOT NULL EXEC(N'ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [' + @var50 + '];');
    ALTER TABLE [EmployeeRoles] DROP COLUMN [Id];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    DECLARE @var51 sysname;
    SELECT @var51 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Employees]') AND [c].[name] = N'Email');
    IF @var51 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Employees] DROP CONSTRAINT [' + @var51 + '];');
    ALTER TABLE [dbo].[Employees] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
    ALTER TABLE [dbo].[Employees] ADD DEFAULT N'' FOR [Email];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    DECLARE @var52 sysname;
    SELECT @var52 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmployeeRoles]') AND [c].[name] = N'Email');
    IF @var52 IS NOT NULL EXEC(N'ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [' + @var52 + '];');
    ALTER TABLE [EmployeeRoles] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    ALTER TABLE [dbo].[Employees] ADD CONSTRAINT [AK_Employees_Email] UNIQUE ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [PK_EmployeeRoles] PRIMARY KEY ([Email], [RoleID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204075713_keyChangeson_EmployeRole')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241204075713_keyChangeson_EmployeRole', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204084108_keyChangeson_EmployeeContactDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [FK_EmployeeContactDetailes_Employees_Email];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204084108_keyChangeson_EmployeeContactDetail')
BEGIN
    DROP INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes];
    DECLARE @var53 sysname;
    SELECT @var53 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'Email');
    IF @var53 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var53 + '];');
    ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
    CREATE INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204084108_keyChangeson_EmployeeContactDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] ADD CONSTRAINT [FK_EmployeeContactDetailes_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241204084108_keyChangeson_EmployeeContactDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241204084108_keyChangeson_EmployeeContactDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241206091951_manager_EmployeBasicDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [ManagerId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241206091951_manager_EmployeBasicDetail')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_ManagerId] ON [dbo].[EmployeeBasicDetailes] ([ManagerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241206091951_manager_EmployeBasicDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_EmployeeBasicDetailes_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241206091951_manager_EmployeBasicDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241206091951_manager_EmployeBasicDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241207075039_tblleaverequeststatus')
BEGIN
    CREATE TABLE [dbo].[LeaveRequestStatuses] (
        [LeaveRequestid] int NOT NULL IDENTITY(1001, 1),
        [EmployeeId] uniqueidentifier NOT NULL,
        [RegularizationTypeId] uniqueidentifier NOT NULL,
        [leaveRequestStatus] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_LeaveRequestStatuses] PRIMARY KEY ([LeaveRequestid]),
        CONSTRAINT [FK_LeaveRequestStatuses_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LeaveRequestStatuses_RegularizationTypeMasters_RegularizationTypeId] FOREIGN KEY ([RegularizationTypeId]) REFERENCES [RegularizationTypeMasters] ([RegularizationTypeId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241207075039_tblleaverequeststatus')
BEGIN
    CREATE INDEX [IX_LeaveRequestStatuses_EmployeeId] ON [dbo].[LeaveRequestStatuses] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241207075039_tblleaverequeststatus')
BEGIN
    CREATE INDEX [IX_LeaveRequestStatuses_RegularizationTypeId] ON [dbo].[LeaveRequestStatuses] ([RegularizationTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241207075039_tblleaverequeststatus')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241207075039_tblleaverequeststatus', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241210095711_ColumnaddRimbursmentRequestStatus')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequestStatuses] ADD [EmployeeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241210095711_ColumnaddRimbursmentRequestStatus')
BEGIN
    CREATE INDEX [IX_ReimbursementRequestStatuses_EmployeeId] ON [dbo].[ReimbursementRequestStatuses] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241210095711_ColumnaddRimbursmentRequestStatus')
BEGIN
    ALTER TABLE [dbo].[ReimbursementRequestStatuses] ADD CONSTRAINT [FK_ReimbursementRequestStatuses_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241210095711_ColumnaddRimbursmentRequestStatus')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241210095711_ColumnaddRimbursmentRequestStatus', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214045112_removeforeignkey_regularizationtypemaster')
BEGIN
    ALTER TABLE [RegularizationTypeMasters] DROP CONSTRAINT [FK_RegularizationTypeMasters_EmployeeBasicDetailes_EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214045112_removeforeignkey_regularizationtypemaster')
BEGIN
    DROP INDEX [IX_RegularizationTypeMasters_EmployeeId] ON [RegularizationTypeMasters];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214045112_removeforeignkey_regularizationtypemaster')
BEGIN
    DECLARE @var54 sysname;
    SELECT @var54 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegularizationTypeMasters]') AND [c].[name] = N'EmployeeId');
    IF @var54 IS NOT NULL EXEC(N'ALTER TABLE [RegularizationTypeMasters] DROP CONSTRAINT [' + @var54 + '];');
    ALTER TABLE [RegularizationTypeMasters] DROP COLUMN [EmployeeId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214045112_removeforeignkey_regularizationtypemaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241214045112_removeforeignkey_regularizationtypemaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [LeaveSettingMasterId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [LeavetypeId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [RequestStatus] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD [TotalDays] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    CREATE INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [AttendanceRegularizationRequests] ([LeaveSettingMasterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    CREATE INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [AttendanceRegularizationRequests] ([LeavetypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    ALTER TABLE [AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214051819_changesintblattendenceregularizationrequest')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241214051819_changesintblattendenceregularizationrequest', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214053041_changesintblleaverequeststatus')
BEGIN
    EXEC sp_rename N'[dbo].[LeaveRequestStatuses].[leaveRequestStatus]', N'ApproverStatus', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214053041_changesintblleaverequeststatus')
BEGIN
    ALTER TABLE [dbo].[LeaveRequestStatuses] ADD [DateofApprover] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214053041_changesintblleaverequeststatus')
BEGIN
    ALTER TABLE [dbo].[LeaveRequestStatuses] ADD [RegularizationRequestId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214053041_changesintblleaverequeststatus')
BEGIN
    CREATE INDEX [IX_LeaveRequestStatuses_RegularizationRequestId] ON [dbo].[LeaveRequestStatuses] ([RegularizationRequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214053041_changesintblleaverequeststatus')
BEGIN
    ALTER TABLE [dbo].[LeaveRequestStatuses] ADD CONSTRAINT [FK_LeaveRequestStatuses_AttendanceRegularizationRequests_RegularizationRequestId] FOREIGN KEY ([RegularizationRequestId]) REFERENCES [AttendanceRegularizationRequests] ([RegularizationRequestId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241214053041_changesintblleaverequeststatus')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241214053041_changesintblleaverequeststatus', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052142_RemoveColumn_MenuMaster')
BEGIN
    DECLARE @var55 sysname;
    SELECT @var55 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MenuMasters]') AND [c].[name] = N'MenuHeader');
    IF @var55 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MenuMasters] DROP CONSTRAINT [' + @var55 + '];');
    ALTER TABLE [dbo].[MenuMasters] DROP COLUMN [MenuHeader];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052142_RemoveColumn_MenuMaster')
BEGIN
    DECLARE @var56 sysname;
    SELECT @var56 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MenuMasters]') AND [c].[name] = N'MenuSubheader');
    IF @var56 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MenuMasters] DROP CONSTRAINT [' + @var56 + '];');
    ALTER TABLE [dbo].[MenuMasters] DROP COLUMN [MenuSubheader];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052142_RemoveColumn_MenuMaster')
BEGIN
    EXEC sp_rename N'[dbo].[MenuMasters].[MenuType]', N'MenuPath', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052142_RemoveColumn_MenuMaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241218052142_RemoveColumn_MenuMaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052833_CreateFkColumn_MenuMaster')
BEGIN
    ALTER TABLE [dbo].[MenuMasters] ADD [MenuParentId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052833_CreateFkColumn_MenuMaster')
BEGIN
    CREATE INDEX [IX_MenuMasters_MenuParentId] ON [dbo].[MenuMasters] ([MenuParentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052833_CreateFkColumn_MenuMaster')
BEGIN
    ALTER TABLE [dbo].[MenuMasters] ADD CONSTRAINT [FK_MenuMasters_MenuMasters_MenuParentId] FOREIGN KEY ([MenuParentId]) REFERENCES [dbo].[MenuMasters] ([MenuID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241218052833_CreateFkColumn_MenuMaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241218052833_CreateFkColumn_MenuMaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241223060844_NewColumn_EmployeeAtendence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD [AttendanceYear] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241223060844_NewColumn_EmployeeAtendence')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241223060844_NewColumn_EmployeeAtendence', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241223063717_yearColumn_Salary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD [SalaryYear] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241223063717_yearColumn_Salary')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241223063717_yearColumn_Salary', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241223080619_column_EmployeLoanDue')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanDues] ADD [Remarks] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241223080619_column_EmployeLoanDue')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241223080619_column_EmployeLoanDue', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040414_removeAddreshID_Branch')
BEGIN
    ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_AddressDetailes_AddressId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040414_removeAddreshID_Branch')
BEGIN
    DROP INDEX [IX_CompanyBranches_AddressId] ON [dbo].[CompanyBranches];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040414_removeAddreshID_Branch')
BEGIN
    DECLARE @var57 sysname;
    SELECT @var57 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[CompanyBranches]') AND [c].[name] = N'AddressId');
    IF @var57 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [' + @var57 + '];');
    ALTER TABLE [dbo].[CompanyBranches] DROP COLUMN [AddressId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040414_removeAddreshID_Branch')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241226040414_removeAddreshID_Branch', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    DECLARE @var58 sysname;
    SELECT @var58 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'AddressLine1');
    IF @var58 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var58 + '];');
    ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [AddressLine1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    DECLARE @var59 sysname;
    SELECT @var59 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'AddressLine2');
    IF @var59 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var59 + '];');
    ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [AddressLine2];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    DECLARE @var60 sysname;
    SELECT @var60 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'AddressLine3');
    IF @var60 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var60 + '];');
    ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [AddressLine3];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    EXEC sp_rename N'[dbo].[AddressDetailes].[guidLocationId]', N'EmployeeId', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    EXEC sp_rename N'[dbo].[AddressDetailes].[AddressName]', N'CountryName', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    DECLARE @var61 sysname;
    SELECT @var61 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'PinCode');
    IF @var61 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var61 + '];');
    ALTER TABLE [dbo].[AddressDetailes] ALTER COLUMN [PinCode] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [AddressLine] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [City] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [State] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    CREATE INDEX [IX_AddressDetailes_EmployeeId] ON [dbo].[AddressDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226040615_addcolumn_AddreshDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241226040615_addcolumn_AddreshDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226041051_table_BrancAdrreshDetail')
BEGIN
    CREATE TABLE [dbo].[BranchAddressDetails] (
        [BranchAddressDetailId] uniqueidentifier NOT NULL,
        [CountryName] nvarchar(max) NOT NULL,
        [State] nvarchar(max) NULL,
        [City] nvarchar(max) NULL,
        [AddressLine] nvarchar(max) NULL,
        [PinCode] nvarchar(max) NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_BranchAddressDetails] PRIMARY KEY ([BranchAddressDetailId]),
        CONSTRAINT [FK_BranchAddressDetails_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226041051_table_BrancAdrreshDetail')
BEGIN
    CREATE INDEX [IX_BranchAddressDetails_CompanyBranchId] ON [dbo].[BranchAddressDetails] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226041051_table_BrancAdrreshDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241226041051_table_BrancAdrreshDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226113623_RemoveKey_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [FK_MinimumWages_Locations_LocationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226113623_RemoveKey_MinimumWages')
BEGIN
    DROP INDEX [IX_MinimumWages_LocationId] ON [dbo].[MinimumWages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226113623_RemoveKey_MinimumWages')
BEGIN
    DECLARE @var62 sysname;
    SELECT @var62 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MinimumWages]') AND [c].[name] = N'LocationId');
    IF @var62 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [' + @var62 + '];');
    ALTER TABLE [dbo].[MinimumWages] DROP COLUMN [LocationId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226113623_RemoveKey_MinimumWages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241226113623_RemoveKey_MinimumWages', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [BranchAddressDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [MinimumWagesCategoryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    CREATE INDEX [IX_MinimumWages_BranchAddressDetailId] ON [dbo].[MinimumWages] ([BranchAddressDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    CREATE INDEX [IX_MinimumWages_CompanyBranchId] ON [dbo].[MinimumWages] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    CREATE INDEX [IX_MinimumWages_MinimumWagesCategoryId] ON [dbo].[MinimumWages] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_BranchAddressDetails_BranchAddressDetailId] FOREIGN KEY ([BranchAddressDetailId]) REFERENCES [dbo].[BranchAddressDetails] ([BranchAddressDetailId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241226114136_ColumnChnages_MinimumWages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241226114136_ColumnChnages_MinimumWages', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241228094950_RemoveAddresh_EmployeeContactDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [FK_EmployeeContactDetailes_AddressDetailes_AddressId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241228094950_RemoveAddresh_EmployeeContactDetail')
BEGIN
    DROP INDEX [IX_EmployeeContactDetailes_AddressId] ON [dbo].[EmployeeContactDetailes];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241228094950_RemoveAddresh_EmployeeContactDetail')
BEGIN
    DECLARE @var63 sysname;
    SELECT @var63 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'AddressId');
    IF @var63 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var63 + '];');
    ALTER TABLE [dbo].[EmployeeContactDetailes] DROP COLUMN [AddressId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241228094950_RemoveAddresh_EmployeeContactDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241228094950_RemoveAddresh_EmployeeContactDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [FK_MinimumWages_BranchAddressDetails_BranchAddressDetailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [FK_MinimumWages_CompanyBranches_CompanyBranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    DROP INDEX [IX_MinimumWages_BranchAddressDetailId] ON [dbo].[MinimumWages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    DROP INDEX [IX_MinimumWages_CompanyBranchId] ON [dbo].[MinimumWages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    DECLARE @var64 sysname;
    SELECT @var64 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MinimumWages]') AND [c].[name] = N'BranchAddressDetailId');
    IF @var64 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [' + @var64 + '];');
    ALTER TABLE [dbo].[MinimumWages] DROP COLUMN [BranchAddressDetailId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    DECLARE @var65 sysname;
    SELECT @var65 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MinimumWages]') AND [c].[name] = N'CompanyBranchId');
    IF @var65 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [' + @var65 + '];');
    ALTER TABLE [dbo].[MinimumWages] DROP COLUMN [CompanyBranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133604_RemoveKey_Miniwages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241231133604_RemoveKey_Miniwages', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133949_locationkey_MiniWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [LocationId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133949_locationkey_MiniWages')
BEGIN
    CREATE INDEX [IX_MinimumWages_LocationId] ON [dbo].[MinimumWages] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133949_locationkey_MiniWages')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231133949_locationkey_MiniWages')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241231133949_locationkey_MiniWages', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134605_Table_BonuParameter')
BEGIN
    CREATE TABLE [dbo].[BonusParameters] (
        [BonusParameterId] uniqueidentifier NOT NULL,
        [MinimumBonusPercentage] decimal(18,2) NULL,
        [MaximumBonusPercentage] decimal(18,2) NULL,
        [EligbiltyMaxSalaryLimit] decimal(18,2) NULL,
        [BonusCalculationCelling] decimal(18,2) NULL,
        [MinimumWorkingDays] decimal(18,2) NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_BonusParameters] PRIMARY KEY ([BonusParameterId]),
        CONSTRAINT [FK_BonusParameters_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134605_Table_BonuParameter')
BEGIN
    CREATE INDEX [IX_BonusParameters_UtilityFinancialYearId] ON [dbo].[BonusParameters] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134605_Table_BonuParameter')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241231134605_Table_BonuParameter', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134837_Table_BonuRuleRate')
BEGIN
    CREATE TABLE [dbo].[BonusRuleRates] (
        [BonusRuleRateId] uniqueidentifier NOT NULL,
        [BonusRuleRatePercentage] decimal(18,2) NULL,
        [MinimumWagesCategoryId] uniqueidentifier NULL,
        [DepartmentId] uniqueidentifier NULL,
        [DesignationId] uniqueidentifier NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_BonusRuleRates] PRIMARY KEY ([BonusRuleRateId]),
        CONSTRAINT [FK_BonusRuleRates_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]) ON DELETE CASCADE,
        CONSTRAINT [FK_BonusRuleRates_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]) ON DELETE CASCADE,
        CONSTRAINT [FK_BonusRuleRates_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134837_Table_BonuRuleRate')
BEGIN
    CREATE INDEX [IX_BonusRuleRates_DepartmentId] ON [dbo].[BonusRuleRates] ([DepartmentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134837_Table_BonuRuleRate')
BEGIN
    CREATE INDEX [IX_BonusRuleRates_DesignationId] ON [dbo].[BonusRuleRates] ([DesignationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134837_Table_BonuRuleRate')
BEGIN
    CREATE INDEX [IX_BonusRuleRates_MinimumWagesCategoryId] ON [dbo].[BonusRuleRates] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231134837_Table_BonuRuleRate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241231134837_Table_BonuRuleRate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135220_Table_EmployeeEligibiltyDetail')
BEGIN
    CREATE TABLE [dbo].[EmployeeEligibiltyDetails] (
        [EmployeeEligibiltyDetailId] uniqueidentifier NOT NULL,
        [FixedSalary] decimal(18,2) NULL,
        [TotalWorkingDays] decimal(18,2) NULL,
        [BonusRatePercentage] decimal(18,2) NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [BonusParameterId] uniqueidentifier NOT NULL,
        [BonusRuleRateId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_EmployeeEligibiltyDetails] PRIMARY KEY ([EmployeeEligibiltyDetailId]),
        CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusParameters_BonusParameterId] FOREIGN KEY ([BonusParameterId]) REFERENCES [dbo].[BonusParameters] ([BonusParameterId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusRuleRates_BonusRuleRateId] FOREIGN KEY ([BonusRuleRateId]) REFERENCES [dbo].[BonusRuleRates] ([BonusRuleRateId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeEligibiltyDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135220_Table_EmployeeEligibiltyDetail')
BEGIN
    CREATE INDEX [IX_EmployeeEligibiltyDetails_BonusParameterId] ON [dbo].[EmployeeEligibiltyDetails] ([BonusParameterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135220_Table_EmployeeEligibiltyDetail')
BEGIN
    CREATE INDEX [IX_EmployeeEligibiltyDetails_BonusRuleRateId] ON [dbo].[EmployeeEligibiltyDetails] ([BonusRuleRateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135220_Table_EmployeeEligibiltyDetail')
BEGIN
    CREATE INDEX [IX_EmployeeEligibiltyDetails_EmployeeId] ON [dbo].[EmployeeEligibiltyDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135220_Table_EmployeeEligibiltyDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241231135220_Table_EmployeeEligibiltyDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135453_Table_BonusCalculation')
BEGIN
    CREATE TABLE [dbo].[BonusCalculations] (
        [BonusCalculationId] uniqueidentifier NOT NULL,
        [FixedSalary] decimal(18,2) NULL,
        [PaidSalary] decimal(18,2) NULL,
        [MinimumWageAmount] decimal(18,2) NULL,
        [MaximumWageCelling] decimal(18,2) NULL,
        [BonusWage] decimal(18,2) NULL,
        [BonusCalculationValue] decimal(18,2) NULL,
        [Month] datetime2 NULL,
        [Eligibility] nvarchar(max) NULL,
        [EmployeeEligibiltyDetailId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_BonusCalculations] PRIMARY KEY ([BonusCalculationId]),
        CONSTRAINT [FK_BonusCalculations_EmployeeEligibiltyDetails_EmployeeEligibiltyDetailId] FOREIGN KEY ([EmployeeEligibiltyDetailId]) REFERENCES [dbo].[EmployeeEligibiltyDetails] ([EmployeeEligibiltyDetailId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135453_Table_BonusCalculation')
BEGIN
    CREATE INDEX [IX_BonusCalculations_EmployeeEligibiltyDetailId] ON [dbo].[BonusCalculations] ([EmployeeEligibiltyDetailId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20241231135453_Table_BonusCalculation')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20241231135453_Table_BonusCalculation', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250101114154_changes_minimumwagescategory')
BEGIN
    ALTER TABLE [dbo].[MinimumWagesCategories] ADD [Description] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250101114154_changes_minimumwagescategory')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250101114154_changes_minimumwagescategory', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250104060302_Fk_BonusRuleRate')
BEGIN
    ALTER TABLE [dbo].[MinimumWagesCategories] ADD [SerialNumber] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250104060302_Fk_BonusRuleRate')
BEGIN
    ALTER TABLE [dbo].[BonusRuleRates] ADD [CompanyBranchId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250104060302_Fk_BonusRuleRate')
BEGIN
    CREATE INDEX [IX_BonusRuleRates_CompanyBranchId] ON [dbo].[BonusRuleRates] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250104060302_Fk_BonusRuleRate')
BEGIN
    ALTER TABLE [dbo].[BonusRuleRates] ADD CONSTRAINT [FK_BonusRuleRates_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250104060302_Fk_BonusRuleRate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250104060302_Fk_BonusRuleRate', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106111748_RemoveColumn_BonusRule')
BEGIN
    ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [FK_BonusRules_PayHeads_PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106111748_RemoveColumn_BonusRule')
BEGIN
    DROP INDEX [IX_BonusRules_PayHeadId] ON [dbo].[BonusRules];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106111748_RemoveColumn_BonusRule')
BEGIN
    DECLARE @var66 sysname;
    SELECT @var66 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusRules]') AND [c].[name] = N'BonusRate');
    IF @var66 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [' + @var66 + '];');
    ALTER TABLE [dbo].[BonusRules] DROP COLUMN [BonusRate];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106111748_RemoveColumn_BonusRule')
BEGIN
    DECLARE @var67 sysname;
    SELECT @var67 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusRules]') AND [c].[name] = N'PayHeadId');
    IF @var67 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [' + @var67 + '];');
    ALTER TABLE [dbo].[BonusRules] DROP COLUMN [PayHeadId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106111748_RemoveColumn_BonusRule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250106111748_RemoveColumn_BonusRule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106113806_addfk_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [CompanyBranchID] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106113806_addfk_BonusRuleTable')
BEGIN
    CREATE INDEX [IX_BonusRules_CompanyBranchID] ON [dbo].[BonusRules] ([CompanyBranchID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106113806_addfk_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_CompanyBranches_CompanyBranchID] FOREIGN KEY ([CompanyBranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106113806_addfk_BonusRuleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250106113806_addfk_BonusRuleTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106115940_addfkminimumWages_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [MinimumWagesCategoryId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106115940_addfkminimumWages_BonusRuleTable')
BEGIN
    CREATE INDEX [IX_BonusRules_MinimumWagesCategoryId] ON [dbo].[BonusRules] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106115940_addfkminimumWages_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106115940_addfkminimumWages_BonusRuleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250106115940_addfkminimumWages_BonusRuleTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [DepartmentId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [DesignationId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    CREATE INDEX [IX_BonusRules_DepartmentId] ON [dbo].[BonusRules] ([DepartmentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    CREATE INDEX [IX_BonusRules_DesignationId] ON [dbo].[BonusRules] ([DesignationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250106120543_fkDepartDesig_BonusRule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250106120543_fkDepartDesig_BonusRule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250107135104_removenull_bonusrule')
BEGIN
    DROP INDEX [IX_BonusRules_CompanyBranchID] ON [dbo].[BonusRules];
    DECLARE @var68 sysname;
    SELECT @var68 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusRules]') AND [c].[name] = N'CompanyBranchID');
    IF @var68 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [' + @var68 + '];');
    ALTER TABLE [dbo].[BonusRules] ALTER COLUMN [CompanyBranchID] uniqueidentifier NOT NULL;
    ALTER TABLE [dbo].[BonusRules] ADD DEFAULT '00000000-0000-0000-0000-000000000000' FOR [CompanyBranchID];
    CREATE INDEX [IX_BonusRules_CompanyBranchID] ON [dbo].[BonusRules] ([CompanyBranchID]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250107135104_removenull_bonusrule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250107135104_removenull_bonusrule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250109093554_Romve_RuleRateTable')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusRuleRates_BonusRuleRateId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250109093554_Romve_RuleRateTable')
BEGIN
    DROP INDEX [IX_EmployeeEligibiltyDetails_BonusRuleRateId] ON [dbo].[EmployeeEligibiltyDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250109093554_Romve_RuleRateTable')
BEGIN
    DECLARE @var69 sysname;
    SELECT @var69 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeEligibiltyDetails]') AND [c].[name] = N'BonusRuleRateId');
    IF @var69 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [' + @var69 + '];');
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP COLUMN [BonusRuleRateId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250109093554_Romve_RuleRateTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250109093554_Romve_RuleRateTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110073621_RemoveBonusParameter')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusParameters_BonusParameterId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110073621_RemoveBonusParameter')
BEGIN
    DROP INDEX [IX_EmployeeEligibiltyDetails_BonusParameterId] ON [dbo].[EmployeeEligibiltyDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110073621_RemoveBonusParameter')
BEGIN
    DECLARE @var70 sysname;
    SELECT @var70 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeEligibiltyDetails]') AND [c].[name] = N'BonusParameterId');
    IF @var70 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [' + @var70 + '];');
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP COLUMN [BonusParameterId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110073621_RemoveBonusParameter')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110073621_RemoveBonusParameter', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110074103_AddBonusRul_EmployeeEligible')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [BonusRuleId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110074103_AddBonusRul_EmployeeEligible')
BEGIN
    CREATE INDEX [IX_EmployeeEligibiltyDetails_BonusRuleId] ON [dbo].[EmployeeEligibiltyDetails] ([BonusRuleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110074103_AddBonusRul_EmployeeEligible')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusRules_BonusRuleId] FOREIGN KEY ([BonusRuleId]) REFERENCES [dbo].[BonusRules] ([BonusRuleId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110074103_AddBonusRul_EmployeeEligible')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110074103_AddBonusRul_EmployeeEligible', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110083911_financialyear_employeeeligible')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [UtilityFinancialYearId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110083911_financialyear_employeeeligible')
BEGIN
    CREATE INDEX [IX_EmployeeEligibiltyDetails_UtilityFinancialYearId] ON [dbo].[EmployeeEligibiltyDetails] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110083911_financialyear_employeeeligible')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD CONSTRAINT [FK_EmployeeEligibiltyDetails_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110083911_financialyear_employeeeligible')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110083911_financialyear_employeeeligible', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102209_removecolumnAddreshDetail')
BEGIN
    DECLARE @var71 sysname;
    SELECT @var71 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'City');
    IF @var71 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var71 + '];');
    ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [City];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102209_removecolumnAddreshDetail')
BEGIN
    DECLARE @var72 sysname;
    SELECT @var72 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'CountryName');
    IF @var72 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var72 + '];');
    ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [CountryName];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102209_removecolumnAddreshDetail')
BEGIN
    DECLARE @var73 sysname;
    SELECT @var73 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'State');
    IF @var73 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var73 + '];');
    ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [State];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102209_removecolumnAddreshDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110102209_removecolumnAddreshDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [CityId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [CountryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [StateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    CREATE INDEX [IX_AddressDetailes_CityId] ON [dbo].[AddressDetailes] ([CityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    CREATE INDEX [IX_AddressDetailes_CountryId] ON [dbo].[AddressDetailes] ([CountryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    CREATE INDEX [IX_AddressDetailes_StateId] ON [dbo].[AddressDetailes] ([StateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_Locations_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Locations] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_Locations_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_Locations_StateId] FOREIGN KEY ([StateId]) REFERENCES [dbo].[Locations] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110102650_addCoutrystateAddreshDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110102650_addCoutrystateAddreshDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110115640_RemoveCol_BranchAddress')
BEGIN
    DECLARE @var74 sysname;
    SELECT @var74 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'City');
    IF @var74 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var74 + '];');
    ALTER TABLE [dbo].[BranchAddressDetails] DROP COLUMN [City];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110115640_RemoveCol_BranchAddress')
BEGIN
    DECLARE @var75 sysname;
    SELECT @var75 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'CountryName');
    IF @var75 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var75 + '];');
    ALTER TABLE [dbo].[BranchAddressDetails] DROP COLUMN [CountryName];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110115640_RemoveCol_BranchAddress')
BEGIN
    DECLARE @var76 sysname;
    SELECT @var76 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'State');
    IF @var76 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var76 + '];');
    ALTER TABLE [dbo].[BranchAddressDetails] DROP COLUMN [State];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110115640_RemoveCol_BranchAddress')
BEGIN
    DECLARE @var77 sysname;
    SELECT @var77 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'AddressLine');
    IF @var77 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var77 + '];');
    ALTER TABLE [dbo].[BranchAddressDetails] ALTER COLUMN [AddressLine] nvarchar(max) NOT NULL;
    ALTER TABLE [dbo].[BranchAddressDetails] ADD DEFAULT N'' FOR [AddressLine];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110115640_RemoveCol_BranchAddress')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110115640_RemoveCol_BranchAddress', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    DECLARE @var78 sysname;
    SELECT @var78 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'AddressLine');
    IF @var78 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var78 + '];');
    ALTER TABLE [dbo].[BranchAddressDetails] ALTER COLUMN [AddressLine] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [CityId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [CountryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [StateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    CREATE INDEX [IX_BranchAddressDetails_CityId] ON [dbo].[BranchAddressDetails] ([CityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    CREATE INDEX [IX_BranchAddressDetails_CountryId] ON [dbo].[BranchAddressDetails] ([CountryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    CREATE INDEX [IX_BranchAddressDetails_StateId] ON [dbo].[BranchAddressDetails] ([StateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD CONSTRAINT [FK_BranchAddressDetails_Locations_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Locations] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD CONSTRAINT [FK_BranchAddressDetails_Locations_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD CONSTRAINT [FK_BranchAddressDetails_Locations_StateId] FOREIGN KEY ([StateId]) REFERENCES [dbo].[Locations] ([LocationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250110120552_addmigration_BranchAddress')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250110120552_addmigration_BranchAddress', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111034227_removekey_bonusparameter')
BEGIN
    ALTER TABLE [dbo].[BonusParameters] DROP CONSTRAINT [FK_BonusParameters_UtilityFinancialYears_UtilityFinancialYearId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111034227_removekey_bonusparameter')
BEGIN
    DROP INDEX [IX_BonusParameters_UtilityFinancialYearId] ON [dbo].[BonusParameters];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111034227_removekey_bonusparameter')
BEGIN
    DECLARE @var79 sysname;
    SELECT @var79 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusParameters]') AND [c].[name] = N'UtilityFinancialYearId');
    IF @var79 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusParameters] DROP CONSTRAINT [' + @var79 + '];');
    ALTER TABLE [dbo].[BonusParameters] DROP COLUMN [UtilityFinancialYearId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111034227_removekey_bonusparameter')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250111034227_removekey_bonusparameter', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111035126_addcolumn_bonusparameter')
BEGIN
    ALTER TABLE [dbo].[BonusParameters] ADD [EffectiveDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111035126_addcolumn_bonusparameter')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250111035126_addcolumn_bonusparameter', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111040720_NewColumnAdd_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [BonusParameterId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111040720_NewColumnAdd_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [EffectiveDate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111040720_NewColumnAdd_BonusRuleTable')
BEGIN
    CREATE INDEX [IX_BonusRules_BonusParameterId] ON [dbo].[BonusRules] ([BonusParameterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111040720_NewColumnAdd_BonusRuleTable')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_BonusParameters_BonusParameterId] FOREIGN KEY ([BonusParameterId]) REFERENCES [dbo].[BonusParameters] ([BonusParameterId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250111040720_NewColumnAdd_BonusRuleTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250111040720_NewColumnAdd_BonusRuleTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250124091659_Googleuser')
BEGIN
    CREATE TABLE [dbo].[Google_Users] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [ProfilePicture] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Google_Users] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250124091659_Googleuser')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250124091659_Googleuser', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250128080309_AddstatusColumninAttendencesource')
BEGIN
    ALTER TABLE [dbo].[AttendenceSources] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250128080309_AddstatusColumninAttendencesource')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250128080309_AddstatusColumninAttendencesource', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250130103008_updatePayheadtemplteMappingnull')
BEGIN
    DECLARE @var80 sysname;
    SELECT @var80 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateMappings]') AND [c].[name] = N'PayHeadValue');
    IF @var80 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateMappings] DROP CONSTRAINT [' + @var80 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ALTER COLUMN [PayHeadValue] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250130103008_updatePayheadtemplteMappingnull')
BEGIN
    DECLARE @var81 sysname;
    SELECT @var81 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateMappings]') AND [c].[name] = N'PayHeadCalculationBasedOnFixedOrPercent');
    IF @var81 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateMappings] DROP CONSTRAINT [' + @var81 + '];');
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ALTER COLUMN [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250130103008_updatePayheadtemplteMappingnull')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250130103008_updatePayheadtemplteMappingnull', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250218080201_Addstatuscolumninholidaymaster')
BEGIN
    ALTER TABLE [HolidayMasters] ADD [status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250218080201_Addstatuscolumninholidaymaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250218080201_Addstatuscolumninholidaymaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250218105058_Adstatuscolumninleavetypemasterandleavesettingmaster')
BEGIN
    ALTER TABLE [dbo].[LeaveTypeMasters] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250218105058_Adstatuscolumninleavetypemasterandleavesettingmaster')
BEGIN
    ALTER TABLE [dbo].[LeaveSettingMasters] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250218105058_Adstatuscolumninleavetypemasterandleavesettingmaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250218105058_Adstatuscolumninleavetypemasterandleavesettingmaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219063403_UpdatedColumn_LoanPayment')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [EMICalculationBasis] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219063403_UpdatedColumn_LoanPayment')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250219063403_UpdatedColumn_LoanPayment', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120126_MenumasterData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''12fa1336-63f0-4ac0-8fcf-006ee1297141'', N''User Roles And Permissions'', N''userRolesAndPermissions'', NULL, N''/userRolesAndPermissions'', N''Testing'', 1),
    (''22144069-4752-4c14-af1c-000beeb4f11c'', N''Employee'', N''Employee'', NULL, N''/employee'', N''Testing'', 1),
    (''2586cdc2-a5ec-4b6f-ad39-3e8751d39622'', N''Pay'', N''Pay'', NULL, N''/perquisites'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc3'', N''Bonus'', N''Bonus'', NULL, N''/bonus'', N''Testing'', 1),
    (''96c848a7-e087-43ec-ad31-a67fa5904bcf'', N''Salary'', N''Salary'', NULL, N''/salary'', N''Testing'', 1),
    (''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''Income Tax'', N''IncomeTax'', NULL, N''/investment'', N''Testing'', 1),
    (''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''Reimbursement'', N''Reimbursement'', NULL, N''/reimbursement'', N''Testing'', 1),
    (''adc1ec46-6c68-410a-b198-a128ab856b31'', N''Loan'', N''Loan'', NULL, N''/loan'', N''Testing'', 1),
    (''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''Attendance & Leave'', N''Attendance & Leave'', NULL, N''/attendance'', N''Testing'', 1),
    (''d4769139-c09e-4284-9083-9f79740c118a'', N''Reports'', N''Reports'', NULL, N''/Reports'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''Master'', N''Master'', NULL, N''/master'', N''Testing'', 1),
    (''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', N''Settings'', N''Settings'', NULL, N''/company'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120126_MenumasterData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''0fd66e6f-2a64-468c-b5fb-6f3516e41011'', N''Investment Section'', N''InvestmentSection'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''/investment/investment'', N''Testing'', 1),
    (''1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4'', N''Upload'', N''Upload'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employee/addEmployeeAttendance'', N''Testing'', 1),
    (''22244069-4752-4c14-af1c-000beeb4f11c'', N''List'', N''List'', ''22144069-4752-4c14-af1c-000beeb4f11c'', N''/employee/employeesList'', N''Testing'', 1),
    (''22344069-4752-4c14-af1c-000beeb4f11c'', N''CTC'', N''CTC'', ''22144069-4752-4c14-af1c-000beeb4f11c'', N''/employee/employeeCTC'', N''Testing'', 1),
    (''22444069-4752-4c14-af1c-000beeb4f11c'', N''Supervisor'', N''Supervisor'', ''22144069-4752-4c14-af1c-000beeb4f11c'', N''/employee/supervisor'', N''Testing'', 1),
    (''2686cdc2-a5ec-4b6f-ad39-3e8751d39622'', N''Perquisite'', N''Perquisite'', ''2586cdc2-a5ec-4b6f-ad39-3e8751d39622'', N''/perquisites/perquisiteHead'', N''Testing'', 1),
    (''38e2bbca-b8c8-428f-939d-03871711d808'', N''Other Sources Of Income Head'', N''OtherSourcesOfIncomeHead'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''/investment/otherSourcesOfIncomeHead'', N''Testing'', 1),
    (''494cad6f-030b-4d89-9f2a-d24025e256d3'', N''Role Master'', N''RoleMaster'', ''12fa1336-63f0-4ac0-8fcf-006ee1297141'', N''/userRolesAndPermissions/roles'', N''Testing'', 1),
    (''4a7c9836-103d-4f48-ae19-b5d0cc4ce313'', N''Reimberment Type'', N''reimbursementType'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''/reimbursement/reimbursement-list'', N''Testing'', 1),
    (''5363ce6f-3e23-4a46-9db3-25e2ab750888'', N''SourceMaster'', N''SourceMaster'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/source-master'', N''Testing'', 1),
    (''7c410b14-e4ce-4807-94e5-f061240b0f7c'', N''LeaveMasterSetting'', N''LeaveMasterSetting'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/leavemaster-list'', N''Testing'', 1),
    (''7ca4ca7a-adde-4f79-bbb9-4a8d25396d33'', N''Investment Option'', N''InvestmentOption'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''/investment/investmentOption'', N''Testing'', 1),
    (''8192f58e-1f96-4c34-8068-73f68a0cf4aa'', N''Other Sources Of Income Amount'', N''OtherSourcesOfIncomeAmount'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''/investment/otherSourcesOfIncomeAmount'', N''Testing'', 1),
    (''8b35e287-cc2d-438a-b2e6-eeb45f233c70'', N''SupervisorAttendanceDashboard'', N''SupervisorAttendanceDashboard'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/supervisor-attedance-leave-dashboard'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc4'', N''Configuration'', N''Configuration'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', N''/bonus/bonus-list'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc5'', N''BonusRules'', N''BonusRules'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', N''/bonus/bonus-rate-list'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc6'', N''Employee Eligibility'', N''EmployeeEligibility'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', N''/bonus/employee-eligibility-list'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc7'', N''Management Bonus Report'', N''ManagementBonusReport'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', N''/bonus/management-bonus-report'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc8'', N''Statutory Bonus'', N''StatutoryBonus'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', N''/bonus/statutory-bonus-report'', N''Testing'', 1),
    (''8fd3abad-5d17-485a-b192-c91521820bc9'', N''Bonus Freeze'', N''BonusFreeze'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', N''/bonus/bonus-freeze-list'', N''Testing'', 1),
    (''904bb248-7963-449e-9eb6-d8dfbec79e8e'', N''View'', N''View'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employee/employeeAttendance'', N''Testing'', 1),
    (''929e181f-7cb1-433c-9c0e-4910570765da'', N''LeaveMaster'', N''LeaveMaster'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/leave-master-list'', N''Testing'', 1),
    (''934d66ea-ddb6-4ccc-a416-a302951cb6ae'', N''Loan List'', N''LoanList'', ''adc1ec46-6c68-410a-b198-a128ab856b31'', N''loan/loan'', N''Testing'', 1),
    (''94fe850f-d059-48f2-8c2d-6833d256962b'', N''Approval'', N''Approval'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''/reimbursement/ApproveReimbusementRequest'', N''Testing'', 1),
    (''95c848a7-e087-43ec-ad31-a67fa5904bcf'', N''Salary Freeze'', N''SalaryFreeze'', ''96c848a7-e087-43ec-ad31-a67fa5904bcf'', N''/salary/salaryFreezeList'', N''Testing'', 1),
    (''97c848a7-e087-43ec-ad31-a67fa5904bcf'', N''Salary Defination'', N''SalaryDefination'', ''96c848a7-e087-43ec-ad31-a67fa5904bcf'', N''/salary/salaryy'', N''Testing'', 1),
    (''98c848a7-e087-43ec-ad31-a67fa5904bcf'', N''Salary Slip'', N''SalarySlip'', ''96c848a7-e087-43ec-ad31-a67fa5904bcf'', N''/salary/salarySlip'', N''Testing'', 1),
    (''99c848a7-e087-43ec-ad31-a67fa5904bcf'', N''Salary Report'', N''SalaryReport'', ''96c848a7-e087-43ec-ad31-a67fa5904bcf'', N''/salary/reportsalary'', N''Testing'', 1),
    (''9ff760b9-d689-4595-a8d7-3ff0443ac3f9'', N''RegularizationMaster'', N''RegularizationMaster'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/regularization-list'', N''Testing'', 1),
    (''a40d4470-4277-4f37-9dc8-8499408806a8'', N''MenuMaster'', N''MenuMaster'', ''12fa1336-63f0-4ac0-8fcf-006ee1297141'', N''//MenuMaster/MenuMasterList'', N''Testing'', 1),
    (''b478a86d-ec26-4a63-94b2-0beb8b5be8dc'', N''MIS Report'', N''Reimbursement MIS'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''/reimbursement/mis-report'', N''Testing'', 1),
    (''b557182d-0b0e-4119-b177-153a22ef9b3a'', N''Reimbersament Limit'', N''reimbursementLimit'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''/reimbursement/ReimbursementLimitComponen'', N''Testing'', 1),
    (''c6dd7c37-88f2-4235-8094-4e4a0b4495b8'', N''MenuRole'', N''MenuRole'', ''12fa1336-63f0-4ac0-8fcf-006ee1297141'', N''/MenuMaster/MenuRoleMapping'', N''Testing'', 1),
    (''d3769139-c09e-4284-9083-9f79740c118a'', N''Basic'', N''Basic'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/payRoll/salaryreport'', N''Testing'', 1),
    (''d3d6b137-8187-4841-8825-c0536965c55e'', N''EmployeeAttendanceDashboard'', N''EmployeeAttendanceDashboard'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/employee-attedance-dashboard'', N''Testing'', 1),
    (''d5769139-c09e-4284-9083-9f79740c118a'', N''Education'', N''Education'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/employee/educationDetailreport'', N''Testing'', 1),
    (''d6769139-c09e-4284-9083-9f79740c118a'', N''Contact'', N''Contact'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/employee/contactListReport'', N''Testing'', 1),
    (''d7769139-c09e-4284-9083-9f79740c118a'', N''Family'', N''Family'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/employee/familyDetailReport'', N''Testing'', 1),
    (''d7833f80-6e5a-4442-85fe-7b59b4d8abd6'', N''Investment Amount'', N''InvestmentAmount'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''/investment/itInvestmentAmount'', N''Testing'', 1),
    (''d8769139-c09e-4284-9083-9f79740c118a'', N''Nominee'', N''Nominee'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/employee/nomineeDetailReport'', N''Testing'', 1),
    (''de768a2c-349d-4345-ba10-2e09658c4358'', N''Repayment'', N''Repayment'', ''adc1ec46-6c68-410a-b198-a128ab856b31'', N''/loan/loanRepaymentList'', N''Testing'', 1),
    (''df65a9d2-1413-4e71-bc21-43cd4cc73e78'', N''Request'', N''Request'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''/reimbursement/reimbursement-request'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120126_MenumasterData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''df66588c-8e38-4124-ba99-16d7ca9ee185'', N''Currency'', N''Currency'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/currency'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee186'', N''Location Type'', N''LocationType'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/locationType'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee187'', N''Lacation'', N''Lacation'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/location'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee188'', N''Department'', N''Department'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/department'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee189'', N''Designation'', N''Designation'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/designation'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee190'', N''PayHead'', N''PayHead'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/payRoll/payHead'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee191'', N''PayHead Group'', N''PayHeadGroup'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/payRoll/payHeadGroup'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee192'', N''PayHead Template'', N''PayHeadTemplate'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/payRoll/payHeadTemplate'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee193'', N''Nominee Type'', N''NomineeType'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/nomineeType'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee194'', N''Minimun Wages'', N''MinimunWages'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/minimumWages'', N''Testing'', 1),
    (''df66588c-8e38-4124-ba99-16d7ca9ee195'', N''Minimum Wages Category'', N''MinimumWagesCategory'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/minimumWagesCategory'', N''Testing'', 1),
    (''e53cde3a-cb5f-4bbc-972f-a3bb62cabb55'', N''SourceMaster'', N''SourceMaster'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/source-master'', N''Testing'', 1),
    (''f310197b-f0fd-4e96-bc3d-0e3cfae31029'', N''Finacial Dashboard'', N''FinancialDashboard'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', N''/reimbursement/finance-dashboard'', N''Testing'', 1),
    (''fc79a019-bd0c-45d9-907c-2c50034926bf'', N''Laon Payment'', N''LoanPayment'', ''adc1ec46-6c68-410a-b198-a128ab856b31'', N''/loan/employeeLoanPayment'', N''Testing'', 1),
    (''fc8fbf4e-c455-4c9d-a8bd-1707eb247043'', N''Companygroup'', N''Companygroup'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', N''/company/companyGroup'', N''Testing'', 1),
    (''fc8fbf4e-c455-4c9d-a8bd-1707eb247044'', N''Company'', N''Company'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', N''/company/list'', N''Testing'', 1),
    (''fc8fbf4e-c455-4c9d-a8bd-1707eb247045'', N''FinancialYear'', N''FinancialYear'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', N''/utility/utility'', N''Testing'', 1),
    (''fc8fbf4e-c455-4c9d-a8bd-1707eb247046'', N''Custom Formula'', N''CustomFormula'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', N''/payRoll/customformula'', N''Testing'', 1),
    (''fc8fbf4e-c455-4c9d-a8bd-1707eb247047'', N''Start Tracing'', N''StartTracing'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', N''/company/tracing-view'', N''Testing'', 1),
    (''fdd6ce20-2528-466c-a0d6-4291c2e913ed'', N''HolidayMaster'', N''HolidayMaster'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/attendance/holiday-master'', N''Testing'', 1),
    (''fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492'', N''Other Sources Of Income Amount'', N''OtherSourcesOfIncomeAmount'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', N''/investment/otherSourcesOfIncomeAmount'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120126_MenumasterData_Database')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250219120126_MenumasterData_Database', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120459_RoleData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
        SET IDENTITY_INSERT [dbo].[Role] ON;
    EXEC(N'INSERT INTO [dbo].[Role] ([RoleID], [Remarks], [RoleDisplayName], [RoleName], [Status])
    VALUES (''12488b66-6c5b-46fe-f2d3-08dd49ca0c67'', N''Testing'', N''HR'', N''HR'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
        SET IDENTITY_INSERT [dbo].[Role] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120459_RoleData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
        SET IDENTITY_INSERT [dbo].[Role] ON;
    EXEC(N'INSERT INTO [dbo].[Role] ([RoleID], [Remarks], [RoleDisplayName], [RoleName], [Status])
    VALUES (''24c37ee9-70f2-4ac0-fa83-08dd49b50109'', N''Testing'', N''Admin'', N''Admin'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
        SET IDENTITY_INSERT [dbo].[Role] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250219120459_RoleData_Database')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250219120459_RoleData_Database', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250220101352_RoleMenuData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''11488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''12488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee185'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''13488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee186'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''14488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee187'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''15488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee188'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''16488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee189'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''17488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee190'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''18488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee191'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''19488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee192'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''21488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee193'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''22488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee195'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''23488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee194'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''24488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''22144069-4752-4c14-af1c-000beeb4f11c'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''25488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''22244069-4752-4c14-af1c-000beeb4f11c'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''26488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''22344069-4752-4c14-af1c-000beeb4f11c'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''27488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''22444069-4752-4c14-af1c-000beeb4f11c'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''28488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc3'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''29488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc4'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''30488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc5'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''31488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc6'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''32488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc7'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''33488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc8'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''34488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8fd3abad-5d17-485a-b192-c91521820bc9'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''35488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''96c848a7-e087-43ec-ad31-a67fa5904bcf'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''36488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''97c848a7-e087-43ec-ad31-a67fa5904bcf'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''37488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''98c848a7-e087-43ec-ad31-a67fa5904bcf'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''38488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''99c848a7-e087-43ec-ad31-a67fa5904bcf'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''39488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''95c848a7-e087-43ec-ad31-a67fa5904bcf'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''40488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''2586cdc2-a5ec-4b6f-ad39-3e8751d39622'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''41488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''2686cdc2-a5ec-4b6f-ad39-3e8751d39622'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''42488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d4769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''43488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d3769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''44488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d5769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''45488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d6769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''46488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d7769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''47488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d8769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''48488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''adc1ec46-6c68-410a-b198-a128ab856b31'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''49488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''934d66ea-ddb6-4ccc-a416-a302951cb6ae'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''50488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc79a019-bd0c-45d9-907c-2c50034926bf'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''51488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''de768a2c-349d-4345-ba10-2e09658c4358'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''52488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''98adc918-bb66-4f65-8652-ac0c02fcc577'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''53488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''0fd66e6f-2a64-468c-b5fb-6f3516e41011'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250220101352_RoleMenuData_Database')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''54488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''7ca4ca7a-adde-4f79-bbb9-4a8d25396d33'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''55488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d7833f80-6e5a-4442-85fe-7b59b4d8abd6'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''56488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''38e2bbca-b8c8-428f-939d-03871711d808'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''57488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8192f58e-1f96-4c34-8068-73f68a0cf4aa'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''58488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''59488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''12fa1336-63f0-4ac0-8fcf-006ee1297141'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''60488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''494cad6f-030b-4d89-9f2a-d24025e256d3'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''61488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a40d4470-4277-4f37-9dc8-8499408806a8'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''62488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''c6dd7c37-88f2-4235-8094-4e4a0b4495b8'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''63488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a02167e2-a61e-44a1-8310-e0a08a71888f'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''64488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''b478a86d-ec26-4a63-94b2-0beb8b5be8dc'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''65488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''b557182d-0b0e-4119-b177-153a22ef9b3a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''66488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''4a7c9836-103d-4f48-ae19-b5d0cc4ce313'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''67488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''94fe850f-d059-48f2-8c2d-6833d256962b'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''68488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''f310197b-f0fd-4e96-bc3d-0e3cfae31029'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''69488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df65a9d2-1413-4e71-bc21-43cd4cc73e78'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''70488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''c88b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''71488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''904bb248-7963-449e-9eb6-d8dfbec79e8e'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''72488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''73488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''e53cde3a-cb5f-4bbc-972f-a3bb62cabb55'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''74488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''5363ce6f-3e23-4a46-9db3-25e2ab750888'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''75488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fdd6ce20-2528-466c-a0d6-4291c2e913ed'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''76488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''9ff760b9-d689-4595-a8d7-3ff0443ac3f9'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''77488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''929e181f-7cb1-433c-9c0e-4910570765da'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''78488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''7c410b14-e4ce-4807-94e5-f061240b0f7c'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''79488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d3d6b137-8187-4841-8825-c0536965c55e'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''80488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''8b35e287-cc2d-438a-b2e6-eeb45f233c70'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''81488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247042'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''82488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247043'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''83488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247044'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''84488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247045'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''85488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247046'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''86488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''fc8fbf4e-c455-4c9d-a8bd-1707eb247047'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250220101352_RoleMenuData_Database')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250220101352_RoleMenuData_Database', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250220102149_EmployeeStatutaryCol_add')
BEGIN
    ALTER TABLE [dbo].[EmployeeStatutoryIdentityNos] ADD [TDSRegime] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250220102149_EmployeeStatutaryCol_add')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250220102149_EmployeeStatutaryCol_add', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250225060727_TDS_MenuDAta')
BEGIN
    EXEC(N'UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N''TDS'', [MenuName] = N''TDS'', [MenuPath] = N''/employee/employeeTdsList''
    WHERE [MenuID] = ''22444069-4752-4c14-af1c-000beeb4f11c'';
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250225060727_TDS_MenuDAta')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250225060727_TDS_MenuDAta', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250227053500_addedcolumninCompanystaturitytable')
BEGIN
    ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [EIDNumber] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250227053500_addedcolumninCompanystaturitytable')
BEGIN
    ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [TradeNumber] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250227053500_addedcolumninCompanystaturitytable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250227053500_addedcolumninCompanystaturitytable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250227054343_addedcolumninEmployeebankdetailtable')
BEGIN
    ALTER TABLE [dbo].[EmployeeBankDetailes] ADD [IBANNumber] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250227054343_addedcolumninEmployeebankdetailtable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250227054343_addedcolumninEmployeebankdetailtable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    CREATE TABLE [dbo].[BankMasters] (
        [BankMasterId] uniqueidentifier NOT NULL,
        [BankName] nvarchar(max) NULL,
        [BankCode] nvarchar(max) NULL,
        [ShortBankName] nvarchar(max) NULL,
        [SwiftCode] nvarchar(max) NULL,
        [CountryId] uniqueidentifier NOT NULL,
        [StateId] uniqueidentifier NOT NULL,
        [CityId] uniqueidentifier NOT NULL,
        [CurrencyId] uniqueidentifier NOT NULL,
        [Address] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_BankMasters] PRIMARY KEY ([BankMasterId]),
        CONSTRAINT [FK_BankMasters_Currencies_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currencies] ([CurrencyId]),
        CONSTRAINT [FK_BankMasters_Locations_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Locations] ([LocationId]),
        CONSTRAINT [FK_BankMasters_Locations_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE,
        CONSTRAINT [FK_BankMasters_Locations_StateId] FOREIGN KEY ([StateId]) REFERENCES [dbo].[Locations] ([LocationId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    EXEC(N'UPDATE [dbo].[MenuMasters] SET [MenuPath] = N''/reimbursement/ReimbursementLimitComponent''
    WHERE [MenuID] = ''b557182d-0b0e-4119-b177-153a22ef9b3a'';
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    CREATE INDEX [IX_BankMasters_CityId] ON [dbo].[BankMasters] ([CityId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    CREATE INDEX [IX_BankMasters_CountryId] ON [dbo].[BankMasters] ([CountryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    CREATE INDEX [IX_BankMasters_CurrencyId] ON [dbo].[BankMasters] ([CurrencyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    CREATE INDEX [IX_BankMasters_StateId] ON [dbo].[BankMasters] ([StateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307045840_BankMaster_Table')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250307045840_BankMaster_Table', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307074548_addCol_EmployeebankDetail')
BEGIN
    DECLARE @var82 sysname;
    SELECT @var82 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBankDetailes]') AND [c].[name] = N'BranchName');
    IF @var82 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBankDetailes] DROP CONSTRAINT [' + @var82 + '];');
    ALTER TABLE [dbo].[EmployeeBankDetailes] ALTER COLUMN [BranchName] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307074548_addCol_EmployeebankDetail')
BEGIN
    DECLARE @var83 sysname;
    SELECT @var83 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBankDetailes]') AND [c].[name] = N'Bank');
    IF @var83 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBankDetailes] DROP CONSTRAINT [' + @var83 + '];');
    ALTER TABLE [dbo].[EmployeeBankDetailes] ALTER COLUMN [Bank] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307074548_addCol_EmployeebankDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeBankDetailes] ADD [BankMasterId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307074548_addCol_EmployeebankDetail')
BEGIN
    CREATE INDEX [IX_EmployeeBankDetailes_BankMasterId] ON [dbo].[EmployeeBankDetailes] ([BankMasterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307074548_addCol_EmployeebankDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeBankDetailes] ADD CONSTRAINT [FK_EmployeeBankDetailes_BankMasters_BankMasterId] FOREIGN KEY ([BankMasterId]) REFERENCES [dbo].[BankMasters] ([BankMasterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250307074548_addCol_EmployeebankDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250307074548_addCol_EmployeebankDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [AdjustForDST] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [TimeDisplayFormat] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [TimeFormat] nvarchar(10) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [Timezone] nvarchar(100) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    CREATE TABLE [CompanySetting] (
        [CompanySettingsId] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [DateFormat] nvarchar(20) NOT NULL,
        [DateSeparator] nvarchar(5) NOT NULL,
        [TimeFormat] nvarchar(10) NOT NULL,
        [TimeDisplayFormat] nvarchar(20) NOT NULL,
        [Timezone] nvarchar(100) NOT NULL,
        [AdjustForDST] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_CompanySetting] PRIMARY KEY ([CompanySettingsId]),
        CONSTRAINT [FK_CompanySetting_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    CREATE INDEX [IX_CompanySetting_CompanyId] ON [CompanySetting] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250308061617_updatecolumnincompanytable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250308061617_updatecolumnincompanytable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310065708_EmployeeContactDetail_ColAdd')
BEGIN
    DECLARE @var84 sysname;
    SELECT @var84 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'SecondaryMobileNo');
    IF @var84 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var84 + '];');
    ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [SecondaryMobileNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310065708_EmployeeContactDetail_ColAdd')
BEGIN
    DECLARE @var85 sysname;
    SELECT @var85 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'ExtensionNo');
    IF @var85 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var85 + '];');
    ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [ExtensionNo] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310065708_EmployeeContactDetail_ColAdd')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [FloorNumber] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310065708_EmployeeContactDetail_ColAdd')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [SeatingType] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310065708_EmployeeContactDetail_ColAdd')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250310065708_EmployeeContactDetail_ColAdd', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310073232_BankMaste_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''df66588c-8e38-4124-ba99-16d7ca9ee196'', N''Bank'', N''BankMaster'', ''df66588c-8e38-4124-ba99-16d7ca9ee184'', N''/master/bankMasterList'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310073232_BankMaste_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''20488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''df66588c-8e38-4124-ba99-16d7ca9ee196'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250310073232_BankMaste_MenuData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250310073232_BankMaste_MenuData', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250311065629_MonthCTcCol_addEmployeeCtc')
BEGIN
    ALTER TABLE [dbo].[EmployeeCtcs] ADD [MonthlyCtcAmount] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250311065629_MonthCTcCol_addEmployeeCtc')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250311065629_MonthCTcCol_addEmployeeCtc', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312073336_colAdd_EmployeeBasicDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [Group] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312073336_colAdd_EmployeeBasicDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250312073336_colAdd_EmployeeBasicDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312084554_DatatypeChange_Contactdetail')
BEGIN
    DECLARE @var86 sysname;
    SELECT @var86 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'ExtensionNo');
    IF @var86 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var86 + '];');
    ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [ExtensionNo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312084554_DatatypeChange_Contactdetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250312084554_DatatypeChange_Contactdetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312110548_Remark_EmployeeContactDetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [Remark] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312110548_Remark_EmployeeContactDetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250312110548_Remark_EmployeeContactDetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312111023_EmployeeFamilyContactdetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeFamilyContactDetailes] ADD [EmergencyContactNumber] bit NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312111023_EmployeeFamilyContactdetail')
BEGIN
    ALTER TABLE [dbo].[EmployeeFamilyContactDetailes] ADD [Remark] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250312111023_EmployeeFamilyContactdetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250312111023_EmployeeFamilyContactdetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313021116_EmployeeBasicDetail_GoupLeader')
BEGIN
    EXEC sp_rename N'[dbo].[EmployeeBasicDetailes].[Group]', N'GroupLeader', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313021116_EmployeeBasicDetail_GoupLeader')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250313021116_EmployeeBasicDetail_GoupLeader', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313053456_RemovePinCode_Location')
BEGIN
    DECLARE @var87 sysname;
    SELECT @var87 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Locations]') AND [c].[name] = N'PinCode');
    IF @var87 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Locations] DROP CONSTRAINT [' + @var87 + '];');
    ALTER TABLE [dbo].[Locations] DROP COLUMN [PinCode];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313053456_RemovePinCode_Location')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250313053456_RemovePinCode_Location', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313055938_EmployeeCtcdetail_ChcangeCapacity')
BEGIN
    DECLARE @var88 sysname;
    SELECT @var88 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeCtcs]') AND [c].[name] = N'CtcAmount');
    IF @var88 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [' + @var88 + '];');
    ALTER TABLE [dbo].[EmployeeCtcs] ALTER COLUMN [CtcAmount] decimal(18,6) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313055938_EmployeeCtcdetail_ChcangeCapacity')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250313055938_EmployeeCtcdetail_ChcangeCapacity', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313060810_EmployeeCtcdetailvalue_CapacityDecimal')
BEGIN
    DECLARE @var89 sysname;
    SELECT @var89 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeCtcDetails]') AND [c].[name] = N'Value');
    IF @var89 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeCtcDetails] DROP CONSTRAINT [' + @var89 + '];');
    ALTER TABLE [dbo].[EmployeeCtcDetails] ALTER COLUMN [Value] decimal(18,6) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313060810_EmployeeCtcdetailvalue_CapacityDecimal')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250313060810_EmployeeCtcdetailvalue_CapacityDecimal', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313061119_EmployeeSalaryDetail_TypeChnage')
BEGIN
    DECLARE @var90 sysname;
    SELECT @var90 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SalaryDetails]') AND [c].[name] = N'Amount');
    IF @var90 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SalaryDetails] DROP CONSTRAINT [' + @var90 + '];');
    ALTER TABLE [dbo].[SalaryDetails] ALTER COLUMN [Amount] decimal(18,6) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313061119_EmployeeSalaryDetail_TypeChnage')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250313061119_EmployeeSalaryDetail_TypeChnage', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313093331_View_EmployeeExtensionReports')
BEGIN

            CREATE VIEW EmployeeExtensionReport AS
                   SELECT 
                   E.EmployeeId,
                   E.EmployeeCode,
                   CONCAT(
                       E.EmployeeFirstName, ' ',
                       ISNULL(E.EmployeeMiddleName + ' ', ''), 
                       E.EmployeeLastName
                   ) AS EmployeeName,
    	           E.GroupLeader,
    	            E.Status,
                   C.CompanyName,
                   CB.CompanyBranchName,
                   E.DateOfJoining,
                   E.DateOfExit,
                   EP.GenderId,
                   EP.EmployeeDob,
                   EP.MaritalStatus,
                   EP.EmployeeNationality AS EmployeeNationality,
                   EP.EmployeeBloodGroup AS EmployeeBloodGroup,
                   D.DepartmentName,
                   DS.DesignationName,
                   EC.Email,
                   EC.PersonalEmailId AS PersonalEmailId,
                   EC.PrimaryMobileNo,
                   EC.SecondaryMobileNo,
                   EC.WorkPhoneNo,
                   EC.FloorNumber,
                   EC.SeatingType,
                   EC.ExtensionNo,
                   ES.EmployeePanno,
                   ES.EmployeePfno,
                   Es.EmployeeUanno,
                   ES.EmployeeEsino,
                M.EmployeeId AS ManagerId,
                M.EmployeeCode AS ManagerCode,
                CONCAT(
                    M.EmployeeFirstName, ' ',
                    ISNULL(M.EmployeeMiddleName + ' ', ''), 
                    M.EmployeeLastName
                ) AS ManagerName,

                
                  (SELECT TOP 1 EF.MemberName 
                  FROM EmployeeFamilyDetailes EF
                  WHERE EF.EmployeeId = E.EmployeeId
                  AND EF.MemberRelation = 'Father'
                  AND EF.Status = 1) AS FatherName,

                (SELECT TOP 1 EFC.PrimaryMobileNo
                 FROM EmployeeFamilyDetailes EF
                     INNER JOIN EmployeeFamilyContactDetailes EFC ON EF.EmployeeFamilyId = EFC.EmployeeFamilyId
                     WHERE EF.EmployeeId = E.EmployeeId
                     AND EFC.EmergencyContactNumber = 'true'
                     AND EF.Status = 1
                     AND EFC.Status = 1
                     AND EF.EmployeeFamilyId = EFC.EmployeeFamilyId) AS EmergencyContactNumber,

                 (SELECT TOP 1 RIGHT(EmployeeQualification, LEN(EmployeeQualification) - 12)
                 FROM EmployeeEducationDetails EE
                 WHERE EE.EmployeeId = E.EmployeeId
    	            And EE.EmployeeQualification Like 'Educational%'
                   ORDER BY EE.EmployeeYearOfPassing DESC) AS EmployeeQualification,

    	        (SELECT TOP 1 RIGHT(EmployeeQualification, LEN(EmployeeQualification) - 13) 
                   FROM EmployeeEducationDetails EE
                   WHERE EE.EmployeeId = E.EmployeeId
    	           And EE.EmployeeQualification Like 'Professional%'
                   ORDER BY EE.EmployeeYearOfPassing DESC) AS ProfessionaleQualification,
                 
                  (SELECT 
                    CAST(DATEDIFF(MONTH, PE.DateOfJoining, PE.DateOfExit) / 12 AS VARCHAR) + ' Years ' +
                    CAST(DATEDIFF(MONTH, PE.DateOfJoining, PE.DateOfExit) % 12 AS VARCHAR) + ' Months'
                    FROM PfPreviousEmployeeDetails PE
                    WHERE PE.EmployeeId = E.EmployeeId
                    ORDER BY PE.DateOfExit DESC
                    OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY) AS PreviousExperience,

    	            CONCAT(
                  DATEDIFF(YEAR, E.DateOfJoining, GETDATE()), ' Years, ', 
                  DATEDIFF(MONTH, E.DateOfJoining, GETDATE()) % 12, ' Months'
                  ) AS ExperinceWithCurrentCompany,  

                      CONCAT(
                  COALESCE((SELECT DATEDIFF(YEAR, PE.DateOfJoining, PE.DateOfExit)
                      FROM PfPreviousEmployeeDetails PE
                      WHERE PE.EmployeeId = E.EmployeeId
                      ORDER BY PE.DateOfExit DESC
                      OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY), 0) 
                  + DATEDIFF(YEAR, E.DateOfJoining, GETDATE()), ' Years, ',
            
                  COALESCE((SELECT DATEDIFF(MONTH, PE.DateOfJoining, PE.DateOfExit) % 12
                      FROM PfPreviousEmployeeDetails PE
                      WHERE PE.EmployeeId = E.EmployeeId
                      ORDER BY PE.DateOfExit DESC
                      OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY), 0)
                 + (DATEDIFF(MONTH, E.DateOfJoining, GETDATE()) % 12), ' Months'
                 ) AS TotalExperience



            FROM 
                EmployeeBasicDetailes E
            LEFT JOIN 
                Companies C ON E.CompanyId = C.CompanyId
            LEFT JOIN 
                CompanyBranches CB ON E.CompanyBranchId = CB.CompanyBranchId
            LEFT JOIN 
                Departments D ON E.DepartmentId = D.DepartmentId
            LEFT JOIN 
                Designations DS ON E.DesignationId = DS.DesignationId
            LEFT JOIN 
                EmployeeBasicDetailes M ON E.ManagerId = M.EmployeeId
            LEFT JOIN 
                EmployeeContactDetailes EC ON E.EmployeeId = EC.EmployeeId
            LEFT JOIN 
                 EmployeeStatutoryIdentityNos ES ON E.EmployeeId = ES.EmployeeId
            LEFT JOIN 
                EmployeePersonalDetails EP ON E.EmployeeId = EP.EmployeeId;
            
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250313093331_View_EmployeeExtensionReports')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250313093331_View_EmployeeExtensionReports', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250315101718_MenPowerAndExtention_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''d2769139-c09e-4284-9083-9f79740c118a'', N''Manpower'', N''ManpowerReport'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/payRoll/manpowerReport'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250315101718_MenPowerAndExtention_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''d9769139-c09e-4284-9083-9f79740c118a'', N''Extension'', N''ExtensionReport'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/payRoll/extensionReport'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250315101718_MenPowerAndExtention_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''47288b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d2769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250315101718_MenPowerAndExtention_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''47388b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d9769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250315101718_MenPowerAndExtention_MenuData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250315101718_MenPowerAndExtention_MenuData', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250318055829_EmployeeMom_ChgMomomentTime')
BEGIN
    ALTER TABLE [dbo].[EmployeeMovements] ADD [MovementTimeUnix] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250318055829_EmployeeMom_ChgMomomentTime')
BEGIN

                    UPDATE dbo.EmployeeMovements 
                    SET MovementTimeUnix = DATEDIFF(SECOND, '1970-01-01', MovementTime)
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250318055829_EmployeeMom_ChgMomomentTime')
BEGIN
    DECLARE @var91 sysname;
    SELECT @var91 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'MovementTime');
    IF @var91 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var91 + '];');
    ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [MovementTime];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250318055829_EmployeeMom_ChgMomomentTime')
BEGIN
    EXEC sp_rename N'[dbo].[EmployeeMovements].[MovementTimeUnix]', N'MovementTime', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250318055829_EmployeeMom_ChgMomomentTime')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250318055829_EmployeeMom_ChgMomomentTime', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250321092750_EmployeeAddresh_ColAdd')
BEGIN
    ALTER TABLE [dbo].[AddressDetailes] ADD [AddressType] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250321092750_EmployeeAddresh_ColAdd')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250321092750_EmployeeAddresh_ColAdd', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250322081604_IncludeInSalarySlipcolumninpayhead')
BEGIN
    ALTER TABLE [dbo].[PayHeads] ADD [IncludeInSalarySlip] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250322081604_IncludeInSalarySlipcolumninpayhead')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250322081604_IncludeInSalarySlipcolumninpayhead', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [RoleClaims];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [RegularizationTypeMasters];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [HolidayMasters];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [EmployeeRoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [EmployeeLogins];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [EmployeeEsiDetails];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [EmployeeClaims];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [CompanySetting];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [AttendanceRegularizationRequests];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [AspNetUserTokens];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [AspNetUserRoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER SCHEMA [dbo] TRANSFER [AspNetRoles];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER TABLE [dbo].[AttendenceSources] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER TABLE [dbo].[AttendenceSources] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER TABLE [dbo].[AttendenceSources] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    ALTER TABLE [dbo].[AttendenceSources] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250323132926_addedbaseentityinAttandanceSource')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250323132926_addedbaseentityinAttandanceSource', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326053421_Col_AddSalaryTable')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD [MonthlySalaryAmount] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326053421_Col_AddSalaryTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250326053421_Col_AddSalaryTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326061419_chnagedatatypehilidaymaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250326061419_chnagedatatypehilidaymaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326085426_changedatatypelonginholidaymaster')
BEGIN
    ALTER TABLE [HolidayMasters] ADD [Date_temp] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326085426_changedatatypelonginholidaymaster')
BEGIN

                UPDATE HolidayMasters 
                SET Date_temp = DATEDIFF(SECOND, '1970-01-01', Date)
            
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326085426_changedatatypelonginholidaymaster')
BEGIN
    DECLARE @var92 sysname;
    SELECT @var92 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HolidayMasters]') AND [c].[name] = N'Date');
    IF @var92 IS NOT NULL EXEC(N'ALTER TABLE [HolidayMasters] DROP CONSTRAINT [' + @var92 + '];');
    ALTER TABLE [HolidayMasters] DROP COLUMN [Date];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326085426_changedatatypelonginholidaymaster')
BEGIN
    EXEC sp_rename N'[HolidayMasters].[Date_temp]', N'Date', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326085426_changedatatypelonginholidaymaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250326085426_changedatatypelonginholidaymaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326100817_PFAndESIReportVIEW')
BEGIN

           CREATE VIEW PFAndESIReport AS
        SELECT 
        S.SalaryID,
        E.EmployeeId,
        E.EmployeeCode,
        CONCAT(
            E.EmployeeFirstName, ' ',
            ISNULL(E.EmployeeMiddleName + ' ', ''), 
            E.EmployeeLastName
        ) AS EmployeeName,
    	CB.CompanyBranchName As BranchName,
    	D.DepartmentName,
        DS.DesignationName,
        ES.EmployeePanno AS PAN,
    	ES.EmployeeUanno AS UAN,
    	ES.EmployeePfno AS PF,
    	ES.EmployeeEsino AS ESI,
        S.Month As SalaryMonth,
    	S.SalaryYear As SalaryYear,
        S.MonthlySalaryAmount,
     

    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'Basic'
        ) AS Basic_Amount,
     

        CASE 
            WHEN 
                (SELECT EPD.EmployeeContributionCalculate 
                 FROM EmployeePfDetails EPD 
                 WHERE EPD.EmployeeId = E.EmployeeId) = 'Full' 
            THEN 
                (SELECT SD.Amount 
                 FROM SalaryDetails SD
                 JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
                 WHERE SD.SalaryID = S.SalaryID 
                   AND PH.PayHeadName = 'Basic')
            WHEN 
                (SELECT EPD.EmployeeContributionCalculate 
                 FROM EmployeePfDetails EPD 
                 WHERE EPD.EmployeeId = E.EmployeeId) = 'Max'
            THEN 
                CASE 
                    WHEN 
                        (SELECT SD.Amount 
                         FROM SalaryDetails SD
                         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
                         WHERE SD.SalaryID = S.SalaryID 
                           AND PH.PayHeadName = 'Basic') > 15000 
                    THEN 15000
                    ELSE 
                        (SELECT SD.Amount 
                         FROM SalaryDetails SD
                         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
                         WHERE SD.SalaryID = S.SalaryID 
                           AND PH.PayHeadName = 'Basic')
                END
            ELSE NULL
        END AS EPF_Wages,

            (SELECT Top (1) EA.AbsentDays 
             FROM EmployeeAttendances EA
             WHERE EA.EmployeeId = E.EmployeeId
             AND EA.AttendanceYear = S.SalaryYear
             AND EA.AttendanceMonth = S.Month
            ) AS NCP_Days,

    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'PF_EE'
        ) AS PF_EE_Amount,
    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'PF_ER'
        ) AS PF_ER_Amount,
    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'EPS'
        ) AS EPS_Amount,
    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'PF_Admin'
        ) AS PF_Admin,
    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'EDLI'
        ) AS EDLI_Amount,
    	(SELECT Top (1) SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'VPF'
        ) AS VPF_Amount,
    	  (
             (SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'VPF') 
             +
            (SELECT SD.Amount 
             FROM SalaryDetails SD
             JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
             WHERE SD.SalaryID = S.SalaryID 
               AND PH.PayHeadName = 'PF_EE') 
            +
            (SELECT SD.Amount 
             FROM SalaryDetails SD
             JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
             WHERE SD.SalaryID = S.SalaryID 
               AND PH.PayHeadName = 'PF_ER')
        ) AS TotalPFContribution,
    	(SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'ESI_EE'
        ) AS ESI_EE,
    	(SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'ESI_ER'
        ) AS ESI_ER,
    	(
    	(SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'ESI_EE' ) 
    	+
    	(SELECT SD.Amount 
         FROM SalaryDetails SD
         JOIN PayHeads PH ON SD.PayHeadId = PH.PayHeadId
         WHERE SD.SalaryID = S.SalaryID 
           AND PH.PayHeadName = 'ESI_ER' ) 
    	) AS TotalESIContribution

     
    FROM 
        Salaries S
    LEFT JOIN 
        EmployeeBasicDetailes E ON S.EmployeeId = E.EmployeeId
    LEFT JOIN 
        CompanyBranches CB ON S.BranchId = CB.CompanyBranchId
    LEFT JOIN 
        EmployeeStatutoryIdentityNos ES ON E.EmployeeId = ES.EmployeeId
    LEFT JOIN 
        Departments D ON E.DepartmentId = D.DepartmentId
    LEFT JOIN 
        Designations DS ON E.DesignationId = DS.DesignationId;
            
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250326100817_PFAndESIReportVIEW')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250326100817_PFAndESIReportVIEW', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328053908_SkillCategorey_EmpMaster')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [MinimumWagesCategoryId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328053908_SkillCategorey_EmpMaster')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_MinimumWagesCategoryId] ON [dbo].[EmployeeBasicDetailes] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328053908_SkillCategorey_EmpMaster')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328053908_SkillCategorey_EmpMaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250328053908_SkillCategorey_EmpMaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328055922_colladd_EmplSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD [MonthlySalaryDeduction] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328055922_colladd_EmplSalary')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD [MonthlySalaryNetAmount] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328055922_colladd_EmplSalary')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250328055922_colladd_EmplSalary', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328115146_PFAndESI_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''d1169139-c09e-4284-9083-9f79740c118a'', N''ESI'', N''ESI Report'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/payRoll/esiReport'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328115146_PFAndESI_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''d1769139-c09e-4284-9083-9f79740c118a'', N''PF'', N''PFReport'', ''d4769139-c09e-4284-9083-9f79740c118a'', N''/payRoll/pfReport'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328115146_PFAndESI_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''41188b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d1169139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328115146_PFAndESI_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''47188b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''d1769139-c09e-4284-9083-9f79740c118a'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250328115146_PFAndESI_MenuData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250328115146_PFAndESI_MenuData', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Weeklyoffs] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Weeklyoffs] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Weeklyoffs] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Weeklyoffs] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[SalaryFreezings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[SalaryFreezings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[SalaryFreezings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[SalaryFreezings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabs] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroups] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroups] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroups] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroups] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[PayHeadCalculations] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWagesCategories] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWagesCategories] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWagesCategories] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWagesCategories] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[MinimumWages] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveTypeMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveTypeMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveSettingMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveSettingMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveSettingMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[LeaveSettingMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[HolidayMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[HolidayMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[HolidayMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[HolidayMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeRoles] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeRoles] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeRoles] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeRoles] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeReimbursements] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeReimbursements] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeReimbursements] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeReimbursements] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeMovements] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeMovements] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeMovements] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeMovements] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CustomFormulas] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CustomFormulas] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CustomFormulas] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CustomFormulas] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Currencies] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Currencies] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Currencies] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[Currencies] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CompanySetting] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CompanySetting] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CompanySetting] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[CompanySetting] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BranchAddressDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRules] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRuleRates] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRuleRates] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRuleRates] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusRuleRates] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusParameters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusParameters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusParameters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusParameters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusCalculations] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusCalculations] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusCalculations] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[BonusCalculations] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250330113743_BaseClass_AddInMOdel')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250330113743_BaseClass_AddInMOdel', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250331051819_ModeofPayment_DueTable')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanDues] ADD [ModeOfPayment] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250331051819_ModeofPayment_DueTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250331051819_ModeofPayment_DueTable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401064059_addnewtableleaveapplytable')
BEGIN
    CREATE TABLE [dbo].[LeaveApplys] (
        [LeaveApplyId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [Startdate] datetime2 NOT NULL,
        [Enddate] datetime2 NOT NULL,
        [RequestStatus] nvarchar(max) NOT NULL,
        [LeaveSettingMasterId] int NOT NULL,
        [LeavetypeId] int NOT NULL,
        CONSTRAINT [PK_LeaveApplys] PRIMARY KEY ([LeaveApplyId]),
        CONSTRAINT [FK_LeaveApplys_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]),
        CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401064059_addnewtableleaveapplytable')
BEGIN
    CREATE INDEX [IX_LeaveApplys_EmployeeId] ON [dbo].[LeaveApplys] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401064059_addnewtableleaveapplytable')
BEGIN
    CREATE INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys] ([LeaveSettingMasterId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401064059_addnewtableleaveapplytable')
BEGIN
    CREATE INDEX [IX_LeaveApplys_LeavetypeId] ON [dbo].[LeaveApplys] ([LeavetypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401064059_addnewtableleaveapplytable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250401064059_addnewtableleaveapplytable', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401073309_addcolumndescriptiontableleveapply')
BEGIN
    ALTER TABLE [dbo].[LeaveApplys] ADD [Description] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401073309_addcolumndescriptiontableleveapply')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250401073309_addcolumndescriptiontableleveapply', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401084844_addpending')
BEGIN
    DECLARE @var93 sysname;
    SELECT @var93 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LeaveApplys]') AND [c].[name] = N'RequestStatus');
    IF @var93 IS NOT NULL EXEC(N'ALTER TABLE [LeaveApplys] DROP CONSTRAINT [' + @var93 + '];');
    ALTER TABLE [LeaveApplys] ALTER COLUMN [RequestStatus] nvarchar(max) NOT NULL;
    ALTER TABLE [LeaveApplys] ADD DEFAULT N'Pending' FOR [RequestStatus];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401084844_addpending')
BEGIN
    DECLARE @var94 sysname;
    SELECT @var94 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
    IF @var94 IS NOT NULL EXEC(N'ALTER TABLE [LeaveApplys] DROP CONSTRAINT [' + @var94 + '];');
    ALTER TABLE [LeaveApplys] ALTER COLUMN [LeaveSettingMasterId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250401084844_addpending')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250401084844_addpending', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250402102513_AnnualComponent_Tbl')
BEGIN
    CREATE TABLE [dbo].[AnnualComponents] (
        [AnnualComponentsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [Bonus] decimal(18,2) NULL,
        [PujaBonus] decimal(18,2) NULL,
        [LeaveEncashment] decimal(18,2) NULL,
        [Mediclaim] decimal(18,2) NULL,
        [InterestOnLoan] decimal(18,2) NULL,
        [VehicleRunningMaintenance] decimal(18,2) NULL,
        [BonusMonth] int NULL,
        [PujaBonusMonth] int NULL,
        [LeaveEncashmentMonth] int NULL,
        [MediclaimMonth] int NULL,
        [InterestOnLoanMonth] int NULL,
        [VehicleRunningMaintenanceMonth] int NULL,
        [Statust] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_AnnualComponents] PRIMARY KEY ([AnnualComponentsId]),
        CONSTRAINT [FK_AnnualComponents_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250402102513_AnnualComponent_Tbl')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250402102513_AnnualComponent_Tbl', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250404112801_AddCol_SalryANdAttenedence')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD [UtilityFinancialYearId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250404112801_AddCol_SalryANdAttenedence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD [UtilityFinancialYearId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250404112801_AddCol_SalryANdAttenedence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD [WorkingDays] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250404112801_AddCol_SalryANdAttenedence')
BEGIN
    ALTER TABLE [dbo].[EmployeeAttendances] ADD CONSTRAINT [FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250404112801_AddCol_SalryANdAttenedence')
BEGIN
    ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250404112801_AddCol_SalryANdAttenedence')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250404112801_AddCol_SalryANdAttenedence', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405063708_createnewtableemployeeleavedetils')
BEGIN
    DECLARE @var95 sysname;
    SELECT @var95 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'MovementType');
    IF @var95 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var95 + '];');
    ALTER TABLE [dbo].[EmployeeMovements] ALTER COLUMN [MovementType] nvarchar(30) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405063708_createnewtableemployeeleavedetils')
BEGIN
    CREATE TABLE [dbo].[EmployeeleaveDetails] (
        [EmployeeleaveDetailID] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NULL,
        [LeavetypeId] int NULL,
        [TotalEntitlement] decimal(18,2) NULL,
        [TotalEcumulated] decimal(18,2) NULL,
        [Availed] decimal(18,2) NULL,
        [TotalAvailable] decimal(18,2) NULL,
        [TotalApplied] decimal(18,2) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeleaveDetails] PRIMARY KEY ([EmployeeleaveDetailID]),
        CONSTRAINT [FK_EmployeeleaveDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]),
        CONSTRAINT [FK_EmployeeleaveDetails_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405063708_createnewtableemployeeleavedetils')
BEGIN
    CREATE INDEX [IX_EmployeeleaveDetails_EmployeeId] ON [dbo].[EmployeeleaveDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405063708_createnewtableemployeeleavedetils')
BEGIN
    CREATE INDEX [IX_EmployeeleaveDetails_LeavetypeId] ON [dbo].[EmployeeleaveDetails] ([LeavetypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405063708_createnewtableemployeeleavedetils')
BEGIN
    CREATE INDEX [IX_EmployeeleaveDetails_UtilityFinancialYearId] ON [dbo].[EmployeeleaveDetails] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405063708_createnewtableemployeeleavedetils')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250405063708_createnewtableemployeeleavedetils', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405095540_FinancialYearAdd_AnualComponent')
BEGIN
    ALTER TABLE [dbo].[AnnualComponents] ADD [UtilityFinancialYearId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405095540_FinancialYearAdd_AnualComponent')
BEGIN
    CREATE INDEX [IX_AnnualComponents_UtilityFinancialYearId] ON [dbo].[AnnualComponents] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405095540_FinancialYearAdd_AnualComponent')
BEGIN
    ALTER TABLE [dbo].[AnnualComponents] ADD CONSTRAINT [FK_AnnualComponents_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250405095540_FinancialYearAdd_AnualComponent')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250405095540_FinancialYearAdd_AnualComponent', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250407065109_Addcolumnholidayyearintoholidaymaster')
BEGIN
    ALTER TABLE [dbo].[HolidayMasters] ADD [HolidayYear] nvarchar(10) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250407065109_Addcolumnholidayyearintoholidaymaster')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250407065109_Addcolumnholidayyearintoholidaymaster', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408080107_CompanyAddInFinancial')
BEGIN
    ALTER TABLE [dbo].[UtilityFinancialYears] ADD [CompanyId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408080107_CompanyAddInFinancial')
BEGIN
    CREATE INDEX [IX_UtilityFinancialYears_CompanyId] ON [dbo].[UtilityFinancialYears] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408080107_CompanyAddInFinancial')
BEGIN
    ALTER TABLE [dbo].[UtilityFinancialYears] ADD CONSTRAINT [FK_UtilityFinancialYears_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408080107_CompanyAddInFinancial')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250408080107_CompanyAddInFinancial', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408112551_AnnualComponenet_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''22544069-4752-4c14-af1c-000beeb4f11c'', N''AnnualComponent'', N''AnnualComponent'', ''22144069-4752-4c14-af1c-000beeb4f11c'', N''/employee/employeeAnnualBonus'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408112551_AnnualComponenet_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''27188b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''22544069-4752-4c14-af1c-000beeb4f11c'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250408112551_AnnualComponenet_MenuData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250408112551_AnnualComponenet_MenuData', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250409075921_newtableEmployeeloanRequest')
BEGIN
    CREATE TABLE [dbo].[EmployeeLoanRequests] (
        [EmployeeLoanRequestId] uniqueidentifier NOT NULL,
        [LoanAmount] decimal(18,2) NOT NULL,
        [InterestAmount] decimal(18,2) NULL,
        [DeductFromSalary] nvarchar(max) NULL,
        [InstallmentAmount] decimal(18,2) NOT NULL,
        [LoanTenure] int NOT NULL,
        [DateofPayment] datetime2 NULL,
        [EMIStartdate] datetime2 NULL,
        [EMIEnddate] datetime2 NULL,
        [Balance] decimal(18,2) NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [EMICalculationBasis] nvarchar(max) NOT NULL,
        [Remarks] nvarchar(max) NULL,
        [RequestStatus] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NOT NULL,
        [ModifiedBy] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeLoanRequests] PRIMARY KEY ([EmployeeLoanRequestId]),
        CONSTRAINT [FK_EmployeeLoanRequests_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeLoanRequests_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250409075921_newtableEmployeeloanRequest')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRequests_EmployeeId] ON [dbo].[EmployeeLoanRequests] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250409075921_newtableEmployeeloanRequest')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRequests_LoanId] ON [dbo].[EmployeeLoanRequests] ([LoanId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250409075921_newtableEmployeeloanRequest')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250409075921_newtableEmployeeloanRequest', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250411054642_menudata_EmployeeSelfService')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''Employee Self Service'', N''EmployeeSelfService'', NULL, N''/employeeSelfService'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250411054642_menudata_EmployeeSelfService')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''a81b9bd6-14a4-4e72-9781-a465aabb3576'', N''Dashboard'', N''Dashboard'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/dashboard'', N''Testing'', 1),
    (''a82b9bd6-14a4-4e72-9781-a465aabb3576'', N''My Profile'', N''MyProfile'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/addEmployeeProfileInfo'', N''Testing'', 1),
    (''a83b9bd6-14a4-4e72-9781-a465aabb3576'', N''Leave Management'', N''LeaveManagement'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/leave-management'', N''Testing'', 1),
    (''a84b9bd6-14a4-4e72-9781-a465aabb3576'', N''Attendance'', N''Attendance'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/attendance'', N''Testing'', 1),
    (''a85b9bd6-14a4-4e72-9781-a465aabb3576'', N''PaySummary'', N''PaySummary'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/salary&Tax'', N''Testing'', 1),
    (''a86b9bd6-14a4-4e72-9781-a465aabb3576'', N''Salary Advance'', N''SalaryAdvance'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/salaryAdvance'', N''Testing'', 1),
    (''a87b9bd6-14a4-4e72-9781-a465aabb3576'', N''Employee Directory'', N''EmployeeDirectory'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/directory'', N''Testing'', 1),
    (''a89b9bd6-14a4-4e72-9781-a465aabb3576'', N''Documents'', N''Documents'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/documents'', N''Testing'', 1),
    (''a90b9bd6-14a4-4e72-9781-a465aabb3576'', N''Settings'', N''Settings'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/settings'', N''Testing'', 1),
    (''a91b9bd6-14a4-4e72-9781-a465aabb3576'', N''Help'', N''Help'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', N''/employeeSelfService/help'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250411054642_menudata_EmployeeSelfService')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''91188b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a88b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250411054642_menudata_EmployeeSelfService')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''91288b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a81b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91388b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a82b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91488b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a83b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91588b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a84b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91688b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a85b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91788b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a86b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91888b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a87b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''91988b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a89b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''92088b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a90b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109''),
    (''92188b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''a91b9bd6-14a4-4e72-9781-a465aabb3576'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250411054642_menudata_EmployeeSelfService')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250411054642_menudata_EmployeeSelfService', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250421114645_RemoveRemarkColunm')
BEGIN
    DECLARE @var96 sysname;
    SELECT @var96 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'Remarks');
    IF @var96 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var96 + '];');
    ALTER TABLE [dbo].[EmployeeLoanPayments] DROP COLUMN [Remarks];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250421114645_RemoveRemarkColunm')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250421114645_RemoveRemarkColunm', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250421115056_addLoanStatus_LoanPayment')
BEGIN
    ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [LoanStatus] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250421115056_addLoanStatus_LoanPayment')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250421115056_addLoanStatus_LoanPayment', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250424102841_TenantSchema_Company')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [TenantSchema] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250424102841_TenantSchema_Company')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250424102841_TenantSchema_Company', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250424112238_USERLink_CompanyGroup')
BEGIN
    ALTER TABLE [dbo].[CompanyGroups] ADD [Email] nvarchar(256) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250424112238_USERLink_CompanyGroup')
BEGIN
    CREATE INDEX [IX_CompanyGroups_Email] ON [dbo].[CompanyGroups] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250424112238_USERLink_CompanyGroup')
BEGIN
    ALTER TABLE [dbo].[CompanyGroups] ADD CONSTRAINT [FK_CompanyGroups_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250424112238_USERLink_CompanyGroup')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250424112238_USERLink_CompanyGroup', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250502080034_LoanReport_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''de778a2c-349d-4345-ba10-2e09658c4358'', N''Loan Supervisor'', N''LoanSupervisor'', ''adc1ec46-6c68-410a-b198-a128ab856b31'', N''/loan/loanSupervisor'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250502080034_LoanReport_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
    EXEC(N'INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
    VALUES (''de788a2c-349d-4345-ba10-2e09658c4358'', N''Loan Report'', N''LoanReport'', ''adc1ec46-6c68-410a-b198-a128ab856b31'', N''/loan/loanManagement'', N''Testing'', 1)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
        SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250502080034_LoanReport_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''51188b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''de778a2c-349d-4345-ba10-2e09658c4358'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250502080034_LoanReport_MenuData')
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
    EXEC(N'INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
    VALUES (''51288b66-6c5b-46fe-f2d3-08dd49ca0c67'', ''de788a2c-349d-4345-ba10-2e09658c4358'', ''24c37ee9-70f2-4ac0-fa83-08dd49b50109'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
        SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250502080034_LoanReport_MenuData')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250502080034_LoanReport_MenuData', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250503090255_RemoveTenant_Company')
BEGIN
    DECLARE @var97 sysname;
    SELECT @var97 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Companies]') AND [c].[name] = N'TenantSchema');
    IF @var97 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [' + @var97 + '];');
    ALTER TABLE [dbo].[Companies] DROP COLUMN [TenantSchema];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250503090255_RemoveTenant_Company')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250503090255_RemoveTenant_Company', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250503090809_addTenant_EmployeeLogin')
BEGIN
    ALTER TABLE [dbo].[Employees] ADD [TenantSchema] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20250503090809_addTenant_EmployeeLogin')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250503090809_addTenant_EmployeeLogin', N'6.0.20');
END;
GO

COMMIT;
GO

