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

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240223091445_sprintdigitech', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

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
GO

CREATE TABLE [dbo].[Currencies] (
    [CurrencyId] uniqueidentifier NOT NULL,
    [CurrencyName] nvarchar(max) NOT NULL,
    [CurrencySymbol] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Currencies] PRIMARY KEY ([CurrencyId])
);
GO

CREATE TABLE [dbo].[CustomFormulas] (
    [CustomFormulaId] uniqueidentifier NOT NULL,
    [CustomFormulaName] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_CustomFormulas] PRIMARY KEY ([CustomFormulaId])
);
GO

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
GO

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
GO

CREATE TABLE [dbo].[EmployeeNomineeTypes] (
    [EmployeeNomineeTypeId] uniqueidentifier NOT NULL,
    [NomineeType] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeNomineeTypes] PRIMARY KEY ([EmployeeNomineeTypeId])
);
GO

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
GO

CREATE TABLE [dbo].[ItInvestmentSections] (
    [ItInvestmentSectionsId] uniqueidentifier NOT NULL,
    [InvestmentSectionName] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ItInvestmentSections] PRIMARY KEY ([ItInvestmentSectionsId])
);
GO

CREATE TABLE [dbo].[ItOtherSourcesOfIncomeHeads] (
    [ItOtherSourcesOfIncomeHeadId] uniqueidentifier NOT NULL,
    [OtherSourcesOfIncomeHeadName] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ItOtherSourcesOfIncomeHeads] PRIMARY KEY ([ItOtherSourcesOfIncomeHeadId])
);
GO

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
GO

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
GO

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
GO

CREATE TABLE [dbo].[MinimumWagesCategories] (
    [MinimumWagesCategoryId] uniqueidentifier NOT NULL,
    [MinimumWagesCategoryName] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_MinimumWagesCategories] PRIMARY KEY ([MinimumWagesCategoryId])
);
GO

CREATE TABLE [dbo].[PayHeadGroups] (
    [PayHeadGroupId] uniqueidentifier NOT NULL,
    [PayHeadGroupName] nvarchar(max) NOT NULL,
    [RoundedOff] decimal(18,2) NOT NULL,
    [EffectiveDate] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_PayHeadGroups] PRIMARY KEY ([PayHeadGroupId])
);
GO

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
GO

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
GO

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
GO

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
GO

CREATE TABLE [dbo].[Roles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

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
GO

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
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [EmployeeClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_EmployeeClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmployeeClaims_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [EmployeeLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_EmployeeLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_EmployeeLogins_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
);
GO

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
GO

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
GO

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
GO

CREATE TABLE [dbo].[BonusRules] (
    [BonusRuleId] uniqueidentifier NOT NULL,
    [BonusRuleLimit] decimal(18,2) NOT NULL,
    [BonusRate] decimal(18,2) NOT NULL,
    [PayHeadId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_BonusRules] PRIMARY KEY ([BonusRuleId]),
    CONSTRAINT [FK_BonusRules_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
);
GO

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
GO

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
GO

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
GO

CREATE TABLE [EmployeeRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_EmployeeRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_EmployeeRoles_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [RoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]) ON DELETE CASCADE
);
GO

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
GO

CREATE TABLE [dbo].[MinimumWages] (
    [MinimumWagesId] uniqueidentifier NOT NULL,
    [MinWages] nvarchar(max) NOT NULL,
    [EffectiveDate] nvarchar(max) NOT NULL,
    [LocationId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_MinimumWages] PRIMARY KEY ([MinimumWagesId]),
    CONSTRAINT [FK_MinimumWages_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE
);
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

CREATE TABLE [dbo].[PayHeadGroupMappings] (
    [PayHeadGroupMappingId] uniqueidentifier NOT NULL,
    [PayHeadGroupId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_PayHeadGroupMappings] PRIMARY KEY ([PayHeadGroupMappingId]),
    CONSTRAINT [FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PayHeadGroupMappings_PayHeadGroups_PayHeadGroupId] FOREIGN KEY ([PayHeadGroupId]) REFERENCES [dbo].[PayHeadGroups] ([PayHeadGroupId]) ON DELETE CASCADE
);
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

CREATE INDEX [IX_BonusRules_PayHeadId] ON [dbo].[BonusRules] ([PayHeadId]);
GO

CREATE INDEX [IX_Companies_CompanyGroupId] ON [dbo].[Companies] ([CompanyGroupId]);
GO

CREATE INDEX [IX_CompanyBranchContactDetailes_CompanyBranchId] ON [dbo].[CompanyBranchContactDetailes] ([CompanyBranchId]);
GO

CREATE INDEX [IX_CompanyBranches_AddressId] ON [dbo].[CompanyBranches] ([AddressId]);
GO

CREATE INDEX [IX_CompanyBranches_CompanyId] ON [dbo].[CompanyBranches] ([CompanyId]);
GO

CREATE INDEX [IX_CompanyBranches_CurrencyId] ON [dbo].[CompanyBranches] ([CurrencyId]);
GO

CREATE INDEX [IX_CompanyStatutoryIdentities_CompanyBranchId] ON [dbo].[CompanyStatutoryIdentities] ([CompanyBranchId]);
GO

CREATE INDEX [IX_CompanyTaxDeductors_CompanyBranchId] ON [dbo].[CompanyTaxDeductors] ([CompanyBranchId]);
GO

CREATE INDEX [IX_EmployeeAllowedLeaves_EmployeeId] ON [dbo].[EmployeeAllowedLeaves] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeAllowedLeaves_LeavesPolicyId] ON [dbo].[EmployeeAllowedLeaves] ([LeavesPolicyId]);
GO

CREATE INDEX [IX_EmployeeAttendances_EmployeeId] ON [dbo].[EmployeeAttendances] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeBankDetailes_EmployeeId] ON [dbo].[EmployeeBankDetailes] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeBasicDetailes_CompanyBranchId] ON [dbo].[EmployeeBasicDetailes] ([CompanyBranchId]);
GO

CREATE INDEX [IX_EmployeeBasicDetailes_CompanyId] ON [dbo].[EmployeeBasicDetailes] ([CompanyId]);
GO

CREATE INDEX [IX_EmployeeBasicDetailes_DesignationId] ON [dbo].[EmployeeBasicDetailes] ([DesignationId]);
GO

CREATE INDEX [IX_EmployeeClaims_UserId] ON [EmployeeClaims] ([UserId]);
GO

CREATE INDEX [IX_EmployeeContactDetailes_AddressId] ON [dbo].[EmployeeContactDetailes] ([AddressId]);
GO

CREATE INDEX [IX_EmployeeContactDetailes_EmployeeId] ON [dbo].[EmployeeContactDetailes] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeCtcDetails_EmployeeCtcId] ON [dbo].[EmployeeCtcDetails] ([EmployeeCtcId]);
GO

CREATE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeCtcs_PayHeadTemplateId] ON [dbo].[EmployeeCtcs] ([PayHeadTemplateId]);
GO

CREATE INDEX [IX_EmployeeEducationDetails_EmployeeId] ON [dbo].[EmployeeEducationDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeEsiDetails_EmployeeId] ON [EmployeeEsiDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeFamilyContactDetailes_EmployeeFamilyId] ON [dbo].[EmployeeFamilyContactDetailes] ([EmployeeFamilyId]);
GO

CREATE INDEX [IX_EmployeeFamilyDetailes_EmployeeId] ON [dbo].[EmployeeFamilyDetailes] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeGratuities_EmployeeId] ON [dbo].[EmployeeGratuities] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeGratuities_GratuituRuleId] ON [dbo].[EmployeeGratuities] ([GratuituRuleId]);
GO

CREATE INDEX [IX_EmployeeIdentificationProofs_EmployeeId] ON [dbo].[EmployeeIdentificationProofs] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeLeavesTakens_EmployeeAllowedLeavesId] ON [dbo].[EmployeeLeavesTakens] ([EmployeeAllowedLeavesId]);
GO

CREATE INDEX [IX_EmployeeLoanPayments_EmployeeId] ON [dbo].[EmployeeLoanPayments] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeLoanPayments_LoanId] ON [dbo].[EmployeeLoanPayments] ([LoanId]);
GO

CREATE INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanPayementId]);
GO

CREATE INDEX [IX_EmployeeLoanRecoveries_PayHeadDeductionId] ON [dbo].[EmployeeLoanRecoveries] ([PayHeadDeductionId]);
GO

CREATE INDEX [IX_EmployeeLogins_UserId] ON [EmployeeLogins] ([UserId]);
GO

CREATE INDEX [IX_EmployeeMonthlyPays_EmployeeId] ON [dbo].[EmployeeMonthlyPays] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeNominees_EmployeeFamilyId] ON [dbo].[EmployeeNominees] ([EmployeeFamilyId]);
GO

CREATE INDEX [IX_EmployeeNominees_EmployeeId] ON [dbo].[EmployeeNominees] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeNominees_EmployeeNomineeTypeId] ON [dbo].[EmployeeNominees] ([EmployeeNomineeTypeId]);
GO

CREATE INDEX [IX_EmployeePerquisites_EmployeeId] ON [dbo].[EmployeePerquisites] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeePerquisites_PerquisitesHeadId] ON [dbo].[EmployeePerquisites] ([PerquisitesHeadId]);
GO

CREATE INDEX [IX_EmployeePersonalDetails_EmployeeId] ON [dbo].[EmployeePersonalDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeePfDetails_EmployeeId] ON [dbo].[EmployeePfDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeReimbursements_EmployeeId] ON [dbo].[EmployeeReimbursements] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeReimbursements_ReimbursementsHeadId] ON [dbo].[EmployeeReimbursements] ([ReimbursementsHeadId]);
GO

CREATE INDEX [IX_EmployeeRoles_RoleId] ON [EmployeeRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [dbo].[Employees] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[Employees] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_EmployeeStatutoryIdentityNos_EmployeeId] ON [dbo].[EmployeeStatutoryIdentityNos] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeVpfDetails_EmployeeId] ON [dbo].[EmployeeVpfDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_Esirules_CompanyBranchId] ON [dbo].[Esirules] ([CompanyBranchId]);
GO

CREATE INDEX [IX_Esirules_CompanyId] ON [dbo].[Esirules] ([CompanyId]);
GO

CREATE INDEX [IX_GratuityRules_PayHeadId] ON [dbo].[GratuityRules] ([PayHeadId]);
GO

CREATE INDEX [IX_ItHomeLoanRepayments_EmployeeId] ON [dbo].[ItHomeLoanRepayments] ([EmployeeId]);
GO

CREATE INDEX [IX_ItHomeLoanRepayments_UtilityFinancialYearId] ON [dbo].[ItHomeLoanRepayments] ([UtilityFinancialYearId]);
GO

CREATE INDEX [IX_ItHouseRents_EmployeeId] ON [dbo].[ItHouseRents] ([EmployeeId]);
GO

CREATE INDEX [IX_ItInvestmentAmounts_EmployeeId] ON [dbo].[ItInvestmentAmounts] ([EmployeeId]);
GO

CREATE INDEX [IX_ItInvestmentAmounts_ItInvestmentOptionsId] ON [dbo].[ItInvestmentAmounts] ([ItInvestmentOptionsId]);
GO

CREATE INDEX [IX_ItInvestmentAmounts_UtilityFinancialYearId] ON [dbo].[ItInvestmentAmounts] ([UtilityFinancialYearId]);
GO

CREATE INDEX [IX_ItInvestmentOptions_ItInvestmentSectionsId] ON [dbo].[ItInvestmentOptions] ([ItInvestmentSectionsId]);
GO

CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_EmployeeId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([EmployeeId]);
GO

CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeadId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([ItOtherSourcesOfIncomeHeadId]);
GO

CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYearId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([UtilityFinancialYearId]);
GO

CREATE INDEX [IX_ItPreviousEmployments_EmployeeId] ON [dbo].[ItPreviousEmployments] ([EmployeeId]);
GO

CREATE INDEX [IX_ItPreviousEmployments_UtilityFinancialYearId] ON [dbo].[ItPreviousEmployments] ([UtilityFinancialYearId]);
GO

CREATE INDEX [IX_ItRentalIncomes_EmployeeId] ON [dbo].[ItRentalIncomes] ([EmployeeId]);
GO

CREATE INDEX [IX_ItRentalIncomes_ItHomeLoanRepaymentId] ON [dbo].[ItRentalIncomes] ([ItHomeLoanRepaymentId]);
GO

CREATE INDEX [IX_ItRentalIncomes_UtilityFinancialYearId] ON [dbo].[ItRentalIncomes] ([UtilityFinancialYearId]);
GO

CREATE INDEX [IX_LabourWelfares_CompanyBranchId] ON [dbo].[LabourWelfares] ([CompanyBranchId]);
GO

CREATE INDEX [IX_LabourWelfares_CompanyId] ON [dbo].[LabourWelfares] ([CompanyId]);
GO

CREATE INDEX [IX_LeavesPolicies_LeavesTypeId] ON [dbo].[LeavesPolicies] ([LeavesTypeId]);
GO

CREATE INDEX [IX_Locations_LocationTypeId] ON [dbo].[Locations] ([LocationTypeId]);
GO

CREATE INDEX [IX_MinimumWages_LocationId] ON [dbo].[MinimumWages] ([LocationId]);
GO

CREATE INDEX [IX_PayHeadCalculations_CustomFormulaId] ON [dbo].[PayHeadCalculations] ([CustomFormulaId]);
GO

CREATE INDEX [IX_PayHeadCalculations_PayHeadDetailId] ON [dbo].[PayHeadCalculations] ([PayHeadDetailId]);
GO

CREATE INDEX [IX_PayHeadCalculations_PayHeadId] ON [dbo].[PayHeadCalculations] ([PayHeadId]);
GO

CREATE INDEX [IX_PayHeadDetails_PayHeadId] ON [dbo].[PayHeadDetails] ([PayHeadId]);
GO

CREATE INDEX [IX_PayHeadGroupMappings_CompanyBranchId] ON [dbo].[PayHeadGroupMappings] ([CompanyBranchId]);
GO

CREATE INDEX [IX_PayHeadGroupMappings_PayHeadGroupId] ON [dbo].[PayHeadGroupMappings] ([PayHeadGroupId]);
GO

CREATE INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails] ([CustomFormulaId]);
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateId]);
GO

CREATE INDEX [IX_Pfrules_CompanyBranchId] ON [dbo].[Pfrules] ([CompanyBranchId]);
GO

CREATE INDEX [IX_Pfrules_CompanyId] ON [dbo].[Pfrules] ([CompanyId]);
GO

CREATE INDEX [IX_ProfessionalTaxes_CompanyBranchId] ON [dbo].[ProfessionalTaxes] ([CompanyBranchId]);
GO

CREATE INDEX [IX_ProfessionalTaxSlabs_ProfessionalTaxId] ON [dbo].[ProfessionalTaxSlabs] ([ProfessionalTaxId]);
GO

CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240413142139_sprintdigitechcopyright', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] ADD [EligibilityMaxSalaryLimit] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [EligibilityMinSalaryLimit] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [IsIncludeInCTC] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [IsOverrideAtCompanyLevel] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [IsOverrideAtEmployeeLevel] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [MaxSalaryAmt] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [MinSalaryAmt] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [PayHeadFrequency] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeads] ADD [PayHeadGroupId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[PayHeads] ADD [PayHeadMaxAmount] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [PayHeadMaxSalaryAmountAsPerCompany] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeads] ADD [PayHeadMaxSalaryAmountEmployee] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [PayHeadType] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_PayHeads_PayHeadGroupId] ON [dbo].[PayHeads] ([PayHeadGroupId]);
GO

ALTER TABLE [dbo].[PayHeads] ADD CONSTRAINT [FK_PayHeads_PayHeadGroups_PayHeadGroupId] FOREIGN KEY ([PayHeadGroupId]) REFERENCES [dbo].[PayHeadGroups] ([PayHeadGroupId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240413143702_SolvedIssu_priyanshu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadCalculationBasedOnFixedOrPercent');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [PayHeadCalculationBasedOnFixedOrPercent];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240416053659_changeFieldPayheadCalculation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD [CalculationType] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240416053822_FieldPayheadCalculationType', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadIdToCalculatePercentOn');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadIdToCalculatePercentOn];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240421050230_FieldPayheadtempltedetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadCalculationId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadCalculationId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadCalculationId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadCalculations_PayHeadCalculationId] FOREIGN KEY ([PayHeadCalculationId]) REFERENCES [dbo].[PayHeadCalculations] ([PayHeadCalculationId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240421051458_PayheadtempltedetailChnagefield', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [ArrearDays] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [Statu] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [TotalDaysPayable] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240504064402_newattendence', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE INDEX [IX_EmployeeCtcDetails_PayHeadId] ON [dbo].[EmployeeCtcDetails] ([PayHeadId]);
GO

ALTER TABLE [dbo].[EmployeeCtcDetails] ADD CONSTRAINT [FK_EmployeeCtcDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240518045309_employeectc', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId];
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'CustomFormulaId');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] ALTER COLUMN [CustomFormulaId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240523091746_payheadcalculationfield', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [FK_EmployeeLoanRecoveries_PayHeadDetails_PayHeadDeductionId];
GO

DROP INDEX [IX_EmployeeLoanRecoveries_PayHeadDeductionId] ON [dbo].[EmployeeLoanRecoveries];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'PayHeadDeductionId');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [PayHeadDeductionId];
GO

EXEC sp_rename N'[dbo].[EmployeeLoanRecoveries].[InstallmentDue]', N'InstallmentAmountDue', N'COLUMN';
GO

ALTER TABLE [dbo].[Loans] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [DueDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'InstallmentAmount');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [dbo].[EmployeeLoanPayments] ALTER COLUMN [InstallmentAmount] decimal(18,2) NOT NULL;
ALTER TABLE [dbo].[EmployeeLoanPayments] ADD DEFAULT 0.0 FOR [InstallmentAmount];
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [Balance] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [DateofPayment] datetime2 NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [EMIEnddate] datetime2 NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [EMIStartdate] datetime2 NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [Remarks] int NULL;
GO

CREATE INDEX [IX_Loans_PayHeadId] ON [dbo].[Loans] ([PayHeadId]);
GO

ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [FK_Loans_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240524042704_loan', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240527062817_salary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_Salaries_BranchId] ON [dbo].[Salaries] ([BranchId]);
GO

CREATE INDEX [IX_Salaries_EmployeeAttendanceId] ON [dbo].[Salaries] ([EmployeeAttendanceId]);
GO

CREATE INDEX [IX_Salaries_EmployeeCtcDetailId] ON [dbo].[Salaries] ([EmployeeCtcDetailId]);
GO

CREATE INDEX [IX_Salaries_EmployeeId] ON [dbo].[Salaries] ([EmployeeId]);
GO

CREATE INDEX [IX_Salaries_EmployeeLoanRecoveryId] ON [dbo].[Salaries] ([EmployeeLoanRecoveryId]);
GO

CREATE INDEX [IX_Salaries_PayHeadId] ON [dbo].[Salaries] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240527063935_salarytabel', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId];
GO

DROP INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails];
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240529053434_removeforegnkey', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[PayHeadTemplateMappings] (
    [PayHeadTemplateMappingId] uniqueidentifier NOT NULL,
    [PayHeadId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_PayHeadTemplateMappings] PRIMARY KEY ([PayHeadTemplateMappingId]),
    CONSTRAINT [FK_PayHeadTemplateMappings_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_PayHeadTemplateMappings_PayHeadId] ON [dbo].[PayHeadTemplateMappings] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240529054505_payheadtemplatemapping', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadTemplateMappingId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateMappingId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateMappingId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplateMappings_PayHeadTemplateMappingId] FOREIGN KEY ([PayHeadTemplateMappingId]) REFERENCES [dbo].[PayHeadTemplateMappings] ([PayHeadTemplateMappingId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240529055456_addforegnkey', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadCalculations_PayHeadCalculationId];
GO

DROP INDEX [IX_PayHeadTemplateDetails_PayHeadCalculationId] ON [dbo].[PayHeadTemplateDetails];
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadCalculationId');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadCalculationId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240530112559_changesintempaletdetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240530113843_templatedetailForegnKey', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240605063254_nullpayhead', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_PayHeads_PayHeadId];
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadId');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] ALTER COLUMN [PayHeadId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD CONSTRAINT [FK_PayHeadCalculations_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240606101811_chnagepayheadcalculation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs];
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [LoansLoanId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeLoanPayments_LoansLoanId] ON [dbo].[EmployeeLoanPayments] ([LoansLoanId]);
GO

CREATE UNIQUE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD CONSTRAINT [FK_EmployeeLoanPayments_Loans_LoansLoanId] FOREIGN KEY ([LoansLoanId]) REFERENCES [dbo].[Loans] ([LoanId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240610114212_EmployeeDetails', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [FK_EmployeeLoanPayments_Loans_LoansLoanId];
GO

DROP INDEX [IX_EmployeeLoanPayments_LoansLoanId] ON [dbo].[EmployeeLoanPayments];
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'LoansLoanId');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [dbo].[EmployeeLoanPayments] DROP COLUMN [LoansLoanId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240612050943_updateinEmployeloanPayment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId];
GO

DROP INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails];
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadTemplateId');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadTemplateId];
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [PayHeadTemplateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateMappings_PayHeadTemplateId] ON [dbo].[PayHeadTemplateMappings] ([PayHeadTemplateId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD CONSTRAINT [FK_PayHeadTemplateMappings_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240622060515_templatemappingchnages', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadTemplateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240622094707_payheadtemplatedetailForegnKey', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId];
GO

DROP INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails];
GO

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'CustomFormulaId');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [CustomFormulaId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240624104339_removeforengkey_template', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [CustomFormulaId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails] ([CustomFormulaId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240624104545_addforengkey_template', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId];
GO

DROP INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails];
GO

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'CustomFormulaId');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [CustomFormulaId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240624110516_removeforegnkey_intemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [CustomFormulaId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[PayHeadTemplateDetails] ([CustomFormulaId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240624110714_addkey_intemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId];
GO

DROP INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails];
GO

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadId');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240629130114_removepayhead_templatedetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240629130547_addpayhead_templatedetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadValue');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] ALTER COLUMN [PayHeadValue] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240629132636_nullchanges_templatedetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadValue');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadValue];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240629133939_removefield_templatedetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD [PayHeadValue] nvarchar(max) NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240629134047_addfield_templatedetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadCalculationBasedOnFixedOrPercent');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadCalculationBasedOnFixedOrPercent];
GO

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateDetails]') AND [c].[name] = N'PayHeadValue');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP COLUMN [PayHeadValue];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240702070058_removefield_detailtemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [PayHeadValue] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240702070318_AddNewField_MappingTemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_CustomFormulas_CustomFormulaId];
GO

DROP INDEX [IX_PayHeadCalculations_CustomFormulaId] ON [dbo].[PayHeadCalculations];
GO

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'CalculationType');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [CalculationType];
GO

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'CustomFormulaId');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [CustomFormulaId];
GO

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadValue');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [PayHeadValue];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240705163301_fieldremove_payheadclaculation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId];
GO

DROP INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs];
GO

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeCtcs]') AND [c].[name] = N'EmployeeId');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [' + @var20 + '];');
ALTER TABLE [dbo].[EmployeeCtcs] DROP COLUMN [EmployeeId];
GO

ALTER TABLE [dbo].[PayHeadDetails] ADD [CalculationType] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadDetails] ADD [PayHeadValue] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240705164809_fieldadd_payheaddetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcs] ADD [EmployeeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
GO

ALTER TABLE [dbo].[EmployeeCtcs] ADD CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240705170616_fieldadd_EmloyeeCtc', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Departments]') AND [c].[name] = N'DepartmentCode');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Departments] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [dbo].[Departments] DROP COLUMN [DepartmentCode];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240708054549_removefield_department', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Departments] ADD [DepartmentCode] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240708054908_addField_department', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs];
GO

CREATE INDEX [IX_EmployeeCtcs_EmployeeId] ON [dbo].[EmployeeCtcs] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240709065526_salarychanges', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeCtcDetails_EmployeeCtcDetailId];
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId];
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_PayHeads_PayHeadId];
GO

DROP INDEX [IX_Salaries_EmployeeCtcDetailId] ON [dbo].[Salaries];
GO

DROP INDEX [IX_Salaries_EmployeeLoanRecoveryId] ON [dbo].[Salaries];
GO

DROP INDEX [IX_Salaries_PayHeadId] ON [dbo].[Salaries];
GO

DECLARE @var22 sysname;
SELECT @var22 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'Amount');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var22 + '];');
ALTER TABLE [dbo].[Salaries] DROP COLUMN [Amount];
GO

DECLARE @var23 sysname;
SELECT @var23 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'EmployeeCtcDetailId');
IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var23 + '];');
ALTER TABLE [dbo].[Salaries] DROP COLUMN [EmployeeCtcDetailId];
GO

DECLARE @var24 sysname;
SELECT @var24 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'EmployeeLoanRecoveryId');
IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var24 + '];');
ALTER TABLE [dbo].[Salaries] DROP COLUMN [EmployeeLoanRecoveryId];
GO

DECLARE @var25 sysname;
SELECT @var25 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'PayHeadId');
IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var25 + '];');
ALTER TABLE [dbo].[Salaries] DROP COLUMN [PayHeadId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240710171356_RemoveFiled_SalaryTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[SalaryDetails] (
    [SalaryDetailId] uniqueidentifier NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [SalaryID] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_SalaryDetails] PRIMARY KEY ([SalaryDetailId]),
    CONSTRAINT [FK_SalaryDetails_Salaries_SalaryID] FOREIGN KEY ([SalaryID]) REFERENCES [dbo].[Salaries] ([SalaryID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_SalaryDetails_SalaryID] ON [dbo].[SalaryDetails] ([SalaryID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240710171953_Create_SalaryDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[SalaryDetails] ADD [EmployeeCtcDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[SalaryDetails] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_SalaryDetails_EmployeeCtcDetailId] ON [dbo].[SalaryDetails] ([EmployeeCtcDetailId]);
GO

CREATE INDEX [IX_SalaryDetails_PayHeadId] ON [dbo].[SalaryDetails] ([PayHeadId]);
GO

ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId] FOREIGN KEY ([EmployeeCtcDetailId]) REFERENCES [dbo].[EmployeeCtcDetails] ([EmployeeCtcDetailId]);
GO

ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240710172559_foregnkey_salarydetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[SalaryLoanRecoveries] (
    [SalaryLoanRecoveryId] uniqueidentifier NOT NULL,
    [SalaryID] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_SalaryLoanRecoveries] PRIMARY KEY ([SalaryLoanRecoveryId]),
    CONSTRAINT [FK_SalaryLoanRecoveries_Salaries_SalaryID] FOREIGN KEY ([SalaryID]) REFERENCES [dbo].[Salaries] ([SalaryID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_SalaryLoanRecoveries_SalaryID] ON [dbo].[SalaryLoanRecoveries] ([SalaryID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240710173654_Create_SalaryLoanRecovery', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [EmployeeLoanRecoveryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_SalaryLoanRecoveries_EmployeeLoanRecoveryId] ON [dbo].[SalaryLoanRecoveries] ([EmployeeLoanRecoveryId]);
GO

ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD CONSTRAINT [FK_SalaryLoanRecoveries_EmployeeLoanRecoveries_EmployeeLoanRecoveryId] FOREIGN KEY ([EmployeeLoanRecoveryId]) REFERENCES [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanRecoveryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240710173834_ForegnKey_SalaryLoanRecovery', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[SalaryLoanRecoveries] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[SalaryDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[SalaryDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[SalaryDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[SalaryDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240710174049_add_BaseClass_inSalaryAndSalaryLoan', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId];
GO

DROP INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanRecoveries];
GO

DECLARE @var26 sysname;
SELECT @var26 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'DueDate');
IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var26 + '];');
ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [DueDate];
GO

DECLARE @var27 sysname;
SELECT @var27 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'EmployeeLoanPayementId');
IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var27 + '];');
ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [EmployeeLoanPayementId];
GO

DECLARE @var28 sysname;
SELECT @var28 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'InstallmentAmountDue');
IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var28 + '];');
ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP COLUMN [InstallmentAmountDue];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240712024414_RemoveField_Recovery', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_EmployeeLoanDues_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanDues] ([EmployeeLoanPayementId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240712025354_EmoloyeeLoanDue', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [EmployeeLoanDueId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanDueId] ON [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanDueId]);
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD CONSTRAINT [FK_EmployeeLoanRecoveries_EmployeeLoanDues_EmployeeLoanDueId] FOREIGN KEY ([EmployeeLoanDueId]) REFERENCES [dbo].[EmployeeLoanDues] ([EmployeeLoanDueId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240712025819_Foregnkay_Recovery', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [EmployeeBankDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_Salaries_EmployeeBankDetailId] ON [dbo].[Salaries] ([EmployeeBankDetailId]);
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId] FOREIGN KEY ([EmployeeBankDetailId]) REFERENCES [dbo].[EmployeeBankDetailes] ([EmployeeBankDetailId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240715104107_ForegnKeyBankDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240716060826_EmployeeAttendencechanges', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var29 sysname;
SELECT @var29 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Companies]') AND [c].[name] = N'CompanyCode');
IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [' + @var29 + '];');
ALTER TABLE [dbo].[Companies] DROP COLUMN [CompanyCode];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723030416_removefiel_company', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] ADD [CompanyCode] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723031046_addfield_company', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId];
GO

ALTER TABLE [dbo].[Companies] ADD CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723074344_deletecompany', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId];
GO

ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Companies_CompanyId];
GO

ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId];
GO

ALTER TABLE [dbo].[Companies] ADD CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currencies] ([CurrencyId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723080114_deletecompanyBranch', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId];
GO

ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Companies_CompanyId];
GO

ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId];
GO

ALTER TABLE [dbo].[Companies] ADD CONSTRAINT [FK_Companies_CompanyGroups_CompanyGroupId] FOREIGN KEY ([CompanyGroupId]) REFERENCES [dbo].[CompanyGroups] ([CompanyGroupId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[CompanyBranches] ADD CONSTRAINT [FK_CompanyBranches_Currencies_CurrencyId] FOREIGN KEY ([CurrencyId]) REFERENCES [dbo].[Currencies] ([CurrencyId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723080953_deletecompanyBranch_Second', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_Companies_CompanyId];
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId];
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_Designations_DesignationId];
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723083121_deleteEmployee', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadGroupMappings] DROP CONSTRAINT [FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId];
GO

ALTER TABLE [dbo].[PayHeadGroupMappings] ADD CONSTRAINT [FK_PayHeadGroupMappings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723091512_deleteGroup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [FK_PayHeads_PayHeadGroups_PayHeadGroupId];
GO

ALTER TABLE [dbo].[PayHeads] ADD CONSTRAINT [FK_PayHeads_PayHeadGroups_PayHeadGroupId] FOREIGN KEY ([PayHeadGroupId]) REFERENCES [dbo].[PayHeadGroups] ([PayHeadGroupId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723092218_deletePayhead', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId];
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] DROP CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId];
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] DROP CONSTRAINT [FK_PayHeadTemplateMappings_PayHeads_PayHeadId];
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateDetails] ADD CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD CONSTRAINT [FK_PayHeadTemplateMappings_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723093100_deletePayHeadtemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcDetails] DROP CONSTRAINT [FK_EmployeeCtcDetails_PayHeads_PayHeadId];
GO

ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId];
GO

ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId];
GO

ALTER TABLE [dbo].[EmployeeCtcDetails] ADD CONSTRAINT [FK_EmployeeCtcDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcs] ADD CONSTRAINT [FK_EmployeeCtcs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcs] ADD CONSTRAINT [FK_EmployeeCtcs_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240723094554_deleteEmployeeCtc', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_CompanyBranches_BranchId];
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeAttendances_EmployeeAttendanceId];
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId];
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeBasicDetailes_EmployeeId];
GO

ALTER TABLE [dbo].[SalaryDetails] DROP CONSTRAINT [FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId];
GO

