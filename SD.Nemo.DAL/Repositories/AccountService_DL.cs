using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;


namespace SD.Nemo.DAL.Repositories
{
    public class AccountService_DL : IAccountService_DL
    {
        private readonly UserManager<Employee> _userManager;
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AccountService_DL> _logger;


        public AccountService_DL(UserManager<Employee> userManager, SD_NemoDbContext SD_NemoDbContext, 
            RoleManager<IdentityRole> roleManager, ILogger<AccountService_DL> logger)
        {
            _userManager = userManager;
            _SD_NemoDbContext = SD_NemoDbContext;
            _roleManager = roleManager;
            _logger = logger;

        }
        //public async Task<IdentityResult> Register(Employee tblEmployee, string Password)
        //{
        //    return await _userManager.CreateAsync(tblEmployee, Password);

        //}






        public async Task<IdentityResult> Register(Employee tblEmployee, string password, string schemaName)
        {
            // Validate schema name
            if (string.IsNullOrWhiteSpace(schemaName))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = "Schema name cannot be empty."
                });

            if (schemaName.Length > 128)
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = "Schema name cannot exceed 128 characters."
                });

            if (!Regex.IsMatch(schemaName, @"^[a-zA-Z][a-zA-Z0-9_]*$"))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = "Schema name must start with a letter and can only contain letters, numbers, and underscores."
                });

            // Check for SQL Server reserved words
            var reservedWords = new[] { "dbo", "guest", "sys", "information_schema" };
            if (reservedWords.Contains(schemaName.ToLower()))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = $"Schema name '{schemaName}' is a reserved word."
                });

            // Add prefix to avoid conflicts
            //schemaName = $"tenant_{schemaName}";

            // First, create the schema
            try
            {
                await CreateAndMigrateSchema(schemaName);
                await CopyEfMigrationHistoryAsync(schemaName);
                var seeder = new TenantSchemaSeeder(_SD_NemoDbContext);
                await seeder.SeedTenantSchemaAsync(schemaName);
            }
            catch (Exception ex)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "SchemaCreationFailed",
                    Description = $"Failed to create schema: {ex.Message}"
                });
            }

            // Then, register the user in a separate transaction
            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            try
            {
                var result = await _userManager.CreateAsync(tblEmployee, password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

               // Inject validated schema name
                var tableName = $"[{schemaName}].[Employees]";

                var sql = $@"
            INSERT INTO {tableName} 
                (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
                 PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
                 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema)
            VALUES 
                (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
                 @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    tblEmployee.Id,
                    tblEmployee.FirstName,
                    tblEmployee.LastName,
                    tblEmployee.UserName,
                    tblEmployee.NormalizedUserName,
                    tblEmployee.Email,
                    tblEmployee.NormalizedEmail,
                    tblEmployee.EmailConfirmed,
                    tblEmployee.PasswordHash,
                    tblEmployee.SecurityStamp,
                    tblEmployee.ConcurrencyStamp,
                    tblEmployee.PhoneNumber,
                    tblEmployee.PhoneNumberConfirmed,
                    tblEmployee.TwoFactorEnabled,
                    tblEmployee.LockoutEnd,
                    tblEmployee.LockoutEnabled,
                    tblEmployee.AccessFailedCount,
                    tblEmployee.TenantSchema
                );

                await transaction.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserRegistrationFailed",
                    Description = $"Failed to register user: {ex.Message}"
                });
            }
        }

        private async Task CopyEfMigrationHistoryAsync(string targetSchema)
        {
            var copySql = $@"
        INSERT INTO [{targetSchema}].[__EFMigrationsHistory] (MigrationId, ProductVersion)
        SELECT MigrationId, ProductVersion FROM [dbo].[__EFMigrationsHistory]
        WHERE NOT EXISTS (
            SELECT 1 FROM [{targetSchema}].[__EFMigrationsHistory] h
            WHERE h.MigrationId = [dbo].[__EFMigrationsHistory].MigrationId
        );";

            await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(copySql);
        }

        public async Task<Role> RoleByAdmin( string value , string schema)
        {
            var sql = $"SELECT * FROM [{schema}].[Role] WHERE RoleName = @p0";
            var result = await _SD_NemoDbContext.Roles
                            .FromSqlRaw(sql, value)
                            .AsNoTracking()
                            .FirstOrDefaultAsync();

            return result;
        }

        //public async Task<Role> RoleByAdmin(string value)
        //{
        //    var result = await _SD_NemoDbContext.Roles
        //                .FirstOrDefaultAsync(u => u.RoleName == value);
        //    return result;
        //}




        //public async Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole)
        //{
        //    var result = await _SD_NemoDbContext.AddAsync(employeeRole);
        //    _SD_NemoDbContext.SaveChanges();
        //    return employeeRole;
        //}


        public async Task<EmployeeRole> CreateEmployeeRole(EmployeeRole employeeRole, string schema)
        {
            // Fill system-generated fields
            employeeRole.CreatedDate = DateTime.UtcNow;
            employeeRole.ModifiedDate = DateTime.UtcNow;
            employeeRole.CreatedBy = "System"; // or pass user ID/email from session
            employeeRole.ModifiedBy = "System";

            // Insert using raw SQL (schema existence already validated in calling method)
            var sql = $@"
        INSERT INTO [{schema}].[EmployeeRoles]
        ( Email, RoleId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
        VALUES
        (@p0, @p1, @p2, @p3, @p4, @p5);";

            await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                employeeRole.Email,
                employeeRole.RoleID,
                employeeRole.CreatedBy,
                employeeRole.CreatedDate,
                employeeRole.ModifiedBy,
                employeeRole.ModifiedDate
            );

            return employeeRole;
        }

        // AccountService_DL
        public async Task<IdentityResult> ChangePasswordAsync(string email, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found in tenant schema." });

            var tenantResult = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!tenantResult.Succeeded)
                return tenantResult;

            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            try
            {
                var updatedUser = await _userManager.FindByEmailAsync(email);
                if (updatedUser == null)
                {
                    await transaction.RollbackAsync();
                    return IdentityResult.Failed(new IdentityError { Description = "User not found after password change." });
                }

                var sql = @"
            UPDATE [dbo].[Employees]
            SET PasswordHash = @p0,
                SecurityStamp = @p1,
                ConcurrencyStamp = @p2
            WHERE Email = @p3";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    updatedUser.PasswordHash,
                    updatedUser.SecurityStamp,
                    updatedUser.ConcurrencyStamp,
                    updatedUser.Email
                );

                await transaction.CommitAsync();
                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "PasswordChangeFailed",
                    Description = $"Failed to update dbo.Employees: {ex.Message}"
                });
            }
        }

        //public async Task<IdentityResult> ChangePasswordAsync(Employee employee, string currentPassword, string newPassword)
        //{
        //    // Step 1: Update in dbo (base schema via Identity)
        //    var result = await _userManager.ChangePasswordAsync(employee, currentPassword, newPassword);
        //    if (!result.Succeeded) return result;

        //    // Step 2: Update in tenant schema
        //    try
        //    {
        //        var passwordHasher = new PasswordHasher<Employee>();
        //        var newHash = passwordHasher.HashPassword(employee, newPassword);

        //        var sql = $@"
        //    UPDATE [dbo].[Employees]
        //    SET PasswordHash = @p0, SecurityStamp = @p1, ConcurrencyStamp = @p2
        //    WHERE Id = @p3";

        //        await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
        //            newHash,
        //            Guid.NewGuid().ToString(), // new SecurityStamp
        //            Guid.NewGuid().ToString(), // new ConcurrencyStamp
        //            employee.Id
        //        );
        //    }
        //    catch (Exception ex)
        //    {
        //        return IdentityResult.Failed(new IdentityError
        //        {
        //            Code = "TenantPasswordUpdateFailed",
        //            Description = $"Failed to update password in tenant schema: {ex.Message}"
        //        });
        //    }

        //    return result;
        //}


        public async Task<Employee> getEmployeeByEmailAsync(string email)
        {
            return await _userManager
                .FindByEmailAsync(email);

        }
        public async Task<bool> CheckEmployeePasswordAsync(Employee tblEmployee, string Password)
        {
            return await _userManager.CheckPasswordAsync(tblEmployee, Password);
        }



        

        public async Task<EmployeeBasicDetail?> getEmployeeBasicData(string Email)
        {
            var result = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e =>e.EmployeePersonalDetails)
                 .Include(e => e.Company)
                 .Include(e => e.CompanyBranch)
                 .Include(D => D.Department)
                 .Include(d => d.Designation)
                .Include(e => e.EmployeeContactDetails)
                .FirstOrDefaultAsync(e => e.EmployeeContactDetails.Any(x => x.Email == Email));
            return result;
        }




        public async Task<Company?> getCompanyGroupData(string Email)
        {
            var result = await _SD_NemoDbContext.Companies
                .Include(e => e.CompanyGroup)
                // .Include(e => e.CompanyBranch)
                .FirstOrDefaultAsync(e => e.CompanyGroup.Email == Email);
            return result;
        }

        public async Task<CompanyBranch?> getCompanyBranchData(Guid? companyId)
        {
            var result = await _SD_NemoDbContext.CompanyBranches
                //.Include(e => e.CompanyGroup)
                // .Include(e => e.CompanyBranch)
                .FirstOrDefaultAsync(e => e.CompanyId == companyId);
            return result;
        }

                public async Task<List<TblRoleForlogin>> getEmployeeRoleandMenuData(string email)
                {
                     var menus = await _SD_NemoDbContext.EmployeeRoles
                        .Where(er => er.Email == email)
                        .SelectMany(er => er.Role.MenuRoleMappings)
                        .Select(mrm => new
                        {
                            Menu = mrm.MenuMaster,
                            RoleName = mrm.RoleMaster.RoleName,
                            RoleDisplayName = mrm.RoleMaster.RoleDisplayName
                        })
                        .ToListAsync();  // Load data into memory

                    var distinctMenus = menus
                        .DistinctBy(data => data.Menu.MenuID)  // Now safe client-side distinct
                        .Select(data => new TblRoleForlogin
                        {
                            MenuID = data.Menu.MenuID,
                            SrNo = data.Menu.SrNo,
                            MenuName = data.Menu.MenuName,
                            MenuDisplayName = data.Menu.MenuDisplayName,
                            MenuPath = data.Menu.MenuPath,
                            MenuParentId = data.Menu.MenuParentId,
                            RoleName = data.RoleName,
                            RoleDisplayName = data.RoleDisplayName,
                            Status = data.Menu.Status,
                        })
                        .ToList();

                    return distinctMenus;

                 }




        //public async Task<List<MenuMaster>> getEmployeeRoleandMenuData(string email)
        //{
        //    var result = await _SD_NemoDbContext.EmployeeRoles
        //        .Where(er => er.Email == email)
        //        .Include(er => er.Role.MenuRoleMappings) // Include MenuRoleMappings
        //        .ThenInclude(mrm => mrm.MenuMaster)     // Include MenuMaster
        //        .SelectMany(er => er.Role.MenuRoleMappings.Select(mrm => mrm.MenuMaster)) // Flatten menus
        //        .Include(menu => menu.MenuParent)      // Include parent menus if they exist
        //        .Distinct()
        //        .ToListAsync();
        //    return result;
        //}




        //public async Task<IdentityResult> EmployeerRegister(Employee tblEmployee, string password)
        //{
        //    using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

        //    try
        //    {
        //       // Primary insert using Identity
        //       var result = await _userManager.CreateAsync(tblEmployee, password);

        //        if (!result.Succeeded)
        //        {
        //            await transaction.RollbackAsync();
        //            return result;
        //        }


        //        await transaction.CommitAsync();
        //        return result;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw; // or return IdentityResult.Failed(...)
        //    }
        //}




        //EmployeeRegistration

        public async Task<IdentityResult> EmployeerRegister(Employee tblEmployee, string password)
        {
            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();

            try
            {
                // Step 1: Register via Identity Framework
                var result = await _userManager.CreateAsync(tblEmployee, password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                string schemaName = "dbo";

                // Step 2: Insert into schema-specific Employees table manually
                var tableName = $"[{schemaName}].[Employees]";

                var sql = $@"
INSERT INTO {tableName} 
    (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
     PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
     TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema)
VALUES 
    (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
     @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    tblEmployee.Id,
                    tblEmployee.FirstName,
                    tblEmployee.LastName,
                    tblEmployee.UserName,
                    tblEmployee.NormalizedUserName,
                    tblEmployee.Email,
                    tblEmployee.NormalizedEmail,
                    tblEmployee.EmailConfirmed,
                    tblEmployee.PasswordHash,
                    tblEmployee.SecurityStamp,
                    tblEmployee.ConcurrencyStamp,
                    tblEmployee.PhoneNumber,
                    tblEmployee.PhoneNumberConfirmed,
                    tblEmployee.TwoFactorEnabled,
                    tblEmployee.LockoutEnd,
                    tblEmployee.LockoutEnabled,
                    tblEmployee.AccessFailedCount,
                    tblEmployee.TenantSchema
                );

                await transaction.CommitAsync();
                return result;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IdentityResult> CreateEmployeeAsync(Employee employee, string password)
        {
            Console.WriteLine($"[INFO] CreateEmployeeAsync called. EmployeeId: {employee.Id}, Email: {employee.Email}, TenantSchema: {employee.TenantSchema}");
            
            var result = await _userManager.CreateAsync(employee, password);

            if (!result.Succeeded)
            {
                Console.WriteLine($"[ERROR] Identity user creation failed. EmployeeId: {employee.Id}, Email: {employee.Email}, Errors: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                return result;
            }

            Console.WriteLine($"[SUCCESS] Identity user created successfully. EmployeeId: {employee.Id}, Email: {employee.Email}");

            try
            {
                Console.WriteLine($"[INFO] Starting SQL insertion into Employees table. EmployeeId: {employee.Id}");
                // Step 1: Insert into dbo.Employees table (using MERGE to handle existing records)
                string dboSchemaName = "dbo";
                var dboTableName = $"[{dboSchemaName}].[Employees]";

                var dboSql = $@"
MERGE {dboTableName} AS target
USING (SELECT @p0 AS Id) AS source ON target.Id = source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
            PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
            TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema, GroupTenant)
    VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
            @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18)
WHEN MATCHED THEN
    UPDATE SET 
        FirstName = @p1,
        LastName = @p2,
        UserName = @p3,
        NormalizedUserName = @p4,
        Email = @p5,
        NormalizedEmail = @p6,
        EmailConfirmed = @p7,
        PasswordHash = @p8,
        SecurityStamp = @p9,
        ConcurrencyStamp = @p10,
        PhoneNumber = @p11,
        PhoneNumberConfirmed = @p12,
        TwoFactorEnabled = @p13,
        LockoutEnd = @p14,
        LockoutEnabled = @p15,
        AccessFailedCount = @p16,
        TenantSchema = @p17,
        GroupTenant = @p18;";

                var rowsAffected = await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(dboSql,
                    employee.Id,
                    employee.FirstName,
                    employee.LastName,
                    employee.UserName,
                    employee.NormalizedUserName,
                    employee.Email,
                    employee.NormalizedEmail,
                    employee.EmailConfirmed,
                    employee.PasswordHash,
                    employee.SecurityStamp,
                    employee.ConcurrencyStamp,
                    employee.PhoneNumber,
                    employee.PhoneNumberConfirmed,
                    employee.TwoFactorEnabled,
                    employee.LockoutEnd,
                    employee.LockoutEnabled,
                    employee.AccessFailedCount,
                    employee.TenantSchema,
                    employee.GroupTenant
                );

                Console.WriteLine($"[INFO] dbo.Employees MERGE executed. Rows affected: {rowsAffected}, EmployeeId: {employee.Id}");

                // Step 2: Insert into tenant schema's Employees table (if TenantSchema is provided)
                if (!string.IsNullOrWhiteSpace(employee.TenantSchema))
                {
                    var tenantSchemaName = employee.TenantSchema;
                    var tenantTableName = $"[{tenantSchemaName}].[Employees]";

                    var tenantSql = $@"
MERGE {tenantTableName} AS target
USING (SELECT @p0 AS Id) AS source ON target.Id = source.Id
WHEN NOT MATCHED THEN
    INSERT (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
            PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
            TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema, GroupTenant)
    VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
            @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18)
WHEN MATCHED THEN
    UPDATE SET 
        FirstName = @p1,
        LastName = @p2,
        UserName = @p3,
        NormalizedUserName = @p4,
        Email = @p5,
        NormalizedEmail = @p6,
        EmailConfirmed = @p7,
        PasswordHash = @p8,
        SecurityStamp = @p9,
        ConcurrencyStamp = @p10,
        PhoneNumber = @p11,
        PhoneNumberConfirmed = @p12,
        TwoFactorEnabled = @p13,
        LockoutEnd = @p14,
        LockoutEnabled = @p15,
        AccessFailedCount = @p16,
        TenantSchema = @p17,
        GroupTenant = @p18;";

                    var tenantRowsAffected = await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(tenantSql,
                        employee.Id,
                        employee.FirstName,
                        employee.LastName,
                        employee.UserName,
                        employee.NormalizedUserName,
                        employee.Email,
                        employee.NormalizedEmail,
                        employee.EmailConfirmed,
                        employee.PasswordHash,
                        employee.SecurityStamp,
                        employee.ConcurrencyStamp,
                        employee.PhoneNumber,
                        employee.PhoneNumberConfirmed,
                        employee.TwoFactorEnabled,
                        employee.LockoutEnd,
                        employee.LockoutEnabled,
                        employee.AccessFailedCount,
                        employee.TenantSchema,
                        employee.GroupTenant
                    );

                    Console.WriteLine($"[INFO] {tenantSchemaName}.Employees MERGE executed. Rows affected: {tenantRowsAffected}, EmployeeId: {employee.Id}");
                }
            }
            catch (Exception ex)
            {
                // Log the error and rethrow to ensure transaction rollback
                Console.WriteLine($"[ERROR] Exception in CreateEmployeeAsync SQL insertion. EmployeeId: {employee.Id}, Email: {employee.Email}, Error: {ex.Message}");
                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                }
                Serilog.Log.Error(ex, $"Error inserting employee into Employees table. EmployeeId: {employee.Id}, Email: {employee.Email}");
                throw new Exception($"Failed to insert employee into Employees table: {ex.Message}", ex);
            }
            
            Console.WriteLine($"[SUCCESS] SQL insertion completed successfully. EmployeeId: {employee.Id}, Email: {employee.Email}");

            // Do NOT call SaveChangesAsync here, defer to BL layer for transaction control

            return result;
        }

        public async Task CreateEmployeeContactAsync(EmployeeContactDetail employeeContactDetail)
        {
            await _SD_NemoDbContext.AddAsync(employeeContactDetail);

            // Do NOT call SaveChangesAsync here, defer to BL layer for cohesion
        }



        public async Task<EmployeeContactDetail> CreateEmployeeContact(EmployeeContactDetail employeeContactDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeContactDetail;
        }


        public async Task<bool> AssignEmployeeRole(string email, string role)
        {
            Console.WriteLine($"[AssignEmployeeRole] Called with Email: {email}, Role: {role}");
            _logger.LogInformation("AssignEmployeeRole: Called with Email: {Email}, Role: {Role}", email, role);
            
            try
            {
                // Trim email and role to handle whitespace
                email = email?.Trim();
                role = role?.Trim();

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(role))
                {
                    Console.WriteLine($"[AssignEmployeeRole] ERROR: Email or role is empty. Email: {email}, Role: {role}");
                    _logger.LogWarning("AssignEmployeeRole: Email or role is empty. Email: {Email}, Role: {Role}", email, role);
                    return false;
                }

                // Use UserManager to find user by email (case-insensitive and uses Identity store)
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _logger.LogWarning("AssignEmployeeRole: User not found with email: {Email}", email);
                    return false;
                }

                _logger.LogInformation("AssignEmployeeRole: Found user {Email}, UserId: {UserId}", email, user.Id);

                // Get tenant schema for custom EmployeeRole table
                var tenantSchema = user.TenantSchema ?? "dbo";

                // Step 1: Look up Role in custom Role table by RoleName to get RoleID
                var customRole = await _SD_NemoDbContext.Roles
                    .FirstOrDefaultAsync(r => r.RoleName == role);
                
                if (customRole == null)
                {
                    // Auto-create the role if it doesn't exist (similar to Identity roles)
                    _logger.LogInformation("AssignEmployeeRole: Role '{Role}' not found in Role table. Creating it automatically.", role);
                    customRole = new Role
                    {
                        RoleID = Guid.NewGuid(),
                        RoleName = role,
                        RoleDisplayName = role,
                        Remarks = "Auto-created during employee role assignment",
                        Status = 1
                    };
                    
                    try
                    {
                        await _SD_NemoDbContext.Roles.AddAsync(customRole);
                        await _SD_NemoDbContext.SaveChangesAsync();
                        _logger.LogInformation("AssignEmployeeRole: Successfully created role '{Role}' with RoleID: {RoleID}", role, customRole.RoleID);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "AssignEmployeeRole: Failed to create role '{Role}' in Role table.", role);
                        return false;
                    }
                }

                _logger.LogInformation("AssignEmployeeRole: Found custom role '{Role}' with RoleID: {RoleID}", role, customRole.RoleID);

                // Step 2: Check if EmployeeRole entry already exists
                var existingEmployeeRole = await _SD_NemoDbContext.EmployeeRoles
                    .FirstOrDefaultAsync(er => er.Email == email && er.RoleID == customRole.RoleID);

                if (existingEmployeeRole == null)
                {
                    // Step 3: Create EmployeeRole entry in custom table
                    var employeeRole = new EmployeeRole
                    {
                        Email = email,
                        RoleID = customRole.RoleID,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        CreatedBy = "System",
                        ModifiedBy = "System"
                    };

                    try
                    {
                        Console.WriteLine($"[AssignEmployeeRole] Adding EmployeeRole to DbContext: Email={email}, RoleID={customRole.RoleID}");
                        await _SD_NemoDbContext.EmployeeRoles.AddAsync(employeeRole);
                        Console.WriteLine($"[AssignEmployeeRole] Calling SaveChangesAsync...");
                        var rowsAffected = await _SD_NemoDbContext.SaveChangesAsync();
                        Console.WriteLine($"[AssignEmployeeRole] SaveChangesAsync completed. Rows affected: {rowsAffected}");
                        _logger.LogInformation("AssignEmployeeRole: Created EmployeeRole entry for {Email} with RoleID {RoleID}", email, customRole.RoleID);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[AssignEmployeeRole] EXCEPTION during SaveChangesAsync: {ex.Message}");
                        Console.WriteLine($"[AssignEmployeeRole] Exception type: {ex.GetType().Name}");
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine($"[AssignEmployeeRole] Inner exception: {ex.InnerException.Message}");
                        }
                        _logger.LogError(ex, "AssignEmployeeRole: Failed to create EmployeeRole entry for {Email} with RoleID {RoleID}", email, customRole.RoleID);
                        // Continue to try Identity role assignment even if custom table insert fails
                    }
                }
                else
                {
                    _logger.LogInformation("AssignEmployeeRole: EmployeeRole entry already exists for {Email} with RoleID {RoleID}", email, customRole.RoleID);
                }

                // Step 4: Also assign Identity role (for ASP.NET Identity compatibility)
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    _logger.LogInformation("AssignEmployeeRole: Identity role '{Role}' does not exist, creating it.", role);
                    var createRoleResult = await _roleManager.CreateAsync(new IdentityRole(role));
                    if (!createRoleResult.Succeeded)
                    {
                        _logger.LogWarning("AssignEmployeeRole: Failed to create Identity role '{Role}'. Errors: {Errors}. Continuing anyway.", 
                            role, string.Join(", ", createRoleResult.Errors.Select(e => e.Description)));
                    }
                    else
                    {
                        _logger.LogInformation("AssignEmployeeRole: Identity role '{Role}' created successfully.", role);
                    }
                }

                // Check if user already has the Identity role to avoid duplicate assignment
                var isInRole = await _userManager.IsInRoleAsync(user, role);
                if (!isInRole)
                {
                    var result = await _userManager.AddToRoleAsync(user, role);
                    if (!result.Succeeded)
                    {
                        _logger.LogWarning("AssignEmployeeRole: Failed to assign Identity role '{Role}' to user {Email}. Errors: {Errors}. Custom EmployeeRole was created successfully.", 
                            role, email, string.Join(", ", result.Errors.Select(e => e.Description)));
                        // Return true anyway since custom EmployeeRole was created
                        return true;
                    }
                    _logger.LogInformation("AssignEmployeeRole: Successfully assigned Identity role '{Role}' to user {Email}.", role, email);
                }
                else
                {
                    _logger.LogInformation("AssignEmployeeRole: User {Email} already has Identity role '{Role}'.", email, role);
                }

                _logger.LogInformation("AssignEmployeeRole: Successfully assigned role '{Role}' to user {Email} (both custom and Identity).", role, email);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AssignEmployeeRole: Exception occurred while assigning role '{Role}' to user {Email}.", role, email);
                return false;
            }
        }


    
         public async Task<Employee> GetUserByEmailAsync(string email)
         {
            var result = await _SD_NemoDbContext.Employees.FirstOrDefaultAsync(u => u.Email == email);
            return result;
         }



        public async Task AddUserAsync(Employee employee)
        {
            await _SD_NemoDbContext.Employees.AddAsync(employee);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task UpdateUserAsync(Employee user)
        {
            var existingUser = await _SD_NemoDbContext.Employees
                                  .FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser != null)
            {
                existingUser.FirstName = user.FirstName;
                existingUser.LastName = user.LastName;

                await _SD_NemoDbContext.SaveChangesAsync();
            }
        }




        public async Task<bool> CreateAndMigrateSchema(string schemaName)
        {
            _logger.LogInformation("Starting schema creation and migration for {SchemaName}", schemaName);

            // Validate schema name
            if (string.IsNullOrWhiteSpace(schemaName))
                throw new ArgumentException("Schema name cannot be empty.");

            if (schemaName.Length > 128)
                throw new ArgumentException("Schema name cannot exceed 128 characters.");

            if (!Regex.IsMatch(schemaName, @"^[a-zA-Z][a-zA-Z0-9_]*$"))
                throw new ArgumentException("Schema name must start with a letter and can only contain letters, numbers, and underscores.");

            // Check for SQL Server reserved words
            var reservedWords = new[] { "dbo", "guest", "sys", "information_schema" };
            if (reservedWords.Contains(schemaName.ToLower()))
                throw new ArgumentException($"Schema name '{schemaName}' is a reserved word.");



            var connection = _SD_NemoDbContext.Database.GetDbConnection();
            await connection.OpenAsync();

            using var dbTransaction = await connection.BeginTransactionAsync();
            try
            {
                // Check if schema already exists - use EXISTS for better performance
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = dbTransaction;
                    command.CommandText = "SELECT CASE WHEN EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @p0) THEN 1 ELSE 0 END";
                    var param = command.CreateParameter();
                    param.ParameterName = "@p0";
                    param.Value = schemaName;
                    command.Parameters.Add(param);

                    var schemaExists = Convert.ToInt32(await command.ExecuteScalarAsync());
                    if (schemaExists == 1)
                    {
                        _logger.LogWarning("Schema {SchemaName} already exists. Dropping and recreating.", schemaName);
                        await CleanupSchema(schemaName, connection, dbTransaction);
                    }
                }

                // Create new schema with proper permissions
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = dbTransaction;
                    command.CommandText = $"CREATE SCHEMA [{schemaName}] AUTHORIZATION dbo";
                    await command.ExecuteNonQueryAsync();
                    _logger.LogInformation("Created schema {SchemaName}", schemaName);
                }

                // Grant permissions separately
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = dbTransaction;
                    command.CommandText = $"GRANT SELECT, INSERT, UPDATE, DELETE, ALTER ON SCHEMA::[{schemaName}] TO dbo";
                    await command.ExecuteNonQueryAsync();
                    _logger.LogInformation("Granted permissions on schema {SchemaName}", schemaName);
                }

                // Get all tables from dbo schema
                List<string> tables;
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = dbTransaction;
                    command.CommandText = @"
                        SELECT TABLE_NAME 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_SCHEMA = 'dbo' 
                        AND TABLE_TYPE = 'BASE TABLE'
                        ORDER BY CASE 
                            WHEN TABLE_NAME IN ('Companies', 'CompanyBranches', 'Departments', 'Designations') THEN 1
                            WHEN TABLE_NAME IN ('Employees', 'EmployeeRoles', 'EmployeeBasicDetails') THEN 2
                            ELSE 3
                        END";
                    using var reader = await command.ExecuteReaderAsync();
                    tables = new List<string>();
                    while (await reader.ReadAsync())
                    {
                        tables.Add(reader.GetString(0));
                    }
                }

                //List<string> tables;
                //using (var command = connection.CreateCommand())
                //{
                //    command.Transaction = dbTransaction;
                //    command.CommandText = @"
                //SELECT TABLE_NAME 
                //FROM INFORMATION_SCHEMA.TABLES 
                //WHERE TABLE_SCHEMA = 'dbo' 
                //  AND TABLE_TYPE = 'BASE TABLE'
                //  AND TABLE_NAME IN ('Employees', 'CompanyGroups', 'Companies', 'Currencies', 'CompanyBranches')
                //ORDER BY CASE 
                //    WHEN TABLE_NAME = 'Employees' THEN 1
                //    WHEN TABLE_NAME = 'CompanyGroups' THEN 2
                //    WHEN TABLE_NAME = 'Companies' THEN 3
                //    WHEN TABLE_NAME = 'Currencies' THEN 4
                //    WHEN TABLE_NAME = 'CompanyBranches' THEN 5
                //    ELSE 6
                //END";

                //    using var reader = await command.ExecuteReaderAsync();
                //    tables = new List<string>();
                //    while (await reader.ReadAsync())
                //    {
                //        tables.Add(reader.GetString(0));
                //    }
                //}


                // Create tables in new schema
                foreach (var table in tables)
                {
                    Debug.WriteLine(table);
                    try
                    {
                        _logger.LogInformation("Creating table {TableName} in schema {SchemaName}", table, schemaName);

                        // Get table creation script from dbo schema
                        string createTableScript;
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = $@"
                                SELECT 
                                    CASE 
                                        WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.{table}')) IS NULL 
                                        THEN (
                                            SELECT 'CREATE TABLE [' + @schemaName + '].[' + @tableName + '] (' + 
                                            CHAR(13) + CHAR(10) + 
                                            STUFF((
                                                SELECT CHAR(13) + CHAR(10) + '    ' + QUOTENAME(c.name) + ' ' + 
                                                    CASE WHEN t.name IN ('varchar', 'nvarchar', 'char', 'nchar') 
                                                        THEN t.name + '(' + 
                                                            CASE WHEN c.max_length = -1 THEN 'MAX' 
                                                                ELSE CAST(c.max_length AS VARCHAR) 
                                                            END + ')'
                                                        WHEN t.name IN ('decimal', 'numeric') 
                                                            THEN t.name + '(' + CAST(c.precision AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR) + ')'
                                                        ELSE t.name 
                                                    END + ' ' +
                                                    CASE WHEN c.is_nullable = 1 THEN 'NULL' ELSE 'NOT NULL' END +
                                                    CASE WHEN ROW_NUMBER() OVER (ORDER BY c.column_id) < COUNT(*) OVER () THEN ',' ELSE '' END
                                                FROM sys.columns c
                                                JOIN sys.types t ON c.user_type_id = t.user_type_id
                                                WHERE c.object_id = OBJECT_ID('dbo.' + @tableName)
                                                ORDER BY c.column_id
                                                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 0, '') +
                                            CHAR(13) + CHAR(10) + ')'
                                        )
                                        ELSE OBJECT_DEFINITION(OBJECT_ID('dbo.{table}'))
                                    END";

                            var schemaParam = command.CreateParameter();
                            schemaParam.ParameterName = "@schemaName";
                            schemaParam.Value = schemaName;
                            command.Parameters.Add(schemaParam);

                            var tableParam = command.CreateParameter();
                            tableParam.ParameterName = "@tableName";
                            tableParam.Value = table;
                            command.Parameters.Add(tableParam);

                            var result = await command.ExecuteScalarAsync();
                            createTableScript = result?.ToString();
                        }

                        if (string.IsNullOrEmpty(createTableScript))
                        {
                            _logger.LogWarning("Could not generate creation script for table {TableName}", table);
                            continue;
                        }

                        // Replace schema name in the script
                        createTableScript = createTableScript.Replace("[dbo].", $"[{schemaName}].");
                        createTableScript = createTableScript.Replace("dbo.", $"{schemaName}.");

                        // Log the script for debugging
                        _logger.LogDebug("Generated script for table {TableName}: {Script}", table, createTableScript);

                        // Execute the modified script
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = createTableScript;
                            try
                            {
                                await command.ExecuteNonQueryAsync();
                                _logger.LogInformation("Successfully created table {TableName} in schema {SchemaName}", table, schemaName);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Failed to execute script for table {TableName}. Script: {Script}", table, createTableScript);
                                throw;
                            }
                        }

                        // Migrate primary key and alternate key indexes and constraints


                        await GenerateAndApplyKeyConstraintsAsync(
                            connection,
                            dbTransaction,
                            table,
                            schemaName,
                            _logger);




                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to create table {TableName} in schema {SchemaName}", table, schemaName);
                        await CleanupSchema(schemaName, connection, dbTransaction);
                        throw;
                    }
                }

                // 3) NOW INSERT FOREIGN-KEY CREATION HERE, before you commit


                _logger.LogInformation("Creating foreign key constraints in schema {SchemaName}", schemaName);

                List<string> foreignKeyScripts = new();

                using (var fkCommand = connection.CreateCommand())
                {
                    fkCommand.Transaction = dbTransaction;
                    fkCommand.CommandText = @"
SELECT 
    'ALTER TABLE [' + @NewSchema + '].[' + fkTab.name + '] ADD CONSTRAINT [' + fk.name + '] FOREIGN KEY ([' + col.name + ']) REFERENCES [' + @NewSchema + '].[' + pkTab.name + ']([' + pkCol.name + '])' +
    CASE WHEN fk.delete_referential_action_desc = 'CASCADE' THEN ' ON DELETE CASCADE' ELSE '' END
    AS ForeignKeyScript
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.tables fkTab ON fkTab.object_id = fk.parent_object_id
INNER JOIN sys.columns col ON col.column_id = fkc.parent_column_id AND col.object_id = fkTab.object_id
INNER JOIN sys.tables pkTab ON pkTab.object_id = fkc.referenced_object_id
INNER JOIN sys.columns pkCol ON pkCol.column_id = fkc.referenced_column_id AND pkCol.object_id = pkTab.object_id
INNER JOIN sys.schemas fkSchema ON fkTab.schema_id = fkSchema.schema_id
WHERE fkSchema.name = 'dbo'"; // Use only base schema

                    var schemaParam = fkCommand.CreateParameter();
                    schemaParam.ParameterName = "@NewSchema";
                    schemaParam.Value = schemaName;
                    fkCommand.Parameters.Add(schemaParam);

                    using var reader = await fkCommand.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        foreignKeyScripts.Add(reader.GetString(0));
                    }
                }

                foreach (var fkScript in foreignKeyScripts)
                {
                    _logger.LogDebug("Executing foreign key script: {Script}", fkScript);

                    using (var command = connection.CreateCommand())
                    {
                        command.Transaction = dbTransaction;
                        command.CommandText = fkScript;

                        try
                        {
                            await command.ExecuteNonQueryAsync();
                            _logger.LogInformation("Successfully executed foreign key script.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to apply foreign key constraint. Script: {Script}", fkScript);
                            throw;
                        }
                    }
                }

                // Create views from dbo schema
                _logger.LogInformation("Creating views in schema {SchemaName}", schemaName);

                // Get all views from dbo schema
                List<string> views;
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = dbTransaction;
                    command.CommandText = @"
                        SELECT TABLE_NAME 
                        FROM INFORMATION_SCHEMA.VIEWS 
                        WHERE TABLE_SCHEMA = 'dbo'
                        ORDER BY TABLE_NAME";
                    using var reader = await command.ExecuteReaderAsync();
                    views = new List<string>();
                    while (await reader.ReadAsync())
                    {
                        views.Add(reader.GetString(0));
                    }
                }

                // Create each view in the new schema
                foreach (var viewName in views)
                {
                    try
                    {
                        _logger.LogInformation("Creating view {ViewName} in schema {SchemaName}", viewName, schemaName);

                        // Get view definition from dbo schema
                        string viewDefinition;
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = $@"
                                SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.{viewName}'))";
                            
                            var result = await command.ExecuteScalarAsync();
                            viewDefinition = result?.ToString();
                        }

                        if (string.IsNullOrEmpty(viewDefinition))
                        {
                            _logger.LogWarning("Could not get definition for view {ViewName}", viewName);
                            continue;
                        }

                        // Replace schema references in the view definition
                        // First, replace CREATE VIEW statement to ensure it targets the new schema
                        // Handle: CREATE VIEW dbo.ViewName, CREATE VIEW [dbo].ViewName, CREATE VIEW ViewName
                        viewDefinition = Regex.Replace(viewDefinition, 
                            @"CREATE\s+VIEW\s+(?:\[?dbo\]?\.)?\[?(\w+)\]?", 
                            $"CREATE VIEW [{schemaName}].$1", 
                            RegexOptions.IgnoreCase);
                        
                        // Replace all [dbo]. references with [schemaName]. (for quoted schema references)
                        viewDefinition = viewDefinition.Replace("[dbo].", $"[{schemaName}].");
                        
                        // Replace all dbo. references with schemaName. (for unquoted schema references)
                        // But be careful not to replace "dbo" in other contexts (like in strings or comments)
                        // Use word boundaries to avoid replacing "dbo" in other words
                        viewDefinition = Regex.Replace(viewDefinition, 
                            @"\bdbo\.", 
                            $"{schemaName}.", 
                            RegexOptions.IgnoreCase);

                        // Log the modified script for debugging
                        _logger.LogDebug("Generated script for view {ViewName}: {Script}", viewName, viewDefinition);

                        // Execute the modified script
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = viewDefinition;
                            try
                            {
                                await command.ExecuteNonQueryAsync();
                                _logger.LogInformation("Successfully created view {ViewName} in schema {SchemaName}", viewName, schemaName);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Failed to execute script for view {ViewName}. Script: {Script}", viewName, viewDefinition);
                                throw;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to create view {ViewName} in schema {SchemaName}", viewName, schemaName);
                        // Continue with other views instead of failing completely
                        // await CleanupSchema(schemaName, connection, dbTransaction);
                        // throw;
                    }
                }

                //        _logger.LogInformation("Creating foreign key constraints in schema {SchemaName}", schemaName);

                //        List<string> foreignKeyScripts = new();

                //        using (var fkCommand = connection.CreateCommand())
                //        {
                //            fkCommand.Transaction = dbTransaction;
                //            fkCommand.CommandText = @"
                //SELECT 
                //    'ALTER TABLE [' + @NewSchema + '].[' + fkTab.name + '] ADD CONSTRAINT [' + fk.name + '] FOREIGN KEY ([' + col.name + ']) REFERENCES [' + @NewSchema + '].[' + pkTab.name + ']([' + pkCol.name + '])' 
                //    AS ForeignKeyScript
                //FROM sys.foreign_keys fk
                //INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                //INNER JOIN sys.tables fkTab ON fkTab.object_id = fk.parent_object_id
                //INNER JOIN sys.columns col ON col.column_id = fkc.parent_column_id AND col.object_id = fkTab.object_id
                //INNER JOIN sys.tables pkTab ON pkTab.object_id = fkc.referenced_object_id
                //INNER JOIN sys.columns pkCol ON pkCol.column_id = fkc.referenced_column_id AND pkCol.object_id = pkTab.object_id
                //INNER JOIN sys.schemas fkSchema ON fkTab.schema_id = fkSchema.schema_id
                //WHERE fkSchema.name = 'dbo'";

                //            var schemaParam = fkCommand.CreateParameter();
                //            schemaParam.ParameterName = "@NewSchema";
                //            schemaParam.Value = schemaName;
                //            fkCommand.Parameters.Add(schemaParam);

                //            using var reader = await fkCommand.ExecuteReaderAsync();
                //            while (await reader.ReadAsync())
                //            {
                //                foreignKeyScripts.Add(reader.GetString(0));
                //            }
                //        }

                //        foreach (var fkScript in foreignKeyScripts)
                //        {
                //            _logger.LogDebug("Executing foreign key script: {Script}", fkScript);

                //            using (var command = connection.CreateCommand())
                //            {
                //                command.Transaction = dbTransaction;
                //                command.CommandText = fkScript;

                //                try
                //                {
                //                    await command.ExecuteNonQueryAsync();
                //                    _logger.LogInformation("Successfully executed foreign key script.");
                //                }
                //                catch (Exception ex)
                //                {
                //                    _logger.LogError(ex, "Failed to apply foreign key constraint. Script: {Script}", fkScript);
                //                    throw;
                //                }
                //            }
                //        }



                // Migrate data for specific tables
                var tablesToMigrate = new[] { "Role", "MenuMasters", "MenuRoleMappings" };
                foreach (var table in tablesToMigrate)
                {
                    try
                    {
                        // Get columns from both schemas
                        List<string> sourceColumns;
                        List<string> targetColumns;

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = $@"
                                SELECT COLUMN_NAME 
                                FROM INFORMATION_SCHEMA.COLUMNS 
                                WHERE TABLE_SCHEMA = 'dbo' 
                                AND TABLE_NAME = '{table}'
                                ORDER BY ORDINAL_POSITION";

                            using var reader = await command.ExecuteReaderAsync();
                            sourceColumns = new List<string>();
                            while (await reader.ReadAsync())
                            {
                                sourceColumns.Add(reader.GetString(0));
                            }
                        }

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = $@"
                                SELECT COLUMN_NAME 
                                FROM INFORMATION_SCHEMA.COLUMNS 
                                WHERE TABLE_SCHEMA = '{schemaName}' 
                                AND TABLE_NAME = '{table}'
                                ORDER BY ORDINAL_POSITION";

                            using var reader = await command.ExecuteReaderAsync();
                            targetColumns = new List<string>();
                            while (await reader.ReadAsync())
                            {
                                targetColumns.Add(reader.GetString(0));
                            }
                        }

                        // Find common columns
                        var commonColumns = sourceColumns.Intersect(targetColumns, StringComparer.OrdinalIgnoreCase).ToList();

                        if (!commonColumns.Any())
                        {
                            _logger.LogWarning("No common columns found between source and target tables for {TableName}", table);
                            continue;
                        }

                        // Log column differences
                        var missingColumns = sourceColumns.Except(targetColumns, StringComparer.OrdinalIgnoreCase).ToList();
                        if (missingColumns.Any())
                        {
                            _logger.LogWarning("Columns missing in target table {TableName}: {MissingColumns}",
                                table, string.Join(", ", missingColumns));
                        }

                        var extraColumns = targetColumns.Except(sourceColumns, StringComparer.OrdinalIgnoreCase).ToList();
                        if (extraColumns.Any())
                        {
                            _logger.LogWarning("Extra columns in target table {TableName}: {ExtraColumns}",
                                table, string.Join(", ", extraColumns));
                        }

                        // Create insert script with only common columns
                        var columnList = string.Join(", ", commonColumns.Select(c => $"[{c}]"));
                        var insertScript = $@"
                            INSERT INTO [{schemaName}].[{table}] ({columnList})
                            SELECT {columnList} 
                            FROM [dbo].[{table}]";

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = insertScript;
                            var rowsAffected = await command.ExecuteNonQueryAsync();
                            _logger.LogInformation("Migrated {RowCount} rows for table {TableName}", rowsAffected, table);
                        }

                        // Verify data migration
                        int sourceCount, targetCount;
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = $"SELECT COUNT(*) FROM [dbo].[{table}]";
                            sourceCount = Convert.ToInt32(await command.ExecuteScalarAsync());
                        }

                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = dbTransaction;
                            command.CommandText = $"SELECT COUNT(*) FROM [{schemaName}].[{table}]";
                            targetCount = Convert.ToInt32(await command.ExecuteScalarAsync());
                        }

                        if (sourceCount != targetCount)
                        {
                            _logger.LogWarning("Data migration count mismatch for table {TableName}. Source: {SourceCount}, Target: {TargetCount}",
                                table, sourceCount, targetCount);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to migrate data for table {TableName} to schema {SchemaName}", table, schemaName);
                        await CleanupSchema(schemaName, connection, dbTransaction);
                        throw;
                    }
                }


                await dbTransaction.CommitAsync();
                _logger.LogInformation("Successfully created and migrated schema {SchemaName}", schemaName);
                return true;
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                _logger.LogError(ex, "Failed to create and migrate schema {SchemaName}", schemaName);
                throw new Exception($"Failed to create and migrate schema {schemaName}: {ex.Message}", ex);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }









        private async Task CleanupSchema(string schemaName, System.Data.Common.DbConnection connection, System.Data.Common.DbTransaction transaction)
        {
            try
            {

                var dropConstraintsSql = @"
            SELECT 
                'ALTER TABLE [' + OBJECT_SCHEMA_NAME(parent_object_id) + '].[' + OBJECT_NAME(parent_object_id) + '] DROP CONSTRAINT [' + name + ']' AS DropStatement
            FROM sys.foreign_keys
            WHERE OBJECT_SCHEMA_NAME(parent_object_id) = @SchemaName OR OBJECT_SCHEMA_NAME(referenced_object_id) = @SchemaName";

                var dropStatements = new List<string>();
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = dropConstraintsSql;

                    var schemaParam = command.CreateParameter();
                    schemaParam.ParameterName = "@SchemaName";
                    schemaParam.Value = schemaName;
                    command.Parameters.Add(schemaParam);

                    using var reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        dropStatements.Add(reader.GetString(0));
                    }
                }

                foreach (var stmt in dropStatements)
                {
                    using var dropCommand = connection.CreateCommand();
                    dropCommand.Transaction = transaction;
                    dropCommand.CommandText = stmt;
                    await dropCommand.ExecuteNonQueryAsync();
                }

                // Step 2: Drop all tables in the schema
                var tables = new List<string>();
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = $"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = @SchemaName";

                    var schemaParam = command.CreateParameter();
                    schemaParam.ParameterName = "@SchemaName";
                    schemaParam.Value = schemaName;
                    command.Parameters.Add(schemaParam);

                    using var reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        tables.Add(reader.GetString(0));
                    }
                }

                foreach (var table in tables)
                {
                    using var dropTableCommand = connection.CreateCommand();
                    dropTableCommand.Transaction = transaction;
                    dropTableCommand.CommandText = $"DROP TABLE [{schemaName}].[{table}]";
                    await dropTableCommand.ExecuteNonQueryAsync();
                }

                // Step 3: Drop the schema
                using (var dropSchemaCommand = connection.CreateCommand())
                {
                    dropSchemaCommand.Transaction = transaction;
                    dropSchemaCommand.CommandText = $"DROP SCHEMA [{schemaName}]";
                    await dropSchemaCommand.ExecuteNonQueryAsync();
                }




            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cleanup schema {SchemaName}", schemaName);
                throw;
            }
        }




        public async Task<bool> SynchronizeAllSchemas()
        {
            _logger.LogInformation("Starting synchronization of all schemas");

            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            try
            {
                // Get all schemas except dbo
                var schemas = await _SD_NemoDbContext.Set<string>()
                    .FromSqlRaw("SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME != 'dbo'")
                    .ToListAsync();

                // Get all tables from dbo schema
                var dboTables = await _SD_NemoDbContext.Set<string>()
                    .FromSqlRaw("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'")
                    .ToListAsync();

                foreach (var schema in schemas)
                {
                    _logger.LogInformation("Synchronizing schema: {SchemaName}", schema);

                    // Get existing tables in the schema
                    var existingTables = await _SD_NemoDbContext.Set<string>()
                        .FromSqlRaw($"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = '{schema}'")
                        .ToListAsync();

                    // Create missing tables
                    foreach (var table in dboTables)
                    {
                        try
                        {
                            if (!existingTables.Contains(table))
                            {
                                _logger.LogInformation("Creating missing table {TableName} in schema {SchemaName}", table, schema);

                                // Get table creation script from dbo schema
                                var createTableScript = await _SD_NemoDbContext.Set<string>()
                                    .FromSqlRaw($@"SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.{table}'))")
                                    .FirstOrDefaultAsync();

                                if (createTableScript != null)
                                {
                                    // Replace schema name in the script
                                    createTableScript = createTableScript.Replace("[dbo].", $"[{schema}].");
                                    createTableScript = createTableScript.Replace("dbo.", $"{schema}.");

                                    // Execute the modified script
                                    await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(createTableScript);

                                    // Migrate indexes and constraints
                                    // await MigrateIndexesAndConstraints(schema, table, _SD_NemoDbContext.Database.GetDbConnection(), null);
                                }
                            }
                            else
                            {
                                _logger.LogInformation("Updating structure of table {TableName} in schema {SchemaName}", table, schema);

                                // Compare and update table structure
                                var dboColumns = await _SD_NemoDbContext.Set<string>()
                                    .FromSqlRaw($"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '{table}'")
                                    .ToListAsync();

                                var schemaColumns = await _SD_NemoDbContext.Set<string>()
                                    .FromSqlRaw($"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = '{schema}' AND TABLE_NAME = '{table}'")
                                    .ToListAsync();

                                // Add missing columns
                                foreach (var column in dboColumns)
                                {
                                    if (!schemaColumns.Contains(column))
                                    {
                                        _logger.LogInformation("Adding missing column {ColumnName} to table {TableName} in schema {SchemaName}",
                                            column, table, schema);

                                        var columnDefinition = await _SD_NemoDbContext.Set<string>()
                                            .FromSqlRaw($@"SELECT 
                                                'ALTER TABLE [{schema}].[{table}] ADD ' + 
                                                QUOTENAME(COLUMN_NAME) + ' ' + 
                                                DATA_TYPE + 
                                                CASE 
                                                    WHEN CHARACTER_MAXIMUM_LENGTH IS NOT NULL 
                                                    THEN '(' + CAST(CHARACTER_MAXIMUM_LENGTH AS VARCHAR) + ')' 
                                                    ELSE '' 
                                                END + 
                                                CASE WHEN IS_NULLABLE = 'NO' THEN ' NOT NULL' ELSE ' NULL' END
                                            FROM INFORMATION_SCHEMA.COLUMNS 
                                            WHERE TABLE_SCHEMA = 'dbo' 
                                            AND TABLE_NAME = '{table}' 
                                            AND COLUMN_NAME = '{column}'")
                                            .FirstOrDefaultAsync();

                                        if (columnDefinition != null)
                                        {
                                            await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(columnDefinition);
                                        }
                                    }
                                }

                                // Update indexes and constraints
                                // await MigrateIndexesAndConstraints(schema, table, _SD_NemoDbContext.Database.GetDbConnection(), null);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to synchronize table {TableName} in schema {SchemaName}", table, schema);
                            throw;
                        }
                    }
                }

                await transaction.CommitAsync();
                _logger.LogInformation("Successfully synchronized all schemas");
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Failed to synchronize schemas");
                throw new Exception("Failed to synchronize schemas", ex);
            }
        }


        public async Task<(string Email, string FirstName, string TenantSchema)?> GetEmployeeSchemaAsync(string employeeId)
        {
            var employee = await _SD_NemoDbContext.Employees
                .Where(e => e.Id == employeeId)
                .Select(e => new { e.Email, e.FirstName, e.TenantSchema })
                .FirstOrDefaultAsync();

            if (employee == null)
                return null;

            return (employee.Email, employee.FirstName, employee.TenantSchema);
        }



        public async Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });

            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            try
            {
                var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                var updatedUser = await _userManager.FindByEmailAsync(email);
                if (updatedUser == null)
                {
                    await transaction.RollbackAsync();
                    return IdentityResult.Failed(new IdentityError { Description = "User not found after reset." });
                }

                var sql = @"
            UPDATE [dbo].[Employees]
            SET PasswordHash = @p0,
                SecurityStamp = @p1,
                ConcurrencyStamp = @p2
            WHERE Email = @p3";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    updatedUser.PasswordHash,
                    updatedUser.SecurityStamp,
                    updatedUser.ConcurrencyStamp,
                    updatedUser.Email
                );

                // Sync to Tenant Schema
                if (!string.IsNullOrEmpty(updatedUser.TenantSchema) && updatedUser.TenantSchema.ToLower() != "dbo")
                {
                    var tenantSql = $@"
                UPDATE [{updatedUser.TenantSchema}].[Employees]
                SET PasswordHash = @p0,
                    SecurityStamp = @p1,
                    ConcurrencyStamp = @p2
                WHERE Email = @p3";

                    await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(tenantSql,
                        updatedUser.PasswordHash,
                        updatedUser.SecurityStamp,
                        updatedUser.ConcurrencyStamp,
                        updatedUser.Email
                    );
                }

                await transaction.CommitAsync();
                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "PasswordResetFailed",
                    Description = $"Failed to update dbo.Employees: {ex.Message}"
                });
            }
        }

        public async Task<Guid?> GetEmployeeIdFromTempBatchByEmailAsync(string email, Guid? employeeId = null)
        {
            // Optimization: If employeeId is known, try to find the batch by ID first (Indexed/Fast)
            if (employeeId.HasValue && employeeId != Guid.Empty)
            {
                var tempBatchById = await _SD_NemoDbContext.EmployeeTempBatches
                    .OrderByDescending(x => x.SubmittedDate)
                    .FirstOrDefaultAsync(x => x.EmployeeId == employeeId);

                if (tempBatchById != null)
                {
                    return employeeId; 
                }
            }

            // Fallback: Search by Email inside JSON (Non-Indexed/Slow)
            var tempBatch = await _SD_NemoDbContext.EmployeeTempBatches
                .OrderByDescending(x => x.SubmittedDate)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => EF.Functions.Like(x.SubmittedDataJson, $"%{email}%"));

            if (tempBatch == null)
                return null;

            try
            {
                using var jsonDoc = JsonDocument.Parse(tempBatch.SubmittedDataJson);

                if (jsonDoc.RootElement.TryGetProperty("BasicDetail", out var basicDetail))
                {
                    var empIdStr = basicDetail.GetProperty("EmployeeId").GetString();
                    if (!string.IsNullOrEmpty(empIdStr) && Guid.TryParse(empIdStr, out var empId))
                    {
                        return empId;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return null;
        }

        


        public async Task InsertOnboardingStatusAsync(string email, DateTime? invitationDate = null)
        {
            var onboardingStatus = new OnBoardstatus
            {
                Email = email,
                Status = "Pending",
                InvitationDate = invitationDate ?? DateTime.UtcNow
            };

            await _SD_NemoDbContext.OnBoardstatuses.AddAsync(onboardingStatus);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task<List<OnBoardstatus>> Getbustatus(string status)
        {
            var records = await _SD_NemoDbContext.OnBoardstatuses
                                     .Where(x => x.Status.ToLower() == status.ToLower())
                                     .ToListAsync();
            return records;
        }


        public async Task<List<OnBoardStatusDto>> GetBusStatuswithName(string status)
        {
            var onboardRecords = await _SD_NemoDbContext.OnBoardstatuses
                .Where(x => x.Status.ToLower() == status.ToLower())
                .ToListAsync();

            var result = new List<OnBoardStatusDto>();

            foreach (var record in onboardRecords)
            {
                string fullName = string.Empty;

                var tempBatches = await _SD_NemoDbContext.EmployeeTempBatches
                    .OrderByDescending(e => e.SubmittedDate)
                    .ToListAsync();

                var matchedBatch = tempBatches.FirstOrDefault(e =>
                {
                    var json = JObject.Parse(e.SubmittedDataJson);
                    var email = json["contactDetails"]?["Email"]?.ToString();
                    return email != null && email.Equals(record.Email, StringComparison.OrdinalIgnoreCase);
                });

                if (matchedBatch != null)
                {
                    var json = JObject.Parse(matchedBatch.SubmittedDataJson);

                    var firstName = json["BasicDetail"]?["EmployeeFirstName"]?.ToString() ?? "";
                    var middleName = json["BasicDetail"]?["EmployeeMiddleName"]?.ToString() ?? "";
                    var lastName = json["BasicDetail"]?["EmployeeLastName"]?.ToString() ?? "";

                    fullName = $"{firstName} {middleName} {lastName}".Replace("  ", " ").Trim();
                }

                result.Add(new OnBoardStatusDto
                {
                    BoardId = record.BoardId,
                    Email = record.Email,
                    Status = record.Status,
                    Name = string.IsNullOrEmpty(fullName) ? "Not Found" : fullName,
                    InvitationDate = record.InvitationDate
                });
            }

            return result;
        }


        public async Task<List<OnBoardStatusDto>> GetBusStatusemail(string status)
        {
            var onboardRecords = await _SD_NemoDbContext.OnBoardstatuses
                .Where(x => x.Status.ToLower() == status.ToLower())
                .ToListAsync();

            var result = new List<OnBoardStatusDto>();

            foreach (var record in onboardRecords)
            {
                string fullName = "Not Found";

                var employee = await _SD_NemoDbContext.Employees
                    .FirstOrDefaultAsync(e => e.Email.ToLower() == record.Email.ToLower());

                if (employee != null)
                {
                    fullName = $"{employee.FirstName} {employee.LastName}".Trim();
                }

                result.Add(new OnBoardStatusDto
                {
                    BoardId = record.BoardId,
                    Email = record.Email,
                    Status = record.Status,
                    Name = fullName,
                    InvitationDate = record.InvitationDate
                });
            }

            return result;
        }




        private async Task GenerateAndApplyKeyConstraintsAsync(
    DbConnection connection,
    DbTransaction dbTransaction,
    string table,
    string schemaName,
    ILogger _logger)
        {
            var constraintScripts = new List<string>();

            // Common logic for PK and AK constraints
            var constraintQuery = @"
    SELECT 
        'ALTER TABLE [' + @SchemaName + '].[' + t.name + '] ADD CONSTRAINT [' + i.name + ']' +
        CASE 
            WHEN i.is_primary_key = 1 THEN ' PRIMARY KEY'
            WHEN i.is_unique = 1 THEN ' UNIQUE'
            ELSE ''
        END +
        CASE i.type
            WHEN 1 THEN ' CLUSTERED'
            WHEN 2 THEN ' NONCLUSTERED'
            ELSE ''
        END +
        ' (' +
        STUFF((
            SELECT ', [' + c.name + ']'
            FROM sys.index_columns ic
            INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
            WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
            ORDER BY ic.key_ordinal
            FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') +
        ');' AS ConstraintScript
    FROM sys.tables t
    INNER JOIN sys.schemas s ON t.schema_id = s.schema_id
    INNER JOIN sys.indexes i ON t.object_id = i.object_id
    WHERE 
        (i.is_primary_key = 1 OR i.is_unique = 1)
        AND s.name = 'dbo'
        AND t.name = @TableName;";

            using (var cmd = connection.CreateCommand())
            {
                cmd.Transaction = dbTransaction;
                cmd.CommandText = constraintQuery;

                var schemaParam = cmd.CreateParameter();
                schemaParam.ParameterName = "@SchemaName";
                schemaParam.Value = schemaName;
                cmd.Parameters.Add(schemaParam);

                var tableParam = cmd.CreateParameter();
                tableParam.ParameterName = "@TableName";
                tableParam.Value = table;
                cmd.Parameters.Add(tableParam);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    constraintScripts.Add(reader.GetString(0));
                }
            }

            if (constraintScripts.Count == 0)
            {
                _logger.LogWarning("No PK or AK scripts found for table {TableName}", table);
                return;
            }

            foreach (var script in constraintScripts)
            {
                _logger.LogDebug("Executing constraint script for {TableName}: {Script}", table, script);
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = dbTransaction;
                    command.CommandText = script;
                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        _logger.LogInformation("Constraint applied for table {TableName}", table);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to apply constraint for table {TableName}. Script: {Script}", table, script);
                        throw;
                    }
                }
            }
        }


        //Group Tenant ...........................x..............................x...............................x..............................x.......................................x
        public async Task<GroupTenantMapping> CreateGroupTenant(GroupTenantMapping groupTenantMapping)
        {
            var result = await _SD_NemoDbContext.AddAsync(groupTenantMapping);
            _SD_NemoDbContext.SaveChanges();
            return groupTenantMapping;
        }



        public List<GroupTenantMapping> GroupTenantList(string email)
        {
            return _SD_NemoDbContext.GroupTenantMappings
                .Where(gt => gt.Email == email)
                .AsNoTracking()
                .ToList();
        }

        public async Task<GroupTenantMapping> GroupTenantById(Guid GroupTenantMappingId)
        {

            var shiftMaster = await _SD_NemoDbContext.GroupTenantMappings.FindAsync(GroupTenantMappingId);

            return shiftMaster;

        }





        public async Task<GroupTenantMapping> GroupTenantUpdate(GroupTenantMapping GroupTenantMapping)
        {
            _SD_NemoDbContext.Entry(GroupTenantMapping).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return GroupTenantMapping;
        }

        public async Task<bool> DeleteGroupTenant(Guid GroupTenantMappingId)
        {
            var shift = await _SD_NemoDbContext.GroupTenantMappings.FirstOrDefaultAsync(x => x.GroupTenantMappingId == GroupTenantMappingId);
            var result = _SD_NemoDbContext.GroupTenantMappings.Remove(shift);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        public async Task<IdentityResult> GroupTenantRegister(Employee tblEmployee, string password, string schemaName)
        {
            // Validate schema name
            if (string.IsNullOrWhiteSpace(schemaName))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = "Schema name cannot be empty."
                });

            if (schemaName.Length > 128)
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = "Schema name cannot exceed 128 characters."
                });

            if (!Regex.IsMatch(schemaName, @"^[a-zA-Z][a-zA-Z0-9_]*$"))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = "Schema name must start with a letter and can only contain letters, numbers, and underscores."
                });

            // Check for SQL Server reserved words
            var reservedWords = new[] { "dbo", "guest", "sys", "information_schema" };
            if (reservedWords.Contains(schemaName.ToLower()))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidSchemaName",
                    Description = $"Schema name '{schemaName}' is a reserved word."
                });

            // Add prefix to avoid conflicts
            //schemaName = $"tenant_{schemaName}";

            // Check if schema already exists - this is much faster than creating it
            // Performance optimization: Skip expensive schema creation if schema already exists
            bool schemaExists = false;
            var connection = _SD_NemoDbContext.Database.GetDbConnection();
            var wasOpen = connection.State == System.Data.ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync();
            }

            try
            {
                using (var command = connection.CreateCommand())
                {
                    // Use EXISTS for better performance - stops at first match
                    command.CommandText = "SELECT CASE WHEN EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @p0) THEN 1 ELSE 0 END";
                    var param = command.CreateParameter();
                    param.ParameterName = "@p0";
                    param.Value = schemaName;
                    command.Parameters.Add(param);

                    var exists = Convert.ToInt32(await command.ExecuteScalarAsync());
                    schemaExists = exists == 1;
                }
            }
            finally
            {
                if (!wasOpen)
                {
                    await connection.CloseAsync();
                }
            }

            // Only create the schema if it doesn't exist - this is the performance optimization
            if (!schemaExists)
            {
                try
                {
                    await CreateAndMigrateSchema(schemaName);
                    await CopyEfMigrationHistoryAsync(schemaName);
                    var seeder = new TenantSchemaSeeder(_SD_NemoDbContext);
                    await seeder.SeedTenantSchemaAsync(schemaName);
                }
                catch (Exception ex)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Code = "SchemaCreationFailed",
                        Description = $"Failed to create schema: {ex.Message}"
                    });
                }
            }

            // Then, register the user in a separate transaction
            using var transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            try
            {
                var result = await _userManager.CreateAsync(tblEmployee, password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                // Step 1: Insert into dbo.Employees table
                string dboSchemaName = "dbo";
                var dboTableName = $"[{dboSchemaName}].[Employees]";

                var dboSql = $@"
            INSERT INTO {dboTableName} 
                (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
                 PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
                 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema, GroupTenant)
            VALUES 
                (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
                 @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(dboSql,
                    tblEmployee.Id,
                    tblEmployee.FirstName,
                    tblEmployee.LastName,
                    tblEmployee.UserName,
                    tblEmployee.NormalizedUserName,
                    tblEmployee.Email,
                    tblEmployee.NormalizedEmail,
                    tblEmployee.EmailConfirmed,
                    tblEmployee.PasswordHash,
                    tblEmployee.SecurityStamp,
                    tblEmployee.ConcurrencyStamp,
                    tblEmployee.PhoneNumber,
                    tblEmployee.PhoneNumberConfirmed,
                    tblEmployee.TwoFactorEnabled,
                    tblEmployee.LockoutEnd,
                    tblEmployee.LockoutEnabled,
                    tblEmployee.AccessFailedCount,
                    tblEmployee.TenantSchema,
                    tblEmployee.GroupTenant
                );

                // Step 2: Insert into tenant schema's Employees table
                var tableName = $"[{schemaName}].[Employees]";

                var sql = $@"
            INSERT INTO {tableName} 
                (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, 
                 PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, 
                 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema,GroupTenant)
            VALUES 
                (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, 
                 @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18)";

                await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                    tblEmployee.Id,
                    tblEmployee.FirstName,
                    tblEmployee.LastName,
                    tblEmployee.UserName,
                    tblEmployee.NormalizedUserName,
                    tblEmployee.Email,
                    tblEmployee.NormalizedEmail,
                    tblEmployee.EmailConfirmed,
                    tblEmployee.PasswordHash,
                    tblEmployee.SecurityStamp,
                    tblEmployee.ConcurrencyStamp,
                    tblEmployee.PhoneNumber,
                    tblEmployee.PhoneNumberConfirmed,
                    tblEmployee.TwoFactorEnabled,
                    tblEmployee.LockoutEnd,
                    tblEmployee.LockoutEnabled,
                    tblEmployee.AccessFailedCount,
                    tblEmployee.TenantSchema,
                    tblEmployee.GroupTenant
                );

                await transaction.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserRegistrationFailed",
                    Description = $"Failed to register user: {ex.Message}"
                });
            }
        }


        public async Task<(bool IsUpdated, string Message)> UpdateTenantSchemaAsync(string emailID, string tenantSchema, string companyName)
        {
            try
            {
                // Step 1: Fetch employee directly from dbo schema
                var employeeQuery = "SELECT * FROM [dbo].[Employees] WHERE Email = @Email";
                var emailParam = new SqlParameter("@Email", emailID);

                var employee = await _SD_NemoDbContext.Employees
                    .FromSqlRaw(employeeQuery, emailParam)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (employee == null)
                    return (false, $"Employee with email '{emailID}' not found in dbo schema.");

                // Step 2: Check if the company exists in dbo schema (Companies table is in dbo schema)
                // Use direct SQL connection to bypass DbContext schema configuration
                var connection = _SD_NemoDbContext.Database.GetDbConnection();
                await connection.OpenAsync();
                
                try
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = @"
                        SELECT COUNT(*) 
                        FROM [dbo].[Companies] 
            WHERE CompanyName = @CompanyName";

                    var companyParam = command.CreateParameter();
                    companyParam.ParameterName = "@CompanyName";
                    companyParam.Value = companyName;
                    command.Parameters.Add(companyParam);
                    
                    var companyCount = Convert.ToInt32(await command.ExecuteScalarAsync());

                    if (companyCount == 0)
                        return (false, $"The specified company '{companyName}' does not exist in dbo schema.");
                }
                finally
                {
                    await connection.CloseAsync();
                }

                // Step 3: Update GroupTenant directly in dbo.Employees using SQL query
                string updateQuery = @"
            UPDATE [dbo].[Employees]
            SET GroupTenant = @GroupTenant
            WHERE Email = @Email";

                var groupTenantParam = new SqlParameter("@GroupTenant", tenantSchema);

                int rowsAffected = await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(
                    updateQuery,
                    groupTenantParam,
                    emailParam
                );

                if (rowsAffected == 0)
                    return (false, "Update failed. No rows were affected.");

                // Step 4: Return success message
                return (true, "You successfully took control.");
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred while updating tenant: {ex.Message}");
            }
        }




        public async Task<(bool IsRemoved, string Message)> RemoveTenantSchemaAsync(string emailID)
        {
            try
            {
                // Step 1: Fetch employee directly from dbo schema using raw SQL (same as UpdateTenantSchemaAsync)
                var employeeQuery = "SELECT * FROM [dbo].[Employees] WHERE Email = @Email";
                var emailParam = new SqlParameter("@Email", emailID);

                var employee = await _SD_NemoDbContext.Employees
                    .FromSqlRaw(employeeQuery, emailParam)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (employee == null)
                    return (false, $"Employee with email '{emailID}' not found in dbo schema.");

                // Step 2: Update GroupTenant to NULL directly in dbo.Employees using SQL query (same pattern as UpdateTenantSchemaAsync)
                string updateQuery = @"
            UPDATE [dbo].[Employees]
            SET GroupTenant = NULL
            WHERE Email = @Email";

                int rowsAffected = await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(
                    updateQuery,
                    emailParam
                );

                if (rowsAffected == 0)
                    return (false, "Remove failed. No rows were affected.");

                // Step 3: Return success message
                return (true, "Tenant control removed successfully.");
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred while removing tenant control: {ex.Message}");
            }
        }

      
        public async Task<List<Employee>> GetEmployeesGroupedByTenantAsync()
        {
            var sql = "SELECT * FROM [dbo].[Employees]";
            return await _SD_NemoDbContext.Employees
                .FromSqlRaw(sql)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> GetEmployeeCountBySchemaAsync(string schema)
        {
            return await _SD_NemoDbContext.EmployeeBasicDetails
                .FromSqlRaw($"SELECT * FROM [{schema}].[EmployeeBasicDetailes]")
                .CountAsync();
        }
       

        public async Task<(string PayStatus, string? PayRunDate)> GetPayStatusBySchemaAsync(string schema)
        {
            try
            {
                // --- Step 1: Calculate last month and year ---
                var lastMonthDate = DateTime.UtcNow.AddMonths(-1);
                string lastMonthName = lastMonthDate.ToString("MMMM"); // e.g. "March"
                string lastYearString = lastMonthDate.Year.ToString(); // e.g. "2025"

                // --- Step 2: Check EmployeeAttendance for last month/year (strings) ---
                var attendance = await _SD_NemoDbContext.EmployeeAttendances
                    .FromSqlRaw(
                        $"SELECT * FROM [{schema}].[EmployeeAttendances] WHERE AttendanceMonth = @p0 AND AttendanceYear = @p1",
                        lastMonthName, lastYearString)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                // --- Step 3: Check SalaryFreezings for last month (datetime column) ---
                // Compare SalaryMonthAndYear to last month (any date within that month)
                var freeze = await _SD_NemoDbContext.SalaryFreezings
                    .FromSqlRaw(
                        $"SELECT * FROM [{schema}].[SalaryFreezings] WHERE MONTH(SalaryMonthAndYear) = @p0 AND YEAR(SalaryMonthAndYear) = @p1",
                        lastMonthDate.Month, lastMonthDate.Year)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                // --- Step 4: Return proper status based on data presence ---
                if (attendance == null && freeze == null)
                    return ("Pending", null);

                if (attendance != null && freeze == null)
                    return ("InProgress", null);

                return ("Completed", freeze?.PayRunDate?.ToString("yyyy-MM-dd"));
            }
            catch (Exception ex)
            {
                // --- Step 5: Fail-safe fallback if schema/table missing ---
                // Do NOT throw — just mark as Pending
                return ("Pending", null);
            }
        }

        public async Task<Employee?> GetEmployeeByEmailAsync(string email)
        {
            const string sql = "SELECT * FROM [dbo].[Employees] WHERE Email = @Email";
            var emailParam = new SqlParameter("@Email", email);

            return await _SD_NemoDbContext.Employees
                .FromSqlRaw(sql, emailParam)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }
        public async Task<Company?> GetCompanyDetailsBySchemaAsync(string schema)
        {
            return await _SD_NemoDbContext.Companies
                .FromSqlRaw($"SELECT * FROM [{schema}].[Companies]")
                .FirstOrDefaultAsync();
        }


        public async Task<List<(string Email, bool HasStarted, string EmployeeId, string TenantSchema, string FirstName)>> GetPendingOnboardingProgressAsync()
        {
            var result = await (from obs in _SD_NemoDbContext.OnBoardstatuses
                                where obs.Status == "Pending"
                                join emp in _SD_NemoDbContext.Employees on obs.Email equals emp.Email into empGroup
                                from emp in empGroup.DefaultIfEmpty()
                                let hasBatch = _SD_NemoDbContext.EmployeeTempBatches.Any(b => b.EmployeeId.ToString() == emp.Id)
                                select new {
                                    obs.Email,
                                    HasStarted = hasBatch,
                                    EmployeeId = emp != null ? emp.Id : null,
                                    TenantSchema = emp != null ? emp.TenantSchema : null,
                                    FirstName = emp != null ? emp.FirstName : null
                                })
                                .ToListAsync();

            return result.Select(x => (x.Email, x.HasStarted, x.EmployeeId, x.TenantSchema, x.FirstName)).ToList();
        }
    }
}