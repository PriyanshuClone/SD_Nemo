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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[AddressDetailes] (
        [AddressId] uniqueidentifier NOT NULL,
        [AddressName] nvarchar(max) NOT NULL,
        [guidLocationId] uniqueidentifier NOT NULL,
        [AddressLine1] nvarchar(max) NOT NULL,
        [AddressLine2] nvarchar(max) NOT NULL,
        [AddressLine3] nvarchar(max) NOT NULL,
        [PinCode] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_AddressDetailes] PRIMARY KEY ([AddressId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[Companies] (
        [CompanyId] uniqueidentifier NOT NULL,
        [CompanyName] nvarchar(max) NOT NULL,
        [Industry] nvarchar(max) NOT NULL,
        [DateFormat] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [DateFieldSeperator] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NOT NULL,
        CONSTRAINT [PK_Companies] PRIMARY KEY ([CompanyId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[Designations] (
        [DesignationId] uniqueidentifier NOT NULL,
        [DesignationName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Designations] PRIMARY KEY ([DesignationId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeNomineeTypes] (
        [EmployeeNomineeTypeId] uniqueidentifier NOT NULL,
        [NomineeType] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EmployeeNomineeTypes] PRIMARY KEY ([EmployeeNomineeTypeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[PayHeads] (
        [PayHeadId] uniqueidentifier NOT NULL,
        [PayHeadName] nvarchar(max) NOT NULL,
        [PayHeadDisplayName] nvarchar(max) NULL,
        [PayHeadFrequency] nvarchar(max) NOT NULL,
        [PayHeadCalculationBasedOnFixedOrPercent] nvarchar(max) NOT NULL,
        [PayHeadPercent] decimal(18,2) NULL,
        [GuidPayHeadIdToCalculatePercentOn] uniqueidentifier NULL,
        [CalculatePercentOnCtc] bit NULL,
        [PayHeadAmount] decimal(18,2) NULL,
        [PayHeadType] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PayHeads] PRIMARY KEY ([PayHeadId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[PayHeadTemplates] (
        [PayHeadTemplateId] uniqueidentifier NOT NULL,
        [PayHeadTemplateName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PayHeadTemplates] PRIMARY KEY ([PayHeadTemplateId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[UtilityFinancialYears] (
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [FinancialYearStarts] nvarchar(max) NOT NULL,
        [FinancialYearEnds] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_UtilityFinancialYears] PRIMARY KEY ([UtilityFinancialYearId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[CompanyBranches] (
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [AddressId] uniqueidentifier NULL,
        [CompanyBranchName] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_CompanyBranches] PRIMARY KEY ([CompanyBranchId]),
        CONSTRAINT [FK_CompanyBranches_AddressDetailes_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [dbo].[AddressDetailes] ([AddressId]),
        CONSTRAINT [FK_CompanyBranches_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeBasicDetailes] (
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeCode] nvarchar(max) NOT NULL,
        [DesignationId] int NOT NULL,
        [EmployeeFirstName] nvarchar(max) NOT NULL,
        [EmployeeMiddleName] nvarchar(max) NULL,
        [EmployeeLastName] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_EmployeeBasicDetailes] PRIMARY KEY ([EmployeeId]),
        CONSTRAINT [FK_EmployeeBasicDetailes_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[PayHeadTemplateDetails] (
        [PayHeadTemplateDetailsId] uniqueidentifier NOT NULL,
        [PayHeadTemplateId] uniqueidentifier NOT NULL,
        [PayHeadId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_PayHeadTemplateDetails] PRIMARY KEY ([PayHeadTemplateDetailsId]),
        CONSTRAINT [FK_PayHeadTemplateDetails_PayHeads_PayHeadId] FOREIGN KEY ([PayHeadId]) REFERENCES [dbo].[PayHeads] ([PayHeadId]) ON DELETE CASCADE,
        CONSTRAINT [FK_PayHeadTemplateDetails_PayHeadTemplates_PayHeadTemplateId] FOREIGN KEY ([PayHeadTemplateId]) REFERENCES [dbo].[PayHeadTemplates] ([PayHeadTemplateId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_CompanyBranchContactDetailes] PRIMARY KEY ([CompanyBranchContactDetailId]),
        CONSTRAINT [FK_CompanyBranchContactDetailes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_CompanyStatutoryIdentities] PRIMARY KEY ([CompanyStatutoryIdentityNoId]),
        CONSTRAINT [FK_CompanyStatutoryIdentities_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_CompanyTaxDeductors] PRIMARY KEY ([CompanyTaxDeductorId]),
        CONSTRAINT [FK_CompanyTaxDeductors_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_EmployeeAttendances] PRIMARY KEY ([EmployeeAttendanceId]),
        CONSTRAINT [FK_EmployeeAttendances_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_EmployeeBankDetailes] PRIMARY KEY ([EmployeeBankDetailId]),
        CONSTRAINT [FK_EmployeeBankDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_EmployeeContactDetailes] PRIMARY KEY ([EmployeeContactDetailsId]),
        CONSTRAINT [FK_EmployeeContactDetailes_AddressDetailes_AddressId] FOREIGN KEY ([AddressId]) REFERENCES [dbo].[AddressDetailes] ([AddressId]),
        CONSTRAINT [FK_EmployeeContactDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_EmployeeEducationDetails] PRIMARY KEY ([EmployeeEducationDetailsId]),
        CONSTRAINT [FK_EmployeeEducationDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeFamilyDetailes] (
        [EmployeeFamilyId] uniqueidentifier NOT NULL,
        [MemberName] nvarchar(max) NOT NULL,
        [MemberRelation] nvarchar(max) NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_EmployeeFamilyDetailes] PRIMARY KEY ([EmployeeFamilyId]),
        CONSTRAINT [FK_EmployeeFamilyDetailes_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeIdentificationProofs] (
        [EmployeeIdentificationProofId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeIdentificationType] nvarchar(max) NOT NULL,
        [EmployeeIdentificationNo] nvarchar(max) NOT NULL,
        [EmployeeIdentificationProofImage] nvarchar(max) NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_EmployeeIdentificationProofs] PRIMARY KEY ([EmployeeIdentificationProofId]),
        CONSTRAINT [FK_EmployeeIdentificationProofs_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeMonthlyPays] (
        [EmployeeMonthlyPayId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeAttendanceId] uniqueidentifier NOT NULL,
        [GuidEmployeeCtcdetailsId] uniqueidentifier NOT NULL,
        [PayMonth] nvarchar(max) NOT NULL,
        [Remarks] nvarchar(max) NULL,
        CONSTRAINT [PK_EmployeeMonthlyPays] PRIMARY KEY ([EmployeeMonthlyPayId]),
        CONSTRAINT [FK_EmployeeMonthlyPays_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_EmployeePersonalDetails] PRIMARY KEY ([EmployeePersonalDetailsId]),
        CONSTRAINT [FK_EmployeePersonalDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeStatutoryIdentityNos] (
        [EmployeeStatutoryIdentityNoId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeePanno] nvarchar(max) NULL,
        [EmployeePfno] nvarchar(max) NULL,
        [EmployeeUanno] nvarchar(max) NULL,
        [EmployeeEsino] nvarchar(max) NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_EmployeeStatutoryIdentityNos] PRIMARY KEY ([EmployeeStatutoryIdentityNoId]),
        CONSTRAINT [FK_EmployeeStatutoryIdentityNos_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_ItPreviousEmployments] PRIMARY KEY ([ItPreviousEmploymentId]),
        CONSTRAINT [FK_ItPreviousEmployments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItPreviousEmployments_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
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
        CONSTRAINT [PK_EmployeeFamilyContactDetailes] PRIMARY KEY ([EmployeeContactDetailsFamilyId]),
        CONSTRAINT [FK_EmployeeFamilyContactDetailes_EmployeeFamilyDetailes_EmployeeFamilyId] FOREIGN KEY ([EmployeeFamilyId]) REFERENCES [dbo].[EmployeeFamilyDetailes] ([EmployeeFamilyId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE TABLE [dbo].[EmployeeNominees] (
        [EmployeeNomineeId] uniqueidentifier NOT NULL,
        [EmployeeFamilyId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [NomineePercentOfShare] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_EmployeeNominees] PRIMARY KEY ([EmployeeNomineeId]),
        CONSTRAINT [FK_EmployeeNominees_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeNominees_EmployeeFamilyDetailes_EmployeeFamilyId] FOREIGN KEY ([EmployeeFamilyId]) REFERENCES [dbo].[EmployeeFamilyDetailes] ([EmployeeFamilyId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_CompanyBranchContactDetailes_CompanyBranchId] ON [dbo].[CompanyBranchContactDetailes] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_CompanyBranches_AddressId] ON [dbo].[CompanyBranches] ([AddressId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_CompanyBranches_CompanyId] ON [dbo].[CompanyBranches] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_CompanyStatutoryIdentities_CompanyBranchId] ON [dbo].[CompanyStatutoryIdentities] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_CompanyTaxDeductors_CompanyBranchId] ON [dbo].[CompanyTaxDeductors] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeAttendances_EmployeeId] ON [dbo].[EmployeeAttendances] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeBankDetailes_EmployeeId] ON [dbo].[EmployeeBankDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_CompanyId] ON [dbo].[EmployeeBasicDetailes] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeClaims_UserId] ON [EmployeeClaims] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeContactDetailes_AddressId] ON [dbo].[EmployeeContactDetailes] ([AddressId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeContactDetailes_EmployeeId] ON [dbo].[EmployeeContactDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeEducationDetails_EmployeeId] ON [dbo].[EmployeeEducationDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeFamilyContactDetailes_EmployeeFamilyId] ON [dbo].[EmployeeFamilyContactDetailes] ([EmployeeFamilyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeFamilyDetailes_EmployeeId] ON [dbo].[EmployeeFamilyDetailes] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeIdentificationProofs_EmployeeId] ON [dbo].[EmployeeIdentificationProofs] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeLogins_UserId] ON [EmployeeLogins] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeMonthlyPays_EmployeeId] ON [dbo].[EmployeeMonthlyPays] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeNominees_EmployeeFamilyId] ON [dbo].[EmployeeNominees] ([EmployeeFamilyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeNominees_EmployeeId] ON [dbo].[EmployeeNominees] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeePersonalDetails_EmployeeId] ON [dbo].[EmployeePersonalDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeRoles_RoleId] ON [EmployeeRoles] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [EmailIndex] ON [dbo].[Employees] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[Employees] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_EmployeeStatutoryIdentityNos_EmployeeId] ON [dbo].[EmployeeStatutoryIdentityNos] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_ItPreviousEmployments_EmployeeId] ON [dbo].[ItPreviousEmployments] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_ItPreviousEmployments_UtilityFinancialYearId] ON [dbo].[ItPreviousEmployments] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_PayHeadTemplateDetails_PayHeadTemplateId] ON [dbo].[PayHeadTemplateDetails] ([PayHeadTemplateId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105095353_new')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240105095353_new', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105100753_new_2')
BEGIN
    ALTER TABLE [dbo].[EmployeeNominees] ADD [EmployeeNomineeTypeId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105100753_new_2')
BEGIN
    CREATE INDEX [IX_EmployeeNominees_EmployeeNomineeTypeId] ON [dbo].[EmployeeNominees] ([EmployeeNomineeTypeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105100753_new_2')
BEGIN
    ALTER TABLE [dbo].[EmployeeNominees] ADD CONSTRAINT [FK_EmployeeNominees_EmployeeNomineeTypes_EmployeeNomineeTypeId] FOREIGN KEY ([EmployeeNomineeTypeId]) REFERENCES [dbo].[EmployeeNomineeTypes] ([EmployeeNomineeTypeId]) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105100753_new_2')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240105100753_new_2', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105105443_new_3')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240105105443_new_3', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105113520_esirule')
BEGIN
    CREATE TABLE [dbo].[Esirules] (
        [EsiRulesId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [CompanyId] uniqueidentifier NOT NULL,
        [EsiDeductionCycle] nvarchar(max) NOT NULL,
        [EsiEmployeeContributionRate] decimal(18,2) NOT NULL,
        [EsiEmployerContributionRate] decimal(18,2) NOT NULL,
        [EsiSalaryBasis] nvarchar(max) NULL,
        [EsiSalaryLimit] decimal(18,2) NULL,
        [IncludeEmployerContributionInCtc] bit NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Esirules] PRIMARY KEY ([EsiRulesId]),
        CONSTRAINT [FK_Esirules_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Esirules_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105113520_esirule')
BEGIN
    CREATE INDEX [IX_Esirules_CompanyBranchId] ON [dbo].[Esirules] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105113520_esirule')
BEGIN
    CREATE INDEX [IX_Esirules_CompanyId] ON [dbo].[Esirules] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105113520_esirule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240105113520_esirule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105123538_pfrule')
BEGIN
    CREATE TABLE [dbo].[Pfrules] (
        [PfRulesId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [PfEffectiveDate] datetime2 NOT NULL,
        [PfDeductionCycle] nvarchar(max) NOT NULL,
        [PfEmployeeContributionRate] decimal(18,2) NOT NULL,
        [PfEmployerContributionRate] decimal(18,2) NOT NULL,
        [PfEmployerPensionRate] decimal(18,2) NOT NULL,
        [PfSalaryBasis] nvarchar(max) NOT NULL,
        [IncludeEmployerContributionInCtcCompanyValue] bit NOT NULL,
        [IncludeEdliInCtcCompanyValue] bit NOT NULL,
        [IncludePfAdminChargesInCtcCompanyValue] bit NOT NULL,
        [OverridePfEmployeeLevel] bit NOT NULL,
        [PfsalaryLimit] decimal(18,2) NULL,
        [Status] int NOT NULL,
        [GuidCompanyBranchId] uniqueidentifier NULL,
        CONSTRAINT [PK_Pfrules] PRIMARY KEY ([PfRulesId]),
        CONSTRAINT [FK_Pfrules_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Pfrules_CompanyBranches_GuidCompanyBranchId] FOREIGN KEY ([GuidCompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105123538_pfrule')
BEGIN
    CREATE INDEX [IX_Pfrules_CompanyBranchId] ON [dbo].[Pfrules] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105123538_pfrule')
BEGIN
    CREATE INDEX [IX_Pfrules_GuidCompanyBranchId] ON [dbo].[Pfrules] ([GuidCompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240105123538_pfrule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240105123538_pfrule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240117051726_department')
BEGIN
    CREATE TABLE [dbo].[Departments] (
        [DepartmentId] uniqueidentifier NOT NULL,
        [DepartmentName] nvarchar(max) NOT NULL,
        [DepartmentCode] int NOT NULL,
        [Description] nvarchar(max) NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Departments] PRIMARY KEY ([DepartmentId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240117051726_department')
BEGIN
    CREATE TABLE [dbo].[PayHeadDeductions] (
        [PayHeadDeductionId] uniqueidentifier NOT NULL,
        [PayHeadDeductionName] nvarchar(max) NOT NULL,
        [PayHeadDeductionDisplayName] nvarchar(max) NULL,
        CONSTRAINT [PK_PayHeadDeductions] PRIMARY KEY ([PayHeadDeductionId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240117051726_department')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240117051726_department', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118100645_loan')
BEGIN
    CREATE TABLE [dbo].[Loans] (
        [LoanId] uniqueidentifier NOT NULL,
        [LoanName] nvarchar(max) NULL,
        [PerquisitesRate] decimal(18,2) NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Loans] PRIMARY KEY ([LoanId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118100645_loan')
BEGIN
    CREATE TABLE [dbo].[EmployeeLoanPayments] (
        [EmployeeLoanPayementId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [LoanAmount] decimal(18,2) NOT NULL,
        [LoanTenure] int NOT NULL,
        [InstallmentAmount] decimal(18,2) NULL,
        [LoanId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_EmployeeLoanPayments] PRIMARY KEY ([EmployeeLoanPayementId]),
        CONSTRAINT [FK_EmployeeLoanPayments_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeLoanPayments_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118100645_loan')
BEGIN
    CREATE INDEX [IX_EmployeeLoanPayments_EmployeeId] ON [dbo].[EmployeeLoanPayments] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118100645_loan')
BEGIN
    CREATE INDEX [IX_EmployeeLoanPayments_LoanId] ON [dbo].[EmployeeLoanPayments] ([LoanId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118100645_loan')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240118100645_loan', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118112853_loanrecovery')
BEGIN
    CREATE TABLE [dbo].[EmployeeLoanRecoveries] (
        [EmployeeLoanRecoveryId] uniqueidentifier NOT NULL,
        [EmployeeLoanPayementId] uniqueidentifier NOT NULL,
        [PayHeadDeductionId] uniqueidentifier NOT NULL,
        [DateOfReceipt] datetime2 NOT NULL,
        [InstallmentDue] decimal(18,2) NULL,
        [AmountRecovered] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_EmployeeLoanRecoveries] PRIMARY KEY ([EmployeeLoanRecoveryId]),
        CONSTRAINT [FK_EmployeeLoanRecoveries_EmployeeLoanPayments_EmployeeLoanPayementId] FOREIGN KEY ([EmployeeLoanPayementId]) REFERENCES [dbo].[EmployeeLoanPayments] ([EmployeeLoanPayementId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeLoanRecoveries_PayHeadDeductions_PayHeadDeductionId] FOREIGN KEY ([PayHeadDeductionId]) REFERENCES [dbo].[PayHeadDeductions] ([PayHeadDeductionId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118112853_loanrecovery')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRecoveries_EmployeeLoanPayementId] ON [dbo].[EmployeeLoanRecoveries] ([EmployeeLoanPayementId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118112853_loanrecovery')
BEGIN
    CREATE INDEX [IX_EmployeeLoanRecoveries_PayHeadDeductionId] ON [dbo].[EmployeeLoanRecoveries] ([PayHeadDeductionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240118112853_loanrecovery')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240118112853_loanrecovery', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240125064735_newchangeesi')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240125064735_newchangeesi', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240128050254_investmentsection')
BEGIN
    CREATE TABLE [dbo].[ItInvestmentSections] (
        [ItInvestmentSectionsId] uniqueidentifier NOT NULL,
        [TInvestmentSectionName] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItInvestmentSections] PRIMARY KEY ([ItInvestmentSectionsId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240128050254_investmentsection')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240128050254_investmentsection', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129065137_investmentoption')
BEGIN
    CREATE TABLE [dbo].[ItInvestmentOptions] (
        [ItInvestmentOptionsId] uniqueidentifier NOT NULL,
        [ItInvestmentSectionsId] uniqueidentifier NOT NULL,
        [TInvestmentName] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItInvestmentOptions] PRIMARY KEY ([ItInvestmentOptionsId]),
        CONSTRAINT [FK_ItInvestmentOptions_ItInvestmentSections_ItInvestmentSectionsId] FOREIGN KEY ([ItInvestmentSectionsId]) REFERENCES [dbo].[ItInvestmentSections] ([ItInvestmentSectionsId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129065137_investmentoption')
BEGIN
    CREATE INDEX [IX_ItInvestmentOptions_ItInvestmentSectionsId] ON [dbo].[ItInvestmentOptions] ([ItInvestmentSectionsId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129065137_investmentoption')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240129065137_investmentoption', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129081614_investmentamount')
BEGIN
    CREATE TABLE [dbo].[ItInvestmentAmounts] (
        [ItInvestmentAmountId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NULL,
        [ItInvestmentOptionsId] uniqueidentifier NOT NULL,
        [DeclaredInvestmentAmount] decimal(18,2) NOT NULL,
        [ActualInvestmentAmount] decimal(18,2) NULL,
        [DeclaredEligibleForDeduction] decimal(18,2) NOT NULL,
        [ActualEligibleForDeduction] decimal(18,2) NULL,
        CONSTRAINT [PK_ItInvestmentAmounts] PRIMARY KEY ([ItInvestmentAmountId]),
        CONSTRAINT [FK_ItInvestmentAmounts_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]),
        CONSTRAINT [FK_ItInvestmentAmounts_ItInvestmentOptions_ItInvestmentOptionsId] FOREIGN KEY ([ItInvestmentOptionsId]) REFERENCES [dbo].[ItInvestmentOptions] ([ItInvestmentOptionsId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItInvestmentAmounts_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129081614_investmentamount')
BEGIN
    CREATE INDEX [IX_ItInvestmentAmounts_EmployeeId] ON [dbo].[ItInvestmentAmounts] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129081614_investmentamount')
BEGIN
    CREATE INDEX [IX_ItInvestmentAmounts_ItInvestmentOptionsId] ON [dbo].[ItInvestmentAmounts] ([ItInvestmentOptionsId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129081614_investmentamount')
BEGIN
    CREATE INDEX [IX_ItInvestmentAmounts_UtilityFinancialYearId] ON [dbo].[ItInvestmentAmounts] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129081614_investmentamount')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240129081614_investmentamount', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129094838_otherincomehead')
BEGIN
    CREATE TABLE [dbo].[ItOtherSourcesOfIncomeHeads] (
        [ItOtherSourcesOfIncomeHeadId] uniqueidentifier NOT NULL,
        [OtherSourcesOfIncomeHeadName] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ItOtherSourcesOfIncomeHeads] PRIMARY KEY ([ItOtherSourcesOfIncomeHeadId])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129094838_otherincomehead')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240129094838_otherincomehead', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129114121_incomeamount')
BEGIN
    CREATE TABLE [dbo].[ItOtherSourcesOfIncomeAmounts] (
        [ItOtherSourcesOfIncomeAmountId] uniqueidentifier NOT NULL,
        [UtilityFinancialYearId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [ItOtherSourcesOfIncomeHeadId] uniqueidentifier NOT NULL,
        [DOtheSourcesOfIncomeDeclaredAmount] decimal(18,2) NOT NULL,
        [DOtheSourcesOfIncomeActualAmount] decimal(18,2) NULL,
        CONSTRAINT [PK_ItOtherSourcesOfIncomeAmounts] PRIMARY KEY ([ItOtherSourcesOfIncomeAmountId]),
        CONSTRAINT [FK_ItOtherSourcesOfIncomeAmounts_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeads_ItOtherSourcesOfIncomeHeadId] FOREIGN KEY ([ItOtherSourcesOfIncomeHeadId]) REFERENCES [dbo].[ItOtherSourcesOfIncomeHeads] ([ItOtherSourcesOfIncomeHeadId]) ON DELETE CASCADE,
        CONSTRAINT [FK_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYears_UtilityFinancialYearId] FOREIGN KEY ([UtilityFinancialYearId]) REFERENCES [dbo].[UtilityFinancialYears] ([UtilityFinancialYearId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129114121_incomeamount')
BEGIN
    CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_EmployeeId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129114121_incomeamount')
BEGIN
    CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_ItOtherSourcesOfIncomeHeadId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([ItOtherSourcesOfIncomeHeadId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129114121_incomeamount')
BEGIN
    CREATE INDEX [IX_ItOtherSourcesOfIncomeAmounts_UtilityFinancialYearId] ON [dbo].[ItOtherSourcesOfIncomeAmounts] ([UtilityFinancialYearId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240129114121_incomeamount')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240129114121_incomeamount', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240130073458_basifk')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD [CompanyBranchId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240130073458_basifk')
BEGIN
    CREATE INDEX [IX_EmployeeBasicDetailes_CompanyBranchId] ON [dbo].[EmployeeBasicDetailes] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240130073458_basifk')
BEGIN
    ALTER TABLE [dbo].[EmployeeBasicDetailes] ADD CONSTRAINT [FK_EmployeeBasicDetailes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240130073458_basifk')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240130073458_basifk', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240130075033_getdatacbbasiemploye')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240130075033_getdatacbbasiemploye', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240201084557_labourwelfare')
BEGIN
    CREATE TABLE [dbo].[LabourWelfares] (
        [LabourWelfareId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [LabourWelfareEmployeeContribution] decimal(18,2) NOT NULL,
        [LabourWelfareEmployerContribution] decimal(18,2) NOT NULL,
        [LabourWelfareDeductionCycle] nvarchar(max) NOT NULL,
        [LabourWelfareStatus] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_LabourWelfares] PRIMARY KEY ([LabourWelfareId]),
        CONSTRAINT [FK_LabourWelfares_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240201084557_labourwelfare')
BEGIN
    CREATE INDEX [IX_LabourWelfares_CompanyBranchId] ON [dbo].[LabourWelfares] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240201084557_labourwelfare')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240201084557_labourwelfare', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240202055534_dateconvertstring')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeLoanRecoveries]') AND [c].[name] = N'DateOfReceipt');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeLoanRecoveries] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [dbo].[EmployeeLoanRecoveries] ALTER COLUMN [DateOfReceipt] nvarchar(max) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240202055534_dateconvertstring')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240202055534_dateconvertstring', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240202105618_vpfdetail')
BEGIN
    CREATE TABLE [dbo].[EmployeeVpfDetails] (
        [EmployeeVpfDetailsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [PayHeadDeductionId] uniqueidentifier NOT NULL,
        [EmployeeVpfEffectiveDate] datetime2 NOT NULL,
        [EmployeeVpfFixedOrPercent] nvarchar(max) NOT NULL,
        [EmployeeVpfAmount] decimal(18,2) NULL,
        [EmployeeVpfPercent] decimal(18,2) NULL,
        CONSTRAINT [PK_EmployeeVpfDetails] PRIMARY KEY ([EmployeeVpfDetailsId]),
        CONSTRAINT [FK_EmployeeVpfDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeeVpfDetails_PayHeadDeductions_PayHeadDeductionId] FOREIGN KEY ([PayHeadDeductionId]) REFERENCES [dbo].[PayHeadDeductions] ([PayHeadDeductionId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240202105618_vpfdetail')
BEGIN
    CREATE INDEX [IX_EmployeeVpfDetails_EmployeeId] ON [dbo].[EmployeeVpfDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240202105618_vpfdetail')
BEGIN
    CREATE INDEX [IX_EmployeeVpfDetails_PayHeadDeductionId] ON [dbo].[EmployeeVpfDetails] ([PayHeadDeductionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240202105618_vpfdetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240202105618_vpfdetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240206093622_companybranchforignkey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240206093622_companybranchforignkey', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Esirules]') AND [c].[name] = N'EsiEffectiveDate');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Esirules] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [dbo].[Esirules] DROP COLUMN [EsiEffectiveDate];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    ALTER TABLE [dbo].[LabourWelfares] ADD [CompanyId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    ALTER TABLE [dbo].[Esirules] ADD [EsiEffectiveDate] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    CREATE TABLE [dbo].[EmployeePfDetails] (
        [EmployeePfDetailsId] uniqueidentifier NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [PayHeadDeductionId] uniqueidentifier NOT NULL,
        [EmployeePfApplicable] bit NOT NULL,
        [EmployeePfEffectiveDate] datetime2 NULL,
        [IncludeEdliInCtcOverruleCompanyValue] bit NULL,
        [IncludePfAdminChargesInCtcOverruleCompanyValue] bit NULL,
        [IncludePfEmployerContributionInCtcOverruleCompanyValue] bit NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_EmployeePfDetails] PRIMARY KEY ([EmployeePfDetailsId]),
        CONSTRAINT [FK_EmployeePfDetails_EmployeeBasicDetailes_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[EmployeeBasicDetailes] ([EmployeeId]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmployeePfDetails_PayHeadDeductions_PayHeadDeductionId] FOREIGN KEY ([PayHeadDeductionId]) REFERENCES [dbo].[PayHeadDeductions] ([PayHeadDeductionId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    CREATE INDEX [IX_LabourWelfares_CompanyId] ON [dbo].[LabourWelfares] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    CREATE INDEX [IX_EmployeePfDetails_EmployeeId] ON [dbo].[EmployeePfDetails] ([EmployeeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    CREATE INDEX [IX_EmployeePfDetails_PayHeadDeductionId] ON [dbo].[EmployeePfDetails] ([PayHeadDeductionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    ALTER TABLE [dbo].[LabourWelfares] ADD CONSTRAINT [FK_LabourWelfares_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240208130917_selfchangepfdetail')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240208130917_selfchangepfdetail', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240210080513_professionaltax')
BEGIN
    CREATE TABLE [dbo].[ProfessionalTaxes] (
        [ProfessionalTaxId] uniqueidentifier NOT NULL,
        [CompanyBranchId] uniqueidentifier NOT NULL,
        [ProfessionalTaxState] nvarchar(max) NOT NULL,
        [ProfessionalTaxDeductionCycle] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_ProfessionalTaxes] PRIMARY KEY ([ProfessionalTaxId]),
        CONSTRAINT [FK_ProfessionalTaxes_CompanyBranches_CompanyBranchId] FOREIGN KEY ([CompanyBranchId]) REFERENCES [dbo].[CompanyBranches] ([CompanyBranchId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240210080513_professionaltax')
BEGIN
    CREATE INDEX [IX_ProfessionalTaxes_CompanyBranchId] ON [dbo].[ProfessionalTaxes] ([CompanyBranchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240210080513_professionaltax')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240210080513_professionaltax', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240210090820_taxslab')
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
        CONSTRAINT [PK_ProfessionalTaxSlabs] PRIMARY KEY ([ProfessionalTaxSlabId]),
        CONSTRAINT [FK_ProfessionalTaxSlabs_ProfessionalTaxes_ProfessionalTaxId] FOREIGN KEY ([ProfessionalTaxId]) REFERENCES [dbo].[ProfessionalTaxes] ([ProfessionalTaxId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240210090820_taxslab')
BEGIN
    CREATE INDEX [IX_ProfessionalTaxSlabs_ProfessionalTaxId] ON [dbo].[ProfessionalTaxSlabs] ([ProfessionalTaxId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240210090820_taxslab')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240210090820_taxslab', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    ALTER TABLE [dbo].[Pfrules] DROP CONSTRAINT [FK_Pfrules_CompanyBranches_GuidCompanyBranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    DROP INDEX [IX_Pfrules_GuidCompanyBranchId] ON [dbo].[Pfrules];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Pfrules]') AND [c].[name] = N'GuidCompanyBranchId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Pfrules] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [dbo].[Pfrules] DROP COLUMN [GuidCompanyBranchId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    ALTER TABLE [dbo].[Pfrules] ADD [CompanyId] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    CREATE INDEX [IX_Pfrules_CompanyId] ON [dbo].[Pfrules] ([CompanyId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    ALTER TABLE [dbo].[Pfrules] ADD CONSTRAINT [FK_Pfrules_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [dbo].[Companies] ([CompanyId]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081000_newfieldpfrule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240212081000_newfieldpfrule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212081718_newfieldEsirule')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240212081718_newfieldEsirule', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240212091813_newfieldpreviousemployement')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240212091813_newfieldpreviousemployement', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214061720_datechanges')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Pfrules]') AND [c].[name] = N'PfEffectiveDate');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Pfrules] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [dbo].[Pfrules] ALTER COLUMN [PfEffectiveDate] nvarchar(max) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214061720_datechanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240214061720_datechanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214081940_pfvpfchanges')
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeeVpfDetails]') AND [c].[name] = N'EmployeeVpfEffectiveDate');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeeVpfDetails] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [dbo].[EmployeeVpfDetails] ALTER COLUMN [EmployeeVpfEffectiveDate] nvarchar(max) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214081940_pfvpfchanges')
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[EmployeePfDetails]') AND [c].[name] = N'EmployeePfEffectiveDate');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[EmployeePfDetails] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [dbo].[EmployeePfDetails] ALTER COLUMN [EmployeePfEffectiveDate] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214081940_pfvpfchanges')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240214081940_pfvpfchanges', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214201519_addCompanyAudit')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214201519_addCompanyAudit')
BEGIN
    ALTER TABLE [dbo].[Companies] ADD [ModifiedBy] nvarchar(max) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214201519_addCompanyAudit')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240214201519_addCompanyAudit', N'6.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214202302_test')
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[Esirules]') AND [c].[name] = N'EsiEffectiveDate');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[Esirules] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [dbo].[Esirules] ALTER COLUMN [EsiEffectiveDate] datetime2 NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20240214202302_test')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20240214202302_test', N'6.0.20');
END;
GO

COMMIT;
GO

