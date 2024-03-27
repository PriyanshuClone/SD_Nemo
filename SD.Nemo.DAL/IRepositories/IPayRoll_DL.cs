using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayRoll_DL
    {
        Task<PayHead> CreatePayHead(PayHead payHead);
        List<PayHead> PayHeadList();
        Task<PayHead> PayHeadById(Guid guidPayHeadId);

        Task<PayHead> PayHeadUpdate(PayHead payHead);

        Task<bool> DeletePayHead(Guid guidPayHeadId);

        ///// PayHeadTemplate.......................x...................x...............x...........x

        Task<PayHeadTemplate> CreatePayHeadTemplate(PayHeadTemplate payHeadTemplate);
        List<PayHeadTemplate> PayHeadTemplateList();
        Task<PayHeadTemplate> PayHeadTemplateById(Guid guidPayHeadTemplateId);

        Task<PayHeadTemplate> PayHeadTemplateUpdate(PayHeadTemplate payHead);

        Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId);



        ///// PayHeadTemplateDetail.......................x...................x...............x...........x

        Task<PayHeadTemplateDetail> CreatePayHeadTemplateDetail(PayHeadTemplateDetail payHeadTemplateDetail);
        List<PayHeadTemplateDetail> PayHeadTemplateDetailList();
        Task<PayHeadTemplateDetail> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId);

        Task<PayHeadTemplateDetail> PayHeadTemplateDetailUpdate(PayHeadTemplateDetail payHeadTemplateDetail);

        Task<bool> DeletePayHeadTemplateDetail(Guid guidPayHeadTemplateDetailId);



        ///// EmployeeMonthlyPay.......................x...................x...............x...........x



        Task<EmployeeMonthlyPay> CreateEmployeeMonthlyPay(EmployeeMonthlyPay employeeMonthlyPay);
        List<EmployeeMonthlyPay> EmployeeMonthlyPayList();
        Task<EmployeeMonthlyPay> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId);

        Task<EmployeeMonthlyPay> EmployeeMonthlyPayUpdate(EmployeeMonthlyPay employeeMonthlyPay);

        Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId);



        ///// PayHeadGroup.......................x...................x...............x...........x



        Task<PayHeadGroup> CreatePayHeadGroup(PayHeadGroup payHeadGroup);
        List<PayHeadGroup> PayHeadGroupList();
        Task<PayHeadGroup> PayHeadGroupById(Guid guidPayHeadGroupById);

        Task<PayHeadGroup> PayHeadGroupUpdate(PayHeadGroup payHeadGroup);

        Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById);

        // EmployeeEsiDetail..............x.....................x.............................x..........................x...............................x.....................x

        Task<EmployeeEsiDetail> CreateEmployeeEsiDetail(EmployeeEsiDetail employeeEsiDetail);

        List<EmployeeEsiDetail> EmployeeEsiDetailsList();

        Task<EmployeeEsiDetail> EmployeeEsiDetailsById(Guid GuidEmployeeEsiDetailsId);

        Task<EmployeeEsiDetail> EmployeeEsiDetailUpdate(EmployeeEsiDetail employeeEsiDetail);

        Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailsId);


        //EmployeeCtc
        Task<EmployeeCtc> CreateEmployeeCtc(EmployeeCtc employeeCtc);

        List<EmployeeCtc> EmployeeCtcList();

        Task<EmployeeCtc> EmployeeCtcById(Guid GuidEmployeeCtcId);

        Task<EmployeeCtc> EmployeeCtcUpdate(EmployeeCtc employeeCtc);

        Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeCtcId);


        // EmployeeCtcDetail

        Task<EmployeeCtcDetail> CreateEmployeeCtcDetail(EmployeeCtcDetail employeeCtcDetail);

        List<EmployeeCtcDetail> EmployeeCtcDetailList();

        Task<EmployeeCtcDetail> EmployeeCtcDetailById(Guid GuidEmployeeId);

        Task<EmployeeCtcDetail> EmployeeCtcDetailUpdate(EmployeeCtcDetail employeeCtcDetail);

        Task<bool> DeleteEmployeeCtcDetail(Guid EmployeeId);

        
        // Employee Allowed Leaves

        Task<EmployeeAllowedLeaves> CreateEmployeeAllowedLeaves(EmployeeAllowedLeaves employeeAllowedLeaves);

        List<EmployeeAllowedLeaves> EmployeeAllowedLeavesList();

        Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesById(Guid employeeAllowedLeavesId);

        Task<EmployeeAllowedLeaves> EmployeeAllowedLeavesUpdate(EmployeeAllowedLeaves employeeAllowedLeaves);

        Task<bool> DeleteEmployeeAllowedLeaves(Guid employeeAllowedLeavesId);


        // Employee Leaves Taken

        Task<EmployeeLeavesTaken> CreateEmployeeLeavesTaken(EmployeeLeavesTaken employeeLeavesTaken);

        List<EmployeeLeavesTaken> EmployeeLeavesTakenList();

        Task<EmployeeLeavesTaken> EmployeeLeavesTakenById(Guid employeeLeavesTakenId);

        Task<EmployeeLeavesTaken> EmployeeLeavesTakenUpdate(EmployeeLeavesTaken employeeLeavesTaken);

        Task<bool> DeleteEmployeeLeavesTaken(Guid employeeLeavesTakenId);
    }
}