ALTER TABLE [dbo].[SalaryDetails] DROP CONSTRAINT [FK_SalaryDetails_PayHeads_PayHeadId];
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_CompanyBranches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId] FOREIGN KEY ([EmployeeBankDetailId]) REFERENCES [dbo].[EmployeeBankDetailes] ([EmployeeBankDetailId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_EmployeeCtcDetails_EmployeeCtcDetailId] FOREIGN KEY ([EmployeeCtcDetailId]) REFERENCES [dbo].[EmployeeCtcDetails] ([EmployeeCtcDetailId]) ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[SalaryDetails] ADD CONSTRAINT [FK_SalaryDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240724052102_deleteSalary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DepartmentId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeBasicDetailes_DepartmentId] ON [dbo].[EmployeeBasicDetailes] ([DepartmentId]);
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240725104924_DepartmentRelation_Employee', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [FK_EmployeeBasicDetailes_Departments_DepartmentId];
GO

DROP INDEX [IX_EmployeeBasicDetailes_DepartmentId] ON [dbo].[EmployeeBasicDetailes];
GO

DECLARE @var30 sysname;
SELECT @var30 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'DepartmentId');
IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var30 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP COLUMN [DepartmentId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240726052130_RemoveFiled_EmployeeBasic', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEducationDetails] DROP CONSTRAINT [FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId];
GO

ALTER TABLE [dbo].[EmployeeEducationDetails] ADD CONSTRAINT [FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240726052348_Delate_Education', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DepartmentId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeBasicDetailes_DepartmentId] ON [dbo].[EmployeeBasicDetailes] ([DepartmentId]);
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240726055953_Add_Department', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO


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
          
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240726084418_DataEmployeeReport', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240809061625_Menumaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[RoleMasters] (
    [RoleID] uniqueidentifier NOT NULL,
    [RoleName] nvarchar(max) NOT NULL,
    [RoleDisplayName] nvarchar(max) NOT NULL,
    [Remarks] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_RoleMasters] PRIMARY KEY ([RoleID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240809065913_RoleMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [PfCalculation] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [PfOverridableEmployee] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240826092017_StatutoryBranchChanges', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeePfDetails] ADD [EmployeeContributionCalculate] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeePfDetails] ADD [EmployerContributionCalculate] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeePfDetails] ADD [PfCalculationOn] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeePfDetails] ADD [PfOverridableEmployee] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240826094956_EmployeePfDetail_NewField', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_PayHeadSlabs_PayHeadId] ON [dbo].[PayHeadSlabs] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240828074515_PayheadSlab', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadSlabs] DROP CONSTRAINT [FK_PayHeadSlabs_PayHeads_PayHeadId];
GO

DROP INDEX [IX_PayHeadSlabs_PayHeadId] ON [dbo].[PayHeadSlabs];
GO

DECLARE @var31 sysname;
SELECT @var31 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadSlabs]') AND [c].[name] = N'PayHeadId');
IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadSlabs] DROP CONSTRAINT [' + @var31 + '];');
ALTER TABLE [dbo].[PayHeadSlabs] DROP COLUMN [PayHeadId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830074150_removeForegnKeyPayhead_Salb', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [PayHeadDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [PayHeadSlabDisplayName] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [PayHeadSlabName] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_PayHeadSlabs_PayHeadDetailId] ON [dbo].[PayHeadSlabs] ([PayHeadDetailId]);
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD CONSTRAINT [FK_PayHeadSlabs_PayHeadDetails_PayHeadDetailId] FOREIGN KEY ([PayHeadDetailId]) REFERENCES [dbo].[PayHeadDetails] ([PayHeadDetailId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830075359_updateinSlab', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD [PayHeadSlabId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_PayHeadCalculations_PayHeadSlabId] ON [dbo].[PayHeadCalculations] ([PayHeadSlabId]);
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD CONSTRAINT [FK_PayHeadCalculations_PayHeadSlabs_PayHeadSlabId] FOREIGN KEY ([PayHeadSlabId]) REFERENCES [dbo].[PayHeadSlabs] ([PayHeadSlabId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830090800_Slabkey_Calculation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD [SerialNumber] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830092403_Update_PayheadGroup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] ADD [SerialNumber] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830092551_Update_Payhead', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplates] ADD [SerialNumber] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830092943_Update_PayheadTemplateChanges', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcs] ADD [SerialNumber] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240830093142_Update_EmployeeCtcChanges', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [FK_PayHeadCalculations_PayHeadSlabs_PayHeadSlabId];
GO

DROP INDEX [IX_PayHeadCalculations_PayHeadSlabId] ON [dbo].[PayHeadCalculations];
GO

DECLARE @var32 sysname;
SELECT @var32 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadCalculations]') AND [c].[name] = N'PayHeadSlabId');
IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadCalculations] DROP CONSTRAINT [' + @var32 + '];');
ALTER TABLE [dbo].[PayHeadCalculations] DROP COLUMN [PayHeadSlabId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240831082920_RemoveKey_SlabFromCalculation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[PayHeadSlabMappings] (
    [PayHeadSlabMappingId] uniqueidentifier NOT NULL,
    [PayHeadSlabId] uniqueidentifier NOT NULL,
    [PayHeadId] uniqueidentifier NULL,
    CONSTRAINT [PK_PayHeadSlabMappings] PRIMARY KEY ([PayHeadSlabMappingId]),
    CONSTRAINT [FK_PayHeadSlabMappings_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]),
    CONSTRAINT [FK_PayHeadSlabMappings_PayHeadSlabs_PayHeadSlabId] FOREIGN KEY ([PayHeadSlabId]) REFERENCES [dbo].[PayHeadSlabs] ([PayHeadSlabId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_PayHeadSlabMappings_PayHeadId] ON [dbo].[PayHeadSlabMappings] ([PayHeadId]);
GO

CREATE INDEX [IX_PayHeadSlabMappings_PayHeadSlabId] ON [dbo].[PayHeadSlabMappings] ([PayHeadSlabId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240831141903_Table_PayheadSlabMapping', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Loans] ADD [InterestRate] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[Loans] ADD [InterestType] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240923030357_ChnagesIn_Loan', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [DeductFromSalary] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [InterestAmount] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240923031955_ChnagesIn_EmployeeLoanPayment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var33 sysname;
SELECT @var33 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'DateOfReceipt');
IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var33 + '];');
ALTER TABLE [dbo].[EmployeeLoanRecoveries] ALTER COLUMN [DateOfReceipt] nvarchar(max) NULL;
GO

DECLARE @var34 sysname;
SELECT @var34 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'AmountRecovered');
IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var34 + '];');
ALTER TABLE [dbo].[EmployeeLoanRecoveries] ALTER COLUMN [AmountRecovered] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [ModeOfPayment] nvarchar(max) NULL;
GO

DECLARE @var35 sysname;
SELECT @var35 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanDues]') AND [c].[name] = N'DueDate');
IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanDues] DROP CONSTRAINT [' + @var35 + '];');
ALTER TABLE [dbo].[EmployeeLoanDues] ALTER COLUMN [DueDate] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240923032814_ChnagesIn_EmployeeLoanRecovery', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var36 sysname;
SELECT @var36 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanDues]') AND [c].[name] = N'DueDate');
IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanDues] DROP CONSTRAINT [' + @var36 + '];');
ALTER TABLE [dbo].[EmployeeLoanDues] ALTER COLUMN [DueDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20240930122034_Chnagesin_LoanDue', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_SalaryFreezings_CompanyBranchId] ON [dbo].[SalaryFreezings] ([CompanyBranchId]);
GO

CREATE INDEX [IX_SalaryFreezings_CompanyId] ON [dbo].[SalaryFreezings] ([CompanyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241001075401_salaryfrezingtable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [isPfExpensesIncludeInCTC] bit NULL;
GO

ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [isPfExpensesOverridableAtEmployeeLevel] bit NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241003120218_Changes_CompanyStatutoryTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanDues] ADD [InterestAmountDue] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241005064024_LonDueChangesColumn', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [InstrumentTransactionNo] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [Remarks] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeeLoanRecoveries] ADD [TransactionSource] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241005070444_EmployeLoanRecover_ChnagesTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeFamilyDetailes] ADD [MemberDob] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241105110457_EmployeeFamilyDetail_Changes', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_EmployeeFamilyIdentificationProofs_EmployeeFamilyId] ON [dbo].[EmployeeFamilyIdentificationProofs] ([EmployeeFamilyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241105112047_EmployeeFamilyIdentification', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DateOfExit] datetime2 NULL;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [DateOfJoining] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241105114511_EmployeeBasicDetail_changes', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_PfPreviousEmployeeDetails_EmployeeId] ON [dbo].[PfPreviousEmployeeDetails] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241107113637_PFPreviousEmployee_newTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var37 sysname;
SELECT @var37 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'WeekOffDays');
IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var37 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [WeekOffDays] decimal(18,2) NULL;
GO

DECLARE @var38 sysname;
SELECT @var38 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'TotalDaysPayable');
IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var38 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [TotalDaysPayable] decimal(18,2) NULL;
GO

DECLARE @var39 sysname;
SELECT @var39 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'PresentDays');
IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var39 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [PresentDays] decimal(18,2) NULL;
GO

DECLARE @var40 sysname;
SELECT @var40 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'LeavesAvailed');
IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var40 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [LeavesAvailed] decimal(18,2) NULL;
GO

DECLARE @var41 sysname;
SELECT @var41 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'Holidays');
IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var41 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [Holidays] decimal(18,2) NULL;
GO

DECLARE @var42 sysname;
SELECT @var42 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'CompOffDays');
IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var42 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [CompOffDays] decimal(18,2) NULL;
GO

DECLARE @var43 sysname;
SELECT @var43 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'ArrearDays');
IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var43 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [ArrearDays] decimal(18,2) NULL;
GO

DECLARE @var44 sysname;
SELECT @var44 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeAttendances]') AND [c].[name] = N'AbsentDays');
IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [' + @var44 + '];');
ALTER TABLE [dbo].[EmployeeAttendances] ALTER COLUMN [AbsentDays] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241114082746_EmployeAttendenceDatatypeChanges', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[MenuRoleMappings] (
    [MenuRoleMappingId] uniqueidentifier NOT NULL,
    [MenuID] uniqueidentifier NOT NULL,
    [RoleID] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_MenuRoleMappings] PRIMARY KEY ([MenuRoleMappingId]),
    CONSTRAINT [FK_MenuRoleMappings_MenuMasters_MenuID] FOREIGN KEY ([MenuID]) REFERENCES [dbo].[MenuMasters] ([MenuID]) ON DELETE CASCADE,
    CONSTRAINT [FK_MenuRoleMappings_RoleMasters_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[RoleMasters] ([RoleID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_MenuRoleMappings_MenuID] ON [dbo].[MenuRoleMappings] ([MenuID]);
GO

CREATE INDEX [IX_MenuRoleMappings_RoleID] ON [dbo].[MenuRoleMappings] ([RoleID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241116050324_Table_menuRoleMapping', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[AttendenceSources] (
    [SourceID] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Type] nvarchar(50) NOT NULL,
    [Location] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_AttendenceSources] PRIMARY KEY ([SourceID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241116053549_tblAttendenceSource', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_EmployeeMovements_EmployeeId] ON [dbo].[EmployeeMovements] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeMovements_SourceID] ON [dbo].[EmployeeMovements] ([SourceID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241116054522_tblEmployeemovement', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [HolidayMasters] (
    [HolidayId] uniqueidentifier NOT NULL,
    [HolidayName] nvarchar(100) NOT NULL,
    [Date] datetime2 NOT NULL,
    [HolidayType] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_HolidayMasters] PRIMARY KEY ([HolidayId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241119052127_tblholidaymaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_AttendanceRegularizationRequests_EmployeeId] ON [AttendanceRegularizationRequests] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241119092750_tblAttendenceRegularizationRequest', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var45 sysname;
SELECT @var45 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceRegularizationRequests]') AND [c].[name] = N'Time');
IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var45 + '];');
ALTER TABLE [AttendanceRegularizationRequests] ALTER COLUMN [Time] datetime2 NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241119104518_changetimedatatype', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [RegularizationTypeMasters] (
    [RegularizationTypeId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [RegularizationTypeName] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [CheckType] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_RegularizationTypeMasters] PRIMARY KEY ([RegularizationTypeId]),
    CONSTRAINT [FK_RegularizationTypeMasters_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_RegularizationTypeMasters_EmployeeId] ON [RegularizationTypeMasters] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241120062527_tblRegularizationMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[AttendanceRegularizationRequests].[TypeOfRegularization]', N'RegularizationTypeName', N'COLUMN';
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [CheckType] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241120110749_tblchangesdatype', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [RegularizationTypeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [Status] int NOT NULL DEFAULT 0;
GO

CREATE INDEX [IX_AttendanceRegularizationRequests_RegularizationTypeId] ON [AttendanceRegularizationRequests] ([RegularizationTypeId]);
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_RegularizationTypeMasters_RegularizationTypeId] FOREIGN KEY ([RegularizationTypeId]) REFERENCES [RegularizationTypeMasters] ([RegularizationTypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241122155819_foreignkeychangesin_tblRegularizationRequest', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ReimburshmentMasters] (
    [ReimburshmentMasterId] uniqueidentifier NOT NULL,
    [ReimburshmentType] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [Status] int NULL,
    CONSTRAINT [PK_ReimburshmentMasters] PRIMARY KEY ([ReimburshmentMasterId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241123033253_Table_ReimburshmentMastr', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [PayCode] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241123035817_Paycode_EmployeeBasicDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ReimburshmentMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[ReimburshmentMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[ReimburshmentMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[ReimburshmentMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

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
GO

CREATE INDEX [IX_ReimburshmentLimits_DesignationId] ON [dbo].[ReimburshmentLimits] ([DesignationId]);
GO

CREATE INDEX [IX_ReimburshmentLimits_ReimburshmentMasterId] ON [dbo].[ReimburshmentLimits] ([ReimburshmentMasterId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241123053915_Table_ReimburshmentLimit', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_Employees_UserId];
GO

ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_Roles_RoleId];
GO

ALTER TABLE [RoleClaims] DROP CONSTRAINT [FK_RoleClaims_Roles_RoleId];
GO

ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [PK_EmployeeRoles];
GO

ALTER TABLE [dbo].[Roles] DROP CONSTRAINT [PK_Roles];
GO

EXEC sp_rename N'[dbo].[Roles]', N'AspNetRoles';
DECLARE @defaultSchema sysname = SCHEMA_NAME();
EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [dbo].[AspNetRoles];');
GO

EXEC sp_rename N'[EmployeeRoles].[RoleId]', N'RoleID', N'COLUMN';
GO

EXEC sp_rename N'[EmployeeRoles].[UserId]', N'Email', N'COLUMN';
GO

EXEC sp_rename N'[EmployeeRoles].[IX_EmployeeRoles_RoleId]', N'IX_EmployeeRoles_RoleID', N'INDEX';
GO

DROP INDEX [IX_EmployeeRoles_RoleID] ON [EmployeeRoles];
DECLARE @var46 sysname;
SELECT @var46 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmployeeRoles]') AND [c].[name] = N'RoleID');
IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [' + @var46 + '];');
ALTER TABLE [EmployeeRoles] ALTER COLUMN [RoleID] uniqueidentifier NOT NULL;
CREATE INDEX [IX_EmployeeRoles_RoleID] ON [EmployeeRoles] ([RoleID]);
GO

ALTER TABLE [EmployeeRoles] ADD [Id] int NOT NULL IDENTITY;
GO

ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [PK_EmployeeRoles] PRIMARY KEY ([Id]);
GO

ALTER TABLE [AspNetRoles] ADD CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id]);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_Employees_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeRoles_Email] ON [EmployeeRoles] ([Email]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE;
GO

ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_RoleMasters_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[RoleMasters] ([RoleID]) ON DELETE CASCADE;
GO

ALTER TABLE [RoleClaims] ADD CONSTRAINT [FK_RoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241125174510_AddEmployeeRole', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241125175846_remove-rolemaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_RoleMasters_RoleID];
GO

ALTER TABLE [dbo].[MenuRoleMappings] DROP CONSTRAINT [FK_MenuRoleMappings_RoleMasters_RoleID];
GO

ALTER TABLE [dbo].[RoleMasters] DROP CONSTRAINT [PK_RoleMasters];
GO

EXEC sp_rename N'[dbo].[RoleMasters]', N'Role';
GO

ALTER TABLE [dbo].[Role] ADD CONSTRAINT [PK_Role] PRIMARY KEY ([RoleID]);
GO

ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_Role_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Role] ([RoleID]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[MenuRoleMappings] ADD CONSTRAINT [FK_MenuRoleMappings_Role_RoleID] FOREIGN KEY ([RoleID]) REFERENCES [dbo].[Role] ([RoleID]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241126040257_rolemastertablerename', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE TABLE [dbo].[Weeklyoffs] (
    [weeklyoffId] int NOT NULL IDENTITY,
    [AttendenceModuleId] int NOT NULL,
    [WeeklyOffDay] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Weeklyoffs] PRIMARY KEY ([weeklyoffId]),
    CONSTRAINT [FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId] FOREIGN KEY ([AttendenceModuleId]) REFERENCES [dbo].[AttendenceModuleSetups] ([AttendenceModuleId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Weeklyoffs_AttendenceModuleId] ON [dbo].[Weeklyoffs] ([AttendenceModuleId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241126060432_tblattendenceModuleandweeklyoff', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_LeaveTypeMasters_EmployeeId] ON [dbo].[LeaveTypeMasters] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241127060508_tblleavemaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_ReimbursementRequests_EmployeeId] ON [dbo].[ReimbursementRequests] ([EmployeeId]);
GO

CREATE INDEX [IX_ReimbursementRequests_ReimburshmentLimitsId] ON [dbo].[ReimbursementRequests] ([ReimburshmentLimitsId]);
GO

CREATE INDEX [IX_ReimbursementRequests_ReimburshmentMasterId] ON [dbo].[ReimbursementRequests] ([ReimburshmentMasterId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241127100145_ReimbursementRequest_table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var47 sysname;
SELECT @var47 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceRegularizationRequests]') AND [c].[name] = N'Status');
IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var47 + '];');
ALTER TABLE [AttendanceRegularizationRequests] DROP COLUMN [Status];
GO

ALTER TABLE [RegularizationTypeMasters] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241127112227_ChangecolumnStatustblRegularizationMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ReimbursementRequests] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[ReimbursementRequests] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[ReimbursementRequests] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[ReimbursementRequests] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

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
GO

CREATE INDEX [IX_ReimbursementRequestStatuses_ReimbursementRequestId] ON [dbo].[ReimbursementRequestStatuses] ([ReimbursementRequestId]);
GO

CREATE INDEX [IX_ReimbursementRequestStatuses_ReimburshmentLimitsId] ON [dbo].[ReimbursementRequestStatuses] ([ReimburshmentLimitsId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241128032608_Table_ReimbursementRequestStatus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241128060249_tblleavesettingmaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var48 sysname;
SELECT @var48 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AttendanceRegularizationRequests]') AND [c].[name] = N'Time');
IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var48 + '];');
ALTER TABLE [AttendanceRegularizationRequests] ALTER COLUMN [Time] datetime2 NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241129122724_regularizationrequestchangestringtodatetime', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ReimbursementRequests] ADD [GSTNumber] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241130090246_NewColumn_Reimbursmentrequest', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var49 sysname;
SELECT @var49 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'WorkEmailId');
IF @var49 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var49 + '];');
ALTER TABLE [dbo].[EmployeeContactDetailes] DROP COLUMN [WorkEmailId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241130091114_RemoveColummn_EmployeeContactDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [Email] nvarchar(450) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes] ([Email]);
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] ADD CONSTRAINT [FK_EmployeeContactDetailes_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241130091748_addcolumn_EmployeeContactDeatil', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [FK_EmployeeRoles_Employees_Email];
GO

ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [PK_EmployeeRoles];
GO

DROP INDEX [IX_EmployeeRoles_Email] ON [EmployeeRoles];
GO

DECLARE @var50 sysname;
SELECT @var50 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmployeeRoles]') AND [c].[name] = N'Id');
IF @var50 IS NOT NULL EXEC(N'ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [' + @var50 + '];');
ALTER TABLE [EmployeeRoles] DROP COLUMN [Id];
GO

DECLARE @var51 sysname;
SELECT @var51 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Employees]') AND [c].[name] = N'Email');
IF @var51 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Employees] DROP CONSTRAINT [' + @var51 + '];');
ALTER TABLE [dbo].[Employees] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
ALTER TABLE [dbo].[Employees] ADD DEFAULT N'' FOR [Email];
GO

DECLARE @var52 sysname;
SELECT @var52 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EmployeeRoles]') AND [c].[name] = N'Email');
IF @var52 IS NOT NULL EXEC(N'ALTER TABLE [EmployeeRoles] DROP CONSTRAINT [' + @var52 + '];');
ALTER TABLE [EmployeeRoles] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
GO

ALTER TABLE [dbo].[Employees] ADD CONSTRAINT [AK_Employees_Email] UNIQUE ([Email]);
GO

ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [PK_EmployeeRoles] PRIMARY KEY ([Email], [RoleID]);
GO

ALTER TABLE [EmployeeRoles] ADD CONSTRAINT [FK_EmployeeRoles_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241204075713_keyChangeson_EmployeRole', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [FK_EmployeeContactDetailes_Employees_Email];
GO

DROP INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes];
DECLARE @var53 sysname;
SELECT @var53 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'Email');
IF @var53 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var53 + '];');
ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [Email] nvarchar(256) NOT NULL;
CREATE INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes] ([Email]);
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] ADD CONSTRAINT [FK_EmployeeContactDetailes_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241204084108_keyChangeson_EmployeeContactDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [ManagerId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_EmployeeBasicDetailes_ManagerId] ON [dbo].[EmployeeBasicDetailes] ([ManagerId]);
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_EmployeeBasicDetailes_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241206091951_manager_EmployeBasicDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_LeaveRequestStatuses_EmployeeId] ON [dbo].[LeaveRequestStatuses] ([EmployeeId]);
GO

CREATE INDEX [IX_LeaveRequestStatuses_RegularizationTypeId] ON [dbo].[LeaveRequestStatuses] ([RegularizationTypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241207075039_tblleaverequeststatus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ReimbursementRequestStatuses] ADD [EmployeeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_ReimbursementRequestStatuses_EmployeeId] ON [dbo].[ReimbursementRequestStatuses] ([EmployeeId]);
GO

ALTER TABLE [dbo].[ReimbursementRequestStatuses] ADD CONSTRAINT [FK_ReimbursementRequestStatuses_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241210095711_ColumnaddRimbursmentRequestStatus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [RegularizationTypeMasters] DROP CONSTRAINT [FK_RegularizationTypeMasters_EmployeeBasicDetailes_EmployeeId];
GO

DROP INDEX [IX_RegularizationTypeMasters_EmployeeId] ON [RegularizationTypeMasters];
GO

DECLARE @var54 sysname;
SELECT @var54 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RegularizationTypeMasters]') AND [c].[name] = N'EmployeeId');
IF @var54 IS NOT NULL EXEC(N'ALTER TABLE [RegularizationTypeMasters] DROP CONSTRAINT [' + @var54 + '];');
ALTER TABLE [RegularizationTypeMasters] DROP COLUMN [EmployeeId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214045112_removeforeignkey_regularizationtypemaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [LeaveSettingMasterId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [LeavetypeId] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [RequestStatus] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD [TotalDays] int NOT NULL DEFAULT 0;
GO

CREATE INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [AttendanceRegularizationRequests] ([LeaveSettingMasterId]);
GO

CREATE INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [AttendanceRegularizationRequests] ([LeavetypeId]);
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]) ON DELETE CASCADE;
GO

ALTER TABLE [AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214051819_changesintblattendenceregularizationrequest', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[dbo].[LeaveRequestStatuses].[leaveRequestStatus]', N'ApproverStatus', N'COLUMN';
GO

ALTER TABLE [dbo].[LeaveRequestStatuses] ADD [DateofApprover] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[LeaveRequestStatuses] ADD [RegularizationRequestId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_LeaveRequestStatuses_RegularizationRequestId] ON [dbo].[LeaveRequestStatuses] ([RegularizationRequestId]);
GO

ALTER TABLE [dbo].[LeaveRequestStatuses] ADD CONSTRAINT [FK_LeaveRequestStatuses_AttendanceRegularizationRequests_RegularizationRequestId] FOREIGN KEY ([RegularizationRequestId]) REFERENCES [AttendanceRegularizationRequests] ([RegularizationRequestId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241214053041_changesintblleaverequeststatus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var55 sysname;
SELECT @var55 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MenuMasters]') AND [c].[name] = N'MenuHeader');
IF @var55 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MenuMasters] DROP CONSTRAINT [' + @var55 + '];');
ALTER TABLE [dbo].[MenuMasters] DROP COLUMN [MenuHeader];
GO

DECLARE @var56 sysname;
SELECT @var56 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MenuMasters]') AND [c].[name] = N'MenuSubheader');
IF @var56 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MenuMasters] DROP CONSTRAINT [' + @var56 + '];');
ALTER TABLE [dbo].[MenuMasters] DROP COLUMN [MenuSubheader];
GO

EXEC sp_rename N'[dbo].[MenuMasters].[MenuType]', N'MenuPath', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241218052142_RemoveColumn_MenuMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MenuMasters] ADD [MenuParentId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_MenuMasters_MenuParentId] ON [dbo].[MenuMasters] ([MenuParentId]);
GO

ALTER TABLE [dbo].[MenuMasters] ADD CONSTRAINT [FK_MenuMasters_MenuMasters_MenuParentId] FOREIGN KEY ([MenuParentId]) REFERENCES [dbo].[MenuMasters] ([MenuID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241218052833_CreateFkColumn_MenuMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [AttendanceYear] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241223060844_NewColumn_EmployeeAtendence', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [SalaryYear] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241223063717_yearColumn_Salary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanDues] ADD [Remarks] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241223080619_column_EmployeLoanDue', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [FK_CompanyBranches_AddressDetailes_AddressId];
GO

DROP INDEX [IX_CompanyBranches_AddressId] ON [dbo].[CompanyBranches];
GO

DECLARE @var57 sysname;
SELECT @var57 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[CompanyBranches]') AND [c].[name] = N'AddressId');
IF @var57 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [' + @var57 + '];');
ALTER TABLE [dbo].[CompanyBranches] DROP COLUMN [AddressId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241226040414_removeAddreshID_Branch', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var58 sysname;
SELECT @var58 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'AddressLine1');
IF @var58 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var58 + '];');
ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [AddressLine1];
GO

DECLARE @var59 sysname;
SELECT @var59 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'AddressLine2');
IF @var59 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var59 + '];');
ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [AddressLine2];
GO

DECLARE @var60 sysname;
SELECT @var60 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'AddressLine3');
IF @var60 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var60 + '];');
ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [AddressLine3];
GO

EXEC sp_rename N'[dbo].[AddressDetailes].[guidLocationId]', N'EmployeeId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[AddressDetailes].[AddressName]', N'CountryName', N'COLUMN';
GO

DECLARE @var61 sysname;
SELECT @var61 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'PinCode');
IF @var61 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var61 + '];');
ALTER TABLE [dbo].[AddressDetailes] ALTER COLUMN [PinCode] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [AddressLine] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [City] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [State] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [Status] int NOT NULL DEFAULT 0;
GO

CREATE INDEX [IX_AddressDetailes_EmployeeId] ON [dbo].[AddressDetailes] ([EmployeeId]);
GO

ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241226040615_addcolumn_AddreshDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_BranchAddressDetails_CompanyBranchId] ON [dbo].[BranchAddressDetails] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241226041051_table_BrancAdrreshDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [FK_MinimumWages_Locations_LocationId];
GO

DROP INDEX [IX_MinimumWages_LocationId] ON [dbo].[MinimumWages];
GO

DECLARE @var62 sysname;
SELECT @var62 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MinimumWages]') AND [c].[name] = N'LocationId');
IF @var62 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [' + @var62 + '];');
ALTER TABLE [dbo].[MinimumWages] DROP COLUMN [LocationId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241226113623_RemoveKey_MinimumWages', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MinimumWages] ADD [BranchAddressDetailId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[MinimumWages] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[MinimumWages] ADD [MinimumWagesCategoryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_MinimumWages_BranchAddressDetailId] ON [dbo].[MinimumWages] ([BranchAddressDetailId]);
GO

CREATE INDEX [IX_MinimumWages_CompanyBranchId] ON [dbo].[MinimumWages] ([CompanyBranchId]);
GO

CREATE INDEX [IX_MinimumWages_MinimumWagesCategoryId] ON [dbo].[MinimumWages] ([MinimumWagesCategoryId]);
GO

ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_BranchAddressDetails_BranchAddressDetailId] FOREIGN KEY ([BranchAddressDetailId]) REFERENCES [dbo].[BranchAddressDetails] ([BranchAddressDetailId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241226114136_ColumnChnages_MinimumWages', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [FK_EmployeeContactDetailes_AddressDetailes_AddressId];
GO

DROP INDEX [IX_EmployeeContactDetailes_AddressId] ON [dbo].[EmployeeContactDetailes];
GO

DECLARE @var63 sysname;
SELECT @var63 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'AddressId');
IF @var63 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var63 + '];');
ALTER TABLE [dbo].[EmployeeContactDetailes] DROP COLUMN [AddressId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241228094950_RemoveAddresh_EmployeeContactDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [FK_MinimumWages_BranchAddressDetails_BranchAddressDetailId];
GO

ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [FK_MinimumWages_CompanyBranches_CompanyBranchId];
GO

DROP INDEX [IX_MinimumWages_BranchAddressDetailId] ON [dbo].[MinimumWages];
GO

DROP INDEX [IX_MinimumWages_CompanyBranchId] ON [dbo].[MinimumWages];
GO

DECLARE @var64 sysname;
SELECT @var64 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MinimumWages]') AND [c].[name] = N'BranchAddressDetailId');
IF @var64 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [' + @var64 + '];');
ALTER TABLE [dbo].[MinimumWages] DROP COLUMN [BranchAddressDetailId];
GO

DECLARE @var65 sysname;
SELECT @var65 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[MinimumWages]') AND [c].[name] = N'CompanyBranchId');
IF @var65 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[MinimumWages] DROP CONSTRAINT [' + @var65 + '];');
ALTER TABLE [dbo].[MinimumWages] DROP COLUMN [CompanyBranchId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241231133604_RemoveKey_Miniwages', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MinimumWages] ADD [LocationId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_MinimumWages_LocationId] ON [dbo].[MinimumWages] ([LocationId]);
GO

ALTER TABLE [dbo].[MinimumWages] ADD CONSTRAINT [FK_MinimumWages_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241231133949_locationkey_MiniWages', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_BonusParameters_UtilityFinancialYearId] ON [dbo].[BonusParameters] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241231134605_Table_BonuParameter', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_BonusRuleRates_DepartmentId] ON [dbo].[BonusRuleRates] ([DepartmentId]);
GO

CREATE INDEX [IX_BonusRuleRates_DesignationId] ON [dbo].[BonusRuleRates] ([DesignationId]);
GO

CREATE INDEX [IX_BonusRuleRates_MinimumWagesCategoryId] ON [dbo].[BonusRuleRates] ([MinimumWagesCategoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241231134837_Table_BonuRuleRate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_EmployeeEligibiltyDetails_BonusParameterId] ON [dbo].[EmployeeEligibiltyDetails] ([BonusParameterId]);
GO

CREATE INDEX [IX_EmployeeEligibiltyDetails_BonusRuleRateId] ON [dbo].[EmployeeEligibiltyDetails] ([BonusRuleRateId]);
GO

CREATE INDEX [IX_EmployeeEligibiltyDetails_EmployeeId] ON [dbo].[EmployeeEligibiltyDetails] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241231135220_Table_EmployeeEligibiltyDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_BonusCalculations_EmployeeEligibiltyDetailId] ON [dbo].[BonusCalculations] ([EmployeeEligibiltyDetailId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241231135453_Table_BonusCalculation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MinimumWagesCategories] ADD [Description] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250101114154_changes_minimumwagescategory', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MinimumWagesCategories] ADD [SerialNumber] int NULL;
GO

ALTER TABLE [dbo].[BonusRuleRates] ADD [CompanyBranchId] uniqueidentifier NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_BonusRuleRates_CompanyBranchId] ON [dbo].[BonusRuleRates] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[BonusRuleRates] ADD CONSTRAINT [FK_BonusRuleRates_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250104060302_Fk_BonusRuleRate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [FK_BonusRules_PayHeads_PayHeadId];
GO

DROP INDEX [IX_BonusRules_PayHeadId] ON [dbo].[BonusRules];
GO

DECLARE @var66 sysname;
SELECT @var66 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusRules]') AND [c].[name] = N'BonusRate');
IF @var66 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [' + @var66 + '];');
ALTER TABLE [dbo].[BonusRules] DROP COLUMN [BonusRate];
GO

DECLARE @var67 sysname;
SELECT @var67 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusRules]') AND [c].[name] = N'PayHeadId');
IF @var67 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusRules] DROP CONSTRAINT [' + @var67 + '];');
ALTER TABLE [dbo].[BonusRules] DROP COLUMN [PayHeadId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250106111748_RemoveColumn_BonusRule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusRules] ADD [CompanyBranchID] uniqueidentifier NULL;
GO

CREATE INDEX [IX_BonusRules_CompanyBranchID] ON [dbo].[BonusRules] ([CompanyBranchID]);
GO

ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_CompanyBranches_CompanyBranchID] FOREIGN KEY ([CompanyBranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250106113806_addfk_BonusRuleTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusRules] ADD [MinimumWagesCategoryId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_BonusRules_MinimumWagesCategoryId] ON [dbo].[BonusRules] ([MinimumWagesCategoryId]);
GO

ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250106115940_addfkminimumWages_BonusRuleTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusRules] ADD [DepartmentId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[BonusRules] ADD [DesignationId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_BonusRules_DepartmentId] ON [dbo].[BonusRules] ([DepartmentId]);
GO

CREATE INDEX [IX_BonusRules_DesignationId] ON [dbo].[BonusRules] ([DesignationId]);
GO

ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]);
GO

ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250106120543_fkDepartDesig_BonusRule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250107135104_removenull_bonusrule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusRuleRates_BonusRuleRateId];
GO

DROP INDEX [IX_EmployeeEligibiltyDetails_BonusRuleRateId] ON [dbo].[EmployeeEligibiltyDetails];
GO

DECLARE @var69 sysname;
SELECT @var69 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeEligibiltyDetails]') AND [c].[name] = N'BonusRuleRateId');
IF @var69 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [' + @var69 + '];');
ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP COLUMN [BonusRuleRateId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250109093554_Romve_RuleRateTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusParameters_BonusParameterId];
GO

DROP INDEX [IX_EmployeeEligibiltyDetails_BonusParameterId] ON [dbo].[EmployeeEligibiltyDetails];
GO

