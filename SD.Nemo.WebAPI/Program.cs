using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SD.Nemo.BAL;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Mapper;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using Serilog;
using Serilog.Events;

using System.Text;
using System.Text.Json.Serialization;
using WebApi.Authorization;
using SD.Nemo.WebAPI.Centralization;

using Microsoft.Extensions.DependencyInjection;
using SD.Nemo.WebAPI.Global_handling;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using ServiceStack.Text;


namespace SD.Nemo.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("SD_Nemo_DB_Connection") ?? throw new InvalidOperationException("Connection string 'SD_Nemo_DB_Connection' not found.");

            builder.Services.AddDbContext<SD_NemoDbContext>(options =>
                options.UseSqlServer(connectionString, t => t.CommandTimeout(180)));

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




            //void CleanupOldLogs(string logDirectoryPath, int retentionDays)
            //{
            //    var logFiles = Directory.GetFiles(logDirectoryPath, "*.txt"); 
            //    foreach (var file in logFiles)
            //    {
            //        var creationDate = File.GetCreationTime(file); 
            //        if ((DateTime.Now - creationDate).TotalDays > retentionDays) 
            //        {
            //            File.Delete(file); 
            //        }
            //    }
            //}



           // string parentDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;

           // string logDirectoryPath = Path.Combine(parentDirectory, "logs");

           // if (!Directory.Exists(logDirectoryPath))
           // {
           //     Directory.CreateDirectory(logDirectoryPath);
           // }

           // Log.Logger = new LoggerConfiguration()
           //    .MinimumLevel.Information()
           //    .WriteTo.Console()
           //   .WriteTo.File(Path.Combine(logDirectoryPath, "log-.txt"),rollingInterval: RollingInterval.Day)
           //   .Filter.ByExcluding(logEvent => logEvent.Level == Serilog.Events.LogEventLevel.Warning)
           //     .CreateLogger();

           // Log.Information("Application has started");


           //// CleanupOldLogs(logDirectoryPath, 5);

           // builder.Host.UseSerilog();

  

            IMapper mapper = mappingConfig.CreateMapper();

            builder.Services.AddSingleton(mapper);

            builder.Services.AddTransient<IRoles_BL, Roles_BL>();

            builder.Services.AddTransient<IRoles_DL, Roles_DL>();

            builder.Services.AddTransient<IAccountService_BL, AccountService_BL>();

            builder.Services.AddTransient<IAccountService_DL, AccountService_DL>();

            builder.Services.AddTransient<ICompanyGroup_BL, CompanyGroup_BL>();

            builder.Services.AddTransient<ICompanyGroup_DL, CompanyGroup_DL>();


            builder.Services.AddTransient<ICompanyService_BL, CompanyService_BL>();

            builder.Services.AddTransient<ICompanyService_DL, CompanyService_DL>();

            builder.Services.AddTransient<ICompanyBranchService_BL, CompanyBranchService_BL>();

            builder.Services.AddTransient<ICompanyBranchService_DL, CompanyBranchService_DL>();


            builder.Services.AddTransient<IEmployeeCommon_BL, EmployeeCommon_BL>();

            builder.Services.AddTransient<IEmployeeService_BL, EmployeeService_BL>();

            builder.Services.AddTransient<IEmployeeService_DL, EmployeeService_DL>();


            builder.Services.AddTransient<IAddressDetail_BL, AddressDetail_BL>();

            builder.Services.AddTransient<IAddressDetail_DL, AddressDetail_DL>();


            builder.Services.AddTransient<IDesignation_BL, Designation_BL>();

            builder.Services.AddTransient<IDesignation_DL, Designation_DL>();


            builder.Services.AddTransient<ICompanyStatutoryIdentity_BL, CompanyStatutoryIdentity_BL>();

            builder.Services.AddTransient<ICompanyStatutoryIdentity_DL, CompanyStatutoryIdentity_DL>();

            builder.Services.AddTransient<IEmployeeAttendance_BL, EmployeeAttendance_BL>();

            builder.Services.AddTransient<IEmployeeAttendance_DL, EmployeeAttendance_DL>();

            builder.Services.AddTransient<ILeaves_BL, Leaves_BL>();

            builder.Services.AddTransient<ILeaves_DL, Leaves_DL>();


            builder.Services.AddTransient<IReimbursements_BL, Reimbursements_BL>();

            builder.Services.AddTransient<IReimbursements_DL, Reimbursements_DL>();

            builder.Services.AddTransient<IPerquisites_BL, Perquisites_BL>();

            builder.Services.AddTransient<IPerquisites_DL, Perquisites_DL>();

            builder.Services.AddTransient<I_IncomeTax_BL, IncomeTax_BL>();

            builder.Services.AddTransient<I_IncomeTax_DL, IncomeTax_DL>();

            builder.Services.AddTransient<IPayRoll_BL, PayRoll_BL>();

            builder.Services.AddTransient<IPayRoll_DL, PayRoll_DL>();

            builder.Services.AddTransient<IPayRollNew_BL, PayRollNew_BL>();
            builder.Services.AddTransient<IPayHead_DL, PayHead_DL>();
            builder.Services.AddTransient<IPayHeadDetail_DL, PayHeadDetail_DL>();
            builder.Services.AddTransient<IPayHeadCalculation_DL, PayHeadCalculation_DL>();


            builder.Services.AddTransient<IPayHeadGroup_DL, PayHeadGroup_DL>();
            builder.Services.AddTransient<IPayHeadGroupMapping_DL, PayHeadGroupMapping_DL>();


            builder.Services.AddTransient<IItPreviousEmployment_BL, ItPreviousEmployment_BL>();

            builder.Services.AddTransient<IItPreviousEmployment_DL, ItPreviousEmployment_DL>();

            builder.Services.AddTransient<IUtilityFinancialYear_BL, UtilityFinancialYear_BL>();

            builder.Services.AddTransient<IUtilityFinancialYear_DL, UtilityFinancialYear_DL>();

            builder.Services.AddTransient<ICompanyTaxDeductor_BL, CompanyTaxDeductor_BL>();

            builder.Services.AddTransient<ICompanyTaxDeductor_DL, CompanyTaxDeductor_DL>();

            builder.Services.AddTransient<IEmployeeNomineeCommon_BL, EmployeeNomineeCommon_BL>();
            builder.Services.AddTransient<IEmployeeNominee_DL, EmployeeNominee_DL>();

            builder.Services.AddTransient<IEmployeeNomineeType_DL, EmployeeNomineeType_DL>();

            builder.Services.AddTransient<IEsirule_BL, Esirule_BL>();

            builder.Services.AddTransient<IEsirule_DL, Esirule_DL>();


            builder.Services.AddTransient<IPfrule_BL, Pfrule_BL>();

            builder.Services.AddTransient<IPfrule_DL, Pfrule_DL>();

            builder.Services.AddTransient<ILoan_BL, Loan_BL>();

            builder.Services.AddTransient<ILoan_DL, Loan_DL>();

            builder.Services.AddTransient<IDepartment_BL, Department_BL>();

            builder.Services.AddTransient<IDepartment_DL, Department_DL>();
            builder.Services.AddTransient<IItInvestment_BL, ItInvestment_BL>();

            builder.Services.AddTransient<IItInvestment_DL, ItInvestment_DL>();

            builder.Services.AddTransient<ILabourWelfare_BL, LabourWelfare_BL>();

            builder.Services.AddTransient<ILabourWelfare_DL, LabourWelfare_DL>();
            builder.Services.AddTransient<IEmployeevpfandpfDetail_BL, EmployeevpfandpfDetail_BL>();

            builder.Services.AddTransient<IEmployeevpfandpfDetail_DL, EmployeevpfandpfDetail_DL>();

            builder.Services.AddTransient<ITax_BL, Tax_BL>();

            builder.Services.AddTransient<ITax_DL, Tax_DL>();



            builder.Services.AddTransient<IUserResolverService, UserResolverService>();

            builder.Services.AddTransient<IJwtUtils, JwtUtils>();
            builder.Services.AddTransient<IEmployeeGratuity_BL, EmployeeGratuity_BL>();

            builder.Services.AddTransient<IEmployeeGratuity_DL, EmployeeGratuity_DL>();

            builder.Services.AddTransient<ILocationType_BL, LocationType_BL>();

            builder.Services.AddTransient<ILocationType_DL, LocationType_DL>();

            builder.Services.AddTransient<ILocation_BL, Location_BL>();

            builder.Services.AddTransient<ILocation_DL, Location_DL>();

            builder.Services.AddTransient<IMinimumWages_BL, MinimumWages_BL>();

            builder.Services.AddTransient<IMinimumWages_DL, MinimumWages_DL>();

            builder.Services.AddTransient<ICurrency_BL, Currency_BL>();

            builder.Services.AddTransient<ICurrency_DL, Currency_DL>();

            builder.Services.AddTransient<ICustomFormula_BL, CustomFormula_BL>();

            builder.Services.AddTransient<ICustomFormula_DL, CustomFormula_DL>();
            builder.Services.AddTransient<ISalary_BL, Salary_BL>();

            builder.Services.AddTransient<ISalary_DL, Salary_DL>();

            builder.Services.AddTransient<IReport_BL, Report_BL>();

            builder.Services.AddTransient<IReport_DL, Report_DL>();
            builder.Services.AddTransient<IMenu_BL, Menu_BL>();
            builder.Services.AddTransient<IMenu_DL, Menu_DL>();


            builder.Services.AddTransient<IAttendenceSource_BL, AttendenceSource_BL>();
            builder.Services.AddTransient<IAttendenceSource_DL, AttendenceSource_DL>();


            builder.Services.AddTransient<IBonusRule_BL, BonusRule_BL>();
            builder.Services.AddTransient<IBonusRule_DL, BonusRule_DL>();

            builder.Services.AddTransient<IBonus_BL, Bonus_BL>();
            builder.Services.AddTransient<IBonus_DL, Bonus_DL>();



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


            //IHttpContextAccessor register
            builder.Services.AddHttpContextAccessor();


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //start

            //enable memory cache
            builder.Services.AddMemoryCache();

            // Only compress responses for HTTPS
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true; 
            });
            //end

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors(option => option.AllowAnyOrigin()
                                         .AllowAnyHeader()
                                          .AllowAnyMethod());

            

            app.UseAuthentication();

            app.UseAuthorization();
            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<ExceptionMiddleware>();


            // Enable compression globally
            app.UseResponseCompression();





            //app.UseStaticFiles(new StaticFileOptions
            //{
            //    FileProvider = new PhysicalFileProvider(
            //    Path.Combine(Directory.GetParent(builder.Environment.ContentRootPath)?.Parent?.FullName, "Trace")), 
            //    RequestPath = "/trace" 
            //});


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


            // custom jwt auth middleware
            app.UseMiddleware<JwtMiddleware>();


            app.MapControllers();

            //using (var scope = app.Services.CreateScope())
            //{
            //    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            //    var roles = new[] { "Admin", "Manager", "Member" };

            //    foreach (var role in roles)
            //    {
            //        if (!await roleManager.RoleExistsAsync(role))
            //            await roleManager.CreateAsync(new IdentityRole(role));
            //    }
            //}

            app.Run();
        }
    }
}