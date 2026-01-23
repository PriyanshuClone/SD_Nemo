using Agent;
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
using SD.Nemo.BAL.DtoModels.ApiSettings;
using SD.Nemo.BAL.Mapper;
using SD.Nemo.BAL.Service;
using SD.Nemo.BAL.Utilities;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.Models;
using SD.Nemo.WebAPI.Centralization;
using SD.Nemo.WebAPI.Filters;
using SD.Nemo.WebAPI.Middlewares;
using Serilog;
using ServiceStack;
using System.Text;
using System.Text.Json.Serialization;


namespace SD.Nemo.WebAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Logging
            builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));

            var connectionString = builder.Configuration.GetConnectionString("SD_Nemo_DB_Connection") ?? throw new InvalidOperationException("Connection string 'SD_Nemo_DB_Connection' not found.");
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ITenantProvider, TenantProvider>();
            builder.Services.AddScoped<IUserProvider, UserProvider>();

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<AgentActionService>();

            builder.Services.AddDbContextFactory<SD_NemoDbContext>((serviceProvider, options) =>
            {
                options.UseSqlServer(connectionString);
                options.ReplaceService<IModelCacheKeyFactory, CustomModelCacheKeyFactory>(); // Register custom cache key factory
            });

            // Use factory-based DbContext creation
            builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();

            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("ApiSetting:JwtOptions"));

            builder.Services.AddIdentity<Employee, IdentityRole>(options =>
            {
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<SD_NemoDbContext>()
            .AddDefaultTokenProviders();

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

            builder.Services.AddBusinessServices();
            builder.Services.AddDataServices();

 
            builder.Services.AddHttpClient();
            builder.Services.AddMemoryCache();

            builder.Services.AddHostedService<AttendanceScheduledHostedService>();
            builder.Services.AddHostedService<LeaveAccrualScheduler>();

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
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.WriteIndented = true;

            });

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

            // --- Priyanshu 23/9/2025 fro sandbox -- start
            // load externalapis.json --- priyanshu fro Sandbox APi 
           // builder.Configuration.AddJsonFile("externalapis.json", optional: true, reloadOnChange: true);

            // bind to strongly typed settings --- priyanshu fro Sandbox APi 
            //builder.Services.Configure<ExternalApiSettings>(
            //    builder.Configuration.GetSection("ExternalApis"));

            builder.Services.AddScoped<SandboxAuthService>();
            builder.Services.AddScoped<SandBoxApiService>();
            builder.Services.AddHttpClient<ApiClientService>();

            // --- Priyanshu 23/9/2025 fro sandbox -- end 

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


            app.UseAgentMiddleware();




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