DECLARE @var70 sysname;
SELECT @var70 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeEligibiltyDetails]') AND [c].[name] = N'BonusParameterId');
IF @var70 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP CONSTRAINT [' + @var70 + '];');
ALTER TABLE [dbo].[EmployeeEligibiltyDetails] DROP COLUMN [BonusParameterId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110073621_RemoveBonusParameter', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [BonusRuleId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeEligibiltyDetails_BonusRuleId] ON [dbo].[EmployeeEligibiltyDetails] ([BonusRuleId]);
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD CONSTRAINT [FK_EmployeeEligibiltyDetails_BonusRules_BonusRuleId] FOREIGN KEY ([BonusRuleId]) REFERENCES [dbo].[BonusRules] ([BonusRuleId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110074103_AddBonusRul_EmployeeEligible', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [UtilityFinancialYearId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeEligibiltyDetails_UtilityFinancialYearId] ON [dbo].[EmployeeEligibiltyDetails] ([UtilityFinancialYearId]);
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD CONSTRAINT [FK_EmployeeEligibiltyDetails_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110083911_financialyear_employeeeligible', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var71 sysname;
SELECT @var71 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'City');
IF @var71 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var71 + '];');
ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [City];
GO

DECLARE @var72 sysname;
SELECT @var72 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'CountryName');
IF @var72 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var72 + '];');
ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [CountryName];
GO

DECLARE @var73 sysname;
SELECT @var73 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AddressDetailes]') AND [c].[name] = N'State');
IF @var73 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AddressDetailes] DROP CONSTRAINT [' + @var73 + '];');
ALTER TABLE [dbo].[AddressDetailes] DROP COLUMN [State];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110102209_removecolumnAddreshDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [CityId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [CountryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [StateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_AddressDetailes_CityId] ON [dbo].[AddressDetailes] ([CityId]);
GO

CREATE INDEX [IX_AddressDetailes_CountryId] ON [dbo].[AddressDetailes] ([CountryId]);
GO

CREATE INDEX [IX_AddressDetailes_StateId] ON [dbo].[AddressDetailes] ([StateId]);
GO

ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_Locations_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Locations] ([LocationId]);
GO

ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_Locations_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD CONSTRAINT [FK_AddressDetailes_Locations_StateId] FOREIGN KEY ([StateId]) REFERENCES [dbo].[Locations] ([LocationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110102650_addCoutrystateAddreshDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var74 sysname;
SELECT @var74 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'City');
IF @var74 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var74 + '];');
ALTER TABLE [dbo].[BranchAddressDetails] DROP COLUMN [City];
GO

DECLARE @var75 sysname;
SELECT @var75 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'CountryName');
IF @var75 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var75 + '];');
ALTER TABLE [dbo].[BranchAddressDetails] DROP COLUMN [CountryName];
GO

DECLARE @var76 sysname;
SELECT @var76 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'State');
IF @var76 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var76 + '];');
ALTER TABLE [dbo].[BranchAddressDetails] DROP COLUMN [State];
GO

DECLARE @var77 sysname;
SELECT @var77 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'AddressLine');
IF @var77 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var77 + '];');
ALTER TABLE [dbo].[BranchAddressDetails] ALTER COLUMN [AddressLine] nvarchar(max) NOT NULL;
ALTER TABLE [dbo].[BranchAddressDetails] ADD DEFAULT N'' FOR [AddressLine];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110115640_RemoveCol_BranchAddress', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var78 sysname;
SELECT @var78 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchAddressDetails]') AND [c].[name] = N'AddressLine');
IF @var78 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchAddressDetails] DROP CONSTRAINT [' + @var78 + '];');
ALTER TABLE [dbo].[BranchAddressDetails] ALTER COLUMN [AddressLine] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [CityId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [CountryId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [StateId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_BranchAddressDetails_CityId] ON [dbo].[BranchAddressDetails] ([CityId]);
GO

CREATE INDEX [IX_BranchAddressDetails_CountryId] ON [dbo].[BranchAddressDetails] ([CountryId]);
GO

CREATE INDEX [IX_BranchAddressDetails_StateId] ON [dbo].[BranchAddressDetails] ([StateId]);
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD CONSTRAINT [FK_BranchAddressDetails_Locations_CityId] FOREIGN KEY ([CityId]) REFERENCES [dbo].[Locations] ([LocationId]);
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD CONSTRAINT [FK_BranchAddressDetails_Locations_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Locations] ([LocationId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD CONSTRAINT [FK_BranchAddressDetails_Locations_StateId] FOREIGN KEY ([StateId]) REFERENCES [dbo].[Locations] ([LocationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250110120552_addmigration_BranchAddress', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusParameters] DROP CONSTRAINT [FK_BonusParameters_UtilityFinancialYears_UtilityFinancialYearId];
GO

DROP INDEX [IX_BonusParameters_UtilityFinancialYearId] ON [dbo].[BonusParameters];
GO

DECLARE @var79 sysname;
SELECT @var79 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BonusParameters]') AND [c].[name] = N'UtilityFinancialYearId');
IF @var79 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BonusParameters] DROP CONSTRAINT [' + @var79 + '];');
ALTER TABLE [dbo].[BonusParameters] DROP COLUMN [UtilityFinancialYearId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250111034227_removekey_bonusparameter', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusParameters] ADD [EffectiveDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250111035126_addcolumn_bonusparameter', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusRules] ADD [BonusParameterId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[BonusRules] ADD [EffectiveDate] datetime2 NULL;
GO

CREATE INDEX [IX_BonusRules_BonusParameterId] ON [dbo].[BonusRules] ([BonusParameterId]);
GO

ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_BonusParameters_BonusParameterId] FOREIGN KEY ([BonusParameterId]) REFERENCES [dbo].[BonusParameters] ([BonusParameterId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250111040720_NewColumnAdd_BonusRuleTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Google_Users] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [ProfilePicture] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Google_Users] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250124091659_Googleuser', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendenceSources] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250128080309_AddstatusColumninAttendencesource', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var80 sysname;
SELECT @var80 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateMappings]') AND [c].[name] = N'PayHeadValue');
IF @var80 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateMappings] DROP CONSTRAINT [' + @var80 + '];');
ALTER TABLE [dbo].[PayHeadTemplateMappings] ALTER COLUMN [PayHeadValue] nvarchar(max) NULL;
GO

DECLARE @var81 sysname;
SELECT @var81 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplateMappings]') AND [c].[name] = N'PayHeadCalculationBasedOnFixedOrPercent');
IF @var81 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplateMappings] DROP CONSTRAINT [' + @var81 + '];');
ALTER TABLE [dbo].[PayHeadTemplateMappings] ALTER COLUMN [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250130103008_updatePayheadtemplteMappingnull', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [HolidayMasters] ADD [status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250218080201_Addstatuscolumninholidaymaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [Status] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250218105058_Adstatuscolumninleavetypemasterandleavesettingmaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [EMICalculationBasis] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250219063403_UpdatedColumn_LoanPayment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('12fa1336-63f0-4ac0-8fcf-006ee1297141', N'User Roles And Permissions', N'userRolesAndPermissions', NULL, N'/userRolesAndPermissions', N'Testing', 1),
('22144069-4752-4c14-af1c-000beeb4f11c', N'Employee', N'Employee', NULL, N'/employee', N'Testing', 1),
('2586cdc2-a5ec-4b6f-ad39-3e8751d39622', N'Pay', N'Pay', NULL, N'/perquisites', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc3', N'Bonus', N'Bonus', NULL, N'/bonus', N'Testing', 1),
('96c848a7-e087-43ec-ad31-a67fa5904bcf', N'Salary', N'Salary', NULL, N'/salary', N'Testing', 1),
('98adc918-bb66-4f65-8652-ac0c02fcc577', N'Income Tax', N'IncomeTax', NULL, N'/investment', N'Testing', 1),
('a02167e2-a61e-44a1-8310-e0a08a71888f', N'Reimbursement', N'Reimbursement', NULL, N'/reimbursement', N'Testing', 1),
('adc1ec46-6c68-410a-b198-a128ab856b31', N'Loan', N'Loan', NULL, N'/loan', N'Testing', 1),
('c88b9bd6-14a4-4e72-9781-a465aabb3576', N'Attendance & Leave', N'Attendance & Leave', NULL, N'/attendance', N'Testing', 1),
('d4769139-c09e-4284-9083-9f79740c118a', N'Reports', N'Reports', NULL, N'/Reports', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee184', N'Master', N'Master', NULL, N'/master', N'Testing', 1),
('fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'Settings', N'Settings', NULL, N'/company', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('0fd66e6f-2a64-468c-b5fb-6f3516e41011', N'Investment Section', N'InvestmentSection', '98adc918-bb66-4f65-8652-ac0c02fcc577', N'/investment/investment', N'Testing', 1),
('1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4', N'Upload', N'Upload', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employee/addEmployeeAttendance', N'Testing', 1),
('22244069-4752-4c14-af1c-000beeb4f11c', N'List', N'List', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/employeesList', N'Testing', 1),
('22344069-4752-4c14-af1c-000beeb4f11c', N'CTC', N'CTC', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/employeeCTC', N'Testing', 1),
('22444069-4752-4c14-af1c-000beeb4f11c', N'Supervisor', N'Supervisor', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/supervisor', N'Testing', 1),
('2686cdc2-a5ec-4b6f-ad39-3e8751d39622', N'Perquisite', N'Perquisite', '2586cdc2-a5ec-4b6f-ad39-3e8751d39622', N'/perquisites/perquisiteHead', N'Testing', 1),
('38e2bbca-b8c8-428f-939d-03871711d808', N'Other Sources Of Income Head', N'OtherSourcesOfIncomeHead', '98adc918-bb66-4f65-8652-ac0c02fcc577', N'/investment/otherSourcesOfIncomeHead', N'Testing', 1),
('494cad6f-030b-4d89-9f2a-d24025e256d3', N'Role Master', N'RoleMaster', '12fa1336-63f0-4ac0-8fcf-006ee1297141', N'/userRolesAndPermissions/roles', N'Testing', 1),
('4a7c9836-103d-4f48-ae19-b5d0cc4ce313', N'Reimberment Type', N'reimbursementType', 'a02167e2-a61e-44a1-8310-e0a08a71888f', N'/reimbursement/reimbursement-list', N'Testing', 1),
('5363ce6f-3e23-4a46-9db3-25e2ab750888', N'SourceMaster', N'SourceMaster', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/source-master', N'Testing', 1),
('7c410b14-e4ce-4807-94e5-f061240b0f7c', N'LeaveMasterSetting', N'LeaveMasterSetting', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/leavemaster-list', N'Testing', 1),
('7ca4ca7a-adde-4f79-bbb9-4a8d25396d33', N'Investment Option', N'InvestmentOption', '98adc918-bb66-4f65-8652-ac0c02fcc577', N'/investment/investmentOption', N'Testing', 1),
('8192f58e-1f96-4c34-8068-73f68a0cf4aa', N'Other Sources Of Income Amount', N'OtherSourcesOfIncomeAmount', '98adc918-bb66-4f65-8652-ac0c02fcc577', N'/investment/otherSourcesOfIncomeAmount', N'Testing', 1),
('8b35e287-cc2d-438a-b2e6-eeb45f233c70', N'SupervisorAttendanceDashboard', N'SupervisorAttendanceDashboard', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/supervisor-attedance-leave-dashboard', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc4', N'Configuration', N'Configuration', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/bonus-list', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc5', N'BonusRules', N'BonusRules', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/bonus-rate-list', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc6', N'Employee Eligibility', N'EmployeeEligibility', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/employee-eligibility-list', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc7', N'Management Bonus Report', N'ManagementBonusReport', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/management-bonus-report', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc8', N'Statutory Bonus', N'StatutoryBonus', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/statutory-bonus-report', N'Testing', 1),
('8fd3abad-5d17-485a-b192-c91521820bc9', N'Bonus Freeze', N'BonusFreeze', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/bonus-freeze-list', N'Testing', 1),
('904bb248-7963-449e-9eb6-d8dfbec79e8e', N'View', N'View', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employee/employeeAttendance', N'Testing', 1),
('929e181f-7cb1-433c-9c0e-4910570765da', N'LeaveMaster', N'LeaveMaster', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/leave-master-list', N'Testing', 1),
('934d66ea-ddb6-4ccc-a416-a302951cb6ae', N'Loan List', N'LoanList', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'loan/loan', N'Testing', 1),
('94fe850f-d059-48f2-8c2d-6833d256962b', N'Approval', N'Approval', 'a02167e2-a61e-44a1-8310-e0a08a71888f', N'/reimbursement/ApproveReimbusementRequest', N'Testing', 1),
('95c848a7-e087-43ec-ad31-a67fa5904bcf', N'Salary Freeze', N'SalaryFreeze', '96c848a7-e087-43ec-ad31-a67fa5904bcf', N'/salary/salaryFreezeList', N'Testing', 1),
('97c848a7-e087-43ec-ad31-a67fa5904bcf', N'Salary Defination', N'SalaryDefination', '96c848a7-e087-43ec-ad31-a67fa5904bcf', N'/salary/salaryy', N'Testing', 1),
('98c848a7-e087-43ec-ad31-a67fa5904bcf', N'Salary Slip', N'SalarySlip', '96c848a7-e087-43ec-ad31-a67fa5904bcf', N'/salary/salarySlip', N'Testing', 1),
('99c848a7-e087-43ec-ad31-a67fa5904bcf', N'Salary Report', N'SalaryReport', '96c848a7-e087-43ec-ad31-a67fa5904bcf', N'/salary/reportsalary', N'Testing', 1),
('9ff760b9-d689-4595-a8d7-3ff0443ac3f9', N'RegularizationMaster', N'RegularizationMaster', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/regularization-list', N'Testing', 1),
('a40d4470-4277-4f37-9dc8-8499408806a8', N'MenuMaster', N'MenuMaster', '12fa1336-63f0-4ac0-8fcf-006ee1297141', N'//MenuMaster/MenuMasterList', N'Testing', 1),
('b478a86d-ec26-4a63-94b2-0beb8b5be8dc', N'MIS Report', N'Reimbursement MIS', 'a02167e2-a61e-44a1-8310-e0a08a71888f', N'/reimbursement/mis-report', N'Testing', 1),
('b557182d-0b0e-4119-b177-153a22ef9b3a', N'Reimbersament Limit', N'reimbursementLimit', 'a02167e2-a61e-44a1-8310-e0a08a71888f', N'/reimbursement/ReimbursementLimitComponen', N'Testing', 1),
('c6dd7c37-88f2-4235-8094-4e4a0b4495b8', N'MenuRole', N'MenuRole', '12fa1336-63f0-4ac0-8fcf-006ee1297141', N'/MenuMaster/MenuRoleMapping', N'Testing', 1),
('d3769139-c09e-4284-9083-9f79740c118a', N'Basic', N'Basic', 'd4769139-c09e-4284-9083-9f79740c118a', N'/payRoll/salaryreport', N'Testing', 1),
('d3d6b137-8187-4841-8825-c0536965c55e', N'EmployeeAttendanceDashboard', N'EmployeeAttendanceDashboard', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/employee-attedance-dashboard', N'Testing', 1),
('d5769139-c09e-4284-9083-9f79740c118a', N'Education', N'Education', 'd4769139-c09e-4284-9083-9f79740c118a', N'/employee/educationDetailreport', N'Testing', 1),
('d6769139-c09e-4284-9083-9f79740c118a', N'Contact', N'Contact', 'd4769139-c09e-4284-9083-9f79740c118a', N'/employee/contactListReport', N'Testing', 1),
('d7769139-c09e-4284-9083-9f79740c118a', N'Family', N'Family', 'd4769139-c09e-4284-9083-9f79740c118a', N'/employee/familyDetailReport', N'Testing', 1),
('d7833f80-6e5a-4442-85fe-7b59b4d8abd6', N'Investment Amount', N'InvestmentAmount', '98adc918-bb66-4f65-8652-ac0c02fcc577', N'/investment/itInvestmentAmount', N'Testing', 1),
('d8769139-c09e-4284-9083-9f79740c118a', N'Nominee', N'Nominee', 'd4769139-c09e-4284-9083-9f79740c118a', N'/employee/nomineeDetailReport', N'Testing', 1),
('de768a2c-349d-4345-ba10-2e09658c4358', N'Repayment', N'Repayment', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'/loan/loanRepaymentList', N'Testing', 1),
('df65a9d2-1413-4e71-bc21-43cd4cc73e78', N'Request', N'Request', 'a02167e2-a61e-44a1-8310-e0a08a71888f', N'/reimbursement/reimbursement-request', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('df66588c-8e38-4124-ba99-16d7ca9ee185', N'Currency', N'Currency', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/currency', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee186', N'Location Type', N'LocationType', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/locationType', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee187', N'Lacation', N'Lacation', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/location', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee188', N'Department', N'Department', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/department', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee189', N'Designation', N'Designation', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/designation', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee190', N'PayHead', N'PayHead', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/payRoll/payHead', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee191', N'PayHead Group', N'PayHeadGroup', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/payRoll/payHeadGroup', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee192', N'PayHead Template', N'PayHeadTemplate', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/payRoll/payHeadTemplate', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee193', N'Nominee Type', N'NomineeType', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/nomineeType', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee194', N'Minimun Wages', N'MinimunWages', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/minimumWages', N'Testing', 1),
('df66588c-8e38-4124-ba99-16d7ca9ee195', N'Minimum Wages Category', N'MinimumWagesCategory', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/minimumWagesCategory', N'Testing', 1),
('e53cde3a-cb5f-4bbc-972f-a3bb62cabb55', N'SourceMaster', N'SourceMaster', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/source-master', N'Testing', 1),
('f310197b-f0fd-4e96-bc3d-0e3cfae31029', N'Finacial Dashboard', N'FinancialDashboard', 'a02167e2-a61e-44a1-8310-e0a08a71888f', N'/reimbursement/finance-dashboard', N'Testing', 1),
('fc79a019-bd0c-45d9-907c-2c50034926bf', N'Laon Payment', N'LoanPayment', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'/loan/employeeLoanPayment', N'Testing', 1),
('fc8fbf4e-c455-4c9d-a8bd-1707eb247043', N'Companygroup', N'Companygroup', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/company/companyGroup', N'Testing', 1),
('fc8fbf4e-c455-4c9d-a8bd-1707eb247044', N'Company', N'Company', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/company/list', N'Testing', 1),
('fc8fbf4e-c455-4c9d-a8bd-1707eb247045', N'FinancialYear', N'FinancialYear', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/utility/utility', N'Testing', 1),
('fc8fbf4e-c455-4c9d-a8bd-1707eb247046', N'Custom Formula', N'CustomFormula', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/payRoll/customformula', N'Testing', 1),
('fc8fbf4e-c455-4c9d-a8bd-1707eb247047', N'Start Tracing', N'StartTracing', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/company/tracing-view', N'Testing', 1),
('fdd6ce20-2528-466c-a0d6-4291c2e913ed', N'HolidayMaster', N'HolidayMaster', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/holiday-master', N'Testing', 1),
('fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492', N'Other Sources Of Income Amount', N'OtherSourcesOfIncomeAmount', '98adc918-bb66-4f65-8652-ac0c02fcc577', N'/investment/otherSourcesOfIncomeAmount', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250219120126_MenumasterData_Database', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
    SET IDENTITY_INSERT [dbo].[Role] ON;
INSERT INTO [dbo].[Role] ([RoleID], [Remarks], [RoleDisplayName], [RoleName], [Status])
VALUES ('12488b66-6c5b-46fe-f2d3-08dd49ca0c67', N'Testing', N'HR', N'HR', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
    SET IDENTITY_INSERT [dbo].[Role] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
    SET IDENTITY_INSERT [dbo].[Role] ON;
INSERT INTO [dbo].[Role] ([RoleID], [Remarks], [RoleDisplayName], [RoleName], [Status])
VALUES ('24c37ee9-70f2-4ac0-fa83-08dd49b50109', N'Testing', N'Admin', N'Admin', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
    SET IDENTITY_INSERT [dbo].[Role] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250219120459_RoleData_Database', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('11488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee184', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('12488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee185', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('13488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee186', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('14488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee187', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('15488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee188', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('16488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee189', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('17488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee190', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('18488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee191', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('19488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee192', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('21488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee193', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('22488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee195', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('23488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee194', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('24488b66-6c5b-46fe-f2d3-08dd49ca0c67', '22144069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('25488b66-6c5b-46fe-f2d3-08dd49ca0c67', '22244069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('26488b66-6c5b-46fe-f2d3-08dd49ca0c67', '22344069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('27488b66-6c5b-46fe-f2d3-08dd49ca0c67', '22444069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('28488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc3', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('29488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc4', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('30488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc5', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('31488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc6', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('32488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc7', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('33488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc8', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('34488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc9', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('35488b66-6c5b-46fe-f2d3-08dd49ca0c67', '96c848a7-e087-43ec-ad31-a67fa5904bcf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('36488b66-6c5b-46fe-f2d3-08dd49ca0c67', '97c848a7-e087-43ec-ad31-a67fa5904bcf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('37488b66-6c5b-46fe-f2d3-08dd49ca0c67', '98c848a7-e087-43ec-ad31-a67fa5904bcf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('38488b66-6c5b-46fe-f2d3-08dd49ca0c67', '99c848a7-e087-43ec-ad31-a67fa5904bcf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('39488b66-6c5b-46fe-f2d3-08dd49ca0c67', '95c848a7-e087-43ec-ad31-a67fa5904bcf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('40488b66-6c5b-46fe-f2d3-08dd49ca0c67', '2586cdc2-a5ec-4b6f-ad39-3e8751d39622', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('41488b66-6c5b-46fe-f2d3-08dd49ca0c67', '2686cdc2-a5ec-4b6f-ad39-3e8751d39622', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('42488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd4769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('43488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd3769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('44488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd5769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('45488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd6769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('46488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd7769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('47488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd8769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('48488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'adc1ec46-6c68-410a-b198-a128ab856b31', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('49488b66-6c5b-46fe-f2d3-08dd49ca0c67', '934d66ea-ddb6-4ccc-a416-a302951cb6ae', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('50488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc79a019-bd0c-45d9-907c-2c50034926bf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('51488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'de768a2c-349d-4345-ba10-2e09658c4358', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('52488b66-6c5b-46fe-f2d3-08dd49ca0c67', '98adc918-bb66-4f65-8652-ac0c02fcc577', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('53488b66-6c5b-46fe-f2d3-08dd49ca0c67', '0fd66e6f-2a64-468c-b5fb-6f3516e41011', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('54488b66-6c5b-46fe-f2d3-08dd49ca0c67', '7ca4ca7a-adde-4f79-bbb9-4a8d25396d33', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('55488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd7833f80-6e5a-4442-85fe-7b59b4d8abd6', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('56488b66-6c5b-46fe-f2d3-08dd49ca0c67', '38e2bbca-b8c8-428f-939d-03871711d808', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('57488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8192f58e-1f96-4c34-8068-73f68a0cf4aa', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('58488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('59488b66-6c5b-46fe-f2d3-08dd49ca0c67', '12fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('60488b66-6c5b-46fe-f2d3-08dd49ca0c67', '494cad6f-030b-4d89-9f2a-d24025e256d3', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('61488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a40d4470-4277-4f37-9dc8-8499408806a8', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('62488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('63488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a02167e2-a61e-44a1-8310-e0a08a71888f', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('64488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'b478a86d-ec26-4a63-94b2-0beb8b5be8dc', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('65488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'b557182d-0b0e-4119-b177-153a22ef9b3a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('66488b66-6c5b-46fe-f2d3-08dd49ca0c67', '4a7c9836-103d-4f48-ae19-b5d0cc4ce313', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('67488b66-6c5b-46fe-f2d3-08dd49ca0c67', '94fe850f-d059-48f2-8c2d-6833d256962b', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('68488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'f310197b-f0fd-4e96-bc3d-0e3cfae31029', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('69488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df65a9d2-1413-4e71-bc21-43cd4cc73e78', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('70488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('71488b66-6c5b-46fe-f2d3-08dd49ca0c67', '904bb248-7963-449e-9eb6-d8dfbec79e8e', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('72488b66-6c5b-46fe-f2d3-08dd49ca0c67', '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('73488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'e53cde3a-cb5f-4bbc-972f-a3bb62cabb55', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74488b66-6c5b-46fe-f2d3-08dd49ca0c67', '5363ce6f-3e23-4a46-9db3-25e2ab750888', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('75488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fdd6ce20-2528-466c-a0d6-4291c2e913ed', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('76488b66-6c5b-46fe-f2d3-08dd49ca0c67', '9ff760b9-d689-4595-a8d7-3ff0443ac3f9', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('77488b66-6c5b-46fe-f2d3-08dd49ca0c67', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('78488b66-6c5b-46fe-f2d3-08dd49ca0c67', '7c410b14-e4ce-4807-94e5-f061240b0f7c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('79488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd3d6b137-8187-4841-8825-c0536965c55e', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('80488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e287-cc2d-438a-b2e6-eeb45f233c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('81488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('82488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247043', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('83488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247044', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('84488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('85488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247046', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('86488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247047', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250220101352_RoleMenuData_Database', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeStatutoryIdentityNos] ADD [TDSRegime] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250220102149_EmployeeStatutaryCol_add', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'TDS', [MenuName] = N'TDS', [MenuPath] = N'/employee/employeeTdsList'
WHERE [MenuID] = '22444069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250225060727_TDS_MenuDAta', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [EIDNumber] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[CompanyStatutoryIdentities] ADD [TradeNumber] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250227053500_addedcolumninCompanystaturitytable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBankDetailes] ADD [IBANNumber] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250227054343_addedcolumninEmployeebankdetailtable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/reimbursement/ReimbursementLimitComponent'
WHERE [MenuID] = 'b557182d-0b0e-4119-b177-153a22ef9b3a';
SELECT @@ROWCOUNT;

GO

CREATE INDEX [IX_BankMasters_CityId] ON [dbo].[BankMasters] ([CityId]);
GO

CREATE INDEX [IX_BankMasters_CountryId] ON [dbo].[BankMasters] ([CountryId]);
GO

CREATE INDEX [IX_BankMasters_CurrencyId] ON [dbo].[BankMasters] ([CurrencyId]);
GO

CREATE INDEX [IX_BankMasters_StateId] ON [dbo].[BankMasters] ([StateId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250307045840_BankMaster_Table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var82 sysname;
SELECT @var82 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBankDetailes]') AND [c].[name] = N'BranchName');
IF @var82 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBankDetailes] DROP CONSTRAINT [' + @var82 + '];');
ALTER TABLE [dbo].[EmployeeBankDetailes] ALTER COLUMN [BranchName] nvarchar(max) NULL;
GO

DECLARE @var83 sysname;
SELECT @var83 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBankDetailes]') AND [c].[name] = N'Bank');
IF @var83 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBankDetailes] DROP CONSTRAINT [' + @var83 + '];');
ALTER TABLE [dbo].[EmployeeBankDetailes] ALTER COLUMN [Bank] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeeBankDetailes] ADD [BankMasterId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_EmployeeBankDetailes_BankMasterId] ON [dbo].[EmployeeBankDetailes] ([BankMasterId]);
GO

ALTER TABLE [dbo].[EmployeeBankDetailes] ADD CONSTRAINT [FK_EmployeeBankDetailes_BankMasters_BankMasterId] FOREIGN KEY ([BankMasterId]) REFERENCES [dbo].[BankMasters] ([BankMasterId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250307074548_addCol_EmployeebankDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] ADD [AdjustForDST] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [dbo].[Companies] ADD [TimeDisplayFormat] nvarchar(20) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Companies] ADD [TimeFormat] nvarchar(10) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Companies] ADD [Timezone] nvarchar(100) NOT NULL DEFAULT N'';
GO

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
GO

CREATE INDEX [IX_CompanySetting_CompanyId] ON [CompanySetting] ([CompanyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250308061617_updatecolumnincompanytable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var84 sysname;
SELECT @var84 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'SecondaryMobileNo');
IF @var84 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var84 + '];');
ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [SecondaryMobileNo] nvarchar(max) NULL;
GO

DECLARE @var85 sysname;
SELECT @var85 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'ExtensionNo');
IF @var85 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var85 + '];');
ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [ExtensionNo] int NULL;
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [FloorNumber] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [SeatingType] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250310065708_EmployeeContactDetail_ColAdd', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('df66588c-8e38-4124-ba99-16d7ca9ee196', N'Bank', N'BankMaster', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/bankMasterList', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250310073232_BankMaste_MenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeCtcs] ADD [MonthlyCtcAmount] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250311065629_MonthCTcCol_addEmployeeCtc', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [Group] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250312073336_colAdd_EmployeeBasicDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var86 sysname;
SELECT @var86 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeContactDetailes]') AND [c].[name] = N'ExtensionNo');
IF @var86 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeContactDetailes] DROP CONSTRAINT [' + @var86 + '];');
ALTER TABLE [dbo].[EmployeeContactDetailes] ALTER COLUMN [ExtensionNo] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250312084554_DatatypeChange_Contactdetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeContactDetailes] ADD [Remark] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250312110548_Remark_EmployeeContactDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeFamilyContactDetailes] ADD [EmergencyContactNumber] bit NULL;
GO

ALTER TABLE [dbo].[EmployeeFamilyContactDetailes] ADD [Remark] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250312111023_EmployeeFamilyContactdetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[dbo].[EmployeeBasicDetailes].[Group]', N'GroupLeader', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250313021116_EmployeeBasicDetail_GoupLeader', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var87 sysname;
SELECT @var87 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Locations]') AND [c].[name] = N'PinCode');
IF @var87 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Locations] DROP CONSTRAINT [' + @var87 + '];');
ALTER TABLE [dbo].[Locations] DROP COLUMN [PinCode];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250313053456_RemovePinCode_Location', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var88 sysname;
SELECT @var88 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeCtcs]') AND [c].[name] = N'CtcAmount');
IF @var88 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeCtcs] DROP CONSTRAINT [' + @var88 + '];');
ALTER TABLE [dbo].[EmployeeCtcs] ALTER COLUMN [CtcAmount] decimal(18,6) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250313055938_EmployeeCtcdetail_ChcangeCapacity', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var89 sysname;
SELECT @var89 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeCtcDetails]') AND [c].[name] = N'Value');
IF @var89 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeCtcDetails] DROP CONSTRAINT [' + @var89 + '];');
ALTER TABLE [dbo].[EmployeeCtcDetails] ALTER COLUMN [Value] decimal(18,6) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250313060810_EmployeeCtcdetailvalue_CapacityDecimal', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var90 sysname;
SELECT @var90 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SalaryDetails]') AND [c].[name] = N'Amount');
IF @var90 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SalaryDetails] DROP CONSTRAINT [' + @var90 + '];');
ALTER TABLE [dbo].[SalaryDetails] ALTER COLUMN [Amount] decimal(18,6) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250313061119_EmployeeSalaryDetail_TypeChnage', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO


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
                    C.CompanyId,   
                    C.CompanyName,

                    CB.CompanyBranchId, 
                    CB.CompanyBranchName,

                    --E.PostedInCity,
                    E.DateOfJoining,
                    E.DateOfExit,
                    EP.GenderId,
                    EP.EmployeeDob,
                    EP.MaritalStatus,
                    EP.EmployeeNationality AS EmployeeNationality,
                    EP.EmployeeBloodGroup AS EmployeeBloodGroup,
                     D.DepartmentId, 
                    D.DepartmentName,
                     DS.DesignationId,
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
                    ES.EmployeeUanno,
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
                       AND EFC.Status = 1) AS EmergencyContactNumber,

                    (SELECT TOP 1 RIGHT(EmployeeQualification, LEN(EmployeeQualification) - 12)
                     FROM EmployeeEducationDetails EE
                     WHERE EE.EmployeeId = E.EmployeeId
                       AND EE.EmployeeQualification LIKE 'Educational%'
                     ORDER BY EE.EmployeeYearOfPassing DESC) AS EmployeeQualification,

                    (SELECT TOP 1 RIGHT(EmployeeQualification, LEN(EmployeeQualification) - 13)
                     FROM EmployeeEducationDetails EE
                     WHERE EE.EmployeeId = E.EmployeeId
                       AND EE.EmployeeQualification LIKE 'Professional%'
                     ORDER BY EE.EmployeeYearOfPassing DESC) AS ProfessionaleQualification,


                    (
                     SELECT 
                         CAST(DATEDIFF(DAY, PE.DateOfJoining, PE.DateOfExit) / 365.25 AS DECIMAL(10,2))
                     FROM PfPreviousEmployeeDetails PE
                     WHERE PE.EmployeeId = E.EmployeeId
                     ORDER BY PE.DateOfExit DESC
                     OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY
                      ) AS PreviousExperience,

                   CAST(DATEDIFF(DAY, E.DateOfJoining, GETDATE()) / 365.25 AS DECIMAL(10,2)) AS ExperinceWithCurrentCompany,


                    CAST((
                    COALESCE((
                        SELECT DATEDIFF(DAY, PE.DateOfJoining, PE.DateOfExit)
                        FROM PfPreviousEmployeeDetails PE
                        WHERE PE.EmployeeId = E.EmployeeId
                        ORDER BY PE.DateOfExit DESC
                        OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY
                    ), 0) + DATEDIFF(DAY, E.DateOfJoining, GETDATE())
                ) / 365.25 AS DECIMAL(10,2)) AS TotalExperience


                FROM 
                  
                    EmployeeBasicDetailes E
                LEFT JOIN Companies C ON E.CompanyId = C.CompanyId
                LEFT JOIN CompanyBranches CB ON E.CompanyBranchId = CB.CompanyBranchId
                LEFT JOIN Departments D ON E.DepartmentId = D.DepartmentId
                LEFT JOIN Designations DS ON E.DesignationId = DS.DesignationId
                LEFT JOIN EmployeeBasicDetailes M ON E.ManagerId = M.EmployeeId
                LEFT JOIN EmployeeContactDetailes EC ON E.EmployeeId = EC.EmployeeId
                LEFT JOIN EmployeeStatutoryIdentityNos ES ON E.EmployeeId = ES.EmployeeId
                LEFT JOIN EmployeePersonalDetails EP ON E.EmployeeId = EP.EmployeeId;
            
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250313093331_View_EmployeeExtensionReports', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('d2769139-c09e-4284-9083-9f79740c118a', N'Manpower', N'ManpowerReport', 'd4769139-c09e-4284-9083-9f79740c118a', N'/payRoll/manpowerReport', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('d9769139-c09e-4284-9083-9f79740c118a', N'Extension', N'ExtensionReport', 'd4769139-c09e-4284-9083-9f79740c118a', N'/payRoll/extensionReport', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('47288b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd2769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('47388b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd9769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250315101718_MenPowerAndExtention_MenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [MovementTimeUnix] bigint NOT NULL DEFAULT CAST(0 AS bigint);
GO


                UPDATE dbo.EmployeeMovements 
                SET MovementTimeUnix = DATEDIFF(SECOND, '1970-01-01', MovementTime)
GO

DECLARE @var91 sysname;
SELECT @var91 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'MovementTime');
IF @var91 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var91 + '];');
ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [MovementTime];
GO

EXEC sp_rename N'[dbo].[EmployeeMovements].[MovementTimeUnix]', N'MovementTime', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250318055829_EmployeeMom_ChgMomomentTime', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AddressDetailes] ADD [AddressType] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250321092750_EmployeeAddresh_ColAdd', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] ADD [IncludeInSalarySlip] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250322081604_IncludeInSalarySlipcolumninpayhead', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER SCHEMA [dbo] TRANSFER [RoleClaims];
GO

ALTER SCHEMA [dbo] TRANSFER [RegularizationTypeMasters];
GO

ALTER SCHEMA [dbo] TRANSFER [HolidayMasters];
GO

ALTER SCHEMA [dbo] TRANSFER [EmployeeRoles];
GO

ALTER SCHEMA [dbo] TRANSFER [EmployeeLogins];
GO

ALTER SCHEMA [dbo] TRANSFER [EmployeeEsiDetails];
GO

ALTER SCHEMA [dbo] TRANSFER [EmployeeClaims];
GO

ALTER SCHEMA [dbo] TRANSFER [CompanySetting];
GO

ALTER SCHEMA [dbo] TRANSFER [AttendanceRegularizationRequests];
GO

ALTER SCHEMA [dbo] TRANSFER [AspNetUserTokens];
GO

ALTER SCHEMA [dbo] TRANSFER [AspNetUserRoles];
GO

ALTER SCHEMA [dbo] TRANSFER [AspNetRoles];
GO

ALTER TABLE [dbo].[AttendenceSources] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[AttendenceSources] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[AttendenceSources] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[AttendenceSources] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250323132926_addedbaseentityinAttandanceSource', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [MonthlySalaryAmount] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326053421_Col_AddSalaryTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326061419_chnagedatatypehilidaymaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [HolidayMasters] ADD [Date_temp] bigint NOT NULL DEFAULT CAST(0 AS bigint);
GO


            UPDATE HolidayMasters 
            SET Date_temp = DATEDIFF(SECOND, '1970-01-01', Date)
        
GO

DECLARE @var92 sysname;
SELECT @var92 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HolidayMasters]') AND [c].[name] = N'Date');
IF @var92 IS NOT NULL EXEC(N'ALTER TABLE [HolidayMasters] DROP CONSTRAINT [' + @var92 + '];');
ALTER TABLE [HolidayMasters] DROP COLUMN [Date];
GO

EXEC sp_rename N'[HolidayMasters].[Date_temp]', N'Date', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326085426_changedatatypelonginholidaymaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO


       CREATE VIEW PFAndESIReport AS
    SELECT 
    S.SalaryID,
    E.EmployeeId,
    E.EmployeeCode,
    E.PayCode,
    CONCAT(
        E.EmployeeFirstName, ' ',
        ISNULL(E.EmployeeMiddleName + ' ', ''), 
        E.EmployeeLastName
    ) AS EmployeeName,
    C.CompanyName AS CompanyName, 
	CB.CompanyBranchName As BranchName,
	D.DepartmentName,
    DS.DesignationName,
    ES.EmployeePanno AS PAN,
	ES.EmployeeUanno AS UAN,
	ES.EmployeePfno AS PF,
	ES.EmployeeEsino AS ESI,
    CSI.CompanyPfNo AS CompanyPFNo, 
    CSI.CompanyEsiNo AS CompanyEsiNo, 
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


    (SELECT Top (1) EA.TotalDaysPayable
     FROM EmployeeAttendances EA
     WHERE EA.EmployeeId = E.EmployeeId
       AND EA.AttendanceYear = S.SalaryYear
       AND EA.AttendanceMonth = S.Month
      ) AS TotalDaysPayable,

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
    Companies C ON CB.CompanyId = C.CompanyId 
LEFT JOIN 
    EmployeeStatutoryIdentityNos ES ON E.EmployeeId = ES.EmployeeId
LEFT JOIN 
    Departments D ON E.DepartmentId = D.DepartmentId
LEFT JOIN 
    Designations DS ON E.DesignationId = DS.DesignationId
LEFT JOIN 
    CompanyStatutoryIdentities CSI ON CB.CompanyBranchId = CSI.CompanyBranchId
        
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250326100817_PFAndESIReportVIEW', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [MinimumWagesCategoryId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_EmployeeBasicDetailes_MinimumWagesCategoryId] ON [dbo].[EmployeeBasicDetailes] ([MinimumWagesCategoryId]);
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250328053908_SkillCategorey_EmpMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [MonthlySalaryDeduction] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[Salaries] ADD [MonthlySalaryNetAmount] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250328055922_colladd_EmplSalary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('d1169139-c09e-4284-9083-9f79740c118a', N'ESI', N'ESI Report', 'd4769139-c09e-4284-9083-9f79740c118a', N'/payRoll/esiReport', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('d1769139-c09e-4284-9083-9f79740c118a', N'PF', N'PFReport', 'd4769139-c09e-4284-9083-9f79740c118a', N'/payRoll/pfReport', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('41188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd1169139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('47188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'd1769139-c09e-4284-9083-9f79740c118a', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250328115146_PFAndESI_MenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[SalaryFreezings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[SalaryFreezings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[SalaryFreezings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[SalaryFreezings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[RegularizationTypeMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadTemplateMappings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadSlabs] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadSlabMappings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadGroupMappings] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[PayHeadCalculations] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[MinimumWagesCategories] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[MinimumWagesCategories] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[MinimumWagesCategories] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[MinimumWagesCategories] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[MinimumWages] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[MinimumWages] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[MinimumWages] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[MinimumWages] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[HolidayMasters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[HolidayMasters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[HolidayMasters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[HolidayMasters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeRoles] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeRoles] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeRoles] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeRoles] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeReimbursements] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeReimbursements] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeReimbursements] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeReimbursements] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[CustomFormulas] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[CustomFormulas] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[CustomFormulas] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[CustomFormulas] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[Currencies] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Currencies] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[Currencies] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Currencies] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[CompanySetting] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[CompanySetting] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[CompanySetting] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[CompanySetting] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BranchAddressDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusRules] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusRules] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusRules] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusRules] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusRuleRates] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusRuleRates] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusRuleRates] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusRuleRates] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusParameters] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusParameters] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusParameters] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusParameters] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusCalculations] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusCalculations] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusCalculations] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusCalculations] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250330113743_BaseClass_AddInMOdel', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanDues] ADD [ModeOfPayment] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250331051819_ModeofPayment_DueTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_LeaveApplys_EmployeeId] ON [dbo].[LeaveApplys] ([EmployeeId]);
GO

CREATE INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys] ([LeaveSettingMasterId]);
GO

CREATE INDEX [IX_LeaveApplys_LeavetypeId] ON [dbo].[LeaveApplys] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250401064059_addnewtableleaveapplytable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [Description] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250401073309_addcolumndescriptiontableleveapply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var93 sysname;
SELECT @var93 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LeaveApplys]') AND [c].[name] = N'RequestStatus');
IF @var93 IS NOT NULL EXEC(N'ALTER TABLE [LeaveApplys] DROP CONSTRAINT [' + @var93 + '];');
ALTER TABLE [LeaveApplys] ALTER COLUMN [RequestStatus] nvarchar(max) NOT NULL;
ALTER TABLE [LeaveApplys] ADD DEFAULT N'Pending' FOR [RequestStatus];
GO

DECLARE @var94 sysname;
SELECT @var94 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var94 IS NOT NULL EXEC(N'ALTER TABLE [LeaveApplys] DROP CONSTRAINT [' + @var94 + '];');
ALTER TABLE [LeaveApplys] ALTER COLUMN [LeaveSettingMasterId] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250401084844_addpending', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250402102513_AnnualComponent_Tbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [UtilityFinancialYearId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [UtilityFinancialYearId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [WorkingDays] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD CONSTRAINT [FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250404112801_AddCol_SalryANdAttenedence', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var95 sysname;
SELECT @var95 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'MovementType');
IF @var95 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var95 + '];');
ALTER TABLE [dbo].[EmployeeMovements] ALTER COLUMN [MovementType] nvarchar(30) NOT NULL;
GO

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
GO

CREATE INDEX [IX_EmployeeleaveDetails_EmployeeId] ON [dbo].[EmployeeleaveDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeleaveDetails_LeavetypeId] ON [dbo].[EmployeeleaveDetails] ([LeavetypeId]);
GO

CREATE INDEX [IX_EmployeeleaveDetails_UtilityFinancialYearId] ON [dbo].[EmployeeleaveDetails] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250405063708_createnewtableemployeeleavedetils', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AnnualComponents] ADD [UtilityFinancialYearId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_AnnualComponents_UtilityFinancialYearId] ON [dbo].[AnnualComponents] ([UtilityFinancialYearId]);
GO

ALTER TABLE [dbo].[AnnualComponents] ADD CONSTRAINT [FK_AnnualComponents_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250405095540_FinancialYearAdd_AnualComponent', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[HolidayMasters] ADD [HolidayYear] nvarchar(10) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250407065109_Addcolumnholidayyearintoholidaymaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[UtilityFinancialYears] ADD [CompanyId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_UtilityFinancialYears_CompanyId] ON [dbo].[UtilityFinancialYears] ([CompanyId]);
GO

ALTER TABLE [dbo].[UtilityFinancialYears] ADD CONSTRAINT [FK_UtilityFinancialYears_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250408080107_CompanyAddInFinancial', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('22544069-4752-4c14-af1c-000beeb4f11c', N'AnnualComponent', N'AnnualComponent', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/employeeAnnualBonus', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('27188b66-6c5b-46fe-f2d3-08dd49ca0c67', '22544069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250408112551_AnnualComponenet_MenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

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
GO

CREATE INDEX [IX_EmployeeLoanRequests_EmployeeId] ON [dbo].[EmployeeLoanRequests] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeLoanRequests_LoanId] ON [dbo].[EmployeeLoanRequests] ([LoanId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250409075921_newtableEmployeeloanRequest', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('a88b9bd6-14a4-4e72-9781-a465aabb3576', N'Employee Self Service', N'EmployeeSelfService', NULL, N'/employeeSelfService', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('a81b9bd6-14a4-4e72-9781-a465aabb3576', N'Dashboard', N'Dashboard', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/dashboard', N'Testing', 1),
('a82b9bd6-14a4-4e72-9781-a465aabb3576', N'My Profile', N'MyProfile', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/addEmployeeProfileInfo', N'Testing', 1),
('a83b9bd6-14a4-4e72-9781-a465aabb3576', N'Leave Management', N'LeaveManagement', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/leave-management', N'Testing', 1),
('a84b9bd6-14a4-4e72-9781-a465aabb3576', N'Attendance', N'Attendance', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/attendance', N'Testing', 1),
('a85b9bd6-14a4-4e72-9781-a465aabb3576', N'PaySummary', N'PaySummary', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/salary&Tax', N'Testing', 1),
('a86b9bd6-14a4-4e72-9781-a465aabb3576', N'Salary Advance', N'SalaryAdvance', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/salaryAdvance', N'Testing', 1),
('a87b9bd6-14a4-4e72-9781-a465aabb3576', N'Employee Directory', N'EmployeeDirectory', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/directory', N'Testing', 1),
('a89b9bd6-14a4-4e72-9781-a465aabb3576', N'Documents', N'Documents', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/documents', N'Testing', 1),
('a90b9bd6-14a4-4e72-9781-a465aabb3576', N'Settings', N'Settings', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/settings', N'Testing', 1),
('a91b9bd6-14a4-4e72-9781-a465aabb3576', N'Help', N'Help', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employeeSelfService/help', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('91188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('91288b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a81b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91388b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a82b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91588b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a84b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91688b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a85b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91788b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a86b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91888b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a87b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91988b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a89b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92088b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a90b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a91b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250411054642_menudata_EmployeeSelfService', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var96 sysname;
SELECT @var96 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanPayments]') AND [c].[name] = N'Remarks');
IF @var96 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanPayments] DROP CONSTRAINT [' + @var96 + '];');
ALTER TABLE [dbo].[EmployeeLoanPayments] DROP COLUMN [Remarks];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250421114645_RemoveRemarkColunm', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeLoanPayments] ADD [LoanStatus] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250421115056_addLoanStatus_LoanPayment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] ADD [TenantSchema] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250424102841_TenantSchema_Company', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[CompanyGroups] ADD [Email] nvarchar(256) NULL;
GO

CREATE INDEX [IX_CompanyGroups_Email] ON [dbo].[CompanyGroups] ([Email]);
GO

ALTER TABLE [dbo].[CompanyGroups] ADD CONSTRAINT [FK_CompanyGroups_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250424112238_USERLink_CompanyGroup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('de778a2c-349d-4345-ba10-2e09658c4358', N'Loan Supervisor', N'LoanSupervisor', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'/loan/loanSupervisor', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('de788a2c-349d-4345-ba10-2e09658c4358', N'Loan Report', N'LoanReport', 'adc1ec46-6c68-410a-b198-a128ab856b31', N'/loan/loanManagement', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('51188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'de778a2c-349d-4345-ba10-2e09658c4358', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('51288b66-6c5b-46fe-f2d3-08dd49ca0c67', 'de788a2c-349d-4345-ba10-2e09658c4358', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250502080034_LoanReport_MenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var97 sysname;
SELECT @var97 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Companies]') AND [c].[name] = N'TenantSchema');
IF @var97 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [' + @var97 + '];');
ALTER TABLE [dbo].[Companies] DROP COLUMN [TenantSchema];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250503090255_RemoveTenant_Company', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Employees] ADD [TenantSchema] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250503090809_addTenant_EmployeeLogin', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[BonusFreezings] (
    [BonusFreezingId] uniqueidentifier NOT NULL,
    [TotalEmpoyees] int NULL,
    [TotalCTC] decimal(18,2) NULL,
    [TotalCalculatedBonus] decimal(18,2) NULL,
    [BonusPayRunDate] datetime2 NULL,
    [FreezeDate] datetime2 NULL,
    [CompanyId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [UtilityFinancialYearId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_BonusFreezings] PRIMARY KEY ([BonusFreezingId]),
    CONSTRAINT [FK_BonusFreezings_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE,
    CONSTRAINT [FK_BonusFreezings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE,
    CONSTRAINT [FK_BonusFreezings_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_BonusFreezings_CompanyBranchId] ON [dbo].[BonusFreezings] ([CompanyBranchId]);
GO

CREATE INDEX [IX_BonusFreezings_CompanyId] ON [dbo].[BonusFreezings] ([CompanyId]);
GO

CREATE INDEX [IX_BonusFreezings_UtilityFinancialYearId] ON [dbo].[BonusFreezings] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250527062137_BonusFeezing_Tbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] ADD [Companylogo] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250604090429_companylogocolumnincompanytable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var98 sysname;
SELECT @var98 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Companies]') AND [c].[name] = N'Companylogo');
IF @var98 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Companies] DROP CONSTRAINT [' + @var98 + '];');
ALTER TABLE [dbo].[Companies] ALTER COLUMN [Companylogo] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250607114047_nullablecompanylogo', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PfPreviousEmployeeDetails] ADD [TotalWorkingExperience] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250623072307_Addedcolumntotalexperience', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Companies] ADD [BiometricURL] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[Companies] ADD [SalaryProcessDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250626104946_ColumnaddCompany', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [PostedInCity] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250628072733_addedpostedincityinemployeebasicdetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ReimburshmentLimitsDesignation] (
    [Id] uniqueidentifier NOT NULL,
    [ReimburshmentLimitsId] uniqueidentifier NOT NULL,
    [DesignationId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_ReimburshmentLimitsDesignation] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReimburshmentLimitsDesignation_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]),
    CONSTRAINT [FK_ReimburshmentLimitsDesignation_ReimburshmentLimits_ReimburshmentLimitsId] FOREIGN KEY ([ReimburshmentLimitsId]) REFERENCES [dbo].[ReimburshmentLimits] ([ReimburshmentLimitsId])
);
GO

CREATE INDEX [IX_ReimburshmentLimitsDesignation_DesignationId] ON [dbo].[ReimburshmentLimitsDesignation] ([DesignationId]);
GO

CREATE INDEX [IX_ReimburshmentLimitsDesignation_ReimburshmentLimitsId] ON [dbo].[ReimburshmentLimitsDesignation] ([ReimburshmentLimitsId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250630080044_Addtbllimitjoindesignation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var99 sysname;
SELECT @var99 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'Bonus');
IF @var99 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var99 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [Bonus];
GO

DECLARE @var100 sysname;
SELECT @var100 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'BonusMonth');
IF @var100 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var100 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [BonusMonth];
GO

DECLARE @var101 sysname;
SELECT @var101 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'InterestOnLoan');
IF @var101 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var101 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [InterestOnLoan];
GO

DECLARE @var102 sysname;
SELECT @var102 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'InterestOnLoanMonth');
IF @var102 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var102 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [InterestOnLoanMonth];
GO

DECLARE @var103 sysname;
SELECT @var103 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'LeaveEncashment');
IF @var103 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var103 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [LeaveEncashment];
GO

DECLARE @var104 sysname;
SELECT @var104 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'LeaveEncashmentMonth');
IF @var104 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var104 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [LeaveEncashmentMonth];
GO

DECLARE @var105 sysname;
SELECT @var105 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'Mediclaim');
IF @var105 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var105 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [Mediclaim];
GO

DECLARE @var106 sysname;
SELECT @var106 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'MediclaimMonth');
IF @var106 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var106 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [MediclaimMonth];
GO

DECLARE @var107 sysname;
SELECT @var107 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'PujaBonus');
IF @var107 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var107 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [PujaBonus];
GO

DECLARE @var108 sysname;
SELECT @var108 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'PujaBonusMonth');
IF @var108 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var108 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [PujaBonusMonth];
GO

DECLARE @var109 sysname;
SELECT @var109 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AnnualComponents]') AND [c].[name] = N'VehicleRunningMaintenance');
IF @var109 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AnnualComponents] DROP CONSTRAINT [' + @var109 + '];');
ALTER TABLE [dbo].[AnnualComponents] DROP COLUMN [VehicleRunningMaintenance];
GO

EXEC sp_rename N'[dbo].[AnnualComponents].[VehicleRunningMaintenanceMonth]', N'Month', N'COLUMN';
GO

ALTER TABLE [dbo].[AnnualComponents] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_AnnualComponents_PayHeadId] ON [dbo].[AnnualComponents] ([PayHeadId]);
GO

ALTER TABLE [dbo].[AnnualComponents] ADD CONSTRAINT [FK_AnnualComponents_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250630095343_RemoveCol_AnnualComponent', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AnnualComponents] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_AnnualComponents_CompanyBranchId] ON [dbo].[AnnualComponents] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[AnnualComponents] ADD CONSTRAINT [FK_AnnualComponents_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250630102918_addcolCompanybranch', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AnnualComponents] ADD [Amount] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250630103529_addcolAmountanualcomponent', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [LeaveType] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250702084019_Addcolumnleavetypeinleavesetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_LeaveSettingMasters_CompanyBranchId] ON [dbo].[LeaveSettingMasters] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD CONSTRAINT [FK_LeaveSettingMasters_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250704055012_updateleavesettingtable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendenceModuleSetups] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_AttendenceModuleSetups_CompanyBranchId] ON [dbo].[AttendenceModuleSetups] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[AttendenceModuleSetups] ADD CONSTRAINT [FK_AttendenceModuleSetups_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250704065210_addbranchAttendencemodulesetup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusRules] ADD [BonusCalculationCelling] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[BonusRules] ADD [EligbiltyMaxSalaryLimit] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[BonusRules] ADD [MinimumWorkingDays] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[BonusRules] ADD [PayHeadId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_BonusRules_PayHeadId] ON [dbo].[BonusRules] ([PayHeadId]);
GO

ALTER TABLE [dbo].[BonusRules] ADD CONSTRAINT [FK_BonusRules_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250704113519_ChnageinAddColBonuRule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [EndMonth] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [StartMonth] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250704114048_ChnageinAddColEmployeeEligibilty', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusFreezings] ADD [DisbursementMonth] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[BonusFreezings] ADD [EndMonth] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[BonusFreezings] ADD [StartMonth] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250704114620_ChnageinAddColBonusFreezing', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [TotalSalary] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250705094856_addcolumninsalary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[BonusDisbursements] (
    [BonusDisbursementId] uniqueidentifier NOT NULL,
    [UtilityFinancialYearId] uniqueidentifier NOT NULL,
    [BonusFreezingId] uniqueidentifier NOT NULL,
    [CompanyBranchID] uniqueidentifier NOT NULL,
    [DepartmentId] uniqueidentifier NULL,
    [DesignationId] uniqueidentifier NULL,
    [DisbursementMonth] nvarchar(max) NULL,
    [DisbursementAmount] decimal(18,2) NULL,
    CONSTRAINT [PK_BonusDisbursements] PRIMARY KEY ([BonusDisbursementId]),
    CONSTRAINT [FK_BonusDisbursements_BonusFreezings_BonusFreezingId] FOREIGN KEY ([BonusFreezingId]) REFERENCES [dbo].[BonusFreezings] ([BonusFreezingId]) ON DELETE CASCADE,
    CONSTRAINT [FK_BonusDisbursements_CompanyBranches_CompanyBranchID] FOREIGN KEY ([CompanyBranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]),
    CONSTRAINT [FK_BonusDisbursements_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]),
    CONSTRAINT [FK_BonusDisbursements_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]),
    CONSTRAINT [FK_BonusDisbursements_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId])
);
GO

CREATE INDEX [IX_BonusDisbursements_BonusFreezingId] ON [dbo].[BonusDisbursements] ([BonusFreezingId]);
GO

CREATE INDEX [IX_BonusDisbursements_CompanyBranchID] ON [dbo].[BonusDisbursements] ([CompanyBranchID]);
GO

CREATE INDEX [IX_BonusDisbursements_DepartmentId] ON [dbo].[BonusDisbursements] ([DepartmentId]);
GO

CREATE INDEX [IX_BonusDisbursements_DesignationId] ON [dbo].[BonusDisbursements] ([DesignationId]);
GO

CREATE INDEX [IX_BonusDisbursements_UtilityFinancialYearId] ON [dbo].[BonusDisbursements] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707042049_Bonusdisbursement_Table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendenceSources] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_AttendenceSources_CompanyBranchId] ON [dbo].[AttendenceSources] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[AttendenceSources] ADD CONSTRAINT [FK_AttendenceSources_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707045802_Addforeignkeyinattendencesource', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[HolidayMasters] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_HolidayMasters_CompanyBranchId] ON [dbo].[HolidayMasters] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[HolidayMasters] ADD CONSTRAINT [FK_HolidayMasters_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707050656_Addforeignkeyinholiday', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [dbo].[BonusRuleRates];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707073610_RemoveBonusRuleRate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BonusDisbursements] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusDisbursements] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[BonusDisbursements] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[BonusDisbursements] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

CREATE TABLE [dbo].[EmployeeBonusDisbursmentDetails] (
    [EmployeeBonusDisbursmentDetailID] uniqueidentifier NOT NULL,
    [UtilityFinancialYearId] uniqueidentifier NOT NULL,
    [BonusDisbursementId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EmployeeEligibiltyDetailId] uniqueidentifier NOT NULL,
    [DisbursementMonth] nvarchar(max) NULL,
    [DisbursementAmount] decimal(18,2) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeBonusDisbursmentDetails] PRIMARY KEY ([EmployeeBonusDisbursmentDetailID]),
    CONSTRAINT [FK_EmployeeBonusDisbursmentDetails_BonusDisbursements_BonusDisbursementId] FOREIGN KEY ([BonusDisbursementId]) REFERENCES [dbo].[BonusDisbursements] ([BonusDisbursementId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeBonusDisbursmentDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_EmployeeBonusDisbursmentDetails_EmployeeEligibiltyDetails_EmployeeEligibiltyDetailId] FOREIGN KEY ([EmployeeEligibiltyDetailId]) REFERENCES [dbo].[EmployeeEligibiltyDetails] ([EmployeeEligibiltyDetailId]),
    CONSTRAINT [FK_EmployeeBonusDisbursmentDetails_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId])
);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentDetails_BonusDisbursementId] ON [dbo].[EmployeeBonusDisbursmentDetails] ([BonusDisbursementId]);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentDetails_EmployeeEligibiltyDetailId] ON [dbo].[EmployeeBonusDisbursmentDetails] ([EmployeeEligibiltyDetailId]);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentDetails_EmployeeId] ON [dbo].[EmployeeBonusDisbursmentDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentDetails_UtilityFinancialYearId] ON [dbo].[EmployeeBonusDisbursmentDetails] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707090103_EmployeeBonusDisbursmentDetail_table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeBonusDisbursmentPartAmounts] (
    [EmployeeBonusDisbursmentPartAmountID] uniqueidentifier NOT NULL,
    [EmployeeBonusDisbursmentDetailID] uniqueidentifier NOT NULL,
    [BonusFreezingId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [DisbursementMonth] nvarchar(max) NULL,
    [DisbursementPartAmount] decimal(18,2) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeBonusDisbursmentPartAmounts] PRIMARY KEY ([EmployeeBonusDisbursmentPartAmountID]),
    CONSTRAINT [FK_EmployeeBonusDisbursmentPartAmounts_BonusFreezings_BonusFreezingId] FOREIGN KEY ([BonusFreezingId]) REFERENCES [dbo].[BonusFreezings] ([BonusFreezingId]),
    CONSTRAINT [FK_EmployeeBonusDisbursmentPartAmounts_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_EmployeeBonusDisbursmentPartAmounts_EmployeeBonusDisbursmentDetails_EmployeeBonusDisbursmentDetailID] FOREIGN KEY ([EmployeeBonusDisbursmentDetailID]) REFERENCES [dbo].[EmployeeBonusDisbursmentDetails] ([EmployeeBonusDisbursmentDetailID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentPartAmounts_BonusFreezingId] ON [dbo].[EmployeeBonusDisbursmentPartAmounts] ([BonusFreezingId]);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentPartAmounts_EmployeeBonusDisbursmentDetailID] ON [dbo].[EmployeeBonusDisbursmentPartAmounts] ([EmployeeBonusDisbursmentDetailID]);
GO

CREATE INDEX [IX_EmployeeBonusDisbursmentPartAmounts_EmployeeId] ON [dbo].[EmployeeBonusDisbursmentPartAmounts] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707091551_EmpoyeeBonusDisbursmentOfPartAmount_Table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_LeaveTypeMasters_CompanyBranchId] ON [dbo].[LeaveTypeMasters] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD CONSTRAINT [FK_LeaveTypeMasters_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707091921_Addforeignkeyinleavetypemaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD [CompanyBranchID] uniqueidentifier NULL;
GO

CREATE INDEX [IX_PayHeadGroups_CompanyBranchID] ON [dbo].[PayHeadGroups] ([CompanyBranchID]);
GO

ALTER TABLE [dbo].[PayHeadGroups] ADD CONSTRAINT [FK_PayHeadGroups_CompanyBranches_CompanyBranchID] FOREIGN KEY ([CompanyBranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707113531_changesinpayheadgroup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] ADD [DisbursementFrequency] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [MonthsToSpread] int NULL;
GO

ALTER TABLE [dbo].[PayHeads] ADD [StartMonthOfDisbursement] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250707114044_ChangesinPayhead', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadGroups] DROP CONSTRAINT [FK_PayHeadGroups_CompanyBranches_CompanyBranchID];
GO

DROP INDEX [IX_PayHeadGroups_CompanyBranchID] ON [dbo].[PayHeadGroups];
GO

DECLARE @var110 sysname;
SELECT @var110 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadGroups]') AND [c].[name] = N'CompanyBranchID');
IF @var110 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadGroups] DROP CONSTRAINT [' + @var110 + '];');
ALTER TABLE [dbo].[PayHeadGroups] DROP COLUMN [CompanyBranchID];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250708054527_RemovCol_PayheadGroup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [Status])
VALUES ('94c848a7-e087-43ec-ad31-a67fa5904bcf', N'Salary Advance Report', N'Salaryadvancereport', '96c848a7-e087-43ec-ad31-a67fa5904bcf', N'/salary/salaryadvancereport', N'Testing', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('39188b66-6c5b-46fe-f2d3-08dd49ca0c67', '94c848a7-e087-43ec-ad31-a67fa5904bcf', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250711143608_salaryAdvanceReportMenuAdded', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] ADD [MinimumWagesCategoryId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_Salaries_MinimumWagesCategoryId] ON [dbo].[Salaries] ([MinimumWagesCategoryId]);
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250712060732_addcolumncategoryintosalary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [EndYear] int NULL;
GO

ALTER TABLE [dbo].[EmployeeEligibiltyDetails] ADD [StartYear] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250714035152_changesEmployeeEligibiltyDetailbonus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] ADD [CompanyBranchId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_PayHeads_CompanyBranchId] ON [dbo].[PayHeads] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[PayHeads] ADD CONSTRAINT [FK_PayHeads_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250716063806_Addedclumnbranchinpayhead', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeadTemplates] ADD [CompanyBranchId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_PayHeadTemplates_CompanyBranchId] ON [dbo].[PayHeadTemplates] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[PayHeadTemplates] ADD CONSTRAINT [FK_PayHeadTemplates_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250716064254_Addedclumnbranchinpayheadtemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [FK_PayHeads_CompanyBranches_CompanyBranchId];
GO

ALTER TABLE [dbo].[PayHeadTemplates] DROP CONSTRAINT [FK_PayHeadTemplates_CompanyBranches_CompanyBranchId];
GO

DROP INDEX [IX_PayHeadTemplates_CompanyBranchId] ON [dbo].[PayHeadTemplates];
GO

DROP INDEX [IX_PayHeads_CompanyBranchId] ON [dbo].[PayHeads];
GO

DECLARE @var111 sysname;
SELECT @var111 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplates]') AND [c].[name] = N'CompanyBranchId');
IF @var111 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplates] DROP CONSTRAINT [' + @var111 + '];');
ALTER TABLE [dbo].[PayHeadTemplates] DROP COLUMN [CompanyBranchId];
GO

