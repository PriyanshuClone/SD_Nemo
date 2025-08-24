using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SD.Nemo.BAL;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Mapper;
using SD.Nemo.BAL.Service;
using SD.Nemo.BAL.Utilities;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD.Nemo.WebAPI.Centralization;
using SD.Nemo.WebAPI.Filters;
using SD.Nemo.WebAPI.Middlewares;
using Serilog;
using ServiceStack;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;
//using Hangfire;
//using Hangfire.SqlServer;


namespace SD.Nemo.WebAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("SD_Nemo_DB_Connection") ?? throw new InvalidOperationException("Connection string 'SD_Nemo_DB_Connection' not found.");
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ITenantProvider, TenantProvider>();
            builder.Services.AddScoped<IUserProvider, UserProvider>();


            builder.Services.AddDbContextFactory<SD_NemoDbContext>((serviceProvider, options) =>
            {
                options.UseSqlServer(connectionString);
                options.ReplaceService<IModelCacheKeyFactory, CustomModelCacheKeyFactory>(); // Register custom cache key factory
            });

            // Use factory-based DbContext creation
            builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();

            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("ApiSetting:JwtOptions"));

            builder.Services.AddIdentity<Employee, IdentityRole>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<SD_NemoDbContext>().AddDefaultTokenProviders();

            // Adding Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })// Adding Jwt Bearer
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration.GetSection("ApiSetting:JwtOptions:Audience").Value,
                    ValidIssuer = builder.Configuration.GetSection("ApiSetting:JwtOptions:Issuer").Value,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration.GetSection("ApiSetting:JwtOptions:Secret").Value))

                };
            });

            // Add services to the container.
            // Auto Mapper Configurations
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            builder.Services.AddResponseCaching();

            IMapper mapper = mappingConfig.CreateMapper();

            builder.Services.AddSingleton(mapper);

            builder.Services.AddScoped<IRoles_BL, Roles_BL>();

            builder.Services.AddScoped<IRoles_DL, Roles_DL>();

            builder.Services.AddScoped<IAccountService_BL, AccountService_BL>();

            builder.Services.AddScoped<IAccountService_DL, AccountService_DL>();

            builder.Services.AddScoped<ICompanyGroup_BL, CompanyGroup_BL>();

            builder.Services.AddScoped<ICompanyGroup_DL, CompanyGroup_DL>();


            builder.Services.AddScoped<ICompanyService_BL, CompanyService_BL>();

            builder.Services.AddScoped<ICompanyService_DL, CompanyService_DL>();

            builder.Services.AddScoped<ICompanyBranchService_BL, CompanyBranchService_BL>();

            builder.Services.AddScoped<ICompanyBranchService_DL, CompanyBranchService_DL>();


            builder.Services.AddScoped<IEmployeeCommon_BL, EmployeeCommon_BL>();

            builder.Services.AddScoped<IEmployeeService_BL, EmployeeService_BL>();

            builder.Services.AddScoped<IEmployeeService_DL, EmployeeService_DL>();


            builder.Services.AddScoped<IAddressDetail_BL, AddressDetail_BL>();

            builder.Services.AddScoped<IAddressDetail_DL, AddressDetail_DL>();


            builder.Services.AddScoped<IDesignation_BL, Designation_BL>();

            builder.Services.AddScoped<IDesignation_DL, Designation_DL>();


            builder.Services.AddScoped<ICompanyStatutoryIdentity_BL, CompanyStatutoryIdentity_BL>();

            builder.Services.AddScoped<ICompanyStatutoryIdentity_DL, CompanyStatutoryIdentity_DL>();

            builder.Services.AddScoped<IEmployeeAttendance_BL, EmployeeAttendance_BL>();

            builder.Services.AddScoped<IEmployeeAttendance_DL, EmployeeAttendance_DL>();

            builder.Services.AddScoped<ILeaves_BL, Leaves_BL>();

            builder.Services.AddScoped<ILeaves_DL, Leaves_DL>();


            builder.Services.AddScoped<IReimbursements_BL, Reimbursements_BL>();

            builder.Services.AddScoped<IReimbursements_DL, Reimbursements_DL>();

            builder.Services.AddScoped<IPerquisites_BL, Perquisites_BL>();

            builder.Services.AddScoped<IPerquisites_DL, Perquisites_DL>();

            builder.Services.AddScoped<I_IncomeTax_BL, IncomeTax_BL>();

            builder.Services.AddScoped<I_IncomeTax_DL, IncomeTax_DL>();

            builder.Services.AddScoped<IPayRoll_BL, PayRoll_BL>();

            builder.Services.AddScoped<IPayRoll_DL, PayRoll_DL>();

            builder.Services.AddScoped<IPayRollNew_BL, PayRollNew_BL>();
            builder.Services.AddScoped<IPayHead_DL, PayHead_DL>();
            builder.Services.AddScoped<IPayHeadDetail_DL, PayHeadDetail_DL>();
            builder.Services.AddScoped<IPayHeadCalculation_DL, PayHeadCalculation_DL>();


            builder.Services.AddScoped<IPayHeadGroup_DL, PayHeadGroup_DL>();
            builder.Services.AddScoped<IPayHeadGroupMapping_DL, PayHeadGroupMapping_DL>();


            builder.Services.AddScoped<IItPreviousEmployment_BL, ItPreviousEmployment_BL>();

            builder.Services.AddScoped<IItPreviousEmployment_DL, ItPreviousEmployment_DL>();

            builder.Services.AddScoped<IUtilityFinancialYear_BL, UtilityFinancialYear_BL>();

            builder.Services.AddScoped<IUtilityFinancialYear_DL, UtilityFinancialYear_DL>();

            builder.Services.AddScoped<ICompanyTaxDeductor_BL, CompanyTaxDeductor_BL>();

            builder.Services.AddScoped<ICompanyTaxDeductor_DL, CompanyTaxDeductor_DL>();

            builder.Services.AddScoped<IEmployeeNomineeCommon_BL, EmployeeNomineeCommon_BL>();
            builder.Services.AddScoped<IEmployeeNominee_DL, EmployeeNominee_DL>();

            builder.Services.AddScoped<IEmployeeNomineeType_DL, EmployeeNomineeType_DL>();

            builder.Services.AddScoped<IEsirule_BL, Esirule_BL>();

            builder.Services.AddScoped<IEsirule_DL, Esirule_DL>();


            builder.Services.AddScoped<IPfrule_BL, Pfrule_BL>();

            builder.Services.AddScoped<IPfrule_DL, Pfrule_DL>();

            builder.Services.AddScoped<ILoan_BL, Loan_BL>();

            builder.Services.AddScoped<ILoan_DL, Loan_DL>();

            builder.Services.AddScoped<IDepartment_BL, Department_BL>();

            builder.Services.AddScoped<IDepartment_DL, Department_DL>();
            builder.Services.AddScoped<IItInvestment_BL, ItInvestment_BL>();

            builder.Services.AddScoped<IItInvestment_DL, ItInvestment_DL>();

            builder.Services.AddScoped<ILabourWelfare_BL, LabourWelfare_BL>();

            builder.Services.AddScoped<ILabourWelfare_DL, LabourWelfare_DL>();
            builder.Services.AddScoped<IEmployeevpfandpfDetail_BL, EmployeevpfandpfDetail_BL>();

            builder.Services.AddScoped<IEmployeevpfandpfDetail_DL, EmployeevpfandpfDetail_DL>();

            builder.Services.AddScoped<ITax_BL, Tax_BL>();

            builder.Services.AddScoped<ITax_DL, Tax_DL>();

            builder.Services.AddScoped<IJwtUtils, JwtUtils_old>();
            builder.Services.AddScoped<IEmployeeGratuity_BL, EmployeeGratuity_BL>();

            builder.Services.AddScoped<IEmployeeGratuity_DL, EmployeeGratuity_DL>();

            builder.Services.AddScoped<ILocationType_BL, LocationType_BL>();

            builder.Services.AddScoped<ILocationType_DL, LocationType_DL>();

            builder.Services.AddScoped<ILocation_BL, Location_BL>();

            builder.Services.AddScoped<ILocation_DL, Location_DL>();

            builder.Services.AddScoped<IMinimumWages_BL, MinimumWages_BL>();

            builder.Services.AddScoped<IMinimumWages_DL, MinimumWages_DL>();

            builder.Services.AddScoped<ICurrency_BL, Currency_BL>();

            builder.Services.AddScoped<ICurrency_DL, Currency_DL>();

            builder.Services.AddScoped<ICustomFormula_BL, CustomFormula_BL>();

            builder.Services.AddScoped<ICustomFormula_DL, CustomFormula_DL>();
            builder.Services.AddScoped<ISalary_BL, Salary_BL>();

            builder.Services.AddScoped<ISalary_DL, Salary_DL>();

            builder.Services.AddScoped<IReport_BL, Report_BL>();

            builder.Services.AddScoped<IReport_DL, Report_DL>();
            builder.Services.AddScoped<IMenu_BL, Menu_BL>();
            builder.Services.AddScoped<IMenu_DL, Menu_DL>();


            builder.Services.AddScoped<IAttendenceSource_BL, AttendenceSource_BL>();
            builder.Services.AddScoped<IAttendenceSource_DL, AttendenceSource_DL>();


            builder.Services.AddScoped<IBonusRule_BL, BonusRule_BL>();
            builder.Services.AddScoped<IBonusRule_DL, BonusRule_DL>();

            builder.Services.AddScoped<IBonus_BL, Bonus_BL>();
            builder.Services.AddScoped<IBonus_DL, Bonus_DL>();
            builder.Services.AddScoped<IBankMaster_BL, BankMaster_BL>();
            builder.Services.AddScoped<IBankMaster_DL, BankMaster_DL>();

            builder.Services.AddScoped<ICompanySettingDAL, CompanySettingDAL>();
            builder.Services.AddScoped<ICompanySettingsBAL, CompanySettingsBAL>();

            builder.Services.AddScoped<IEmployeeSelfService_DL, EmployeeSelfService_DL>();
            builder.Services.AddScoped<IEmployeeSelfservice_BL, EmpployeeSelfService_BL>();
            builder.Services.AddScoped<IArrear_BL, Arrear_BL>();
            builder.Services.AddScoped<IArrear_DL, Arrear_DL>();

            builder.Services.AddScoped<IShift_BL, Shift_BL>();
            builder.Services.AddScoped<IShift_DL, Shift_DL>();



            builder.Services.AddScoped<IAttendanceSyncService, AttendanceSyncService>();
            builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

            builder.Services.AddHttpClient();

            builder.Services.AddScoped<IAttendanceSyncService, AttendanceSyncService>();
           // builder.Services.AddScoped<SalaryBiometricScheduler>();ApplyMigrationsToAllTenantsAsync
            //builder.Services.AddHangfire(config =>
            //{
            //    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("SD_Nemo_DB_Connection"));
            //});
            //builder.Services.AddHangfireServer();
            builder.Services.AddHttpClient();
            builder.Services.AddMemoryCache();
            builder.Services.AddScoped<IOtpService_BL, OtpService_BL>();


            //TemPrarry code 

            //builder.Services.AddHttpClient("CosecClient", client =>
            //{
            //    client.BaseAddress = new Uri("https://your-cosec-api-url.com/");
            //    client.DefaultRequestHeaders.Add("Authorization", "Bearer YOUR_TOKEN");
            //});


            //builder.Services.AddHttpClient("CosecClient", client =>
            //{
            //    client.BaseAddress = new Uri("http://matrixserver/");
            //    client.DefaultRequestHeaders.Accept.Clear();
            //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));
            //});


            //start code custom validation
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                                        .Where(m => m.Value.Errors.Count > 0)
                                        .Select(m => new
                                        {
                                            Field = m.Key,
                                            Messages = m.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                                        });

                    var errorResponse = new
                    {
                        Message = "Validation failed.",
                        Errors = errors
                    };

                    return new BadRequestObjectResult(errorResponse);
                };
            });

            builder.Services.AddSingleton<JwtOptions>();

            //logger
            // reference from https://www.c-sharpcorner.com/article/how-to-implement-serilog-in-asp-net-core-web-api/
            var logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Filter.ByExcluding(logEvent => logEvent.Level == Serilog.Events.LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .CreateLogger();
            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog(logger);

            builder.Services.AddControllers();
            // builder.Services.AddControllers().AddJsonOptions(X => X.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve);
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.WriteIndented = true;

            });




            //builder.Services.AddControllers().AddJsonOptions(options =>
            //{
            //    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
            //    options.JsonSerializerOptions.WriteIndented = true;
            //});
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                // 🔹 Add JWT Authentication
                var jwtSecurityScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter 'Bearer {token}'",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                };

                c.AddSecurityDefinition("Bearer", jwtSecurityScheme);



                // Add a Custom Header (e.g., X-Custom-Header)
                c.OperationFilter<EnforceHeaderOperationFilter>();

                // Apply security globally (except for [AllowAnonymous] methods)
                c.OperationFilter<SecurityRequirementsOperationFilter>();

                //  Add Response Headers to Swagger UI
                c.OperationFilter<ResponseMetricsOperationFilter>();
            });

            //enable memory cache
            builder.Services.AddMemoryCache();

            // Only compress responses for HTTPS
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true; 
            });
            //end

            builder.Services.AddScoped<SchemaMigrationService>();

            var app = builder.Build();

            if (args.Length > 0 && args[0].ToLower() == "migrate")
            {
                using var scope = app.Services.CreateScope();
                var migrator = scope.ServiceProvider.GetRequiredService<SchemaMigrationService>();

                if (args.Length == 2)
                {
                    var schema = args[1];
                    await migrator.ApplyMigrationToSingleSchemaAsync(schema);
                    Console.WriteLine($"✅ Migration completed for schema: {schema}");
                }
                else
                {
                    await migrator.ApplyMigrationsToAllTenantsAsync();
                    Console.WriteLine("✅ Migration completed for all schemas.");
                }

                return;
            }

            //using (var scope = app.Services.CreateScope())
            //{
            //         var jobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
            //        jobManager.AddOrUpdate<SalaryBiometricScheduler>(
            //         recurringJobId: "salary-biometric-job",
            //         methodCall: job => job.ExecuteAsync(),
            //         cronExpression: Cron.Daily(2), // runs at 2 AM daily
            //         timeZone: TimeZoneInfo.Local
            //      );

            //}

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Ensure middleware is added before other middlewares
            app.UseMiddleware<ResponseMetricsMiddleware>();

            app.UseCors(option => option.AllowAnyOrigin()
                                         .AllowAnyHeader()
                                          .AllowAnyMethod());



            app.UseAuthentication();

            app.UseAuthorization();

            // custom jwt auth middleware
            app.UseMiddleware<TenantResolutionMiddleware>();
            app.UseMiddleware<JwtMiddleware>();
            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<ExceptionMiddleware>();
            // Add tenant resolution middleware


            // Enable compression globally
            app.UseResponseCompression();

            app.UseResponseCaching();

            string tracePath = Path.Combine(
             Directory.GetParent(builder.Environment.ContentRootPath)?.Parent?.FullName, "Trace");
            if (!Directory.Exists(tracePath))
            {
                Directory.CreateDirectory(tracePath);
            }

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(tracePath),
                RequestPath = "/trace"
            });

            app.MapControllers();

            app.Run();
        }
    }
 } 
