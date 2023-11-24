using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IEmployeeService_DL
    {
        Task<EmployeeBasicDetail> CreateEmployeeBasicDetail(EmployeeBasicDetail tblEmployeeBasicDetail);

        List<EmployeeBasicDetail> EmployeeBasicDetailList();

        Task<EmployeeBasicDetail> EmployeeBasicDetailById(Guid GuidEmployeeId);

        Task<EmployeeBasicDetail> EmployeeBasicDetailUpdate(EmployeeBasicDetail TblEmployeeBasicDetail);

        Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId);



        //// Employe Contact Detail.................x......x...........x..............x......x.........x..



        Task<EmployeeContactDetail> CreateEmployeeContactDetail(EmployeeContactDetail tblEmployeeContactDetail);

        List<EmployeeContactDetail> EmployeeContactDetailList();

        Task<EmployeeContactDetail> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId);

        Task<EmployeeContactDetail> EmployeeContactDetailUpdate(EmployeeContactDetail tblEmployeeContactDetail);

        Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId);


        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeContactDetailsFamily> CreateEmployeeFamilyDetail(EmployeeContactDetailsFamily tblEmployeeFamilyDetail);

        List<EmployeeContactDetailsFamily> EmployeeFamilyDetailList();

        Task<EmployeeContactDetailsFamily> EmployeeFamilyDetailById(Guid GuidEmployeeContactDetailsFamilyId);

        Task<EmployeeContactDetailsFamily> EmployeeFamilyDetailUpdate(EmployeeContactDetailsFamily tblEmployeeFamilyDetail);

        Task<bool> DeleteEmployeeFamilyDetail(Guid GuidEmployeeContactDetailsFamilyId);


        //// Employe Bank Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeBankDetail> CreateEmployeeBankDetail(EmployeeBankDetail tblEmployeeBankDetail);

        List<EmployeeBankDetail> EmployeeBankDetailList();

        Task<EmployeeBankDetail> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId);

        Task<EmployeeBankDetail> EmployeeBankDetailUpdate(EmployeeBankDetail tblEmployeeBankDetail);

        Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId);


        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..


        Task<EmployeeFamilyDetail> CreateEmployeeFamily(EmployeeFamilyDetail employeeFamilyDetail);

        List<EmployeeFamilyDetail> EmployeeFamilyList();

        Task<EmployeeFamilyDetail> EmployeeFamilyById(Guid Id);

        Task<EmployeeFamilyDetail> EmployeeFamilyUpdate(EmployeeFamilyDetail employeeFamilyDetail);

        Task<bool> DeleteEmployeeFamily(Guid Id);


    }
}