DECLARE @var112 sysname;
SELECT @var112 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeads]') AND [c].[name] = N'CompanyBranchId');
IF @var112 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [' + @var112 + '];');
ALTER TABLE [dbo].[PayHeads] DROP COLUMN [CompanyBranchId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250716073404_removeforeignkey', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId];
GO

DROP INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_LeaveApplys_LeavetypeId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [dbo].[AttendanceRegularizationRequests];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [dbo].[AttendanceRegularizationRequests];
GO

DECLARE @var113 sysname;
SELECT @var113 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var113 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var113 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var114 sysname;
SELECT @var114 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeavetypeId');
IF @var114 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var114 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [LeavetypeId];
GO

DECLARE @var115 sysname;
SELECT @var115 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var115 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var115 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var116 sysname;
SELECT @var116 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeavetypeId');
IF @var116 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var116 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeavetypeId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718104957_removefKleavesettingmaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] DROP CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId];
GO

DROP INDEX [IX_EmployeeleaveDetails_LeavetypeId] ON [dbo].[EmployeeleaveDetails];
GO

DECLARE @var117 sysname;
SELECT @var117 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeleaveDetails]') AND [c].[name] = N'LeavetypeId');
IF @var117 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeleaveDetails] DROP CONSTRAINT [' + @var117 + '];');
ALTER TABLE [dbo].[EmployeeleaveDetails] DROP COLUMN [LeavetypeId];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718110516_removefKleavetype', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveSettingMasters] DROP CONSTRAINT [PK_LeaveSettingMasters];
GO

