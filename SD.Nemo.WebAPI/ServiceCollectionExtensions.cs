using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Service;
using SD.Nemo.BAL.Utilities;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Repositories;
using IJwtUtils = SD.Nemo.BAL.Utilities.IJwtUtils;

namespace SD.Nemo.WebAPI
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IRoles_BL, Roles_BL>();
            services.AddScoped<IAccountService_BL, AccountService_BL>();
            services.AddScoped<ICompanyGroup_BL, CompanyGroup_BL>();
            services.AddScoped<ICompanyService_BL, CompanyService_BL>();
            services.AddScoped<ICompanyBranchService_BL, CompanyBranchService_BL>();
            services.AddScoped<IEmployeeCommon_BL, EmployeeCommon_BL>();
            services.AddScoped<IEmployeeService_BL, EmployeeService_BL>();
            services.AddScoped<IAddressDetail_BL, AddressDetail_BL>();
            services.AddScoped<IDesignation_BL, Designation_BL>();
            services.AddScoped<ICompanyStatutoryIdentity_BL, CompanyStatutoryIdentity_BL>();
            services.AddScoped<IEmployeeAttendance_BL, EmployeeAttendance_BL>();
            services.AddScoped<IReimbursements_BL, Reimbursements_BL>();
            services.AddScoped<IPerquisites_BL, Perquisites_BL>();
            services.AddScoped<I_IncomeTax_BL, IncomeTax_BL>();
            services.AddScoped<IPayRoll_BL, PayRoll_BL>();
            services.AddScoped<IPayRollNew_BL, PayRollNew_BL>();
            services.AddScoped<IItPreviousEmployment_BL, ItPreviousEmployment_BL>();
            services.AddScoped<IUtilityFinancialYear_BL, UtilityFinancialYear_BL>();
            services.AddScoped<ICompanyTaxDeductor_BL, CompanyTaxDeductor_BL>();
            services.AddScoped<IEmployeeNomineeCommon_BL, EmployeeNomineeCommon_BL>();
            services.AddScoped<IEsirule_BL, Esirule_BL>();
            services.AddScoped<IPfrule_BL, Pfrule_BL>();
            services.AddScoped<ILoan_BL, Loan_BL>();
            services.AddScoped<IDepartment_BL, Department_BL>();
            services.AddScoped<IItInvestment_BL, ItInvestment_BL>();
            services.AddScoped<ILabourWelfare_BL, LabourWelfare_BL>();
            services.AddScoped<IEmployeevpfandpfDetail_BL, EmployeevpfandpfDetail_BL>();
            services.AddScoped<ITax_BL, Tax_BL>();
            services.AddScoped<IEmployeeGratuity_BL, EmployeeGratuity_BL>();
            services.AddScoped<ILocationType_BL, LocationType_BL>();
            services.AddScoped<ILocation_BL, Location_BL>();
            services.AddScoped<IMinimumWages_BL, MinimumWages_BL>();
            services.AddScoped<ICurrency_BL, Currency_BL>();
            services.AddScoped<ICustomFormula_BL, CustomFormula_BL>();
            services.AddScoped<ISalary_BL, Salary_BL>();
            services.AddScoped<IReport_BL, Report_BL>();
            services.AddScoped<IMenu_BL, Menu_BL>();
            services.AddScoped<IAttendenceSource_BL, AttendenceSource_BL>();
            services.AddScoped<IBonusRule_BL, BonusRule_BL>();
            services.AddScoped<IBonus_BL, Bonus_BL>();
            services.AddScoped<IBankMaster_BL, BankMaster_BL>();
            services.AddScoped<ICompanySettingsBAL, CompanySettingsBAL>();
            services.AddScoped<IEmployeeSelfservice_BL, EmpployeeSelfService_BL>();
            services.AddScoped<IArrear_BL, Arrear_BL>();
            services.AddScoped<IShift_BL, Shift_BL>();
            services.AddScoped<IAttendanceSyncService, AttendanceSyncService>();
            services.AddScoped<IOtpService_BL, OtpService_BL>();
            services.AddScoped<IInitialSetupService_BL, InitialSetupService_BL>();
            services.AddScoped<IJwtUtils, JwtUtils_old>();
            services.AddScoped<ITranslationService_BL, TranslationService_BL>();
            services.AddScoped<IBranchProbationSetting_BL, BranchProbationSetting_BL>();
            services.AddScoped<IResponsblity_BL, Responsblity_BL>();
            services.AddScoped<IFaceService_BL, FaceService_BL>();

            return services;
        }

        public static IServiceCollection AddDataServices(this IServiceCollection services)
        {
            services.AddScoped<IRoles_DL, Roles_DL>();
            services.AddScoped<IAccountService_DL, AccountService_DL>();
            services.AddScoped<ICompanyGroup_DL, CompanyGroup_DL>();
            services.AddScoped<ICompanyService_DL, CompanyService_DL>();
            services.AddScoped<ICompanyBranchService_DL, CompanyBranchService_DL>();
            services.AddScoped<IEmployeeService_DL, EmployeeService_DL>();
            services.AddScoped<IAddressDetail_DL, AddressDetail_DL>();
            services.AddScoped<IDesignation_DL, Designation_DL>();
            services.AddScoped<ICompanyStatutoryIdentity_DL, CompanyStatutoryIdentity_DL>();
            services.AddScoped<IEmployeeAttendance_DL, EmployeeAttendance_DL>();
            services.AddScoped<IReimbursements_DL, Reimbursements_DL>();
            services.AddScoped<IPerquisites_DL, Perquisites_DL>();
            services.AddScoped<I_IncomeTax_DL, IncomeTax_DL>();
            services.AddScoped<IPayRoll_DL, PayRoll_DL>();
            services.AddScoped<IPayHead_DL, PayHead_DL>();
            services.AddScoped<IPayHeadDetail_DL, PayHeadDetail_DL>();
            services.AddScoped<IPayHeadCalculation_DL, PayHeadCalculation_DL>();
            services.AddScoped<IPayHeadGroup_DL, PayHeadGroup_DL>();
            services.AddScoped<IPayHeadGroupMapping_DL, PayHeadGroupMapping_DL>();
            services.AddScoped<IItPreviousEmployment_DL, ItPreviousEmployment_DL>();
            services.AddScoped<IUtilityFinancialYear_DL, UtilityFinancialYear_DL>();
            services.AddScoped<ICompanyTaxDeductor_DL, CompanyTaxDeductor_DL>();
            services.AddScoped<IEmployeeNominee_DL, EmployeeNominee_DL>();
            services.AddScoped<IEmployeeNomineeType_DL, EmployeeNomineeType_DL>();
            services.AddScoped<IEsirule_DL, Esirule_DL>();
            services.AddScoped<IPfrule_DL, Pfrule_DL>();
            services.AddScoped<ILoan_DL, Loan_DL>();
            services.AddScoped<IDepartment_DL, Department_DL>();
            services.AddScoped<IItInvestment_DL, ItInvestment_DL>();
            services.AddScoped<ILabourWelfare_DL, LabourWelfare_DL>();
            services.AddScoped<IEmployeevpfandpfDetail_DL, EmployeevpfandpfDetail_DL>();
            services.AddScoped<ITax_DL, Tax_DL>();
            services.AddScoped<IEmployeeGratuity_DL, EmployeeGratuity_DL>();
            services.AddScoped<ILocationType_DL, LocationType_DL>();
            services.AddScoped<ILocation_DL, Location_DL>();
            services.AddScoped<IMinimumWages_DL, MinimumWages_DL>();
            services.AddScoped<ICurrency_DL, Currency_DL>();
            services.AddScoped<ICustomFormula_DL, CustomFormula_DL>();
            services.AddScoped<ISalary_DL, Salary_DL>();
            services.AddScoped<IReport_DL, Report_DL>();
            services.AddScoped<IMenu_DL, Menu_DL>();
            services.AddScoped<IAttendenceSource_DL, AttendenceSource_DL>();
            services.AddScoped<IBonusRule_DL, BonusRule_DL>();
            services.AddScoped<IBonus_DL, Bonus_DL>();
            services.AddScoped<IBankMaster_DL, BankMaster_DL>();
            services.AddScoped<ICompanySettingDAL, CompanySettingDAL>();
            services.AddScoped<IEmployeeSelfService_DL, EmployeeSelfService_DL>();
            services.AddScoped<IArrear_DL, Arrear_DL>();
            services.AddScoped<IShift_DL, Shift_DL>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IResponsblity_DL, Responsblity_DL>();
            services.AddScoped<IFaceRepository_DL, FaceRepository_DL>();


            //code For  SandBox Integration - By Priyanshu - Date : 25/9/2025 -- start 

            services.AddScoped<ITaxSandBox_BL, TaxSandBox_BL>();
            services.AddScoped<ITaxSandBox_DL, TaxSandBox_DL>(); // your DL repo
            services.AddScoped<IExternalApiConfigRepository_DL, ExternalApiConfigRepository_DL>();
            services.AddScoped<IExternalApiConfigService_BL, ExternalApiConfigService_BL>();

            //code For  SandBox Integration - By Priyanshu - Date : 25/9/2025 -- End 

            services.AddScoped<IInitialSetupRepository_DL, InitialSetupRepository_DL>();
            services.AddScoped<ITranslation_DL , Translation_DL>();

            services.AddScoped<IBranchProbationSetting_DL, BranchProbationSetting_DL>();
            return services;
        }
    }
}