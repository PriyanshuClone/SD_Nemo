using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Mapper;
using SD.Nemo.BAL.Service;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("SD_Nemo_DB_Connection") ?? throw new InvalidOperationException("Connection string 'SD_Nemo_DB_Connection' not found.");

builder.Services.AddDbContext<SD_NemoDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("ApiSetting:JwtOptions"));

builder.Services.AddIdentity<TblEmployee, IdentityRole>()
    .AddEntityFrameworkStores<SD_NemoDbContext>().AddDefaultTokenProviders();
// Add services to the container.
// Auto Mapper Configurations
var mappingConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new MappingProfile());
});

IMapper mapper = mappingConfig.CreateMapper();

builder.Services.AddSingleton(mapper);

builder.Services.AddTransient<IAccountService_BL, AccountService_BL>();

builder.Services.AddTransient<IAccountService_DL, AccountService_DL>();
builder.Services.AddTransient<ICompanyService_BL, CompanyService_BL>();

builder.Services.AddTransient<ICompanyService_DL, CompanyService_DL>();

builder.Services.AddTransient<ICompanyBranchService_BL, CompanyBranchService_BL>();

builder.Services.AddTransient<ICompanyBranchService_DL, CompanyBranchService_DL>();
builder.Services.AddTransient<IEmployeeService_BL, EmployeeService_BL>();

builder.Services.AddTransient<IEmployeeService_DL, EmployeeService_DL>();

builder.Services.AddTransient<IAddressDetail_BL, AddressDetail_BL>();

builder.Services.AddTransient<IAddressDetail_DL, AddressDetail_DL>();


builder.Services.AddTransient<IDesignation_BL ,Designation_BL > ();

builder.Services.AddTransient<IDesignation_DL, Designation_DL>();


builder.Services.AddTransient<ICompanyStatutoryIdentity_BL, CompanyStatutoryIdentity_BL>();

builder.Services.AddTransient<ICompanyStatutoryIdentity_DL, CompanyStatutoryIdentity_DL>();

builder.Services.AddTransient<IEmployeeAttendance_BL, EmployeeAttendance_BL>();

builder.Services.AddTransient<IEmployeeAttendance_DL, EmployeeAttendance_DL>();

builder.Services.AddTransient<IPayRoll_BL, PayRoll_BL>();

builder.Services.AddTransient<IPayRoll_DL, PayRoll_DL>();

builder.Services.AddTransient<ILeaves_BL, Leaves_BL>();

builder.Services.AddTransient<ILeaves_DL, Leaves_DL>();


builder.Services.AddTransient<IReimbursements_BL, Reimbursements_BL>();

builder.Services.AddTransient<IReimbursements_DL, Reimbursements_DL>();

builder.Services.AddTransient<IPerquisites_BL, Perquisites_BL>();

builder.Services.AddTransient<IPerquisites_DL, Perquisites_DL>();

builder.Services.AddTransient<I_IncomeTax_BL, IncomeTax_BL>();

builder.Services.AddTransient<I_IncomeTax_DL, IncomeTax_DL>();


builder.Services.AddSingleton<JwtOptions>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(option => option.AllowAnyOrigin()
                             .AllowAnyHeader()
                              .AllowAnyMethod());

app.UseAuthorization();

app.MapControllers();

app.Run();