DECLARE @var118 sysname;
SELECT @var118 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveSettingMasters]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var118 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveSettingMasters] DROP CONSTRAINT [' + @var118 + '];');
ALTER TABLE [dbo].[LeaveSettingMasters] DROP COLUMN [LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD [LeaveSettingMasterId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

ALTER TABLE [dbo].[LeaveSettingMasters] ADD CONSTRAINT [PK_LeaveSettingMasters] PRIMARY KEY ([LeaveSettingMasterId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718113715_changePKtypeinTblLeaveSettingMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [PK_LeaveTypeMasters];
GO

DECLARE @var119 sysname;
SELECT @var119 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'LeavetypeId');
IF @var119 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var119 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] DROP COLUMN [LeavetypeId];
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [LeavetypeId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD CONSTRAINT [PK_LeaveTypeMasters] PRIMARY KEY ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718120433_ChangePK_TblLeaveTypeMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [LeaveSettingMasterId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [LeavetypeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [dbo].[AttendanceRegularizationRequests] ([LeaveSettingMasterId]);
GO

CREATE INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [dbo].[AttendanceRegularizationRequests] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]);
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718122106_addFK_AttendanceRegularizationRequest', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD [LeavetypeId] uniqueidentifier NULL;
GO

CREATE INDEX [IX_EmployeeleaveDetails_LeavetypeId] ON [dbo].[EmployeeleaveDetails] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718122849_addFK_EmployeeleaveDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [LeaveSettingMasterId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [LeavetypeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys] ([LeaveSettingMasterId]);
GO

CREATE INDEX [IX_LeaveApplys_LeavetypeId] ON [dbo].[LeaveApplys] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250718124825_addFK_LeaveApply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBonusDisbursmentPartAmounts] DROP CONSTRAINT [FK_EmployeeBonusDisbursmentPartAmounts_BonusFreezings_BonusFreezingId];
GO

EXEC sp_rename N'[dbo].[EmployeeBonusDisbursmentPartAmounts].[BonusFreezingId]', N'UtilityFinancialYearId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeBonusDisbursmentPartAmounts].[IX_EmployeeBonusDisbursmentPartAmounts_BonusFreezingId]', N'IX_EmployeeBonusDisbursmentPartAmounts_UtilityFinancialYearId', N'INDEX';
GO

ALTER TABLE [dbo].[EmployeeBonusDisbursmentPartAmounts] ADD CONSTRAINT [FK_EmployeeBonusDisbursmentPartAmounts_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250723103949_EmployeeBonusDisbursmentPartAmountTblAddCOl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Weeklyoffs] DROP CONSTRAINT [FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId];
GO

ALTER TABLE [dbo].[Weeklyoffs] DROP CONSTRAINT [PK_Weeklyoffs];
GO

ALTER TABLE [dbo].[AttendenceModuleSetups] DROP CONSTRAINT [PK_AttendenceModuleSetups];
GO

DECLARE @var120 sysname;
SELECT @var120 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Weeklyoffs]') AND [c].[name] = N'weeklyoffId');
IF @var120 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Weeklyoffs] DROP CONSTRAINT [' + @var120 + '];');
ALTER TABLE [dbo].[Weeklyoffs] DROP COLUMN [weeklyoffId];
GO

DECLARE @var121 sysname;
SELECT @var121 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendenceModuleSetups]') AND [c].[name] = N'AttendenceModuleId');
IF @var121 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendenceModuleSetups] DROP CONSTRAINT [' + @var121 + '];');
ALTER TABLE [dbo].[AttendenceModuleSetups] DROP COLUMN [AttendenceModuleId];
GO

DROP INDEX [IX_Weeklyoffs_AttendenceModuleId] ON [Weeklyoffs];
GO

DECLARE @var122 sysname;
SELECT @var122 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Weeklyoffs]') AND [c].[name] = N'AttendenceModuleId');
IF @var122 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Weeklyoffs] DROP CONSTRAINT [' + @var122 + '];');
ALTER TABLE [dbo].[Weeklyoffs] DROP COLUMN [AttendenceModuleId];
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD [weeklyoffId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

ALTER TABLE [dbo].[AttendenceModuleSetups] ADD [AttendenceModuleId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

ALTER TABLE [Weeklyoffs] ADD [AttendenceModuleId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD CONSTRAINT [PK_Weeklyoffs] PRIMARY KEY ([WeeklyoffId]);
GO

ALTER TABLE [dbo].[AttendenceModuleSetups] ADD CONSTRAINT [PK_AttendenceModuleSetups] PRIMARY KEY ([AttendenceModuleId]);
GO

ALTER TABLE [dbo].[Weeklyoffs] ADD CONSTRAINT [FK_Weeklyoffs_AttendenceModuleSetups_AttendenceModuleId] FOREIGN KEY ([AttendenceModuleId]) REFERENCES [dbo].[AttendenceModuleSetups] ([AttendenceModuleId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250723173237_correctWeeklyOff', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var123 sysname;
SELECT @var123 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Designations]') AND [c].[name] = N'DesignationName');
IF @var123 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Designations] DROP CONSTRAINT [' + @var123 + '];');
ALTER TABLE [dbo].[Designations] ALTER COLUMN [DesignationName] nvarchar(450) NOT NULL;
GO

CREATE UNIQUE INDEX [IX_Designations_DesignationName] ON [dbo].[Designations] ([DesignationName]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250802094859_AddUniqueConstraintToDesignationName', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[MenuMasters] ADD [SrNo] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250802104054_Addcolumnsrnoinmenumaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 60
WHERE [MenuID] = '0fd66e6f-2a64-468c-b5fb-6f3516e41011';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 66
WHERE [MenuID] = '12fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 79
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 14
WHERE [MenuID] = '22144069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 15
WHERE [MenuID] = '22244069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 16
WHERE [MenuID] = '22344069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 17
WHERE [MenuID] = '22444069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 18
WHERE [MenuID] = '22544069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 41
WHERE [MenuID] = '2586cdc2-a5ec-4b6f-ad39-3e8751d39622';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 42
WHERE [MenuID] = '2686cdc2-a5ec-4b6f-ad39-3e8751d39622';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 63
WHERE [MenuID] = '38e2bbca-b8c8-428f-939d-03871711d808';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 67
WHERE [MenuID] = '494cad6f-030b-4d89-9f2a-d24025e256d3';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 73
WHERE [MenuID] = '4a7c9836-103d-4f48-ae19-b5d0cc4ce313';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 81
WHERE [MenuID] = '5363ce6f-3e23-4a46-9db3-25e2ab750888';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 85
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 61
WHERE [MenuID] = '7ca4ca7a-adde-4f79-bbb9-4a8d25396d33';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 64
WHERE [MenuID] = '8192f58e-1f96-4c34-8068-73f68a0cf4aa';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 87
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 19
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc3';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 20
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 21
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc5';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 22
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc6';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 23
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc7';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 24
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 25
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 78
WHERE [MenuID] = '904bb248-7963-449e-9eb6-d8dfbec79e8e';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 84
WHERE [MenuID] = '929e181f-7cb1-433c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'LoanList', [MenuName] = N'Loan List', [SrNo] = 54
WHERE [MenuID] = '934d66ea-ddb6-4ccc-a416-a302951cb6ae';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 40
WHERE [MenuID] = '94c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 74
WHERE [MenuID] = '94fe850f-d059-48f2-8c2d-6833d256962b';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 30
WHERE [MenuID] = '95c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 26
WHERE [MenuID] = '96c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 27
WHERE [MenuID] = '97c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 59
WHERE [MenuID] = '98adc918-bb66-4f65-8652-ac0c02fcc577';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 28
WHERE [MenuID] = '98c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 29
WHERE [MenuID] = '99c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 83
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 70
WHERE [MenuID] = 'a02167e2-a61e-44a1-8310-e0a08a71888f';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 68
WHERE [MenuID] = 'a40d4470-4277-4f37-9dc8-8499408806a8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 89
WHERE [MenuID] = 'a81b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 90
WHERE [MenuID] = 'a82b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 91
WHERE [MenuID] = 'a83b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 92
WHERE [MenuID] = 'a84b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 93
WHERE [MenuID] = 'a85b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 94
WHERE [MenuID] = 'a86b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 95
WHERE [MenuID] = 'a87b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 88
WHERE [MenuID] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 96
WHERE [MenuID] = 'a89b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 97
WHERE [MenuID] = 'a90b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 98
WHERE [MenuID] = 'a91b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 53
WHERE [MenuID] = 'adc1ec46-6c68-410a-b198-a128ab856b31';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 71
WHERE [MenuID] = 'b478a86d-ec26-4a63-94b2-0beb8b5be8dc';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 72
WHERE [MenuID] = 'b557182d-0b0e-4119-b177-153a22ef9b3a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 69
WHERE [MenuID] = 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 77
WHERE [MenuID] = 'c88b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 52
WHERE [MenuID] = 'd1169139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 51
WHERE [MenuID] = 'd1769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 50
WHERE [MenuID] = 'd2769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 44
WHERE [MenuID] = 'd3769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 86
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 43
WHERE [MenuID] = 'd4769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 45
WHERE [MenuID] = 'd5769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 46
WHERE [MenuID] = 'd6769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 47
WHERE [MenuID] = 'd7769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 62
WHERE [MenuID] = 'd7833f80-6e5a-4442-85fe-7b59b4d8abd6';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 48
WHERE [MenuID] = 'd8769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 49
WHERE [MenuID] = 'd9769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 56
WHERE [MenuID] = 'de768a2c-349d-4345-ba10-2e09658c4358';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'LoanSupervisor', [MenuName] = N'Loan Supervisor', [SrNo] = 57
WHERE [MenuID] = 'de778a2c-349d-4345-ba10-2e09658c4358';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'LoanReport', [MenuName] = N'Loan Report', [SrNo] = 58
WHERE [MenuID] = 'de788a2c-349d-4345-ba10-2e09658c4358';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 76
WHERE [MenuID] = 'df65a9d2-1413-4e71-bc21-43cd4cc73e78';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 1
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee184';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 2
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee185';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 3
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee186';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 4
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee187';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 5
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee188';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 6
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee189';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 7
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee190';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 8
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee191';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 9
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee192';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 10
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee193';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 11
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee194';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 12
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee195';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 13
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee196';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 80
WHERE [MenuID] = 'e53cde3a-cb5f-4bbc-972f-a3bb62cabb55';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 75
WHERE [MenuID] = 'f310197b-f0fd-4e96-bc3d-0e3cfae31029';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'LoanPayment', [MenuName] = N'Laon Payment', [SrNo] = 55
WHERE [MenuID] = 'fc79a019-bd0c-45d9-907c-2c50034926bf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 99
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 100
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247043';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 101
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247044';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 102
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247046';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247047';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 82
WHERE [MenuID] = 'fdd6ce20-2528-466c-a0d6-4291c2e913ed';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 65
WHERE [MenuID] = 'fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250804060421_Addsrnointomenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ArrearMasters] (
    [ArrearMasterId] uniqueidentifier NOT NULL,
    [ArrearMasterName] nvarchar(max) NULL,
    [Discription] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ArrearMasters] PRIMARY KEY ([ArrearMasterId])
);
GO

CREATE TABLE [dbo].[EmployeeArrears] (
    [EmployeeArrearId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [ArrearMasterId] uniqueidentifier NOT NULL,
    [UtilityFinancialYearId] uniqueidentifier NULL,
    [PreviousPayHeadTemplateId] uniqueidentifier NOT NULL,
    [CurrentPayHeadTemplateId] uniqueidentifier NOT NULL,
    [PreviousEffectiveDate] datetime2 NOT NULL,
    [CurrentEffectiveDate] datetime2 NOT NULL,
    [MonthYearOFArrear] datetime2 NOT NULL,
    [PreviousCtcAmount] decimal(18,6) NULL,
    [CurrentCtcAmount] decimal(18,6) NULL,
    [PreviousMonthlyCtcAmount] decimal(18,2) NULL,
    [CurrentMonthlyCtcAmount] decimal(18,2) NULL,
    [PreviousMonthlySalaryAmount] decimal(18,2) NULL,
    [PreviousMonthlySalaryDeduction] decimal(18,2) NULL,
    [PreviousMonthlySalaryNetAmount] decimal(18,2) NULL,
    [MonthlySalaryAmount] decimal(18,2) NULL,
    [MonthlySalaryDeduction] decimal(18,2) NULL,
    [MonthlySalaryNetAmount] decimal(18,2) NULL,
    [DifferenceMonthlySalaryNetAmount] decimal(18,2) NULL,
    [CurrentEmployeeCtcId] uniqueidentifier NOT NULL,
    [PreviousEmployeeCtcId] uniqueidentifier NOT NULL,
    [EmployeeAttendanceId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeArrears] PRIMARY KEY ([EmployeeArrearId]),
    CONSTRAINT [FK_EmployeeArrears_ArrearMasters_ArrearMasterId] FOREIGN KEY ([ArrearMasterId]) REFERENCES [dbo].[ArrearMasters] ([ArrearMasterId]),
    CONSTRAINT [FK_EmployeeArrears_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]),
    CONSTRAINT [FK_EmployeeArrears_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeArrears_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_EmployeeArrears_EmployeeCtcs_CurrentEmployeeCtcId] FOREIGN KEY ([CurrentEmployeeCtcId]) REFERENCES [dbo].[EmployeeCtcs] ([EmployeeCtcId]),
    CONSTRAINT [FK_EmployeeArrears_EmployeeCtcs_PreviousEmployeeCtcId] FOREIGN KEY ([PreviousEmployeeCtcId]) REFERENCES [dbo].[EmployeeCtcs] ([EmployeeCtcId]),
    CONSTRAINT [FK_EmployeeArrears_PayHeadTemplates_CurrentPayHeadTemplateId] FOREIGN KEY ([CurrentPayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]),
    CONSTRAINT [FK_EmployeeArrears_PayHeadTemplates_PreviousPayHeadTemplateId] FOREIGN KEY ([PreviousPayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]),
    CONSTRAINT [FK_EmployeeArrears_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId])
);
GO

CREATE INDEX [IX_EmployeeArrears_ArrearMasterId] ON [dbo].[EmployeeArrears] ([ArrearMasterId]);
GO

CREATE INDEX [IX_EmployeeArrears_CompanyBranchId] ON [dbo].[EmployeeArrears] ([CompanyBranchId]);
GO

CREATE INDEX [IX_EmployeeArrears_CurrentEmployeeCtcId] ON [dbo].[EmployeeArrears] ([CurrentEmployeeCtcId]);
GO

CREATE INDEX [IX_EmployeeArrears_CurrentPayHeadTemplateId] ON [dbo].[EmployeeArrears] ([CurrentPayHeadTemplateId]);
GO

CREATE INDEX [IX_EmployeeArrears_EmployeeAttendanceId] ON [dbo].[EmployeeArrears] ([EmployeeAttendanceId]);
GO

CREATE INDEX [IX_EmployeeArrears_EmployeeId] ON [dbo].[EmployeeArrears] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeArrears_PreviousEmployeeCtcId] ON [dbo].[EmployeeArrears] ([PreviousEmployeeCtcId]);
GO

CREATE INDEX [IX_EmployeeArrears_PreviousPayHeadTemplateId] ON [dbo].[EmployeeArrears] ([PreviousPayHeadTemplateId]);
GO

CREATE INDEX [IX_EmployeeArrears_UtilityFinancialYearId] ON [dbo].[EmployeeArrears] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250805061952_Arrear_EmployeeArrears', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeArrearDetails] (
    [EmployeeArrearDetailId] uniqueidentifier NOT NULL,
    [PayheadID] uniqueidentifier NOT NULL,
    [EmployeeArrearId] uniqueidentifier NOT NULL,
    [CurrentCTCValue] decimal(18,6) NOT NULL,
    [PreviousCTCValue] decimal(18,6) NOT NULL,
    [CurrentValue] decimal(18,6) NOT NULL,
    [PreviousValue] decimal(18,6) NOT NULL,
    [DifferenceSalaryAmount] decimal(18,6) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeArrearDetails] PRIMARY KEY ([EmployeeArrearDetailId]),
    CONSTRAINT [FK_EmployeeArrearDetails_EmployeeArrears_EmployeeArrearId] FOREIGN KEY ([EmployeeArrearId]) REFERENCES [dbo].[EmployeeArrears] ([EmployeeArrearId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeArrearDetails_PayHeads_PayheadID] FOREIGN KEY ([PayheadID]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeArrearDetails_EmployeeArrearId] ON [dbo].[EmployeeArrearDetails] ([EmployeeArrearId]);
GO

CREATE INDEX [IX_EmployeeArrearDetails_PayheadID] ON [dbo].[EmployeeArrearDetails] ([PayheadID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250805065958_Arrear_EmployeeArrearsDeatilTbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '40488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '41488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '51188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '52488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '53488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '54488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '55488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '56488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '57488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '58488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '0fd66e6f-2a64-468c-b5fb-6f3516e41011';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '2686cdc2-a5ec-4b6f-ad39-3e8751d39622';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '38e2bbca-b8c8-428f-939d-03871711d808';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '7ca4ca7a-adde-4f79-bbb9-4a8d25396d33';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8192f58e-1f96-4c34-8068-73f68a0cf4aa';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = 'd7833f80-6e5a-4442-85fe-7b59b4d8abd6';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = 'de778a2c-349d-4345-ba10-2e09658c4358';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = 'fe46bb0c-ed41-4d5e-9d2f-aa45f33e2492';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '2586cdc2-a5ec-4b6f-ad39-3e8751d39622';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '98adc918-bb66-4f65-8652-ac0c02fcc577';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 88
WHERE [MenuID] = '12fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Leave Balances', [MenuName] = N'Leave Detail', [MenuPath] = N'/attendance/employee-leave-details', [SrNo] = 30
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 20
WHERE [MenuID] = '22144069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 21
WHERE [MenuID] = '22244069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 22
WHERE [MenuID] = '22344069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 23
WHERE [MenuID] = '22444069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 24
WHERE [MenuID] = '22544069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 89
WHERE [MenuID] = '494cad6f-030b-4d89-9f2a-d24025e256d3';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Type', [SrNo] = 67
WHERE [MenuID] = '4a7c9836-103d-4f48-ae19-b5d0cc4ce313';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Movement Register', [MenuName] = N'Employee Movement', [MenuParentId] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576', [MenuPath] = N'/attendance/employee-movement', [SrNo] = 73
WHERE [MenuID] = '5363ce6f-3e23-4a46-9db3-25e2ab750888';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Leave Master Setting', [SrNo] = 29
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'View Attendance By Sheet', [MenuName] = N'View Attendance By Sheet', [MenuPath] = N'/employee/employeeAttendanceBysheet', [SrNo] = 34
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 60
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc3';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 61
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Rules', [SrNo] = 62
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc5';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Eligible Employees', [SrNo] = 63
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc6';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Bonus', [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 57
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc7';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 58
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Freeze', [SrNo] = 64
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Weekly Off Setting', [MenuName] = N'WeekOff Settings', [MenuPath] = N'/attendance/attedance-module-setup-list', [SrNo] = 26
WHERE [MenuID] = '904bb248-7963-449e-9eb6-d8dfbec79e8e';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Leave Type Master', [SrNo] = 28
WHERE [MenuID] = '929e181f-7cb1-433c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'List', [SrNo] = 41
WHERE [MenuID] = '934d66ea-ddb6-4ccc-a416-a302951cb6ae';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Salary Advance', [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 55
WHERE [MenuID] = '94c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Reimbursement Approval', [MenuParentId] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576', [SrNo] = 84
WHERE [MenuID] = '94fe850f-d059-48f2-8c2d-6833d256962b';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Freeze', [SrNo] = 39
WHERE [MenuID] = '95c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 36
WHERE [MenuID] = '96c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Defination', [SrNo] = 37
WHERE [MenuID] = '97c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Slip', [SrNo] = 38
WHERE [MenuID] = '98c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Salary', [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 54
WHERE [MenuID] = '99c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Daily Summary', [MenuName] = N'Daily Summary', [MenuPath] = N'/attendance/daily-summary', [SrNo] = 32
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 66
WHERE [MenuID] = 'a02167e2-a61e-44a1-8310-e0a08a71888f';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 91
WHERE [MenuID] = 'a40d4470-4277-4f37-9dc8-8499408806a8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 71
WHERE [MenuID] = 'a81b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 76
WHERE [MenuID] = 'a82b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Leave Apply', [MenuName] = N'Leave Apply', [SrNo] = 78
WHERE [MenuID] = 'a83b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 72
WHERE [MenuID] = 'a84b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Salary Slip', [SrNo] = 77
WHERE [MenuID] = 'a85b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Loan apply', [SrNo] = 81
WHERE [MenuID] = 'a86b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 75
WHERE [MenuID] = 'a87b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 70
WHERE [MenuID] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 85
WHERE [MenuID] = 'a89b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 87
WHERE [MenuID] = 'a90b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 86
WHERE [MenuID] = 'a91b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 40
WHERE [MenuID] = 'adc1ec46-6c68-410a-b198-a128ab856b31';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Reimbursement MIS', [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 59
WHERE [MenuID] = 'b478a86d-ec26-4a63-94b2-0beb8b5be8dc';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Limit', [SrNo] = 68
WHERE [MenuID] = 'b557182d-0b0e-4119-b177-153a22ef9b3a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 90
WHERE [MenuID] = 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'ALMS', [SrNo] = 25
WHERE [MenuID] = 'c88b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 53
WHERE [MenuID] = 'd1169139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 52
WHERE [MenuID] = 'd1769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 51
WHERE [MenuID] = 'd2769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 45
WHERE [MenuID] = 'd3769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Upload Attendance By Sheet', [MenuName] = N'Upload Attendance By Sheet', [MenuPath] = N'/employee/addEmployeeAttendanceBysheet', [SrNo] = 33
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 44
WHERE [MenuID] = 'd4769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 46
WHERE [MenuID] = 'd5769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 47
WHERE [MenuID] = 'd6769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 48
WHERE [MenuID] = 'd7769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 49
WHERE [MenuID] = 'd8769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 50
WHERE [MenuID] = 'd9769139-c09e-4284-9083-9f79740c118a';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 43
WHERE [MenuID] = 'de768a2c-349d-4345-ba10-2e09658c4358';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Loan', [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 56
WHERE [MenuID] = 'de788a2c-349d-4345-ba10-2e09658c4358';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Reimbursement Request', [MenuParentId] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576', [SrNo] = 83
WHERE [MenuID] = 'df65a9d2-1413-4e71-bc21-43cd4cc73e78';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Location'
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee187';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Pay Head', [SrNo] = 8
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee190';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Pay Head Group', [SrNo] = 7
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee191';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Pay Head Template'
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee192';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Relation Type'
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee193';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 12
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee194';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 11
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee195';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Attendance Source', [SrNo] = 31
WHERE [MenuID] = 'e53cde3a-cb5f-4bbc-972f-a3bb62cabb55';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 69
WHERE [MenuID] = 'f310197b-f0fd-4e96-bc3d-0e3cfae31029';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Payment', [SrNo] = 42
WHERE [MenuID] = 'fc79a019-bd0c-45d9-907c-2c50034926bf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 14
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 15
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247043';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 16
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247044';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 17
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 18
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247046';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 19
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247047';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Holiday Master', [SrNo] = 27
WHERE [MenuID] = 'fdd6ce20-2528-466c-a0d6-4291c2e913ed';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('8b35e347-cc2d-438a-b2e6-eeb45f243c70', N'View Attendance By System', N'View', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/employee/employeeAttendance', N'Testing', 35, 1),
('8fd4abad-5d17-485a-b192-c91521820bc9', N'Disbursement', N'BonusDisbursement', '8fd3abad-5d17-485a-b192-c91521820bc3', N'/bonus/bonus-disbursement', N'Testing', 65, 1),
('a83b4bd6-14a4-4e72-9781-a465aabb3576', N'Leave Approval', N'Leave Approval', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/leave-approval', N'Testing', 79, 1),
('a83b5bd6-14a4-4e72-9781-a465aabb3576', N'Loan Approval', N'Loan Approval', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/loan/loanSupervisor', N'Testing', 82, 1),
('a84b7bd6-14a4-4e72-9781-a465aabb3576', N'Monthly Attendance', N'Monthly Attendance', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/monthly-attendance', N'Testing', 74, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('11488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee184', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('12488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee185', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('13488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee186', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('14488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee187', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('15488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee188', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('16488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee189', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('17488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee190', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('18488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee191', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('19488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee192', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('20488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee196', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('21488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee193', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('22488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee195', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('23488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df66588c-8e38-4124-ba99-16d7ca9ee194', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('24488b66-7c5b-46fe-f2d3-08dd49ca0c67', '22144069-4752-4c14-af1c-000beeb4f11c', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('25488b66-7c5b-46fe-f2d3-08dd49ca0c67', '22244069-4752-4c14-af1c-000beeb4f11c', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('26488b66-7c5b-46fe-f2d3-08dd49ca0c67', '22344069-4752-4c14-af1c-000beeb4f11c', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('27188b66-7c5b-46fe-f2d3-08dd49ca0c67', '22544069-4752-4c14-af1c-000beeb4f11c', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('27488b66-7c5b-46fe-f2d3-08dd49ca0c67', '22444069-4752-4c14-af1c-000beeb4f11c', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('28488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc3', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('29488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc4', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('30488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc5', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('31488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc6', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('32488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc7', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('33488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc8', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('34488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd3abad-5d17-485a-b192-c91521820bc9', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('35488b66-7c5b-46fe-f2d3-08dd49ca0c67', '96c848a7-e087-43ec-ad31-a67fa5904bcf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('36488b66-7c5b-46fe-f2d3-08dd49ca0c67', '97c848a7-e087-43ec-ad31-a67fa5904bcf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('37488b66-7c5b-46fe-f2d3-08dd49ca0c67', '98c848a7-e087-43ec-ad31-a67fa5904bcf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('38488b66-7c5b-46fe-f2d3-08dd49ca0c67', '99c848a7-e087-43ec-ad31-a67fa5904bcf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('39188b66-7c5b-46fe-f2d3-08dd49ca0c67', '94c848a7-e087-43ec-ad31-a67fa5904bcf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('39488b66-7c5b-46fe-f2d3-08dd49ca0c67', '95c848a7-e087-43ec-ad31-a67fa5904bcf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('41188b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd1169139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('42488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd4769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('43488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd3769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('44488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd5769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('45488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd6769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('46488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd7769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('47188b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd1769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('47288b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd2769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('47388b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd9769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('47488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd8769139-c09e-4284-9083-9f79740c118a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('48488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'adc1ec46-6c68-410a-b198-a128ab856b31', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('49488b66-7c5b-46fe-f2d3-08dd49ca0c67', '934d66ea-ddb6-4ccc-a416-a302951cb6ae', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('50488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc79a019-bd0c-45d9-907c-2c50034926bf', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('51288b66-7c5b-46fe-f2d3-08dd49ca0c67', 'de788a2c-349d-4345-ba10-2e09658c4358', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('51488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'de768a2c-349d-4345-ba10-2e09658c4358', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('59488b66-7c5b-46fe-f2d3-08dd49ca0c67', '12fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('60488b66-7c5b-46fe-f2d3-08dd49ca0c67', '494cad6f-030b-4d89-9f2a-d24025e256d3', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('61488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a40d4470-4277-4f37-9dc8-8499408806a8', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('62488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('63488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a02167e2-a61e-44a1-8310-e0a08a71888f', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('64488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'b478a86d-ec26-4a63-94b2-0beb8b5be8dc', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('65488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'b557182d-0b0e-4119-b177-153a22ef9b3a', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('66488b66-7c5b-46fe-f2d3-08dd49ca0c67', '4a7c9836-103d-4f48-ae19-b5d0cc4ce313', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('67488b66-7c5b-46fe-f2d3-08dd49ca0c67', '94fe850f-d059-48f2-8c2d-6833d256962b', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('68488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'f310197b-f0fd-4e96-bc3d-0e3cfae31029', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('69488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'df65a9d2-1413-4e71-bc21-43cd4cc73e78', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('70488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('71488b66-7c5b-46fe-f2d3-08dd49ca0c67', '904bb248-7963-449e-9eb6-d8dfbec79e8e', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('72488b66-7c5b-46fe-f2d3-08dd49ca0c67', '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('73488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'e53cde3a-cb5f-4bbc-972f-a3bb62cabb55', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('75488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fdd6ce20-2528-466c-a0d6-4291c2e913ed', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('76488b66-7c5b-46fe-f2d3-08dd49ca0c67', '9ff760b9-d689-4595-a8d7-3ff0443ac3f9', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('77488b66-7c5b-46fe-f2d3-08dd49ca0c67', '929e181f-7cb1-433c-9c0e-4910570765da', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('78488b66-7c5b-46fe-f2d3-08dd49ca0c67', '7c410b14-e4ce-4807-94e5-f061240b0f7c', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('79488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'd3d6b137-8187-4841-8825-c0536965c55e', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('80488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8b35e287-cc2d-438a-b2e6-eeb45f233c70', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('81488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('82488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247043', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('83488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247044', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('84488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('85488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247046', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('86488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247047', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91188b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91288b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a81b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91388b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a82b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a83b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91588b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a84b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91589b66-6c5b-46fe-f2d3-08dd49ca0c67', '5363ce6f-3e23-4a46-9db3-25e2ab750888', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91589b66-7c5b-46fe-f2d3-08dd49ca0c67', '5363ce6f-3e23-4a46-9db3-25e2ab750888', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91688b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a85b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91788b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a86b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91888b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a87b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91988b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a89b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92088b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a90b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('92188b66-7c5b-46fe-f2d3-08dd49ca0c67', 'a91b9bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
    SET IDENTITY_INSERT [dbo].[Role] ON;
INSERT INTO [dbo].[Role] ([RoleID], [Remarks], [RoleDisplayName], [RoleName], [Status])
VALUES ('13488b66-6c5b-46fe-f2d3-08dd49ca0c67', N'Testing', N'Manager', N'Manager', 1),
('14488b66-6c5b-46fe-f2d3-08dd49ca0c67', N'Testing', N'Employee', N'Employee', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleID', N'Remarks', N'RoleDisplayName', N'RoleName', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[Role]'))
    SET IDENTITY_INSERT [dbo].[Role] OFF;
GO

UPDATE [dbo].[MenuRoleMappings] SET [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70'
WHERE [MenuRoleMappingId] = '74488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('34588b66-6c5b-46fe-f2d3-08dd49ca0c67', '8fd4abad-5d17-485a-b192-c91521820bc9', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('34588b66-7c5b-46fe-f2d3-08dd49ca0c67', '8fd4abad-5d17-485a-b192-c91521820bc9', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('67488b66-8c5b-46fe-f2d3-08dd49ca0c67', '94fe850f-d059-48f2-8c2d-6833d256962b', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('69488b66-8c5b-46fe-f2d3-08dd49ca0c67', 'df65a9d2-1413-4e71-bc21-43cd4cc73e78', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('69488b66-9c5b-46fe-f2d3-08dd49ca0c67', 'df65a9d2-1413-4e71-bc21-43cd4cc73e78', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('74488b66-7c5b-46fe-f2d3-08dd49ca0c67', '8b35e347-cc2d-438a-b2e6-eeb45f243c70', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91188b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91188b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91288b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a81b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91288b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a81b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91388b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a82b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91388b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a82b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c87', 'a83b4bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c97', 'a83b5bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-7c5b-46fe-f2d3-08dd49ca0c87', 'a83b4bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-7c5b-46fe-f2d3-08dd49ca0c97', 'a83b5bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a83b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-8c5b-46fe-f2d3-08dd49ca0c87', 'a83b4bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-8c5b-46fe-f2d3-08dd49ca0c97', 'a83b5bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91488b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a83b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91588b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a84b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91588b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a84b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91588b76-6c5b-46fe-f2d3-08dd49ca0c67', 'a84b7bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91588b76-7c5b-46fe-f2d3-08dd49ca0c67', 'a84b7bd6-14a4-4e72-9781-a465aabb3576', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91588b76-8c5b-46fe-f2d3-08dd49ca0c67', 'a84b7bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91588b76-9c5b-46fe-f2d3-08dd49ca0c67', 'a84b7bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91589b66-8c5b-46fe-f2d3-08dd49ca0c67', '5363ce6f-3e23-4a46-9db3-25e2ab750888', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91589b66-9c5b-46fe-f2d3-08dd49ca0c67', '5363ce6f-3e23-4a46-9db3-25e2ab750888', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91688b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a85b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91688b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a85b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91788b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a86b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91788b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a86b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91888b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a87b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91888b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a87b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91988b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a89b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91988b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a89b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('92088b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a90b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('92088b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a90b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('92188b66-8c5b-46fe-f2d3-08dd49ca0c67', 'a91b9bd6-14a4-4e72-9781-a465aabb3576', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('92188b66-9c5b-46fe-f2d3-08dd49ca0c67', 'a91b9bd6-14a4-4e72-9781-a465aabb3576', '14488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250807194557_menuDataUpdated', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId];
GO

DECLARE @var124 sysname;
SELECT @var124 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'EmployeeBankDetailId');
IF @var124 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var124 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [EmployeeBankDetailId] uniqueidentifier NULL;
GO

DECLARE @var125 sysname;
SELECT @var125 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'Description');
IF @var125 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var125 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] ALTER COLUMN [Description] nvarchar(max) NULL;
GO

CREATE TABLE [dbo].[Gratuities] (
    [GratuityId] uniqueidentifier NOT NULL,
    [ServicePeriod] nvarchar(max) NOT NULL,
    [LastSalary] decimal(18,2) NOT NULL,
    [FinalAmount] decimal(18,2) NULL,
    [Status] nvarchar(max) NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [GratuityRuleId] uniqueidentifier NULL,
    CONSTRAINT [PK_Gratuities] PRIMARY KEY ([GratuityId]),
    CONSTRAINT [FK_Gratuities_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Gratuities_GratuityRules_GratuityRuleId] FOREIGN KEY ([GratuityRuleId]) REFERENCES [dbo].[GratuityRules] ([GratuituRuleId])
);
GO

CREATE INDEX [IX_Gratuities_EmployeeId] ON [dbo].[Gratuities] ([EmployeeId]);
GO

CREATE INDEX [IX_Gratuities_GratuityRuleId] ON [dbo].[Gratuities] ([GratuityRuleId]);
GO

ALTER TABLE [dbo].[Salaries] ADD CONSTRAINT [FK_Salaries_EmployeeBankDetailes_EmployeeBankDetailId] FOREIGN KEY ([EmployeeBankDetailId]) REFERENCES [dbo].[EmployeeBankDetailes] ([EmployeeBankDetailId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250808074946_AddnewtableGratuities', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Shifts] (
    [ShiftID] uniqueidentifier NOT NULL,
    [ShiftName] nvarchar(max) NOT NULL,
    [StartTime] nvarchar(max) NOT NULL,
    [EndTime] nvarchar(max) NOT NULL,
    [StartTimeGracePeriod] nvarchar(max) NOT NULL,
    [EndTimeGracePeriod] nvarchar(max) NOT NULL,
    [WorkDuration] nvarchar(max) NOT NULL,
    [HalfDayDuration] nvarchar(max) NOT NULL,
    [MaximumBreakDuration] nvarchar(max) NOT NULL,
    [MaximumNumberOfBreak] nvarchar(max) NOT NULL,
    [AutoClockOut] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Shifts] PRIMARY KEY ([ShiftID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250812115434_ShiftMasteronDB', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ShiftAllocations] (
    [ShiftAllocationID] uniqueidentifier NOT NULL,
    [EffectiveDate] datetime2 NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [ShiftID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ShiftAllocations] PRIMARY KEY ([ShiftAllocationID]),
    CONSTRAINT [FK_ShiftAllocations_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_ShiftAllocations_Shifts_ShiftID] FOREIGN KEY ([ShiftID]) REFERENCES [dbo].[Shifts] ([ShiftID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ShiftAllocations_EmployeeId] ON [dbo].[ShiftAllocations] ([EmployeeId]);
GO

CREATE INDEX [IX_ShiftAllocations_ShiftID] ON [dbo].[ShiftAllocations] ([ShiftID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250818055814_shiftallocation_table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ShiftChangeAndSwaps] (
    [ShiftChangeAndSwapId] uniqueidentifier NOT NULL,
    [ApprovelDate] datetime2 NOT NULL,
    [RequestDate] datetime2 NOT NULL,
    [RequestEmployeeID] uniqueidentifier NOT NULL,
    [ReplacedEmployeeID] uniqueidentifier NOT NULL,
    [CurrentShiftID] uniqueidentifier NOT NULL,
    [RequestShiftID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ShiftChangeAndSwaps] PRIMARY KEY ([ShiftChangeAndSwapId]),
    CONSTRAINT [FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_ReplacedEmployeeID] FOREIGN KEY ([ReplacedEmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_RequestEmployeeID] FOREIGN KEY ([RequestEmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ShiftChangeAndSwaps_Shifts_CurrentShiftID] FOREIGN KEY ([CurrentShiftID]) REFERENCES [dbo].[Shifts] ([ShiftID]),
    CONSTRAINT [FK_ShiftChangeAndSwaps_Shifts_RequestShiftID] FOREIGN KEY ([RequestShiftID]) REFERENCES [dbo].[Shifts] ([ShiftID])
);
GO

CREATE INDEX [IX_ShiftChangeAndSwaps_CurrentShiftID] ON [dbo].[ShiftChangeAndSwaps] ([CurrentShiftID]);
GO

CREATE INDEX [IX_ShiftChangeAndSwaps_ReplacedEmployeeID] ON [dbo].[ShiftChangeAndSwaps] ([ReplacedEmployeeID]);
GO

CREATE INDEX [IX_ShiftChangeAndSwaps_RequestEmployeeID] ON [dbo].[ShiftChangeAndSwaps] ([RequestEmployeeID]);
GO

CREATE INDEX [IX_ShiftChangeAndSwaps_RequestShiftID] ON [dbo].[ShiftChangeAndSwaps] ([RequestShiftID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250818062046_shiftChangeAndRequest_table', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeTempBatches] (
    [TempBatchId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [SubmittedDataJson] nvarchar(max) NULL,
    [Status] nvarchar(max) NULL,
    [SubmittedBy] nvarchar(max) NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [SubmittedDate] datetime2 NULL,
    [ApprovedDate] datetime2 NULL,
    CONSTRAINT [PK_EmployeeTempBatches] PRIMARY KEY ([TempBatchId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250818080830_CreateEmployeeTempBatch', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('13fa1336-63f0-4ac0-8fcf-006ee1297141', N'Gratuity', N'Gratuity', NULL, N'/gratuity', N'Testing', 92, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('31fa1336-63f0-4ac0-8fcf-006ee1297141', N'Arrear', N'Arrear', NULL, N'/arrear', N'Testing', 95, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('14fa1336-63f0-4ac0-8fcf-006ee1297141', N'Gratuity calculator', N'Gratuitycalculator', '13fa1336-63f0-4ac0-8fcf-006ee1297141', N'/gratuity', N'Testing', 93, 1),
('15fa1336-63f0-4ac0-8fcf-006ee1297141', N'Rules', N'Rules', '13fa1336-63f0-4ac0-8fcf-006ee1297141', N'/gratuity/GratuityRule', N'Testing', 94, 1),
('32fa1336-63f0-4ac0-8fcf-006ee1297141', N'Arrear masterr', N'Arrear-master', '31fa1336-63f0-4ac0-8fcf-006ee1297141', N'/arrear/arrear-master', N'Testing', 96, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10418b66-7c5b-46fe-f2d3-08dd49ca0c67', '13fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('10518b66-7c5b-46fe-f2d3-08dd49ca0c67', '31fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10428b66-7c5b-46fe-f2d3-08dd49ca0c67', '14fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10438b66-7c5b-46fe-f2d3-08dd49ca0c67', '15fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10528b66-7c5b-46fe-f2d3-08dd49ca0c67', '32fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250818120946_GratuityandArrear', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[BranchOvertimeSettings] (
    [BranchOvertimeSettingID] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [OTDailyLimit] decimal(18,2) NOT NULL,
    [OTWeeklyLimit] decimal(18,2) NOT NULL,
    [OTMonthlyLimit] decimal(18,2) NOT NULL,
    [OTQuarterlyLimit] decimal(18,2) NOT NULL,
    [OTAnuualyLimit] decimal(18,2) NOT NULL,
    [NormalOTRateMultiplierBase] nvarchar(max) NOT NULL,
    [NormalOTRate] nvarchar(max) NOT NULL,
    [HolidayOTRateMultiplierBase] nvarchar(max) NOT NULL,
    [HolidayOTRate] nvarchar(max) NOT NULL,
    [BookKeeping] nvarchar(max) NOT NULL,
    [ThresholdHours] decimal(18,2) NOT NULL,
    [MaxHours] decimal(18,2) NOT NULL,
    [EarlyEntryIncl] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_BranchOvertimeSettings] PRIMARY KEY ([BranchOvertimeSettingID]),
    CONSTRAINT [FK_BranchOvertimeSettings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_BranchOvertimeSettings_CompanyBranchId] ON [dbo].[BranchOvertimeSettings] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250822064811_table_BranchOvertimeSetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var126 sysname;
SELECT @var126 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[ShiftChangeAndSwaps]') AND [c].[name] = N'RequestDate');
IF @var126 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[ShiftChangeAndSwaps] DROP CONSTRAINT [' + @var126 + '];');
ALTER TABLE [dbo].[ShiftChangeAndSwaps] ALTER COLUMN [RequestDate] datetime2 NULL;
GO

DECLARE @var127 sysname;
SELECT @var127 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[ShiftChangeAndSwaps]') AND [c].[name] = N'ReplacedEmployeeID');
IF @var127 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[ShiftChangeAndSwaps] DROP CONSTRAINT [' + @var127 + '];');
ALTER TABLE [dbo].[ShiftChangeAndSwaps] ALTER COLUMN [ReplacedEmployeeID] uniqueidentifier NULL;
GO

DECLARE @var128 sysname;
SELECT @var128 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[ShiftChangeAndSwaps]') AND [c].[name] = N'ApprovelDate');
IF @var128 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[ShiftChangeAndSwaps] DROP CONSTRAINT [' + @var128 + '];');
ALTER TABLE [dbo].[ShiftChangeAndSwaps] ALTER COLUMN [ApprovelDate] datetime2 NULL;
GO

ALTER TABLE [dbo].[ShiftChangeAndSwaps] ADD [ApprovedByEmployeeID] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[ShiftChangeAndSwaps] ADD [Requeststatus] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_ShiftChangeAndSwaps_ApprovedByEmployeeID] ON [dbo].[ShiftChangeAndSwaps] ([ApprovedByEmployeeID]);
GO

ALTER TABLE [dbo].[ShiftChangeAndSwaps] ADD CONSTRAINT [FK_ShiftChangeAndSwaps_EmployeeBasicDetailes_ApprovedByEmployeeID] FOREIGN KEY ([ApprovedByEmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250822071047_table_ShiftChangeAndSwap_Col_Modidy', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('33fa1336-63f0-4ac0-8fcf-006ee1297141', N'Arrear Calculation', N'Arrear-Calculation', '31fa1336-63f0-4ac0-8fcf-006ee1297141', N'/arrear/arrear-calculation', N'Testing', 96, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10448b66-7c5b-46fe-f2d3-08dd49ca0c67', '13fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('10548b66-7c5b-46fe-f2d3-08dd49ca0c67', '31fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10458b66-7c5b-46fe-f2d3-08dd49ca0c67', '14fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('10468b66-7c5b-46fe-f2d3-08dd49ca0c67', '15fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('10538b66-7c5b-46fe-f2d3-08dd49ca0c67', '33fa1336-63f0-4ac0-8fcf-006ee1297141', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('10558b66-7c5b-46fe-f2d3-08dd49ca0c67', '32fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('10568b66-7c5b-46fe-f2d3-08dd49ca0c67', '33fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250823112043_table_menudataofgratutyandarrear', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeAttendanceSetups] (
    [EmployeeAttendanceSetupID] uniqueidentifier NOT NULL,
    [EmployeeID] uniqueidentifier NOT NULL,
    [ManagmentCategory] nvarchar(max) NOT NULL,
    [OvertimeAllowed] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeAttendanceSetups] PRIMARY KEY ([EmployeeAttendanceSetupID]),
    CONSTRAINT [FK_EmployeeAttendanceSetups_EmployeeBasicDetailes_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeAttendanceSetups_EmployeeID] ON [dbo].[EmployeeAttendanceSetups] ([EmployeeID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250823121223_table_EmployeeAttendanceSetups', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[OvertimeDailyDetails] (
    [OvertimeDailyDetailID] uniqueidentifier NOT NULL,
    [CalculatedOT] nvarchar(max) NOT NULL,
    [ApprovelDate] nvarchar(max) NOT NULL,
    [EmployeeID] uniqueidentifier NOT NULL,
    [BranchOTSettingID] uniqueidentifier NOT NULL,
    [MovementID] uniqueidentifier NOT NULL,
    [ApprovedByEmployeeID] uniqueidentifier NOT NULL,
    [RequestStatus] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_OvertimeDailyDetails] PRIMARY KEY ([OvertimeDailyDetailID]),
    CONSTRAINT [FK_OvertimeDailyDetails_BranchOvertimeSettings_BranchOTSettingID] FOREIGN KEY ([BranchOTSettingID]) REFERENCES [dbo].[BranchOvertimeSettings] ([BranchOvertimeSettingID]),
    CONSTRAINT [FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID] FOREIGN KEY ([ApprovedByEmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_OvertimeDailyDetails_EmployeeBasicDetailes_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_OvertimeDailyDetails_EmployeeMovements_MovementID] FOREIGN KEY ([MovementID]) REFERENCES [dbo].[EmployeeMovements] ([MovementID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_OvertimeDailyDetails_ApprovedByEmployeeID] ON [dbo].[OvertimeDailyDetails] ([ApprovedByEmployeeID]);
GO

CREATE INDEX [IX_OvertimeDailyDetails_BranchOTSettingID] ON [dbo].[OvertimeDailyDetails] ([BranchOTSettingID]);
GO

CREATE INDEX [IX_OvertimeDailyDetails_EmployeeID] ON [dbo].[OvertimeDailyDetails] ([EmployeeID]);
GO

CREATE INDEX [IX_OvertimeDailyDetails_MovementID] ON [dbo].[OvertimeDailyDetails] ([MovementID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250825055943_Table_overtimeDailyDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var129 sysname;
SELECT @var129 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[OvertimeDailyDetails]') AND [c].[name] = N'CalculatedOT');
IF @var129 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[OvertimeDailyDetails] DROP CONSTRAINT [' + @var129 + '];');
ALTER TABLE [dbo].[OvertimeDailyDetails] ALTER COLUMN [CalculatedOT] decimal(18,2) NOT NULL;
GO

CREATE TABLE [dbo].[OverTimeMonthlyDetails] (
    [OverTimeMonthlyDetailID] uniqueidentifier NOT NULL,
    [TotalOTHoursINnonth] nvarchar(max) NOT NULL,
    [BranchOTSettingID] uniqueidentifier NOT NULL,
    [TotalOTHoursInMonth] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OverTimeMonthlyDetails] PRIMARY KEY ([OverTimeMonthlyDetailID]),
    CONSTRAINT [FK_OverTimeMonthlyDetails_BranchOvertimeSettings_BranchOTSettingID] FOREIGN KEY ([BranchOTSettingID]) REFERENCES [dbo].[BranchOvertimeSettings] ([BranchOvertimeSettingID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_OverTimeMonthlyDetails_BranchOTSettingID] ON [dbo].[OverTimeMonthlyDetails] ([BranchOTSettingID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250825062549_Table_overtimeMonthlyDeatil', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250825122228_BaseClass_OvertimeMonthlyDetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('8b35e357-cc2d-438a-b2e6-eeb45f243c70', N'Shift master', N'Shift-master', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/shift-master', N'Testing', 35, 1),
('8b35e358-cc2d-438a-b2e6-eeb45f243c70', N'Shift allocation', N'Shift-allocation', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/shift-allocation', N'Testing', 35, 1),
('8b35e359-cc2d-438a-b2e6-eeb45f243c70', N'Shift Change Requests', N'Shift-Change-Requests', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/shift-change-requests', N'Testing', 35, 1),
('8b35e360-cc2d-438a-b2e6-eeb45f243c70', N'Shift Change Approvals', N'Shift-Change-Approvals', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/shift-change-approval', N'Testing', 35, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92288b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e357-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92388b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92488b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e359-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92588b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e360-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250825125555_shiftmasterinMenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var130 sysname;
SELECT @var130 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchOvertimeSettings]') AND [c].[name] = N'EarlyEntryIncl');
IF @var130 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchOvertimeSettings] DROP CONSTRAINT [' + @var130 + '];');
ALTER TABLE [dbo].[BranchOvertimeSettings] DROP COLUMN [EarlyEntryIncl];
GO

DECLARE @var131 sysname;
SELECT @var131 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchOvertimeSettings]') AND [c].[name] = N'MaxHours');
IF @var131 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchOvertimeSettings] DROP CONSTRAINT [' + @var131 + '];');
ALTER TABLE [dbo].[BranchOvertimeSettings] DROP COLUMN [MaxHours];
GO

DECLARE @var132 sysname;
SELECT @var132 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchOvertimeSettings]') AND [c].[name] = N'ThresholdHours');
IF @var132 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchOvertimeSettings] DROP CONSTRAINT [' + @var132 + '];');
ALTER TABLE [dbo].[BranchOvertimeSettings] DROP COLUMN [ThresholdHours];
GO

ALTER TABLE [dbo].[Shifts] ADD [EarlyEntryIncl] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [dbo].[Shifts] ADD [ThresholdHours] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

DECLARE @var133 sysname;
SELECT @var133 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchOvertimeSettings]') AND [c].[name] = N'NormalOTRate');
IF @var133 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchOvertimeSettings] DROP CONSTRAINT [' + @var133 + '];');
ALTER TABLE [dbo].[BranchOvertimeSettings] ALTER COLUMN [NormalOTRate] decimal(18,2) NOT NULL;
GO

DECLARE @var134 sysname;
SELECT @var134 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchOvertimeSettings]') AND [c].[name] = N'HolidayOTRate');
IF @var134 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchOvertimeSettings] DROP CONSTRAINT [' + @var134 + '];');
ALTER TABLE [dbo].[BranchOvertimeSettings] ALTER COLUMN [HolidayOTRate] decimal(18,2) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250826055249_shiftandOvertimeBranchSettng_Chnages', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Gratuity calculation', [MenuName] = N'Gratuitycalculation'
WHERE [MenuID] = '14fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 97
WHERE [MenuID] = '33fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('22644069-4752-4c14-af1c-000beeb4f11c', N'Appraisel letter', N'Appraisel-letter', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/appraisel-letter', N'Testing', 98, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('27288b66-6c5b-46fe-f2d3-08dd49ca0c67', '22644069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250826122308_apraiselletterinMenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Shifts] ADD [NoOFEmployeesInShift] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Shifts] ADD [ShiftEndDays] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Shifts] ADD [ShiftStartDays] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250827060314_add_columninShift', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [ShiftID] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_EmployeeMovements_ShiftID] ON [dbo].[EmployeeMovements] ([ShiftID]);
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD CONSTRAINT [FK_EmployeeMovements_Shifts_ShiftID] FOREIGN KEY ([ShiftID]) REFERENCES [dbo].[Shifts] ([ShiftID]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250827070531_add_shiftManagment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var135 sysname;
SELECT @var135 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[OvertimeDailyDetails]') AND [c].[name] = N'ApprovelDate');
IF @var135 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[OvertimeDailyDetails] DROP CONSTRAINT [' + @var135 + '];');
ALTER TABLE [dbo].[OvertimeDailyDetails] ALTER COLUMN [ApprovelDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250827072107_addcoluminovertimedail_modification', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] DROP CONSTRAINT [FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID];
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] DROP CONSTRAINT [FK_OvertimeDailyDetails_EmployeeMovements_MovementID];
GO

DROP INDEX [IX_OvertimeDailyDetails_MovementID] ON [dbo].[OvertimeDailyDetails];
GO

DECLARE @var136 sysname;
SELECT @var136 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[OvertimeDailyDetails]') AND [c].[name] = N'MovementID');
IF @var136 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[OvertimeDailyDetails] DROP CONSTRAINT [' + @var136 + '];');
ALTER TABLE [dbo].[OvertimeDailyDetails] DROP COLUMN [MovementID];
GO

DECLARE @var137 sysname;
SELECT @var137 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[OvertimeDailyDetails]') AND [c].[name] = N'ApprovedByEmployeeID');
IF @var137 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[OvertimeDailyDetails] DROP CONSTRAINT [' + @var137 + '];');
ALTER TABLE [dbo].[OvertimeDailyDetails] ALTER COLUMN [ApprovedByEmployeeID] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD [CheckOutMovementID] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD [CheckinMovementID] uniqueidentifier NULL;
GO

CREATE INDEX [IX_OvertimeDailyDetails_CheckinMovementID] ON [dbo].[OvertimeDailyDetails] ([CheckinMovementID]);
GO

CREATE INDEX [IX_OvertimeDailyDetails_CheckOutMovementID] ON [dbo].[OvertimeDailyDetails] ([CheckOutMovementID]);
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD CONSTRAINT [FK_OvertimeDailyDetails_EmployeeBasicDetailes_ApprovedByEmployeeID] FOREIGN KEY ([ApprovedByEmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]);
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD CONSTRAINT [FK_OvertimeDailyDetails_EmployeeMovements_CheckinMovementID] FOREIGN KEY ([CheckinMovementID]) REFERENCES [dbo].[EmployeeMovements] ([MovementID]);
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD CONSTRAINT [FK_OvertimeDailyDetails_EmployeeMovements_CheckOutMovementID] FOREIGN KEY ([CheckOutMovementID]) REFERENCES [dbo].[EmployeeMovements] ([MovementID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250827073748_addcheckoutovertime_modification', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Shifts] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_Shifts_CompanyBranchId] ON [dbo].[Shifts] ([CompanyBranchId]);
GO

ALTER TABLE [dbo].[Shifts] ADD CONSTRAINT [FK_Shifts_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250827094120_BranchIdInside_Shift', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var138 sysname;
SELECT @var138 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'WorkDuration');
IF @var138 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var138 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [WorkDuration] time NOT NULL;
GO

DECLARE @var139 sysname;
SELECT @var139 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'StartTimeGracePeriod');
IF @var139 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var139 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [StartTimeGracePeriod] time NOT NULL;
GO

DECLARE @var140 sysname;
SELECT @var140 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'StartTime');
IF @var140 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var140 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [StartTime] time NOT NULL;
GO

DECLARE @var141 sysname;
SELECT @var141 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'NoOFEmployeesInShift');
IF @var141 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var141 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [NoOFEmployeesInShift] int NOT NULL;
GO

DECLARE @var142 sysname;
SELECT @var142 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'MaximumNumberOfBreak');
IF @var142 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var142 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [MaximumNumberOfBreak] int NOT NULL;
GO

DECLARE @var143 sysname;
SELECT @var143 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'MaximumBreakDuration');
IF @var143 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var143 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [MaximumBreakDuration] time NOT NULL;
GO

DECLARE @var144 sysname;
SELECT @var144 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'HalfDayDuration');
IF @var144 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var144 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [HalfDayDuration] time NOT NULL;
GO

DECLARE @var145 sysname;
SELECT @var145 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'EndTimeGracePeriod');
IF @var145 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var145 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [EndTimeGracePeriod] time NOT NULL;
GO

DECLARE @var146 sysname;
SELECT @var146 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'EndTime');
IF @var146 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var146 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [EndTime] time NOT NULL;
GO

DECLARE @var147 sysname;
SELECT @var147 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'AutoClockOut');
IF @var147 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var147 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [AutoClockOut] bit NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250829061300_columndatatyechnagesinshift', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [NormalDayOvertime] decimal(18,2) NULL;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [WeekOfDayOvetime] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250829095605_AddColumnOvertimeEmployeAttendence', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD [OverTimeDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250830054159_AddColumnOvertimeTableOFDate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BranchOvertimeSettings] ADD [OverTimeWorkingDay] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250830085535_AddColBranchOTWorkingDays', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BranchOvertimeSettings] ADD [WorkkingHours] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250830104748_AddColBranchOTWorkinghours', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var148 sysname;
SELECT @var148 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[OverTimeMonthlyDetails]') AND [c].[name] = N'TotalOTHoursINnonth');
IF @var148 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[OverTimeMonthlyDetails] DROP CONSTRAINT [' + @var148 + '];');
ALTER TABLE [dbo].[OverTimeMonthlyDetails] DROP COLUMN [TotalOTHoursINnonth];
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [AttendanceMonth] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [AttendanceYear] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [EmployeeID] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
GO

CREATE INDEX [IX_OverTimeMonthlyDetails_EmployeeID] ON [dbo].[OverTimeMonthlyDetails] ([EmployeeID]);
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD CONSTRAINT [FK_OverTimeMonthlyDetails_EmployeeBasicDetailes_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250901062717_twocolOverTimeMonthly', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [ProvidedTotalOTHoursInMonth] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [ProvidedTotalWeekofOTHoursInMonth] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[OverTimeMonthlyDetails] ADD [TotalWeekofOTHoursInMonth] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD [OverTimeType] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250903054337_OverTimeTyeColinOvertime', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[OvertimeDailyDetails] ADD [RevisedCalculatedOT] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250904050848_addcolumnRevisedOvertime', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [BiometricCode] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250904083531_AddBiometricCode', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 100
WHERE [MenuID] = 'a90b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('22744069-4752-4c14-af1c-000beeb4f11c', N'On Boarding', N'OnBoarding', '22144069-4752-4c14-af1c-000beeb4f11c', N'/onboarding/onboarding-request', N'Testing', 99, 1),
('8b35e361-cc2d-438a-b2e6-eeb45f243c70', N'Shift Report', N'Shift-Report', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/shift-report', N'Testing', 35, 1),
('8b35e362-cc2d-438a-b2e6-eeb45f243c70', N'Overtime', N'Overtime', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/overtime-list', N'Testing', 35, 1),
('8b35e363-cc2d-438a-b2e6-eeb45f243c70', N'OverTime Approval', N'OverTimeApproval', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/overtime-approval', N'Testing', 101, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('27388b66-6c5b-46fe-f2d3-08dd49ca0c67', '22744069-4752-4c14-af1c-000beeb4f11c', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74588b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e361-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74688b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e362-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74788b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250906064111_addovertimeonBoradinginmenuData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/employee/employeeOnboardingRequest'
WHERE [MenuID] = '22744069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250906080631_UpdateonBoardingPath', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId];
GO

DECLARE @var149 sysname;
SELECT @var149 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeavetypeId');
IF @var149 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var149 + '];');
ALTER TABLE [dbo].[LeaveApplys] ALTER COLUMN [LeavetypeId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [EmployeeAttendanceId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD [Source] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_LeaveApplys_EmployeeAttendanceId] ON [dbo].[LeaveApplys] ([EmployeeAttendanceId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]);
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250908120624_addcolumnnullableintolleaveapply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeavesPolicies] DROP CONSTRAINT [FK_LeavesPolicies_LeavesTypes_LeavesTypeId];
GO

ALTER TABLE [dbo].[LeavesTypes] DROP CONSTRAINT [PK_LeavesTypes];
GO

EXEC sp_rename N'[dbo].[LeavesTypes]', N'LeavesType';
GO

ALTER TABLE [dbo].[LeavesType] ADD CONSTRAINT [PK_LeavesType] PRIMARY KEY ([LeavesTypeId]);
GO

ALTER TABLE [dbo].[LeavesPolicies] ADD CONSTRAINT [FK_LeavesPolicies_LeavesType_LeavesTypeId] FOREIGN KEY ([LeavesTypeId]) REFERENCES [dbo].[LeavesType] ([LeavesTypeId]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250909040646_removetable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId];
GO

DECLARE @var150 sysname;
SELECT @var150 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var150 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var150 + '];');
ALTER TABLE [dbo].[LeaveApplys] ALTER COLUMN [LeaveSettingMasterId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId] FOREIGN KEY ([LeaveSettingMasterId]) REFERENCES [dbo].[LeaveSettingMasters] ([LeaveSettingMasterId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250909084045_nullableleavesettingintoleaveapply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ShiftChangeAndSwaps] ADD [ToDate] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250912050322_FromDateToDateShiftChangeAndSwap', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[ShiftAllocations] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250912052322_statusColinShiftAllocation', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[OnBoardstatuses] (
    [BoardId] uniqueidentifier NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_OnBoardstatuses] PRIMARY KEY ([BoardId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250915063649_Adtblonboard', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BranchOvertimeSettings] ADD [BranchOTHoursRule] decimal(18,2) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250915100309_OThoursRuleBranch', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeFormStatuses] (
    [Id] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [BoardId] uniqueidentifier NOT NULL,
    [FormName] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    CONSTRAINT [PK_EmployeeFormStatuses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmployeeFormStatuses_OnBoardstatuses_BoardId] FOREIGN KEY ([BoardId]) REFERENCES [dbo].[OnBoardstatuses] ([BoardId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeFormStatuses_BoardId] ON [dbo].[EmployeeFormStatuses] ([BoardId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250916094627_AddtblEmployeeformstatus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[HRReviews] (
    [HrId] uniqueidentifier NOT NULL,
    [EId] uniqueidentifier NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Remark] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [UpdatedDate] datetime2 NULL,
    CONSTRAINT [PK_HRReviews] PRIMARY KEY ([HrId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250917074415_addtblhrreview', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var151 sysname;
SELECT @var151 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[HRReviews]') AND [c].[name] = N'Remark');
IF @var151 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[HRReviews] DROP CONSTRAINT [' + @var151 + '];');
ALTER TABLE [dbo].[HRReviews] ALTER COLUMN [Remark] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250917090901_nullablecolumnintohrreview', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('34fa1336-63f0-4ac0-8fcf-006ee1297141', N'Arrear Report', N'Arrear-report', '31fa1336-63f0-4ac0-8fcf-006ee1297141', N'/arrear/arrear-report', N'Testing', 102, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('10578b66-7c5b-46fe-f2d3-08dd49ca0c67', '34fa1336-63f0-4ac0-8fcf-006ee1297141', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250917094101_arrearreportseedData', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var152 sysname;
SELECT @var152 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'BiometricCode');
IF @var152 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var152 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP COLUMN [BiometricCode];
GO

CREATE TABLE [dbo].[EmployeeAttendanceSources] (
    [EmployeeAttendanceSouceId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [SourceID] uniqueidentifier NOT NULL,
    [BiometricCode] int NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeAttendanceSources] PRIMARY KEY ([EmployeeAttendanceSouceId])
);
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/employee/dashboardOnboarding'
WHERE [MenuID] = '22744069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '8b35e357-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = '8b35e358-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = '8b35e359-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 106
WHERE [MenuID] = '8b35e360-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 107
WHERE [MenuID] = '8b35e361-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 108
WHERE [MenuID] = '8b35e362-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 109
WHERE [MenuID] = '8b35e363-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('22844069-4752-4c14-af1c-000beeb4f11c', N'Biometric Allocation', N'BiometricAllocation', '22144069-4752-4c14-af1c-000beeb4f11c', N'/employee/employeeBiometric', N'Testing', 101, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250920133137_AddTblEmployeeAttendanceSource', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var153 sysname;
SELECT @var153 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'Source');
IF @var153 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var153 + '];');
ALTER TABLE [dbo].[LeaveApplys] ALTER COLUMN [Source] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250924111118_nullablesourceleaveapply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[AttendencePolicies] (
    [PolicyId] uniqueidentifier NOT NULL,
    [LateInToHalfDay] int NOT NULL,
    [EarlyOutToHalfDay] int NOT NULL,
    [HalfDaysToLeave] int NOT NULL,
    [UninformedLeaveDeduction] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_AttendencePolicies] PRIMARY KEY ([PolicyId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250924152115_addnewtblattendencepolicy', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [FK_LeaveTypeMasters_CompanyBranches_CompanyBranchId];
GO

DECLARE @var154 sysname;
SELECT @var154 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendencePolicies]') AND [c].[name] = N'CreatedBy');
IF @var154 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendencePolicies] DROP CONSTRAINT [' + @var154 + '];');
ALTER TABLE [dbo].[AttendencePolicies] DROP COLUMN [CreatedBy];
GO

DECLARE @var155 sysname;
SELECT @var155 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendencePolicies]') AND [c].[name] = N'CreatedDate');
IF @var155 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendencePolicies] DROP CONSTRAINT [' + @var155 + '];');
ALTER TABLE [dbo].[AttendencePolicies] DROP COLUMN [CreatedDate];
GO

DECLARE @var156 sysname;
SELECT @var156 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendencePolicies]') AND [c].[name] = N'ModifiedBy');
IF @var156 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendencePolicies] DROP CONSTRAINT [' + @var156 + '];');
ALTER TABLE [dbo].[AttendencePolicies] DROP COLUMN [ModifiedBy];
GO

DECLARE @var157 sysname;
SELECT @var157 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendencePolicies]') AND [c].[name] = N'ModifiedDate');
IF @var157 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendencePolicies] DROP CONSTRAINT [' + @var157 + '];');
ALTER TABLE [dbo].[AttendencePolicies] DROP COLUMN [ModifiedDate];
GO

DECLARE @var158 sysname;
SELECT @var158 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'CompanyBranchId');
IF @var158 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var158 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] ALTER COLUMN [CompanyBranchId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD CONSTRAINT [FK_LeaveTypeMasters_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250925073713_MakeCompanyBranchNullableInLeaveType', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeAttendencepolicies] (
    [EmployeePolicyId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [Month] int NOT NULL,
    [Year] int NOT NULL,
    [LateIn] int NOT NULL,
    [EarlyOut] int NOT NULL,
    CONSTRAINT [PK_EmployeeAttendencepolicies] PRIMARY KEY ([EmployeePolicyId]),
    CONSTRAINT [FK_EmployeeAttendencepolicies_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId])
);
GO

CREATE INDEX [IX_EmployeeAttendencepolicies_EmployeeId] ON [dbo].[EmployeeAttendencepolicies] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250925090439_Addtblemployeepolicy', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeAttendencepolicies] ADD [HalfDays] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[EmployeeAttendencepolicies] ADD [Leaves] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250925114959_Addcolumninpolicytbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeAttendencepolicies] ADD [SalaryDeductionDays] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250925122052_Adddeductioncolumninpolicytbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [EarlyOut] int NULL;
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD [LateIn] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250926095914_addednewtblintoemployeemovement', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[InitialSetupStatuses] (
    [InitialSetupStatusID] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [IsSetupComplete] bit NOT NULL,
    [CompletedOn] datetime2 NULL,
    [LastUpdated] datetime2 NOT NULL,
    [UpdatedBy] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_InitialSetupStatuses] PRIMARY KEY ([InitialSetupStatusID]),
    CONSTRAINT [FK_InitialSetupStatuses_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE TABLE [dbo].[InitialSetupSteps] (
    [SetupStepId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [StepName] nvarchar(max) NOT NULL,
    [IsCompleted] bit NOT NULL,
    [CompletedOn] datetime2 NULL,
    [LastUpdated] datetime2 NOT NULL,
    [UpdatedBy] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_InitialSetupSteps] PRIMARY KEY ([SetupStepId]),
    CONSTRAINT [FK_InitialSetupSteps_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_InitialSetupStatuses_CompanyBranchId] ON [dbo].[InitialSetupStatuses] ([CompanyBranchId]);
GO

CREATE INDEX [IX_InitialSetupSteps_CompanyBranchId] ON [dbo].[InitialSetupSteps] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250928132523_InitialSetup', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ExternalApiConfigs] (
    [ExternalApiConfigID] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [BaseUrl] nvarchar(max) NOT NULL,
    [ApiKey] nvarchar(max) NOT NULL,
    [ApiSecret] nvarchar(max) NOT NULL,
    [ApiVersion] nvarchar(max) NOT NULL,
    [IsSandbox] bit NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ExternalApiConfigs] PRIMARY KEY ([ExternalApiConfigID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930061352_ExternalApiConfigtbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[BranchLeaveEncashmentSettings] (
    [BranchLeaveId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NULL,
    [MaxEncashmentDays] int NULL,
    [MinLeaveBalance] int NULL,
    [TaxExemptionLimit] decimal(18,2) NULL,
    [TDSRate] decimal(18,2) NULL,
    [Remark] nvarchar(500) NULL,
    [Status] int NULL,
    CONSTRAINT [PK_BranchLeaveEncashmentSettings] PRIMARY KEY ([BranchLeaveId]),
    CONSTRAINT [FK_BranchLeaveEncashmentSettings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId])
);
GO

CREATE INDEX [IX_BranchLeaveEncashmentSettings_CompanyBranchId] ON [dbo].[BranchLeaveEncashmentSettings] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930064831_addtblbranchleaveemcashment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[LeaveYears] (
    [LeaveYearId] uniqueidentifier NOT NULL,
    [LeaveYearName] nvarchar(max) NULL,
    [LeaveyearStartDate] nvarchar(max) NULL,
    [LeaveyearEndDate] nvarchar(max) NULL,
    [Status] int NULL,
    [CompanyId] uniqueidentifier NULL,
    CONSTRAINT [PK_LeaveYears] PRIMARY KEY ([LeaveYearId]),
    CONSTRAINT [FK_LeaveYears_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId])
);
GO

CREATE INDEX [IX_LeaveYears_CompanyId] ON [dbo].[LeaveYears] ([CompanyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930094158_Addtblleaveyear', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[SandBoxAPIRequests] (
    [SandBoxAPIRequestID] uniqueidentifier NOT NULL,
    [DateTime] datetime2 NOT NULL,
    [Data] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SandBoxAPIRequests] PRIMARY KEY ([SandBoxAPIRequestID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930112543_SandBoxAPIRequesttbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[SandBoxAPIResponses] (
    [SandBoxAPIResponseID] uniqueidentifier NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [Timestamp] datetime2 NOT NULL,
    [Data] nvarchar(max) NOT NULL,
    [Transaction_ID] nvarchar(max) NOT NULL,
    [SandBoxAPIRequestID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SandBoxAPIResponses] PRIMARY KEY ([SandBoxAPIResponseID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930113226_SandBoxAPIResponsetbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var159 sysname;
SELECT @var159 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SandBoxAPIResponses]') AND [c].[name] = N'Timestamp');
IF @var159 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SandBoxAPIResponses] DROP CONSTRAINT [' + @var159 + '];');
ALTER TABLE [dbo].[SandBoxAPIResponses] DROP COLUMN [Timestamp];
GO

DECLARE @var160 sysname;
SELECT @var160 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SandBoxAPIResponses]') AND [c].[name] = N'Code');
IF @var160 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SandBoxAPIResponses] DROP CONSTRAINT [' + @var160 + '];');
ALTER TABLE [dbo].[SandBoxAPIResponses] ALTER COLUMN [Code] int NOT NULL;
GO

CREATE INDEX [IX_SandBoxAPIResponses_SandBoxAPIRequestID] ON [dbo].[SandBoxAPIResponses] ([SandBoxAPIRequestID]);
GO

ALTER TABLE [dbo].[SandBoxAPIResponses] ADD CONSTRAINT [FK_SandBoxAPIResponses_SandBoxAPIRequests_SandBoxAPIRequestID] FOREIGN KEY ([SandBoxAPIRequestID]) REFERENCES [dbo].[SandBoxAPIRequests] ([SandBoxAPIRequestID]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930120745_SandBoxAPIResponseUpdateColumntbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[SandBoxAPIResponses] ADD [Timestamp] bigint NOT NULL DEFAULT CAST(0 AS bigint);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930121008_SandBoxAPIResponseaddColumn', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TenantTDSSubscriptions] (
    [TenantTDSSubscriptionID] uniqueidentifier NOT NULL,
    [SchemaName] nvarchar(max) NOT NULL,
    [Month] int NOT NULL,
    [Year] int NOT NULL,
    [APIHitCount] int NOT NULL,
    [BranchID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TenantTDSSubscriptions] PRIMARY KEY ([TenantTDSSubscriptionID]),
    CONSTRAINT [FK_TenantTDSSubscriptions_CompanyBranches_BranchID] FOREIGN KEY ([BranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_TenantTDSSubscriptions_BranchID] ON [dbo].[TenantTDSSubscriptions] ([BranchID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20250930123805_TenantTDSSubscriptiontbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeLeaveEncashments] (
    [EmployeeLeaveEncashmentId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [LeaveYearId] uniqueidentifier NULL,
    [LeavetypeId] uniqueidentifier NULL,
    [ApplicationDate] nvarchar(max) NULL,
    [NoOfDaysToEncash] int NULL,
    [Reason] nvarchar(max) NULL,
    [Basic] decimal(18,2) NULL,
    [DA] decimal(18,2) NULL,
    [NetAmount] decimal(18,2) NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_EmployeeLeaveEncashments] PRIMARY KEY ([EmployeeLeaveEncashmentId]),
    CONSTRAINT [FK_EmployeeLeaveEncashments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_EmployeeLeaveEncashments_LeaveTypeMasters_LeavetypeId] FOREIGN KEY ([LeavetypeId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]),
    CONSTRAINT [FK_EmployeeLeaveEncashments_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId])
);
GO

CREATE INDEX [IX_EmployeeLeaveEncashments_EmployeeId] ON [dbo].[EmployeeLeaveEncashments] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeLeaveEncashments_LeavetypeId] ON [dbo].[EmployeeLeaveEncashments] ([LeavetypeId]);
GO

CREATE INDEX [IX_EmployeeLeaveEncashments_LeaveYearId] ON [dbo].[EmployeeLeaveEncashments] ([LeaveYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251001062146_AddtblEmployeeleaveencashment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [Encashable] bit NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251001101319_Addcolumnintotblleavemastertbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[BranchWeeklyoffs] (
    [BranchWeeklyoffId] uniqueidentifier NOT NULL,
    [BranchID] uniqueidentifier NOT NULL,
    [WeeklyOffDay] nvarchar(max) NOT NULL,
    [isWeeklyOffDayOverridableAtShiftLevel] bit NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_BranchWeeklyoffs] PRIMARY KEY ([BranchWeeklyoffId]),
    CONSTRAINT [FK_BranchWeeklyoffs_CompanyBranches_BranchID] FOREIGN KEY ([BranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_BranchWeeklyoffs_BranchID] ON [dbo].[BranchWeeklyoffs] ([BranchID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251006081000_BranchweeklyoffTbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var161 sysname;
SELECT @var161 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[BranchLeaveEncashmentSettings]') AND [c].[name] = N'Status');
IF @var161 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[BranchLeaveEncashmentSettings] DROP CONSTRAINT [' + @var161 + '];');
ALTER TABLE [dbo].[BranchLeaveEncashmentSettings] ALTER COLUMN [Status] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251006081339_statusinleavesetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ShiftWeeklyoffs] (
    [ShiftWeeklyoffId] uniqueidentifier NOT NULL,
    [ShiftID] uniqueidentifier NOT NULL,
    [WeeklyOffDay] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ShiftWeeklyoffs] PRIMARY KEY ([ShiftWeeklyoffId]),
    CONSTRAINT [FK_ShiftWeeklyoffs_Shifts_ShiftID] FOREIGN KEY ([ShiftID]) REFERENCES [dbo].[Shifts] ([ShiftID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ShiftWeeklyoffs_ShiftID] ON [dbo].[ShiftWeeklyoffs] ([ShiftID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251006081750_shiftweeklyoffTbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [FK_AttendanceRegularizationRequests_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[EmployeeAttendances] DROP CONSTRAINT [FK_EmployeeAttendances_UtilityFinancialYears_UtilityFinancialYearId];
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] DROP CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [FK_EmployeeMovements_AttendenceSources_SourceID];
GO

ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [FK_EmployeeMovements_EmployeeBasicDetailes_EmployeeId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_EmployeeAttendances_EmployeeAttendanceId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveSettingMasters_LeaveSettingMasterId];
GO

ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeavetypeId];
GO

ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [FK_LeaveTypeMasters_EmployeeBasicDetailes_EmployeeId];
GO

DROP TABLE [dbo].[EmployeeLeavesTakens];
GO

DROP TABLE [dbo].[LeaveRequestStatuses];
GO

DROP TABLE [dbo].[LeaveSettingMasters];
GO

DROP TABLE [dbo].[Weeklyoffs];
GO

DROP TABLE [dbo].[EmployeeAllowedLeaves];
GO

DROP TABLE [dbo].[AttendenceModuleSetups];
GO

DROP TABLE [dbo].[LeavesPolicies];
GO

DROP TABLE [dbo].[LeavesType];
GO

DROP INDEX [IX_LeaveTypeMasters_EmployeeId] ON [dbo].[LeaveTypeMasters];
GO

DROP INDEX [IX_LeaveApplys_EmployeeAttendanceId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_LeaveApplys_LeaveSettingMasterId] ON [dbo].[LeaveApplys];
GO

DROP INDEX [IX_EmployeeMovements_EmployeeId] ON [dbo].[EmployeeMovements];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeaveSettingMasterId] ON [dbo].[AttendanceRegularizationRequests];
GO

DROP INDEX [IX_AttendanceRegularizationRequests_LeavetypeId] ON [dbo].[AttendanceRegularizationRequests];
GO

DECLARE @var162 sysname;
SELECT @var162 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'EmployeeId');
IF @var162 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var162 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] DROP COLUMN [EmployeeId];
GO

DECLARE @var163 sysname;
SELECT @var163 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'EmployeeAttendanceId');
IF @var163 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var163 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [EmployeeAttendanceId];
GO

DECLARE @var164 sysname;
SELECT @var164 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var164 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var164 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var165 sysname;
SELECT @var165 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'EmployeeId');
IF @var165 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var165 + '];');
ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [EmployeeId];
GO

DECLARE @var166 sysname;
SELECT @var166 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeaveSettingMasterId');
IF @var166 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var166 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeaveSettingMasterId];
GO

DECLARE @var167 sysname;
SELECT @var167 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'LeavetypeId');
IF @var167 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var167 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [LeavetypeId];
GO

DECLARE @var168 sysname;
SELECT @var168 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[AttendanceRegularizationRequests]') AND [c].[name] = N'RegularizationTypeName');
IF @var168 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP CONSTRAINT [' + @var168 + '];');
ALTER TABLE [dbo].[AttendanceRegularizationRequests] DROP COLUMN [RegularizationTypeName];
GO

EXEC sp_rename N'[dbo].[LeaveApplys].[LeavetypeId]', N'LeaveTypeMasterId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[LeaveApplys].[IX_LeaveApplys_LeavetypeId]', N'IX_LeaveApplys_LeaveTypeMasterId', N'INDEX';
GO

EXEC sp_rename N'[dbo].[EmployeeMovements].[SourceID]', N'EmployeeAttendanceSouceId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeMovements].[IX_EmployeeMovements_SourceID]', N'IX_EmployeeMovements_EmployeeAttendanceSouceId', N'INDEX';
GO

EXEC sp_rename N'[dbo].[EmployeeleaveDetails].[LeavetypeId]', N'LeaveYearId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeleaveDetails].[IX_EmployeeleaveDetails_LeavetypeId]', N'IX_EmployeeleaveDetails_LeaveYearId', N'INDEX';
GO

EXEC sp_rename N'[dbo].[EmployeeAttendances].[UtilityFinancialYearId]', N'LeaveYearId', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[EmployeeAttendances].[Statu]', N'Status', N'COLUMN';
GO

EXEC sp_rename N'[dbo].[AttendanceRegularizationRequests].[DateOfRegularization]', N'StartDate', N'COLUMN';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [AccrualDay] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [AccrualFrequency] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [LeaveType] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProRatedAccrual] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProbationLeaveAccrual] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [ProbationPeriod] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [dbo].[LeaveTypeMasters] ADD [RegularLeaveAccrual] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD [LeaveTypeMasterId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ApprovedBy] nvarchar(max) NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [ApprovedDate] datetime2 NULL;
GO

ALTER TABLE [dbo].[AttendanceRegularizationRequests] ADD [EndDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

CREATE INDEX [IX_EmployeeleaveDetails_LeaveTypeMasterId] ON [dbo].[EmployeeleaveDetails] ([LeaveTypeMasterId]);
GO

CREATE INDEX [IX_EmployeeAttendanceSources_EmployeeId] ON [dbo].[EmployeeAttendanceSources] ([EmployeeId]);
GO

CREATE INDEX [IX_EmployeeAttendanceSources_SourceID] ON [dbo].[EmployeeAttendanceSources] ([SourceID]);
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD CONSTRAINT [FK_EmployeeAttendances_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId]);
GO

ALTER TABLE [dbo].[EmployeeAttendanceSources] ADD CONSTRAINT [FK_EmployeeAttendanceSources_AttendenceSources_SourceID] FOREIGN KEY ([SourceID]) REFERENCES [dbo].[AttendenceSources] ([SourceID]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[EmployeeAttendanceSources] ADD CONSTRAINT [FK_EmployeeAttendanceSources_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveTypeMasters_LeaveTypeMasterId] FOREIGN KEY ([LeaveTypeMasterId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

ALTER TABLE [dbo].[EmployeeleaveDetails] ADD CONSTRAINT [FK_EmployeeleaveDetails_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId]);
GO

ALTER TABLE [dbo].[EmployeeMovements] ADD CONSTRAINT [FK_EmployeeMovements_EmployeeAttendanceSources_EmployeeAttendanceSouceId] FOREIGN KEY ([EmployeeAttendanceSouceId]) REFERENCES [dbo].[EmployeeAttendanceSources] ([EmployeeAttendanceSouceId]) ON DELETE CASCADE;
GO

ALTER TABLE [dbo].[LeaveApplys] ADD CONSTRAINT [FK_LeaveApplys_LeaveTypeMasters_LeaveTypeMasterId] FOREIGN KEY ([LeaveTypeMasterId]) REFERENCES [dbo].[LeaveTypeMasters] ([LeavetypeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251006091558_UpdatedAttendanceTables', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var169 sysname;
SELECT @var169 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLeaveEncashments]') AND [c].[name] = N'Status');
IF @var169 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLeaveEncashments] DROP CONSTRAINT [' + @var169 + '];');
ALTER TABLE [dbo].[EmployeeLeaveEncashments] ALTER COLUMN [Status] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251006094808_statuschnegsinEmployeeleaveencashment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[employeeAttendanceDailyDetails] (
    [EmployeeAttendanceDailyDetailId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [ShiftID] uniqueidentifier NOT NULL,
    [LateIn] int NULL,
    [EarlyOut] int NULL,
    [InTime] bigint NOT NULL,
    [OutTime] bigint NOT NULL,
    [TotalHours] decimal(18,2) NOT NULL,
    [DayType] nvarchar(max) NOT NULL,
    [DayStatus] nvarchar(max) NOT NULL,
    [AttendanceDate] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_employeeAttendanceDailyDetails] PRIMARY KEY ([EmployeeAttendanceDailyDetailId]),
    CONSTRAINT [FK_employeeAttendanceDailyDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_employeeAttendanceDailyDetails_Shifts_ShiftID] FOREIGN KEY ([ShiftID]) REFERENCES [dbo].[Shifts] ([ShiftID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_employeeAttendanceDailyDetails_EmployeeId] ON [dbo].[employeeAttendanceDailyDetails] ([EmployeeId]);
GO

CREATE INDEX [IX_employeeAttendanceDailyDetails_ShiftID] ON [dbo].[employeeAttendanceDailyDetails] ([ShiftID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251007064444_tblEmployeeAttendanceDailDetailTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Languages] (
    [LanguageId] uniqueidentifier NOT NULL,
    [LanguageCode] nvarchar(max) NOT NULL,
    [LanguageName] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [IsDefault] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_Languages] PRIMARY KEY ([LanguageId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251007064700_Addtbllanguage', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TranslationKeys] (
    [TranslationKeyId] uniqueidentifier NOT NULL,
    [KeyName] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    CONSTRAINT [PK_TranslationKeys] PRIMARY KEY ([TranslationKeyId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251007071605_Addtbltranslatekeys', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Translations] (
    [TranslationId] uniqueidentifier NOT NULL,
    [TranslationKeyId] uniqueidentifier NULL,
    [LanguageId] uniqueidentifier NULL,
    [TranslatedText] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Translations] PRIMARY KEY ([TranslationId]),
    CONSTRAINT [FK_Translations_Languages_LanguageId] FOREIGN KEY ([LanguageId]) REFERENCES [dbo].[Languages] ([LanguageId]),
    CONSTRAINT [FK_Translations_TranslationKeys_TranslationKeyId] FOREIGN KEY ([TranslationKeyId]) REFERENCES [dbo].[TranslationKeys] ([TranslationKeyId])
);
GO

CREATE INDEX [IX_Translations_LanguageId] ON [dbo].[Translations] ([LanguageId]);
GO

CREATE INDEX [IX_Translations_TranslationKeyId] ON [dbo].[Translations] ([TranslationKeyId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251007081045_Addtbltranslate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[UserLanguagePreferences] (
    [UserLanguagePreferenceId] uniqueidentifier NOT NULL,
    [PrimaryLanguageId] uniqueidentifier NULL,
    [SecondaryLanguageId] uniqueidentifier NULL,
    [EmployeeId] uniqueidentifier NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_UserLanguagePreferences] PRIMARY KEY ([UserLanguagePreferenceId]),
    CONSTRAINT [FK_UserLanguagePreferences_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_UserLanguagePreferences_Languages_PrimaryLanguageId] FOREIGN KEY ([PrimaryLanguageId]) REFERENCES [dbo].[Languages] ([LanguageId]),
    CONSTRAINT [FK_UserLanguagePreferences_Languages_SecondaryLanguageId] FOREIGN KEY ([SecondaryLanguageId]) REFERENCES [dbo].[Languages] ([LanguageId])
);
GO

CREATE INDEX [IX_UserLanguagePreferences_EmployeeId] ON [dbo].[UserLanguagePreferences] ([EmployeeId]);
GO

CREATE INDEX [IX_UserLanguagePreferences_PrimaryLanguageId] ON [dbo].[UserLanguagePreferences] ([PrimaryLanguageId]);
GO

CREATE INDEX [IX_UserLanguagePreferences_SecondaryLanguageId] ON [dbo].[UserLanguagePreferences] ([SecondaryLanguageId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251007085243_Addtbluselanguageprefrence', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[employeeAttendanceDailyDetails] ADD [HalfDays] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251007120746_ColAddEmployeeAttendanceDailDetailTable', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [FK_EmployeeMovements_Shifts_ShiftID];
GO

DROP INDEX [IX_EmployeeMovements_ShiftID] ON [dbo].[EmployeeMovements];
GO

DECLARE @var170 sysname;
SELECT @var170 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'ShiftID');
IF @var170 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var170 + '];');
ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [ShiftID];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251009071516_RemoveshiftFromEmployeeMovment', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var171 sysname;
SELECT @var171 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveApplys]') AND [c].[name] = N'Source');
IF @var171 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveApplys] DROP CONSTRAINT [' + @var171 + '];');
ALTER TABLE [dbo].[LeaveApplys] DROP COLUMN [Source];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251013104208_RemoveColumnFromLeaveApply', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var172 sysname;
SELECT @var172 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'PaidLeave');
IF @var172 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var172 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] DROP COLUMN [PaidLeave];
GO

EXEC sp_rename N'[dbo].[LeaveTypeMasters].[ProbationPeriod]', N'TotalEntitled', N'COLUMN';
GO

DECLARE @var173 sysname;
SELECT @var173 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'ProRatedAccrual');
IF @var173 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var173 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] ALTER COLUMN [ProRatedAccrual] tinyint NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251013111315_RemoveColumnFromLeaveTypeMaster', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [IsOnProbation] tinyint NOT NULL DEFAULT CAST(0 AS tinyint);
GO

CREATE TABLE [dbo].[BranchProbationSettings] (
    [BranchProbationSettingId] uniqueidentifier NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [ProbationPeriodDays] int NOT NULL,
    [IsProbationMandatory] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_BranchProbationSettings] PRIMARY KEY ([BranchProbationSettingId]),
    CONSTRAINT [FK_BranchProbationSettings_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_BranchProbationSettings_CompanyBranchId] ON [dbo].[BranchProbationSettings] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251013112628_TableBranchProbationSettingtbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes];
GO

DECLARE @var174 sysname;
SELECT @var174 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Shifts]') AND [c].[name] = N'ShiftName');
IF @var174 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Shifts] DROP CONSTRAINT [' + @var174 + '];');
ALTER TABLE [dbo].[Shifts] ALTER COLUMN [ShiftName] nvarchar(450) NOT NULL;
GO

DECLARE @var175 sysname;
SELECT @var175 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadTemplates]') AND [c].[name] = N'PayHeadTemplateName');
IF @var175 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadTemplates] DROP CONSTRAINT [' + @var175 + '];');
ALTER TABLE [dbo].[PayHeadTemplates] ALTER COLUMN [PayHeadTemplateName] nvarchar(450) NOT NULL;
GO

DECLARE @var176 sysname;
SELECT @var176 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeads]') AND [c].[name] = N'PayHeadName');
IF @var176 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeads] DROP CONSTRAINT [' + @var176 + '];');
ALTER TABLE [dbo].[PayHeads] ALTER COLUMN [PayHeadName] nvarchar(450) NOT NULL;
GO

DECLARE @var177 sysname;
SELECT @var177 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadGroups]') AND [c].[name] = N'PayHeadGroupName');
IF @var177 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadGroups] DROP CONSTRAINT [' + @var177 + '];');
ALTER TABLE [dbo].[PayHeadGroups] ALTER COLUMN [PayHeadGroupName] nvarchar(450) NOT NULL;
GO

DECLARE @var178 sysname;
SELECT @var178 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[LeaveTypeMasters]') AND [c].[name] = N'LeaveTypeName');
IF @var178 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[LeaveTypeMasters] DROP CONSTRAINT [' + @var178 + '];');
ALTER TABLE [dbo].[LeaveTypeMasters] ALTER COLUMN [LeaveTypeName] nvarchar(450) NOT NULL;
GO

ALTER TABLE [dbo].[Employees] ADD [GroupTenant] nvarchar(max) NULL;
GO

DECLARE @var179 sysname;
SELECT @var179 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'EmployeeCode');
IF @var179 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var179 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] ALTER COLUMN [EmployeeCode] nvarchar(450) NOT NULL;
GO

DECLARE @var180 sysname;
SELECT @var180 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Departments]') AND [c].[name] = N'DepartmentName');
IF @var180 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Departments] DROP CONSTRAINT [' + @var180 + '];');
ALTER TABLE [dbo].[Departments] ALTER COLUMN [DepartmentName] nvarchar(450) NOT NULL;
GO

DECLARE @var181 sysname;
SELECT @var181 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[CompanyGroups]') AND [c].[name] = N'CompanyGroupName');
IF @var181 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[CompanyGroups] DROP CONSTRAINT [' + @var181 + '];');
ALTER TABLE [dbo].[CompanyGroups] ALTER COLUMN [CompanyGroupName] nvarchar(450) NOT NULL;
GO

DECLARE @var182 sysname;
SELECT @var182 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[CompanyBranches]') AND [c].[name] = N'CompanyBranchName');
IF @var182 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[CompanyBranches] DROP CONSTRAINT [' + @var182 + '];');
ALTER TABLE [dbo].[CompanyBranches] ALTER COLUMN [CompanyBranchName] nvarchar(450) NOT NULL;
GO

CREATE UNIQUE INDEX [IX_Shifts_ShiftName] ON [dbo].[Shifts] ([ShiftName]);
GO

CREATE UNIQUE INDEX [IX_PayHeadTemplates_PayHeadTemplateName] ON [dbo].[PayHeadTemplates] ([PayHeadTemplateName]);
GO

CREATE UNIQUE INDEX [IX_PayHeads_PayHeadName] ON [dbo].[PayHeads] ([PayHeadName]);
GO

CREATE UNIQUE INDEX [IX_PayHeadGroups_PayHeadGroupName] ON [dbo].[PayHeadGroups] ([PayHeadGroupName]);
GO

CREATE UNIQUE INDEX [IX_LeaveTypeMasters_LeaveTypeName] ON [dbo].[LeaveTypeMasters] ([LeaveTypeName]);
GO

CREATE UNIQUE INDEX [IX_EmployeeContactDetailes_Email] ON [dbo].[EmployeeContactDetailes] ([Email]);
GO

CREATE UNIQUE INDEX [IX_EmployeeBasicDetailes_EmployeeCode] ON [dbo].[EmployeeBasicDetailes] ([EmployeeCode]);
GO

CREATE UNIQUE INDEX [IX_Departments_DepartmentName] ON [dbo].[Departments] ([DepartmentName]);
GO

CREATE UNIQUE INDEX [IX_CompanyGroups_CompanyGroupName] ON [dbo].[CompanyGroups] ([CompanyGroupName]);
GO

CREATE UNIQUE INDEX [IX_CompanyBranches_CompanyBranchName] ON [dbo].[CompanyBranches] ([CompanyBranchName]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251015061143_AddGroupTennatEmployee', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[GroupTenantMappings] (
    [GroupTenantMappingId] uniqueidentifier NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [TenantSchema] nvarchar(max) NULL,
    [GroupTenant] nvarchar(max) NULL,
    CONSTRAINT [PK_GroupTenantMappings] PRIMARY KEY ([GroupTenantMappingId]),
    CONSTRAINT [FK_GroupTenantMappings_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_GroupTenantMappings_Email] ON [dbo].[GroupTenantMappings] ([Email]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251015073920_tableGroupTenantMappling', N'6.0.20');
GO

COMMIT;
GO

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

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_EmployeeCtcDetails] (
    [AuditId] uniqueidentifier NOT NULL,
    [EmployeeCtcDetailId] uniqueidentifier NOT NULL,
    [EmployeeCtcId] uniqueidentifier NOT NULL,
    [PayHeadId] uniqueidentifier NOT NULL,
    [Value] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_EmployeeCtcDetails] PRIMARY KEY ([AuditId]),
    CONSTRAINT [FK_Audit_EmployeeCtcDetails_EmployeeCtcs_EmployeeCtcId] FOREIGN KEY ([EmployeeCtcId]) REFERENCES [dbo].[EmployeeCtcs] ([EmployeeCtcId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Audit_EmployeeCtcDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Audit_EmployeeCtcDetails_EmployeeCtcId] ON [dbo].[Audit_EmployeeCtcDetails] ([EmployeeCtcId]);
GO

CREATE INDEX [IX_Audit_EmployeeCtcDetails_PayHeadId] ON [dbo].[Audit_EmployeeCtcDetails] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251016093851_Auditemployeectcdetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Calculation'
WHERE [MenuID] = '14fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Annual Components'
WHERE [MenuID] = '22544069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Appraisal Letter'
WHERE [MenuID] = '22644069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Onboarding'
WHERE [MenuID] = '22744069-4752-4c14-af1c-000beeb4f11c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Master'
WHERE [MenuID] = '32fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Calculation'
WHERE [MenuID] = '33fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Report'
WHERE [MenuID] = '34fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 85
WHERE [MenuID] = '94fe850f-d059-48f2-8c2d-6833d256962b';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Definition'
WHERE [MenuID] = '97c848a7-e087-43ec-ad31-a67fa5904bcf';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Menu Master'
WHERE [MenuID] = 'a40d4470-4277-4f37-9dc8-8499408806a8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 81
WHERE [MenuID] = 'a83b4bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 83
WHERE [MenuID] = 'a83b5bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 79
WHERE [MenuID] = 'a83b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Loan Apply', [SrNo] = 82
WHERE [MenuID] = 'a86b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 86
WHERE [MenuID] = 'a89b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 110
WHERE [MenuID] = 'a90b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 100
WHERE [MenuID] = 'a91b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Menu Role'
WHERE [MenuID] = 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 84
WHERE [MenuID] = 'df65a9d2-1413-4e71-bc21-43cd4cc73e78';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Minimum Wages'
WHERE [MenuID] = 'df66588c-8e38-4124-ba99-16d7ca9ee194';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Financial Dashboard'
WHERE [MenuID] = 'f310197b-f0fd-4e96-bc3d-0e3cfae31029';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Company Group'
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247043';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Financial Year'
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('a83b4bd6-14a4-5e72-9781-a465aabb3576', N'Leave Approval', N'Regularization Approval', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/supervisor-attedance-leave-dashboard', N'Testing', 78, 1),
('df66588c-8e38-5124-ba99-16d7ca9ee196', N'Probation Setting', N'ProbationSetting', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/branch-probation-setting', N'Testing', 111, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251016113725_AddedProbationMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_PayHeadTemplates] (
    [PayHeadTemplate_AuditId] uniqueidentifier NOT NULL,
    [PayHeadTemplateId] uniqueidentifier NOT NULL,
    [SerialNumber] int NULL,
    [PayHeadTemplateName] nvarchar(max) NOT NULL,
    [PayHeadTemplateDescription] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_PayHeadTemplates] PRIMARY KEY ([PayHeadTemplate_AuditId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251017061309_Audit_Payheadtemplate', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_PayHeadTemplateDetails] (
    [PayHeadTemplateDetail_AuditId] uniqueidentifier NOT NULL,
    [PayHeadTemplateDetailsId] uniqueidentifier NOT NULL,
    [PayHeadTemplateId] uniqueidentifier NOT NULL,
    [PayHeadTemplateMappingId] uniqueidentifier NOT NULL,
    [PayHeadId] uniqueidentifier NOT NULL,
    [CustomFormulaId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_PayHeadTemplateDetails] PRIMARY KEY ([PayHeadTemplateDetail_AuditId]),
    CONSTRAINT [FK_Audit_PayHeadTemplateDetails_CustomFormulas_CustomFormulaId] FOREIGN KEY ([CustomFormulaId]) REFERENCES [dbo].[CustomFormulas] ([CustomFormulaId]),
    CONSTRAINT [FK_Audit_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]),
    CONSTRAINT [FK_Audit_PayHeadTemplateDetails_PayHeadTemplateMappings_PayHeadTemplateMappingId] FOREIGN KEY ([PayHeadTemplateMappingId]) REFERENCES [dbo].[PayHeadTemplateMappings] ([PayHeadTemplateMappingId]),
    CONSTRAINT [FK_Audit_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId])
);
GO

CREATE INDEX [IX_Audit_PayHeadTemplateDetails_CustomFormulaId] ON [dbo].[Audit_PayHeadTemplateDetails] ([CustomFormulaId]);
GO

CREATE INDEX [IX_Audit_PayHeadTemplateDetails_PayHeadId] ON [dbo].[Audit_PayHeadTemplateDetails] ([PayHeadId]);
GO

CREATE INDEX [IX_Audit_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[Audit_PayHeadTemplateDetails] ([PayHeadTemplateId]);
GO

CREATE INDEX [IX_Audit_PayHeadTemplateDetails_PayHeadTemplateMappingId] ON [dbo].[Audit_PayHeadTemplateDetails] ([PayHeadTemplateMappingId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251017063546_Audit_Payheadtemplatedetails', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_Employeepfdetails] (
    [Audit_EmployeepfdetailID] uniqueidentifier NOT NULL,
    [Id] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EmployeePfApplicable] bit NOT NULL,
    [EmployeePfEffectiveDate] nvarchar(max) NULL,
    [IncludeEdliInCtcOverruleCompanyValue] bit NULL,
    [IncludePfAdminChargesInCtcOverruleCompanyValue] bit NULL,
    [IncludePfEmployerContributionInCtcOverruleCompanyValue] bit NULL,
    [PfCalculationOn] nvarchar(max) NULL,
    [PfOverridableEmployee] nvarchar(max) NULL,
    [EmployerContributionCalculate] nvarchar(max) NULL,
    [EmployeeContributionCalculate] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_Employeepfdetails] PRIMARY KEY ([Audit_EmployeepfdetailID]),
    CONSTRAINT [FK_Audit_Employeepfdetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
);
GO

CREATE TABLE [dbo].[Audit_Employeevpfdetails] (
    [Employeevpfdetailid] uniqueidentifier NOT NULL,
    [Id] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EmployeeVpfEffectiveDate] nvarchar(max) NOT NULL,
    [EmployeeVpfFixedOrPercent] nvarchar(max) NOT NULL,
    [EmployeeVpfAmount] decimal(18,2) NULL,
    [EmployeeVpfPercent] decimal(18,2) NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_Employeevpfdetails] PRIMARY KEY ([Employeevpfdetailid]),
    CONSTRAINT [FK_Audit_Employeevpfdetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Audit_Employeepfdetails_EmployeeId] ON [dbo].[Audit_Employeepfdetails] ([EmployeeId]);
GO

CREATE INDEX [IX_Audit_Employeevpfdetails_EmployeeId] ON [dbo].[Audit_Employeevpfdetails] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251017111427_Audit_pfandvpfdetails', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_EmployeeEsiDetails] (
    [Audit_EmployeeEsiDetailID] uniqueidentifier NOT NULL,
    [Id] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EmployeeEsiEffectiveDate] nvarchar(max) NOT NULL,
    [IncludeEsiEmployerContributionInCtcOverruleCompanyValue] bit NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_EmployeeEsiDetails] PRIMARY KEY ([Audit_EmployeeEsiDetailID]),
    CONSTRAINT [FK_Audit_EmployeeEsiDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Audit_EmployeeEsiDetails_EmployeeId] ON [dbo].[Audit_EmployeeEsiDetails] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251018061622_addAudit_Employeeesidetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Audit_AttendenceSources] (
    [Audit_Attendenceid] uniqueidentifier NOT NULL,
    [SourceID] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Type] nvarchar(50) NOT NULL,
    [Location] nvarchar(100) NOT NULL,
    [Status] int NOT NULL,
    [CompanyBranchId] uniqueidentifier NOT NULL,
    [ActionType] nvarchar(max) NOT NULL,
    [BeforeData] nvarchar(max) NULL,
    [AfterData] nvarchar(max) NULL,
    [ChangedBy] nvarchar(max) NULL,
    [ChangedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Audit_AttendenceSources] PRIMARY KEY ([Audit_Attendenceid]),
    CONSTRAINT [FK_Audit_AttendenceSources_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Audit_AttendenceSources_CompanyBranchId] ON [dbo].[Audit_AttendenceSources] ([CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251018100516_Audit_Attendencesource', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[DataRetentionSettings] (
    [DataRetentionId] int NOT NULL IDENTITY,
    [TableName] nvarchar(max) NOT NULL,
    [RetentionYears] int NOT NULL,
    [UpdatedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_DataRetentionSettings] PRIMARY KEY ([DataRetentionId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251024061256_AddedtblDataRetentionSetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[DataRetentionSettings] DROP CONSTRAINT [PK_DataRetentionSettings];
GO

DECLARE @var183 sysname;
SELECT @var183 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[DataRetentionSettings]') AND [c].[name] = N'DataRetentionId');
IF @var183 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[DataRetentionSettings] DROP CONSTRAINT [' + @var183 + '];');
ALTER TABLE [dbo].[DataRetentionSettings] DROP COLUMN [DataRetentionId];
GO

ALTER TABLE [dbo].[DataRetentionSettings] ADD [DataRetentionId] uniqueidentifier NOT NULL DEFAULT (NEWID());
GO

ALTER TABLE [dbo].[DataRetentionSettings] ADD CONSTRAINT [PK_DataRetentionSettings] PRIMARY KEY ([DataRetentionId]);
GO

CREATE TABLE [dbo].[Hist_EmployeeContactDetailes] (
    [EmployeeContactDetailsId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [Email] nvarchar(450) NOT NULL,
    [PersonalEmailId] nvarchar(max) NULL,
    [PrimaryMobileNo] nvarchar(max) NULL,
    [SecondaryMobileNo] nvarchar(max) NULL,
    [WorkPhoneNo] nvarchar(max) NULL,
    [FloorNumber] nvarchar(max) NULL,
    [SeatingType] nvarchar(max) NULL,
    [ExtensionNo] nvarchar(max) NULL,
    [Remark] nvarchar(max) NULL,
    [Status] int NOT NULL,
    [ArchivedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Hist_EmployeeContactDetailes] PRIMARY KEY ([EmployeeContactDetailsId]),
    CONSTRAINT [FK_Hist_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_EmployeeContactDetailes_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Hist_EmployeeContactDetailes_Email] ON [dbo].[Hist_EmployeeContactDetailes] ([Email]);
GO

CREATE INDEX [IX_Hist_EmployeeContactDetailes_EmployeeId] ON [dbo].[Hist_EmployeeContactDetailes] ([EmployeeId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251024084903_AddtblHist_EmployeeContactDetailes', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251025075506_AddBaseColumnsToHistEmployeeContactDetailes', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] DROP CONSTRAINT [FK_Hist_EmployeeContactDetailes_Employees_Email];
GO

DROP INDEX [IX_Hist_EmployeeContactDetailes_Email] ON [dbo].[Hist_EmployeeContactDetailes];
GO

DECLARE @var184 sysname;
SELECT @var184 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Hist_EmployeeContactDetailes]') AND [c].[name] = N'Email');
IF @var184 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] DROP CONSTRAINT [' + @var184 + '];');
ALTER TABLE [dbo].[Hist_EmployeeContactDetailes] ALTER COLUMN [Email] nvarchar(max) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251025081600_RemoveEmailFKFromHistEmployeeContact', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var185 sysname;
SELECT @var185 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[SalaryFreezings]') AND [c].[name] = N'SalaryMonth');
IF @var185 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[SalaryFreezings] DROP CONSTRAINT [' + @var185 + '];');
ALTER TABLE [dbo].[SalaryFreezings] DROP COLUMN [SalaryMonth];
GO

ALTER TABLE [dbo].[SalaryFreezings] ADD [SalaryMonthAndYear] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027064918_UpdateCOlSalaryFreezYear', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Hist_EmployeeAttendances] (
    [EmployeeAttendanceId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [LeaveYearId] uniqueidentifier NULL,
    [AttendanceMonth] nvarchar(max) NULL,
    [AttendanceYear] nvarchar(max) NULL,
    [WorkingDays] decimal(18,2) NULL,
    [PresentDays] decimal(18,2) NULL,
    [AbsentDays] decimal(18,2) NULL,
    [Holidays] decimal(18,2) NULL,
    [WeekOffDays] decimal(18,2) NULL,
    [CompOffDays] decimal(18,2) NULL,
    [LeavesAvailed] decimal(18,2) NULL,
    [ArrearDays] decimal(18,2) NULL,
    [TotalDaysPayable] decimal(18,2) NULL,
    [NormalDayOvertime] decimal(18,2) NULL,
    [WeekOfDayOvetime] decimal(18,2) NULL,
    [Status] int NOT NULL,
    [ArchivedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Hist_EmployeeAttendances] PRIMARY KEY ([EmployeeAttendanceId]),
    CONSTRAINT [FK_Hist_EmployeeAttendances_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_EmployeeAttendances_LeaveYears_LeaveYearId] FOREIGN KEY ([LeaveYearId]) REFERENCES [dbo].[LeaveYears] ([LeaveYearId])
);
GO

CREATE INDEX [IX_Hist_EmployeeAttendances_EmployeeId] ON [dbo].[Hist_EmployeeAttendances] ([EmployeeId]);
GO

CREATE INDEX [IX_Hist_EmployeeAttendances_LeaveYearId] ON [dbo].[Hist_EmployeeAttendances] ([LeaveYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027071550_addhistemployeeattendencetbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Hist_EmployeeAttendances] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Hist_EmployeeAttendances] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[Hist_EmployeeAttendances] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Hist_EmployeeAttendances] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027074848_addhistemployeeattendencetblbaseclass', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Hist_Employeemovements] (
    [MovementID] uniqueidentifier NOT NULL,
    [EmployeeAttendanceSouceId] uniqueidentifier NOT NULL,
    [MovementType] nvarchar(30) NOT NULL,
    [MovementTime] bigint NOT NULL,
    [LateIn] int NULL,
    [EarlyOut] int NULL,
    [ArchivedOn] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hist_Employeemovements] PRIMARY KEY ([MovementID]),
    CONSTRAINT [FK_Hist_Employeemovements_EmployeeAttendanceSources_EmployeeAttendanceSouceId] FOREIGN KEY ([EmployeeAttendanceSouceId]) REFERENCES [dbo].[EmployeeAttendanceSources] ([EmployeeAttendanceSouceId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Hist_Employeemovements_EmployeeAttendanceSouceId] ON [dbo].[Hist_Employeemovements] ([EmployeeAttendanceSouceId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027090441_addHist_Employeemovement', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var186 sysname;
SELECT @var186 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'EarlyOut');
IF @var186 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var186 + '];');
ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [EarlyOut];
GO

DECLARE @var187 sysname;
SELECT @var187 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeMovements]') AND [c].[name] = N'LateIn');
IF @var187 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeMovements] DROP CONSTRAINT [' + @var187 + '];');
ALTER TABLE [dbo].[EmployeeMovements] DROP COLUMN [LateIn];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027110317_removeColumnEmployeeMovement', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeAttendances] ADD [AttendanceSourceEntry] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027110820_addcolminAttendanceENtry', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Hist_Employeectcs] (
    [EmployeeCtcId] uniqueidentifier NOT NULL,
    [SerialNumber] int NULL,
    [PayHeadTemplateId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [EffectiveDate] datetime2 NOT NULL,
    [CtcAmount] decimal(18,6) NULL,
    [MonthlyCtcAmount] decimal(18,2) NULL,
    [Status] int NOT NULL,
    [ArchivedOn] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hist_Employeectcs] PRIMARY KEY ([EmployeeCtcId]),
    CONSTRAINT [FK_Hist_Employeectcs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_Employeectcs_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Hist_Employeectcs_EmployeeId] ON [dbo].[Hist_Employeectcs] ([EmployeeId]);
GO

CREATE INDEX [IX_Hist_Employeectcs_PayHeadTemplateId] ON [dbo].[Hist_Employeectcs] ([PayHeadTemplateId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251027110959_Addtblhistctcs', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Hist_EmployeeCtcDetails] (
    [EmployeeCtcDetailId] uniqueidentifier NOT NULL,
    [EmployeeCtcId] uniqueidentifier NOT NULL,
    [PayHeadId] uniqueidentifier NOT NULL,
    [Value] decimal(18,6) NOT NULL,
    [Status] int NOT NULL,
    [ArchivedOn] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hist_EmployeeCtcDetails] PRIMARY KEY ([EmployeeCtcDetailId]),
    CONSTRAINT [FK_Hist_EmployeeCtcDetails_EmployeeCtcs_EmployeeCtcId] FOREIGN KEY ([EmployeeCtcId]) REFERENCES [dbo].[EmployeeCtcs] ([EmployeeCtcId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_EmployeeCtcDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Hist_EmployeeCtcDetails_EmployeeCtcId] ON [dbo].[Hist_EmployeeCtcDetails] ([EmployeeCtcId]);
GO

CREATE INDEX [IX_Hist_EmployeeCtcDetails_PayHeadId] ON [dbo].[Hist_EmployeeCtcDetails] ([PayHeadId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251029052836_AddedtblHistemployeectcdetail', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[Hist_Salaries] (
    [SalaryID] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [UtilityFinancialYearId] uniqueidentifier NULL,
    [Month] nvarchar(max) NOT NULL,
    [SalaryYear] nvarchar(max) NULL,
    [MonthlySalaryAmount] decimal(18,2) NULL,
    [MonthlySalaryDeduction] decimal(18,2) NULL,
    [MonthlySalaryNetAmount] decimal(18,2) NULL,
    [TotalSalary] decimal(18,2) NULL,
    [BranchId] uniqueidentifier NOT NULL,
    [EmployeeAttendanceId] uniqueidentifier NOT NULL,
    [EmployeeBankDetailId] uniqueidentifier NULL,
    [MinimumWagesCategoryId] uniqueidentifier NULL,
    [ArchivedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Hist_Salaries] PRIMARY KEY ([SalaryID]),
    CONSTRAINT [FK_Hist_Salaries_CompanyBranches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_Salaries_EmployeeAttendances_EmployeeAttendanceId] FOREIGN KEY ([EmployeeAttendanceId]) REFERENCES [dbo].[EmployeeAttendances] ([EmployeeAttendanceId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_Salaries_EmployeeBankDetailes_EmployeeBankDetailId] FOREIGN KEY ([EmployeeBankDetailId]) REFERENCES [dbo].[EmployeeBankDetailes] ([EmployeeBankDetailId]),
    CONSTRAINT [FK_Hist_Salaries_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
    CONSTRAINT [FK_Hist_Salaries_MinimumWagesCategories_MinimumWagesCategoryId] FOREIGN KEY ([MinimumWagesCategoryId]) REFERENCES [dbo].[MinimumWagesCategories] ([MinimumWagesCategoryId]),
    CONSTRAINT [FK_Hist_Salaries_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId])
);
GO

CREATE TABLE [dbo].[Hist_Salarydetails] (
    [SalaryDetailId] uniqueidentifier NOT NULL,
    [Amount] decimal(18,6) NOT NULL,
    [SalaryID] uniqueidentifier NOT NULL,
    [PayHeadId] uniqueidentifier NOT NULL,
    [EmployeeCtcDetailId] uniqueidentifier NOT NULL,
    [ArchivedOn] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hist_Salarydetails] PRIMARY KEY ([SalaryDetailId]),
    CONSTRAINT [FK_Hist_Salarydetails_EmployeeCtcDetails_EmployeeCtcDetailId] FOREIGN KEY ([EmployeeCtcDetailId]) REFERENCES [dbo].[EmployeeCtcDetails] ([EmployeeCtcDetailId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_Salarydetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Hist_Salarydetails_Salaries_SalaryID] FOREIGN KEY ([SalaryID]) REFERENCES [dbo].[Salaries] ([SalaryID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Hist_Salaries_BranchId] ON [dbo].[Hist_Salaries] ([BranchId]);
GO

CREATE INDEX [IX_Hist_Salaries_EmployeeAttendanceId] ON [dbo].[Hist_Salaries] ([EmployeeAttendanceId]);
GO

CREATE INDEX [IX_Hist_Salaries_EmployeeBankDetailId] ON [dbo].[Hist_Salaries] ([EmployeeBankDetailId]);
GO

CREATE INDEX [IX_Hist_Salaries_EmployeeId] ON [dbo].[Hist_Salaries] ([EmployeeId]);
GO

CREATE INDEX [IX_Hist_Salaries_MinimumWagesCategoryId] ON [dbo].[Hist_Salaries] ([MinimumWagesCategoryId]);
GO

CREATE INDEX [IX_Hist_Salaries_UtilityFinancialYearId] ON [dbo].[Hist_Salaries] ([UtilityFinancialYearId]);
GO

CREATE INDEX [IX_Hist_Salarydetails_EmployeeCtcDetailId] ON [dbo].[Hist_Salarydetails] ([EmployeeCtcDetailId]);
GO

CREATE INDEX [IX_Hist_Salarydetails_PayHeadId] ON [dbo].[Hist_Salarydetails] ([PayHeadId]);
GO

CREATE INDEX [IX_Hist_Salarydetails_SalaryID] ON [dbo].[Hist_Salarydetails] ([SalaryID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251029072042_AddHistSalaryanddetails', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 32
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 31
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 34
WHERE [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = '8b35e357-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = '8b35e358-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 106
WHERE [MenuID] = '8b35e359-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 107
WHERE [MenuID] = '8b35e360-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 108
WHERE [MenuID] = '8b35e361-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 109
WHERE [MenuID] = '8b35e362-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 112
WHERE [MenuID] = '8b35e363-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Biometric', [MenuName] = N'Biometric', [MenuPath] = N'/employee/employeeBiometric', [SrNo] = 28
WHERE [MenuID] = '904bb248-7963-449e-9eb6-d8dfbec79e8e';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 30
WHERE [MenuID] = '929e181f-7cb1-433c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/employeeSelfService/shift-wise-attendance', [SrNo] = 33
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Regularization Approval'
WHERE [MenuID] = 'a83b4bd6-14a4-5e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 35
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 28
WHERE [MenuID] = 'e53cde3a-cb5f-4bbc-972f-a3bb62cabb55';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('fdd6ce20-2528-466c-a0d6-4295c2e913ed', N'Policy', N'Policy', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/policy', N'Testing', 26, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('75488b66-6c5b-47fe-f2d3-08dd49ca0c67', 'fdd6ce20-2528-466c-a0d6-4295c2e913ed', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('75488b66-7c5b-47fe-f2d3-08dd49ca0c67', 'fdd6ce20-2528-466c-a0d6-4295c2e913ed', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251029113402_UpdatedAttendanceMenus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ResponsiblityMasters] (
    [ResponsiblityMasterID] uniqueidentifier NOT NULL,
    [ResponsiblityName] nvarchar(max) NOT NULL,
    [ResponsiblityDisplayName] nvarchar(max) NOT NULL,
    [Remark] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ResponsiblityMasters] PRIMARY KEY ([ResponsiblityMasterID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251029114027_responsiblityMasterTbl', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '77488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '77488b66-7c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '929e181f-7cb1-433c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 29
WHERE [MenuID] = '904bb248-7963-449e-9eb6-d8dfbec79e8e';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251030073843_RemovedExtraAttendanceMenus', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuParentId] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576', [SrNo] = 79
WHERE [MenuID] = '8b35e359-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuParentId] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576', [SrNo] = 81
WHERE [MenuID] = '8b35e360-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Shift', [MenuParentId] = 'd4769139-c09e-4284-9083-9f79740c118a', [SrNo] = 57
WHERE [MenuID] = '8b35e361-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuParentId] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576', [SrNo] = 82
WHERE [MenuID] = '8b35e363-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 58
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc7';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 59
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 106
WHERE [MenuID] = '94fe850f-d059-48f2-8c2d-6833d256962b';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 84
WHERE [MenuID] = 'a83b4bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 86
WHERE [MenuID] = 'a83b5bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 83
WHERE [MenuID] = 'a83b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 85
WHERE [MenuID] = 'a86b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 107
WHERE [MenuID] = 'a89b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 112
WHERE [MenuID] = 'a90b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 110
WHERE [MenuID] = 'a91b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 108
WHERE [MenuID] = 'b478a86d-ec26-4a63-94b2-0beb8b5be8dc';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 100
WHERE [MenuID] = 'df65a9d2-1413-4e71-bc21-43cd4cc73e78';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251030075914_UpdatedMenuOrders', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 34
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 33
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 31
WHERE [MenuID] = '8b35e357-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 32
WHERE [MenuID] = '8b35e358-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 35
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92598b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-46fe-f2d3-18dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-56fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92599b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251030081147_AddedReguralizationApproval', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[ResponsiblityArchMappings] (
    [ResponsiblityArchMappingID] uniqueidentifier NOT NULL,
    [BranchName] nvarchar(max) NOT NULL,
    [DepartmentName] nvarchar(max) NOT NULL,
    [DesignationName] nvarchar(max) NOT NULL,
    [ResponsiblityMasterID] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ResponsiblityArchMappings] PRIMARY KEY ([ResponsiblityArchMappingID]),
    CONSTRAINT [FK_ResponsiblityArchMappings_ResponsiblityMasters_ResponsiblityMasterID] FOREIGN KEY ([ResponsiblityMasterID]) REFERENCES [dbo].[ResponsiblityMasters] ([ResponsiblityMasterID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ResponsiblityArchMappings_ResponsiblityMasterID] ON [dbo].[ResponsiblityArchMappings] ([ResponsiblityMasterID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251030121227_tblResponsiblityArchMapping', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeResponsblityMappings] (
    [EmployeeResponsblityMappingID] uniqueidentifier NOT NULL,
    [ResponsiblityArchMappingId] uniqueidentifier NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeResponsblityMappings] PRIMARY KEY ([EmployeeResponsblityMappingID]),
    CONSTRAINT [FK_EmployeeResponsblityMappings_Employees_Email] FOREIGN KEY ([Email]) REFERENCES [dbo].[Employees] ([Email]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeResponsblityMappings_ResponsiblityArchMappings_ResponsiblityArchMappingId] FOREIGN KEY ([ResponsiblityArchMappingId]) REFERENCES [dbo].[ResponsiblityArchMappings] ([ResponsiblityArchMappingID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeResponsblityMappings_Email] ON [dbo].[EmployeeResponsblityMappings] ([Email]);
GO

CREATE INDEX [IX_EmployeeResponsblityMappings_ResponsiblityArchMappingId] ON [dbo].[EmployeeResponsblityMappings] ([ResponsiblityArchMappingId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251030122132_tbleEmployeeResponsblityMapping', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[Hist_Salaries] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Hist_Salaries] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [dbo].[Hist_Salaries] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [dbo].[Hist_Salaries] ADD [ModifiedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251031101804_Addbasetblintohistsalary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('fc8fbf4e-c455-4c9d-a8bd-1707eb247048', N'Workspace', N'Workspace', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/company/workspace', N'Testing', 113, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-6c5b-46fe-f2d3-08dd49ca0c68', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247048', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b76-7c5b-46fe-f2d3-08dd49ca0c67', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247048', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251031165540_AddedWorkspaceMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '85488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '85488b66-7c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247046';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251031171353_RemovedCustomFormulaMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Access Rights'
WHERE [MenuID] = '12fa1336-63f0-4ac0-8fcf-006ee1297141';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Roles', [SrNo] = 90
WHERE [MenuID] = '494cad6f-030b-4d89-9f2a-d24025e256d3';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Menus', [SrNo] = 89
WHERE [MenuID] = 'a40d4470-4277-4f37-9dc8-8499408806a8';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'ESS Portal'
WHERE [MenuID] = 'a88b9bd6-14a4-4e72-9781-a465aabb3576';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'Map Roles', [SrNo] = 91
WHERE [MenuID] = 'c6dd7c37-88f2-4235-8094-4e4a0b4495b8';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251101065550_RevisedMenuNames', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 19
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247045';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 114
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247047';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 17
WHERE [MenuID] = 'fc8fbf4e-c455-4c9d-a8bd-1707eb247048';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('929e181f-7cb1-433c-9c0e-4910570765da', N'Leave Year', N'LeaveYear', 'fc8fbf4e-c455-4c9d-a8bd-1707eb247042', N'/utility/leaveYear', N'Testing', 113, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251104124434_AddedLeaveYearMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TDSStandardDeductions] (
    [TDSStandardDeductionID] uniqueidentifier NOT NULL,
    [StandardDeductionAmount] decimal(18,2) NULL,
    [EffectiveDate] datetime2 NULL,
    [Status] int NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TDSStandardDeductions] PRIMARY KEY ([TDSStandardDeductionID])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251106044443_tblTDSStandardDeduction', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[TDSSlabsSettings] (
    [TDSSlabsSettingID] uniqueidentifier NOT NULL,
    [MinAmount] decimal(18,2) NULL,
    [MaxAmount] decimal(18,2) NULL,
    [Rate] decimal(18,2) NULL,
    [Status] int NULL,
    [TDSStandardDeductionID] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_TDSSlabsSettings] PRIMARY KEY ([TDSSlabsSettingID]),
    CONSTRAINT [FK_TDSSlabsSettings_TDSStandardDeductions_TDSStandardDeductionID] FOREIGN KEY ([TDSStandardDeductionID]) REFERENCES [dbo].[TDSStandardDeductions] ([TDSStandardDeductionID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_TDSSlabsSettings_TDSStandardDeductionID] ON [dbo].[TDSSlabsSettings] ([TDSStandardDeductionID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251107045931_tbltdsslabsetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeTDSHeaders] (
    [EmployeeTDSHeaderID] uniqueidentifier NOT NULL,
    [EmployeeID] uniqueidentifier NOT NULL,
    [FromDate] datetime2 NOT NULL,
    [ToDate] datetime2 NOT NULL,
    [MonthlySalary] decimal(18,2) NOT NULL,
    [AnnualSalary] decimal(18,2) NOT NULL,
    [ActualAnnualEarning] decimal(18,2) NOT NULL,
    [TaxableIncome] decimal(18,2) NOT NULL,
    [TotalTax] decimal(18,2) NOT NULL,
    [MonthlyTax] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [UtilityFinancialYearId] uniqueidentifier NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeTDSHeaders] PRIMARY KEY ([EmployeeTDSHeaderID]),
    CONSTRAINT [FK_EmployeeTDSHeaders_EmployeeBasicDetailes_EmployeeID] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_EmployeeTDSHeaders_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeTDSHeaders_EmployeeID] ON [dbo].[EmployeeTDSHeaders] ([EmployeeID]);
GO

CREATE INDEX [IX_EmployeeTDSHeaders_UtilityFinancialYearId] ON [dbo].[EmployeeTDSHeaders] ([UtilityFinancialYearId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251110055734_tblEmployeeTDSHeader', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [dbo].[EmployeeTDSSchedules] (
    [EmployeeTDSScheduleID] uniqueidentifier NOT NULL,
    [EmployeeTDSHeaderID] uniqueidentifier NOT NULL,
    [MonthAndYear] datetime2 NOT NULL,
    [ToDate] datetime2 NOT NULL,
    [MonthlyIncome] decimal(18,2) NOT NULL,
    [TaxDeduction] decimal(18,2) NOT NULL,
    [TDSStatus] nvarchar(max) NOT NULL,
    [Revised] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EmployeeTDSSchedules] PRIMARY KEY ([EmployeeTDSScheduleID]),
    CONSTRAINT [FK_EmployeeTDSSchedules_EmployeeTDSHeaders_EmployeeTDSHeaderID] FOREIGN KEY ([EmployeeTDSHeaderID]) REFERENCES [dbo].[EmployeeTDSHeaders] ([EmployeeTDSHeaderID]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_EmployeeTDSSchedules_EmployeeTDSHeaderID] ON [dbo].[EmployeeTDSSchedules] ([EmployeeTDSHeaderID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251110061429_tblEmployeeTDSSchedule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var188 sysname;
SELECT @var188 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeTDSSchedules]') AND [c].[name] = N'ToDate');
IF @var188 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeTDSSchedules] DROP CONSTRAINT [' + @var188 + '];');
ALTER TABLE [dbo].[EmployeeTDSSchedules] DROP COLUMN [ToDate];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251110091921_RemovecolumnfromEMployeeTDSSchedule', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var189 sysname;
SELECT @var189 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeTDSSchedules]') AND [c].[name] = N'TaxDeduction');
IF @var189 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeTDSSchedules] DROP CONSTRAINT [' + @var189 + '];');
ALTER TABLE [dbo].[EmployeeTDSSchedules] ALTER COLUMN [TaxDeduction] decimal(18,2) NULL;
GO

CREATE TABLE [dbo].[ESICalculationMonthLimits] (
    [ESICalculationMonthLimitID] uniqueidentifier NOT NULL,
    [BranchID] uniqueidentifier NOT NULL,
    [FirstMonth] nvarchar(max) NOT NULL,
    [SecondMonth] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ESICalculationMonthLimits] PRIMARY KEY ([ESICalculationMonthLimitID]),
    CONSTRAINT [FK_ESICalculationMonthLimits_CompanyBranches_BranchID] FOREIGN KEY ([BranchID]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ESICalculationMonthLimits_BranchID] ON [dbo].[ESICalculationMonthLimits] ([BranchID]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251112081301_tblESICalculationMonthLimit', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[AttendencePolicies] ADD [Status] int NOT NULL DEFAULT 0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251115055719_AddedStatusInAttendancePolicy', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('929e181f-7cb1-833c-9c0e-4910570765da', N'ESI Rule', N'ESIRule', 'df66588c-8e38-4124-ba99-16d7ca9ee184', N'/master/esiCalculationMonthLimit', N'Testing', 115, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-6c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('86488b66-7c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-433c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c68', '929e181f-7cb1-833c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c69', '929e181f-7cb1-833c-9c0e-4910570765da', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251121071042_AddedESIRuleMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP INDEX [IX_PayHeadGroups_PayHeadGroupName] ON [dbo].[PayHeadGroups];
GO

DROP INDEX [IX_PayHeadGroupMappings_PayHeadGroupId] ON [dbo].[PayHeadGroupMappings];
GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc8';
SELECT @@ROWCOUNT;

GO

DECLARE @var190 sysname;
SELECT @var190 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[PayHeadGroups]') AND [c].[name] = N'PayHeadGroupName');
IF @var190 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[PayHeadGroups] DROP CONSTRAINT [' + @var190 + '];');
ALTER TABLE [dbo].[PayHeadGroups] ALTER COLUMN [PayHeadGroupName] nvarchar(max) NOT NULL;
GO

CREATE TABLE [dbo].[SalarySummaries] (
    [SalarySummaryId] uniqueidentifier NOT NULL,
    [Month] nvarchar(max) NOT NULL,
    [SalaryYear] nvarchar(max) NOT NULL,
    [TotalFixedSalaryAmount] decimal(18,2) NOT NULL,
    [TotalGrossSalary] decimal(18,2) NOT NULL,
    [TotalDeductions] decimal(18,2) NOT NULL,
    [TotalNetSalary] decimal(18,2) NOT NULL,
    [TotalEarnedSalaryAmount] decimal(18,2) NOT NULL,
    [TotalEmployeesProcessed] int NOT NULL,
    [PayRunDate] datetime2 NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [ModifiedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_SalarySummaries] PRIMARY KEY ([SalarySummaryId])
);
GO

UPDATE [dbo].[MenuMasters] SET [MenuPath] = N'/bonus/bonus-report'
WHERE [MenuID] = '8fd3abad-5d17-485a-b192-c91521820bc7';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [MenuDisplayName] = N'ESI Contribution Period', [MenuName] = N'ESIContributionPeriod'
WHERE [MenuID] = '929e181f-7cb1-833c-9c0e-4910570765da';
SELECT @@ROWCOUNT;

GO

CREATE UNIQUE INDEX [IX_PayHeadGroupMappings_PayHeadGroupId_CompanyBranchId] ON [dbo].[PayHeadGroupMappings] ([PayHeadGroupId], [CompanyBranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251210060212_SalarySummary', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

EXEC sp_rename N'[dbo].[LeaveTypeMasters].[TotalEntitled]', N'PaidLeave', N'COLUMN';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213063056_RenameTotalEntitledToPaidLeave', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD [DepartmentId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD [DesignationId] uniqueidentifier NULL;
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD [Status] int NOT NULL DEFAULT 1;
GO

CREATE INDEX [IX_BranchProbationSettings_DepartmentId] ON [dbo].[BranchProbationSettings] ([DepartmentId]);
GO

CREATE INDEX [IX_BranchProbationSettings_DesignationId] ON [dbo].[BranchProbationSettings] ([DesignationId]);
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD CONSTRAINT [FK_BranchProbationSettings_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[Departments] ([DepartmentId]);
GO

ALTER TABLE [dbo].[BranchProbationSettings] ADD CONSTRAINT [FK_BranchProbationSettings_Designations_DesignationId] FOREIGN KEY ([DesignationId]) REFERENCES [dbo].[Designations] ([DesignationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213090342_AddColumnsToBranchProbationSetting', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '80488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '80488b66-7c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuMasters]
WHERE [MenuID] = '8b35e287-cc2d-438a-b2e6-eeb45f233c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 35
WHERE [MenuID] = '1e8f6ff9-1a08-4f59-8033-8e40eab0d6a4';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 34
WHERE [MenuID] = '7c410b14-e4ce-4807-94e5-f061240b0f7c';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 104
WHERE [MenuID] = '8b35e347-cc2d-438a-b2e6-eeb45f243c70';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 103
WHERE [MenuID] = '9ff760b9-d689-4595-a8d7-3ff0443ac3f9';
SELECT @@ROWCOUNT;

GO

UPDATE [dbo].[MenuMasters] SET [SrNo] = 105
WHERE [MenuID] = 'd3d6b137-8187-4841-8825-c0536965c55e';
SELECT @@ROWCOUNT;

GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] ON;
INSERT INTO [dbo].[MenuMasters] ([MenuID], [MenuDisplayName], [MenuName], [MenuParentId], [MenuPath], [Remarks], [SrNo], [Status])
VALUES ('8b35e358-cc2d-438a-b2e6-eeb45f243c76', N'Regularization Type', N'RegularizationType', 'c88b9bd6-14a4-4e72-9781-a465aabb3576', N'/attendance/regularization-list', N'Testing', 33, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuID', N'MenuDisplayName', N'MenuName', N'MenuParentId', N'MenuPath', N'Remarks', N'SrNo', N'Status') AND [object_id] = OBJECT_ID(N'[dbo].[MenuMasters]'))
    SET IDENTITY_INSERT [dbo].[MenuMasters] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('20488b66-6c5b-46fe-f2d3-08dd49ca0c38', 'df66588c-8e38-5124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('20488b66-6c5b-46fe-f2d3-08dd49ca0c78', 'df66588c-8e38-5124-ba99-16d7ca9ee196', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('74888b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c76', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('74898b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c76', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251213111317_AddedReguralizationMenu', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '67488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '69488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91288b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91388b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c87';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91488b66-6c5b-46fe-f2d3-08dd49ca0c97';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91588b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91588b76-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91589b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91688b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91788b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91888b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '91988b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92088b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92188b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92288b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92388b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92488b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92588b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

DELETE FROM [dbo].[MenuRoleMappings]
WHERE [MenuRoleMappingId] = '92598b66-6c5b-46fe-f2d3-08dd49ca0c67';
SELECT @@ROWCOUNT;

GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251215065245_removedEssFromAdmin', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92288b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e357-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('92388b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e358-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251215112524_addedshiftagain', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] ON;
INSERT INTO [dbo].[MenuRoleMappings] ([MenuRoleMappingId], [MenuID], [RoleID])
VALUES ('67488b66-6c5b-46fe-f2d3-08dd49ca0c67', '94fe850f-d059-48f2-8c2d-6833d256962b', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('74782b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '13488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('74784b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e363-cc2d-438a-b2e6-eeb45f243c70', '12488b66-6c5b-46fe-f2d3-08dd49ca0c67'),
('91188b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a88b9bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c87', 'a83b4bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('91488b66-6c5b-46fe-f2d3-08dd49ca0c97', 'a83b5bd6-14a4-4e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92588b66-6c5b-46fe-f2d3-08dd49ca0c67', '8b35e360-cc2d-438a-b2e6-eeb45f243c70', '24c37ee9-70f2-4ac0-fa83-08dd49b50109'),
('92598b66-6c5b-46fe-f2d3-08dd49ca0c67', 'a83b4bd6-14a4-5e72-9781-a465aabb3576', '24c37ee9-70f2-4ac0-fa83-08dd49b50109');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MenuRoleMappingId', N'MenuID', N'RoleID') AND [object_id] = OBJECT_ID(N'[dbo].[MenuRoleMappings]'))
    SET IDENTITY_INSERT [dbo].[MenuRoleMappings] OFF;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251217093207_addedMenusForAdminApproval', N'6.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [dbo].[EmployeeTDSHeaders] ADD [BalanceTaxAmount] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251226082211_addcolumnEmployeetds', N'6.0.20');
GO

COMMIT;
GO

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

BEGIN TRANSACTION;
GO

DECLARE @var191 sysname;
SELECT @var191 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'SalaryYear');
IF @var191 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var191 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [SalaryYear] nvarchar(50) NULL;
GO

DECLARE @var192 sysname;
SELECT @var192 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Salaries]') AND [c].[name] = N'Month');
IF @var192 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Salaries] DROP CONSTRAINT [' + @var192 + '];');
ALTER TABLE [dbo].[Salaries] ALTER COLUMN [Month] nvarchar(50) NOT NULL;
GO

ALTER TABLE [dbo].[OnBoardstatuses] ADD [InvitationDate] datetime2 NULL;
GO

DECLARE @var193 sysname;
SELECT @var193 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeBasicDetailes]') AND [c].[name] = N'EmployeeFirstName');
IF @var193 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeBasicDetailes] DROP CONSTRAINT [' + @var193 + '];');
ALTER TABLE [dbo].[EmployeeBasicDetailes] ALTER COLUMN [EmployeeFirstName] nvarchar(200) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260107100224_AddedInvitationDate', N'6.0.20');
GO

COMMIT;
GO

