using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class EmployeeService_BL : IEmployeeService_BL
    {
        private readonly IEmployeeService_DL _employeeService_DL;
        private readonly IMapper _mapper;


        public EmployeeService_BL(IEmployeeService_DL employeeService_DL, IMapper mapper)
        {
            _employeeService_DL = employeeService_DL;
            _mapper = mapper;
        }

        public async Task<EmployeeBasicDetailResponseDto> CreateEmployeeBasicDetail(EmployeeBasicDetailRequestDto obj_EmployeeBasicDetailRequestDto)
        {
            var tblEmployeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(obj_EmployeeBasicDetailRequestDto);

            var result = await _employeeService_DL.CreateEmployeeBasicDetail(tblEmployeeBasicDetail);

            EmployeeBasicDetailResponseDto employeeBasicDetailResponseDto = new EmployeeBasicDetailResponseDto();

            if (result != null)
            {
                employeeBasicDetailResponseDto.IsSuccessfulEmployeeBasicDetail = true;
            }
            else
            {
                employeeBasicDetailResponseDto.Errors = new List<string>();
            }
            return employeeBasicDetailResponseDto;
        }

        public async Task<List<EmployeeBasicDetailRequestDto>> EmployeeBasicDetailList(Guid? companyBranchId = null)
        {
            List<EmployeeBasicDetail> Employeefromdb = await _employeeService_DL.EmployeeBasicDetailList(companyBranchId);
            List<EmployeeBasicDetailRequestDto> employeeBasicDetailRequestDto = _mapper.Map<List<EmployeeBasicDetailRequestDto>>(Employeefromdb);
            return employeeBasicDetailRequestDto;
        }

        public async Task<EmployeeBasicDetailFieldResponseDto> EmployeeBasicDetailById(Guid GuidEmployeeId)
        {
            var employeerequest = await _employeeService_DL.EmployeeBasicDetailById(GuidEmployeeId);
            EmployeeBasicDetailFieldResponseDto employeeBasicDetailFieldResponseDto = _mapper.Map<EmployeeBasicDetailFieldResponseDto>(employeerequest);
            return employeeBasicDetailFieldResponseDto;
        }

        public async Task<EmployeeBasicDetailResponseDto> EmployeeBasicDetailUpdate(commondto employeeBasicDetailRequestDto)
        {
            EmployeeBasicDetail tblEmployeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(employeeBasicDetailRequestDto);
            var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(employeeBasicDetailRequestDto);

            var result = await _employeeService_DL.EmployeeBasicDetailUpdate(tblEmployeeBasicDetail);
            employeePersonalDetail.EmployeeId = result.EmployeeId;
            var results = await _employeeService_DL.EmployeeBasicDetailUpdate(employeePersonalDetail);
            EmployeeBasicDetailResponseDto employeeBasicDetailResponseDto = new EmployeeBasicDetailResponseDto();
            if (result != null)
            {
                employeeBasicDetailResponseDto.IsSuccessfulEmployeeBasicDetail = true;
            }
            else
            {
                employeeBasicDetailResponseDto.Errors = new List<string>();
            }
            return employeeBasicDetailResponseDto;
        }





        public async Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId)
        {
            var EmployeeToDelet = await _employeeService_DL.DeleteEmployeeBasicDetail(GuidEmployeeId);
            return EmployeeToDelet != null;

            
        }


        //// Employe Contact Detail.................x......x...........x..............x......x.........x..




        public async Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            var tblEmployeeContactDetail = _mapper.Map<EmployeeContactDetail>(obj_EmployeeContactDetailDto);
            var result = await _employeeService_DL.CreateEmployeeContactDetail(tblEmployeeContactDetail);
            EmployeeContactDetailResponseDto employeeContactDetailResponseDto = new EmployeeContactDetailResponseDto();
            if (result != null)
            {
                employeeContactDetailResponseDto.IsSuccessfulEmployeeContactDetail = true;
            }
            else
            {
                employeeContactDetailResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailResponseDto;
        }




        //public async Task ArchiveOldContactsAsync()
        //{
        //    string tableName = "EmployeeContactDetailes";


        //    int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;
        //    var cutoffDate = DateTime.UtcNow.AddYears(-retentionYears);

        //    var oldContacts = await _employeeService_DL.GetOldEmployeeContactsAsync(cutoffDate);
        //    if (!oldContacts.Any())
        //    {
        //        Console.WriteLine(" No records found to archive.");
        //        return;
        //    }

        //    var historyData = oldContacts.Select(x => new Hist_EmployeeContactDetailes
        //    {
        //        EmployeeContactDetailsId = x.EmployeeContactDetailsId,
        //        EmployeeId = x.EmployeeId,
        //        PersonalEmailId = x.PersonalEmailId,
        //        PrimaryMobileNo = x.PrimaryMobileNo,
        //        SecondaryMobileNo = x.SecondaryMobileNo,
        //        WorkPhoneNo = x.WorkPhoneNo,
        //        ExtensionNo = x.ExtensionNo,
        //        Status = x.Status,
        //        CreatedDate = x.CreatedDate,
        //        ModifiedDate = x.ModifiedDate,
        //        CreatedBy = x.CreatedBy,
        //        ModifiedBy = x.ModifiedBy,
        //        Email = x.Email,
        //        FloorNumber = x.FloorNumber,
        //        SeatingType = x.SeatingType,
        //        Remark = x.Remark,
        //        ArchivedOn = DateTime.UtcNow
        //    }).ToList();

        //    await _employeeService_DL.AddHistoryRecordsAsync(historyData);
        //    _employeeService_DL.RemoveOldContacts(oldContacts);
        //    await _employeeService_DL.SaveChangesAsync();

        //    Console.WriteLine($" Archived {historyData.Count} records older than {retentionYears} years.");
        //}


        public async Task ArchiveOldContactsAsync()
        {

            try
            {

            string tableName = "EmployeeContactDetailes";

            int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;

            var cutoffDate = DateTime.Now.AddYears(-retentionYears);

            var oldContacts = await _employeeService_DL.GetOldEmployeeContactsAsync(cutoffDate);
            if (!oldContacts.Any())
            {
                Console.WriteLine("No records found to archive.");
                return;
            }

            var historyData = oldContacts.Select(x => new Hist_EmployeeContactDetailes
            {
                EmployeeContactDetailsId = x.EmployeeContactDetailsId,
                EmployeeId = x.EmployeeId,
                PersonalEmailId = x.PersonalEmailId,
                PrimaryMobileNo = x.PrimaryMobileNo,
                SecondaryMobileNo = x.SecondaryMobileNo,
                WorkPhoneNo = x.WorkPhoneNo,
                ExtensionNo = x.ExtensionNo,
                Status = x.Status,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate,
                CreatedBy = x.CreatedBy,
                ModifiedBy = x.ModifiedBy,
                Email = x.Email,
                FloorNumber = x.FloorNumber,
                SeatingType = x.SeatingType,
                Remark = x.Remark,
                ArchivedOn = DateTime.Now
            }).ToList();

            await _employeeService_DL.AddHistoryRecordsAsync(historyData);

            _employeeService_DL.RemoveOldContacts(oldContacts);

            await _employeeService_DL.SaveChangesAsync();
        }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old employee contacts.", ex);
            }
        }



        public async Task SetRetentionYearsAsync(string tableName, int years)
        {
            await _employeeService_DL.AddOrUpdateRetentionSettingAsync(tableName, years);
        }


        public async Task<DataRetentionSetting> GetRetentionSettingAsync(string tableName)
        {
            return await _employeeService_DL.GetRetentionSettingAsync(tableName);
        }



        public List<EmployeeContactDetailDto> EmployeeContactDetailList()
        {
            List<EmployeeContactDetail> Employeefromdb = _employeeService_DL.EmployeeContactDetailList();
            List<EmployeeContactDetailDto> employeeContactDetailDto = _mapper.Map<List<EmployeeContactDetailDto>>(Employeefromdb);
            return employeeContactDetailDto;
        }

        public List<EmployeeContactDetailDto> EmployeeContactDetailListByEmployeeId(Guid EmployeeId)
        {
            List<EmployeeContactDetail> EmployeeContactDetailFromdb = _employeeService_DL.EmployeeContactDetailListByEmployeeId(EmployeeId);
            List<EmployeeContactDetailDto> employeeContactDetailDto = _mapper.Map<List<EmployeeContactDetailDto>>(EmployeeContactDetailFromdb);
            return employeeContactDetailDto;
        }






        public async Task<EmployeeContactDetailDto> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId)
        {
            var employeeContactrequest = await _employeeService_DL.EmployeeContactDetailById(GuidEmployeeContactDetailsId);
            EmployeeContactDetailDto employeeContactDetailDto = _mapper.Map<EmployeeContactDetailDto>(employeeContactrequest);
            return employeeContactDetailDto;
        }


        public async Task<EmployeeContactDetailResponseDto> EmployeeContactDetailUpdate(EmployeeContactDetailDto employeeContactDetailDto)
        {
            EmployeeContactDetail  tblEmployeeContactDetail = _mapper.Map<EmployeeContactDetail>(employeeContactDetailDto);

            var result = await _employeeService_DL.EmployeeContactDetailUpdate(tblEmployeeContactDetail);
            EmployeeContactDetailResponseDto employeeContactDetailResponseDto = new EmployeeContactDetailResponseDto();
            if (result != null)
            {
                employeeContactDetailResponseDto.IsSuccessfulEmployeeContactDetail = true;
            }
            else
            {
                employeeContactDetailResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId)
        {
            var EmployeeContactToDelet = await _employeeService_DL.DeleteEmployeeContactDetail(GuidEmployeeContactDetailsId);
            return EmployeeContactToDelet != null;


        }


        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..



        public async Task<EmployeeContactDetailsFamilyResponseDto> CreateEmployeeFamilyContactDetail(EmployeeContactDetailsFamilyDto obj_EmployeeContactDetailsFamilyDto)
        {
            var tblEmployeeContactDetailsFamily = _mapper.Map<EmployeeContactDetailsFamily>(obj_EmployeeContactDetailsFamilyDto);
            var result = await _employeeService_DL.CreateEmployeeFamilyContactDetail(tblEmployeeContactDetailsFamily);
            EmployeeContactDetailsFamilyResponseDto employeeContactDetailsFamilyResponseDto = new EmployeeContactDetailsFamilyResponseDto();
            if (result != null)
            {
                employeeContactDetailsFamilyResponseDto.IsSuccessfulEmployeeFamilyContactDetail = true;
            }
            else
            {
                employeeContactDetailsFamilyResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailsFamilyResponseDto;
        }


        public List<EmployeeContactDetailsFamilyDto> EmployeeFamilyContactDetailList()
        {
            List<EmployeeContactDetailsFamily> EmployeeFamilyfromdb = _employeeService_DL.EmployeeFamilyContactDetailList();
            List<EmployeeContactDetailsFamilyDto> employeeContactDetailsFamilyDto = _mapper.Map<List<EmployeeContactDetailsFamilyDto>>(EmployeeFamilyfromdb);
            return employeeContactDetailsFamilyDto;
        }


        public List<EmployeeContactDetailsFamilyDto> EmployeeFamilyConatctDetailListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            List<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailFromdb = _employeeService_DL.EmployeeFamilyConatctDetailListbyEmployeeFamilyId(EmployeeFamilyId);
            List<EmployeeContactDetailsFamilyDto> employeeContactDetailsFamilyDto = _mapper.Map<List<EmployeeContactDetailsFamilyDto>>(EmployeeFamilyContactDetailFromdb);
            return employeeContactDetailsFamilyDto;
        }


        public async Task<EmployeeContactDetailsFamilyDto> EmployeeFamilyContactDetailById(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var employeeFamilyrequest = await _employeeService_DL.EmployeeFamilyContactDetailById(GuidEmployeeContactDetailsFamilyId);
            EmployeeContactDetailsFamilyDto employeeContactDetailsFamilyDto = _mapper.Map<EmployeeContactDetailsFamilyDto>(employeeFamilyrequest);
            return employeeContactDetailsFamilyDto;
        }


        public async Task<EmployeeContactDetailsFamilyResponseDto> EmployeeFamilyContactDetailUpdate(EmployeeContactDetailsFamilyDto employeeContactDetailsFamilyDto)
        {
            EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily = _mapper.Map<EmployeeContactDetailsFamily>(employeeContactDetailsFamilyDto);

            var result = await _employeeService_DL.EmployeeFamilyContactDetailUpdate(tblEmployeeContactDetailsFamily);
            EmployeeContactDetailsFamilyResponseDto employeeContactDetailsFamilyResponseDto = new EmployeeContactDetailsFamilyResponseDto();
            if (result != null)
            {
                employeeContactDetailsFamilyResponseDto.IsSuccessfulEmployeeFamilyContactDetail = true;
            }
            else
            {
                employeeContactDetailsFamilyResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailsFamilyResponseDto;
        }

        public async Task<bool> DeleteEmployeeFamilyContactDetail(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var EmployeeFamilyToDelet = await _employeeService_DL.DeleteEmployeeFamilyContactDetail(GuidEmployeeContactDetailsFamilyId);
            return EmployeeFamilyToDelet != null;
        }


        public async Task<List<object>> GetFamilyDetailsAsync(Guid employeeId)
        {
            return await _employeeService_DL.GetFamilyDetailsAsync(employeeId);
        }


        //// Employe Bank Detail.................x......x...........x..............x......x.........x..




        public async Task<EmployeeBankDetailResponseDto> CreateEmployeeBankDetail(EmployeeBankDetailDto obj_EmployeeBankDetailDto)
        {
            var tblEmployeeBankDetail = _mapper.Map<EmployeeBankDetail>(obj_EmployeeBankDetailDto);
            var result = await _employeeService_DL.CreateEmployeeBankDetail(tblEmployeeBankDetail);
            EmployeeBankDetailResponseDto employeeBankDetailResponseDto = new EmployeeBankDetailResponseDto();
            if (result != null)
            {
                employeeBankDetailResponseDto.IsSuccessfulEmployeeBankDetail = true;
            }
            else
            {
                employeeBankDetailResponseDto.Errors = new List<string>();
            }
            return employeeBankDetailResponseDto;
        }

        public List<EmployeeBankDetailDto> EmployeeBankDetailList()
        {
            List<EmployeeBankDetail> EmployeeFamilyfromdb = _employeeService_DL.EmployeeBankDetailList();
            List<EmployeeBankDetailDto> employeeBankDetailDto = _mapper.Map<List<EmployeeBankDetailDto>>(EmployeeFamilyfromdb);
            return employeeBankDetailDto;
        }


        public List<EmployeeBankDetailFieldDto> EmployeeBankDetailListByEmployeeId(Guid EmployeeId)
        {
            List<EmployeeBankDetail> EmployeebankDetailFromdb = _employeeService_DL.EmployeeBankDetailListByEmployeeId(EmployeeId);
            List<EmployeeBankDetailFieldDto> employeeBankDetailDto = _mapper.Map<List<EmployeeBankDetailFieldDto>>(EmployeebankDetailFromdb);
            return employeeBankDetailDto;
        }




        public async Task<EmployeeBankDetailDto> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId)
        {
            var employeeBankDetailrequest = await _employeeService_DL.EmployeeBankDetailById(GuidEmployeeBankDetailsId);
            EmployeeBankDetailDto employeeBankDetailDto = _mapper.Map<EmployeeBankDetailDto>(employeeBankDetailrequest);
            return employeeBankDetailDto;
        }


        public async Task<EmployeeBankDetailResponseDto> EmployeeBankDetailUpdate(EmployeeBankDetailDto employeeBankDetailDto)
        {
            EmployeeBankDetail tblEmployeeBankDetail = _mapper.Map<EmployeeBankDetail>(employeeBankDetailDto);

            var result = await _employeeService_DL.EmployeeBankDetailUpdate(tblEmployeeBankDetail);
            EmployeeBankDetailResponseDto employeeBankDetailResponseDto = new EmployeeBankDetailResponseDto();
            if (result != null)
            {
                employeeBankDetailResponseDto.IsSuccessfulEmployeeBankDetail = true;
            }
            else
            {
                employeeBankDetailResponseDto.Errors = new List<string>();
            }
            return employeeBankDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId)
        {
            var EmployeeBankDetailToDelet = await _employeeService_DL.DeleteEmployeeBankDetail(GuidEmployeeBankDetailsId);
            return EmployeeBankDetailToDelet != null;
        }



        //// Employe Family  Detail.................x......x...........x..............x......x.........x..
         

        public async Task<EmployeeFamilyDetailResponseDto> CreateEmployeeFamilyDetail(EmployeeFamilyDetailDto obj_EmployeeFamilyDetailDto)
        {
            var employeeFamilyDetail = _mapper.Map<EmployeeFamilyDetail>(obj_EmployeeFamilyDetailDto);
            var result = await _employeeService_DL.CreateEmployeeFamilyDetail(employeeFamilyDetail);
            EmployeeFamilyDetailResponseDto employeeFamilyDetailResponseDto = new EmployeeFamilyDetailResponseDto();
            if (result != null)
            {
                employeeFamilyDetailResponseDto.IsSuccessfulEmployeeFamily = true;
            }
            else
            {
                employeeFamilyDetailResponseDto.Errors = new List<string>();
            }
            return employeeFamilyDetailResponseDto;
        }

        public List<EmployeeFamilyDetailDto> EmployeeFamilyDetailList()
        {
            List<EmployeeFamilyDetail> EmployeeFamilyfromdb = _employeeService_DL.EmployeeFamilyDetailList();
            List<EmployeeFamilyDetailDto> employeeFamilyDetailDto = _mapper.Map<List<EmployeeFamilyDetailDto>>(EmployeeFamilyfromdb);
            return employeeFamilyDetailDto;
        }


        public List<EmployeeFamilyDetailDto> EmployeeFamilyDetailListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeeFamilyDetail> EmployeeFamilyDetailFromdb = _employeeService_DL.EmployeeFamilyDetailListbyEmployeeId(EmployeeId);
            List<EmployeeFamilyDetailDto> employeeFamilyDetailDto = _mapper.Map<List<EmployeeFamilyDetailDto>>(EmployeeFamilyDetailFromdb);
            return employeeFamilyDetailDto;
        }




        public async Task<EmployeeFamilyDetailDto> EmployeeFamilyDetailById(Guid Id)
        {
            var employeeDetailrequest = await _employeeService_DL.EmployeeFamilyDetailById(Id);
            EmployeeFamilyDetailDto employeeFamilyDetailDto = _mapper.Map<EmployeeFamilyDetailDto>(employeeDetailrequest);
            return employeeFamilyDetailDto;
        }


        public async Task<EmployeeFamilyDetailResponseDto> EmployeeFamilyDetailUpdate(EmployeeFamilyDetailDto employeeFamilyDetailDto)
        {
            EmployeeFamilyDetail employeeFamilyDetail = _mapper.Map<EmployeeFamilyDetail>(employeeFamilyDetailDto);

            var result = await _employeeService_DL.EmployeeFamilyDetailUpdate(employeeFamilyDetail);
            EmployeeFamilyDetailResponseDto employeeFamilyDetailResponseDto = new EmployeeFamilyDetailResponseDto();
            if (result != null)
            {
                employeeFamilyDetailResponseDto.IsSuccessfulEmployeeFamily = true;
            }
            else
            {
                employeeFamilyDetailResponseDto.Errors = new List<string>();
            }
            return employeeFamilyDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeFamilyDetail(Guid Id)
        {
            var EmployeeFamilyDetailToDelet = await _employeeService_DL.DeleteEmployeeFamilyDetail(Id);
            return EmployeeFamilyDetailToDelet != null;
        }


        //// Employe Education  Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeEducationDetailResponseDto> CreateEmployeeEducationDetail(EmployeeEducationDetailDto obj_EmployeeEducationDetailDto)
        {
            var employeeEducationDetail = _mapper.Map<EmployeeEducationDetail>(obj_EmployeeEducationDetailDto);
            var result = await _employeeService_DL.CreateEmployeeEducationDetail(employeeEducationDetail);
            EmployeeEducationDetailResponseDto employeeEducationDetailResponseDto = new EmployeeEducationDetailResponseDto();
            if (result != null)
            {
                employeeEducationDetailResponseDto.IsSuccessfulEmployeeEducationDetail = true;
            }
            else
            {
                employeeEducationDetailResponseDto.Errors = new List<string>();
            }
            return employeeEducationDetailResponseDto;
        }

        public List<EmployeeEducationDetailDto> EmployeeEducationDetailList()
        {
            List<EmployeeEducationDetail> EmployeeEducationfromdb = _employeeService_DL.EmployeeEducationDetailList();
            List<EmployeeEducationDetailDto> employeeEducationDetailDto = _mapper.Map<List<EmployeeEducationDetailDto>>(EmployeeEducationfromdb);
            return employeeEducationDetailDto;
        }


        public List<EmployeeEducationDetailDto> EmployeeEductionDetailListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeeEducationDetail> EmployeeEducationDetailFromdb = _employeeService_DL.EmployeeEductionDetailListbyEmployeeId(EmployeeId);
            List<EmployeeEducationDetailDto> employeeEducationDetailDto = _mapper.Map<List<EmployeeEducationDetailDto>>(EmployeeEducationDetailFromdb);
            return employeeEducationDetailDto;
        }




        public async Task<EmployeeEducationDetailDto> EmployeeEducationDetailById(Guid Id)
        {
            var employeeDetailrequest = await _employeeService_DL.EmployeeEducationDetailById(Id);
            EmployeeEducationDetailDto employeeEducationDetailDto = _mapper.Map<EmployeeEducationDetailDto>(employeeDetailrequest);
            return employeeEducationDetailDto;
        }


        public async Task<EmployeeEducationDetailResponseDto> EmployeeEducationDetailUpdate(EmployeeEducationDetailDto employeeEducationDetailDto)
        {
            EmployeeEducationDetail employeeEducationDetail = _mapper.Map<EmployeeEducationDetail>(employeeEducationDetailDto);

            var result = await _employeeService_DL.EmployeeEducationDetailUpdate(employeeEducationDetail);
            EmployeeEducationDetailResponseDto employeeEducationDetailResponseDto = new EmployeeEducationDetailResponseDto();
            if (result != null)
            {
                employeeEducationDetailResponseDto.IsSuccessfulEmployeeEducationDetail = true;
            }
            else
            {
                employeeEducationDetailResponseDto.Errors = new List<string>();
            }
            return employeeEducationDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeEducationDetail(Guid Id)
        {
            var EmployeeEducationDetailToDelet = await _employeeService_DL.DeleteEmployeeEducationDetail(Id);
            return EmployeeEducationDetailToDelet != null;
        }



        //// Employe Personal  Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeePersonalDetailResponseDto> CreateEmployeePersonalDetail(EmployeePersonalDetailDto obj_employeePersonalDetailDto)
        {
            var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(obj_employeePersonalDetailDto);
            var result = await _employeeService_DL.CreateEmployeePersonalDetail(employeePersonalDetail);
            EmployeePersonalDetailResponseDto employeePersonalDetailResponse = new EmployeePersonalDetailResponseDto();
            if (result != null)
            {
                employeePersonalDetailResponse.IsSuccessfulEmployeePersonalDetailDto = true;
            }
            else
            {
                employeePersonalDetailResponse.Errors = new List<string>();
            }
            return employeePersonalDetailResponse;
        }

        public List<EmployeePersonalDetailDto> EmployeePersonalDetailList()
        {
            List<EmployeePersonalDetail> EmployeePersonalfromdb = _employeeService_DL.EmployeePersonalDetailList();
            List<EmployeePersonalDetailDto> employeePersonalDetailDto = _mapper.Map<List<EmployeePersonalDetailDto>>(EmployeePersonalfromdb);
            return employeePersonalDetailDto;
        }


        public List<EmployeePersonalDetailFieldDto> EmployeePersonalDetailFieldDtoListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeePersonalDetail> EmployeePersonalDetailFromdb = _employeeService_DL.EmployeePersonalDetailFieldDtoListbyEmployeeId(EmployeeId);
            List<EmployeePersonalDetailFieldDto> employeePersonalDetailFieldDtos = _mapper.Map<List<EmployeePersonalDetailFieldDto>>(EmployeePersonalDetailFromdb);
            return employeePersonalDetailFieldDtos;
        }




        public async Task<EmployeePersonalDetailDto> EmployeePersonalDetailById(Guid Id)
        {
            var employeeDetailrequest = await _employeeService_DL.EmployeePersonalDetailById(Id);
            EmployeePersonalDetailDto employeePersonalDetailDto = _mapper.Map<EmployeePersonalDetailDto>(employeeDetailrequest);
            return employeePersonalDetailDto;
        }


        public async Task<EmployeePersonalDetailResponseDto> EmployeePersonalDetailUpdate(EmployeePersonalDetailDto employeePersonalDetailDto)
        {
            EmployeePersonalDetail employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(employeePersonalDetailDto);

            var result = await _employeeService_DL.EmployeePersonalDetailUpdate(employeePersonalDetail);
            EmployeePersonalDetailResponseDto employeePersonalDetailResponse = new EmployeePersonalDetailResponseDto();
            if (result != null)
            {
                employeePersonalDetailResponse.IsSuccessfulEmployeePersonalDetailDto = true;
            }
            else
            {
                employeePersonalDetailResponse.Errors = new List<string>();
            }
            return employeePersonalDetailResponse;
        }

        public async Task<bool> DeleteEmployeePersonalDetail(Guid Id)
        {
            var EmployeepersonalDetailToDelet = await _employeeService_DL.DeleteEmployeePersonalDetail(Id);
            return EmployeepersonalDetailToDelet != null;
        }





        //// Employe  Identification  Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeIdentificationProofResponseDto> CreateEmployeeIdentificationDetail(EmployeeIdentificationProofDto employeeIdentificationProofDto)
        {
            var employeeIdentificationProof = _mapper.Map<EmployeeIdentificationProof>(employeeIdentificationProofDto);
            var result = await _employeeService_DL.CreateEmployeeIdentificationDetail(employeeIdentificationProof);
            EmployeeIdentificationProofResponseDto employeeIdentificationProofResponse = new EmployeeIdentificationProofResponseDto();
            if (result != null)
            {
                employeeIdentificationProofResponse.IsSuccessfulEmployeeIdentificationProof = true;
            }
            else
            {
                employeeIdentificationProofResponse.Errors = new List<string>();
            }
            return employeeIdentificationProofResponse;
        }

        public List<EmployeeIdentificationProofDto> EmployeeIdentificationDetailList()
        {
            List<EmployeeIdentificationProof> EmployeeIdentificationfromdb = _employeeService_DL.EmployeeIdentificationDetailList();
            List<EmployeeIdentificationProofDto> employeeIdentificationProofDtos = _mapper.Map<List<EmployeeIdentificationProofDto>>(EmployeeIdentificationfromdb);
            return employeeIdentificationProofDtos;
        }


        public List<EmployeeIdentificationProofDto> EmployeeIdentificationDetailListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeeIdentificationProof> EmployeeIdentificationDetailFromdb = _employeeService_DL.EmployeeIdentificationDetailListbyEmployeeId(EmployeeId);
            List<EmployeeIdentificationProofDto> employeeIdentificationProofDtos = _mapper.Map<List<EmployeeIdentificationProofDto>>(EmployeeIdentificationDetailFromdb);
            
            // Ensure all identification numbers are decrypted in the DTO
            foreach (var dto in employeeIdentificationProofDtos)
            {
                if (!string.IsNullOrWhiteSpace(dto.EmployeeIdentificationNo))
                {
                    try
                    {
                        // Check if it looks like encrypted data (base64 encoded)
                        // If it's already decrypted, Decrypt will throw or return garbage, so try-catch handles it
                        dto.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(dto.EmployeeIdentificationNo);
                    }
                    catch
                    {
                        // If decryption fails, assume it's already decrypted or invalid, keep as is
                    }
                }
            }
            
            return employeeIdentificationProofDtos;
        }




        public async Task<EmployeeIdentificationProofDto> EmployeeIdentificationDetailById(Guid Id)
        {
            var employeeDetailrequest = await _employeeService_DL.EmployeeIdentificationDetailById(Id);
            EmployeeIdentificationProofDto employeeIdentificationProofDto = _mapper.Map<EmployeeIdentificationProofDto>(employeeDetailrequest);
            return employeeIdentificationProofDto;
        }


        public async Task<EmployeeIdentificationProofResponseDto> EmployeeIdentificationDetailUpdate(EmployeeIdentificationProofDto employeeIdentificationProofDto)
        {
            EmployeeIdentificationProof employeeIdentificationProof = _mapper.Map<EmployeeIdentificationProof>(employeeIdentificationProofDto);

            var result = await _employeeService_DL.EmployeeIdentificationDetailUpdate(employeeIdentificationProof);
            EmployeeIdentificationProofResponseDto employeeIdentificationProofResponse = new EmployeeIdentificationProofResponseDto();
            if (result != null)
            {
                employeeIdentificationProofResponse.IsSuccessfulEmployeeIdentificationProof = true;
            }
            else
            {
                employeeIdentificationProofResponse.Errors = new List<string>();
            }
            return employeeIdentificationProofResponse;
        }

        public async Task<bool> DeleteEmployeeIdentificationDetail(Guid Id)
        {
            var EmployeeIdentificationDetailToDelet = await _employeeService_DL.DeleteEmployeeIdentificationDetail(Id);
            return EmployeeIdentificationDetailToDelet != null;
        }






        //// Employee  StatutoryIdentity(.................x......x...........x..............x......x.........x..


        public async Task<EmployeeStatutoryIdentityNoResponseDto> CreateEmployeeStatutoryIdentityNo(EmployeeStatutoryIdentityNoDto employeeStatutoryIdentityNoDto)
        {
            var employeeStatutoryIdentityNo = _mapper.Map<EmployeeStatutoryIdentityNo>(employeeStatutoryIdentityNoDto);
            var result = await _employeeService_DL.CreateEmployeeStatutoryIdentityNo(employeeStatutoryIdentityNo);
            EmployeeStatutoryIdentityNoResponseDto employeeStatutoryIdentityNoResponseDto = new EmployeeStatutoryIdentityNoResponseDto();
            if (result != null)
            {
                employeeStatutoryIdentityNoResponseDto.IsSuccessfulEmployeeStatutoryIdentity = true;
            }
            else
            {
                employeeStatutoryIdentityNoResponseDto.Errors = new List<string>();
            }
            return employeeStatutoryIdentityNoResponseDto;
        }

        public List<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityList()
        {
            List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityfromdb = _employeeService_DL.EmployeeStatutoryIdentityList();
            List<EmployeeStatutoryIdentityNoDto> employeeStatutoryIdentityNoDto = _mapper.Map<List<EmployeeStatutoryIdentityNoDto>>(EmployeeStatutoryIdentityfromdb);
            return employeeStatutoryIdentityNoDto;
        }


        public List<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityListbyEmployeeId(Guid EmployeeId)
        {
            List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityfromdb = _employeeService_DL.EmployeeStatutoryIdentityListbyEmployeeId(EmployeeId);
            List<EmployeeStatutoryIdentityNoDto> employeeStatutoryIdentityNoDto = _mapper.Map<List<EmployeeStatutoryIdentityNoDto>>(EmployeeStatutoryIdentityfromdb);
            return employeeStatutoryIdentityNoDto;
        }




        public async Task<EmployeeStatutoryIdentityNoDto> EmployeeStatutoryIdentityById(Guid Id)
        {
            var employeeStatutoryDetailrequest = await _employeeService_DL.EmployeeStatutoryIdentityById(Id);
            EmployeeStatutoryIdentityNoDto employeeStatutoryIdentityNoDto = _mapper.Map<EmployeeStatutoryIdentityNoDto>(employeeStatutoryDetailrequest);
            return employeeStatutoryIdentityNoDto;
        }


        public async Task<EmployeeStatutoryIdentityNoResponseDto> EmployeeStatutoryIdentityUpdate(EmployeeStatutoryIdentityNoDto employeeStatutoryIdentityNoDto)
        {
            EmployeeStatutoryIdentityNo employeeStatutoryIdentity = _mapper.Map<EmployeeStatutoryIdentityNo>(employeeStatutoryIdentityNoDto);

            var result = await _employeeService_DL.EmployeeStatutoryIdentityUpdate(employeeStatutoryIdentity);
            EmployeeStatutoryIdentityNoResponseDto employeeStatutoryIdentityNoResponseDto = new EmployeeStatutoryIdentityNoResponseDto();
            if (result != null)
            {
                employeeStatutoryIdentityNoResponseDto.IsSuccessfulEmployeeStatutoryIdentity = true;
            }
            else
            {
                employeeStatutoryIdentityNoResponseDto.Errors = new List<string>();
            }
            return employeeStatutoryIdentityNoResponseDto;
        }

        public async Task<bool> DeleteEmployeeStatutoryIdentity(Guid Id)
        {
            var EmployeeStatutoryDetailToDelet = await _employeeService_DL.DeleteEmployeeStatutoryIdentity(Id);
            return EmployeeStatutoryDetailToDelet != null;
        }




        //// Employe Family  Identification   ...................x....................................x.................x......x...........x..............x......x.........x..


        public async Task<EmployeeContactDetailsFamilyResponseDto> CreateEmployeeFamilyIdentification(EmployeeFamilyIdentificationProofDto obj_EmployeeFamilyIdentificationProofDto)
        {
            var employeeFamilyidentification = _mapper.Map<EmployeeFamilyIdentificationProof>(obj_EmployeeFamilyIdentificationProofDto);
            var result = await _employeeService_DL.CreateEmployeeFamilyIdentification(employeeFamilyidentification);
            EmployeeContactDetailsFamilyResponseDto employeeContactDetailsFamilyResponseDto = new EmployeeContactDetailsFamilyResponseDto();
            if (result != null)
            {
                employeeContactDetailsFamilyResponseDto.IsSuccessfulEmployeeFamilyContactDetail = true;
            }
            else
            {
                employeeContactDetailsFamilyResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailsFamilyResponseDto;
        }

        public List<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdenficationList()
        {
            List<EmployeeFamilyIdentificationProof> EmployeeFamilyfromdb = _employeeService_DL.EmployeeFamilyIdenficationList();
            List<EmployeeFamilyIdentificationProofDto> employeeFamilyIdentificationProofDtos = _mapper.Map<List<EmployeeFamilyIdentificationProofDto>>(EmployeeFamilyfromdb);
            return employeeFamilyIdentificationProofDtos;
        }


        public List<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdentificationListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            List<EmployeeFamilyIdentificationProof> EmployeeFamilyFromdb = _employeeService_DL.EmployeeFamilyIdentificationListbyEmployeeFamilyId(EmployeeFamilyId);
            List<EmployeeFamilyIdentificationProofDto> employeeFamilyIdentificationProofDtos = _mapper.Map<List<EmployeeFamilyIdentificationProofDto>>(EmployeeFamilyFromdb);
            return employeeFamilyIdentificationProofDtos;
        }


        public async Task<EmployeeFamilyIdentificationProofDto> EmployeeFamilyIdentificationById(Guid EmployeeFamilyIdentificationProofId)
        {
            var employeeFamilyrequest = await _employeeService_DL.EmployeeFamilyIdentificationById(EmployeeFamilyIdentificationProofId);
            EmployeeFamilyIdentificationProofDto employeeFamilyIdentificationProof = _mapper.Map<EmployeeFamilyIdentificationProofDto>(employeeFamilyrequest);
            return employeeFamilyIdentificationProof;
        }


        public async Task<EmployeeContactDetailsFamilyResponseDto> EmployeeFamilyIdentificationUpdate(EmployeeFamilyIdentificationProofDto employeeFamilyIdentificationProof)
        {
            EmployeeFamilyIdentificationProof tblEmployeeFamilyDb = _mapper.Map<EmployeeFamilyIdentificationProof>(employeeFamilyIdentificationProof);

            var result = await _employeeService_DL.EmployeeFamilyIdentificationUpdate(tblEmployeeFamilyDb);
            EmployeeContactDetailsFamilyResponseDto employeeContactDetailsFamilyResponseDto = new EmployeeContactDetailsFamilyResponseDto();
            if (result != null)
            {
                employeeContactDetailsFamilyResponseDto.IsSuccessfulEmployeeFamilyContactDetail = true;
            }
            else
            {
                employeeContactDetailsFamilyResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailsFamilyResponseDto;
        }

        public async Task<bool> DeleteEmployeeFamilyIdentification(Guid EmployeeFamilyIdentificationProofId)
        {
            var EmployeeFamilyToDelet = await _employeeService_DL.DeleteEmployeeFamilyIdentification(EmployeeFamilyIdentificationProofId);
            return EmployeeFamilyToDelet != null;
        }


        //PfPreviousEmployeeDetail........................x................................x......................................x.................................x.....................x


        public async Task<ItPreviousEmploymentResponse> CreatePfPreviousEmployeeDetail(PfPreviousEmployeeDetailDto obj_PfPreviousEmployeeDetailDto)
        {
            var pfPreviousEmployeeDetail = _mapper.Map<PfPreviousEmployeeDetail>(obj_PfPreviousEmployeeDetailDto);
            var result = await _employeeService_DL.CreatePfPreviousEmployeeDetail(pfPreviousEmployeeDetail);
            ItPreviousEmploymentResponse itPreviousEmploymentResponse = new ItPreviousEmploymentResponse();
            if (result != null)
            {
                itPreviousEmploymentResponse.IsSuccessfulItPreviousEmployment = true;
            }
            else
            {
                itPreviousEmploymentResponse.Errors = new List<string>();
            }
            return itPreviousEmploymentResponse;

        }

        public List<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailList()
        {
            List<PfPreviousEmployeeDetail> pfPreviousEmployeeDetails1 = _employeeService_DL.PfPreviousEmployeeDetailList();
            List<PfPreviousEmployeeDetailDto> pfPreviousEmployeeDetails = _mapper.Map<List<PfPreviousEmployeeDetailDto>>(pfPreviousEmployeeDetails1);
            return pfPreviousEmployeeDetails;
        }


        public List<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailListByEmployeeId(Guid EmployeeId)
        {
            List<PfPreviousEmployeeDetail> pfPreviousEmployeeDetails = _employeeService_DL.PfPreviousEmployeeDetailListByEmployeeId(EmployeeId);
            List<PfPreviousEmployeeDetailDto> previousEmployeeDetailDtos = _mapper.Map<List<PfPreviousEmployeeDetailDto>>(pfPreviousEmployeeDetails);
            return previousEmployeeDetailDtos;
        }


        public async Task<PfPreviousEmployeeDetailDto> PfPreviousEmployeeDetailById(Guid PfPreviousEmployeeDetailId)
        {
            var PfEmployeePreviousDetail = await _employeeService_DL.PfPreviousEmployeeDetailById(PfPreviousEmployeeDetailId);
            PfPreviousEmployeeDetailDto previousEmployeeDetailDto = _mapper.Map<PfPreviousEmployeeDetailDto>(PfEmployeePreviousDetail);
            return previousEmployeeDetailDto;
        }

        public async Task<ItPreviousEmploymentResponse> PfPreviousEmployeeDetailUpdate(PfPreviousEmployeeDetailDto pfPreviousEmployeeDetail)
        {
            PfPreviousEmployeeDetail pfPreviousEmployee = _mapper.Map<PfPreviousEmployeeDetail>(pfPreviousEmployeeDetail);

            var result = await _employeeService_DL.PfPreviousEmployeeDetailUpdate(pfPreviousEmployee);
            ItPreviousEmploymentResponse itPreviousEmploymentResponse = new ItPreviousEmploymentResponse();
            if (result != null)
            {
                itPreviousEmploymentResponse.IsSuccessfulItPreviousEmployment = true;
            }
            else
            {
                itPreviousEmploymentResponse.Errors = new List<string>();
            }
            return itPreviousEmploymentResponse;
        }

        public async Task<bool> DeletePfPreviousEmployeeDetail(Guid PfPreviousEmployeeDetailId)
        {
            var deletePreviousEmployment = await _employeeService_DL.DeletePfPreviousEmployeeDetail(PfPreviousEmployeeDetailId);
            return deletePreviousEmployment != null;

        }



  
        public async Task<List<string>> GetAllEmployeeEmailsAsync()
        {
            return await _employeeService_DL.GetAllEmployeeEmailsAsync();
        }

        public async Task<List<EmployeeNameCodeDto>> GetEmployeeNamesWithCodesAsync()
        {
            var employees = await _employeeService_DL.GetEmployeeNamesWithCodesAsync();

            return employees.Select(e => new EmployeeNameCodeDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeCode = e.EmployeeCode,
                EmployeeName = e.EmployeeName
            }).ToList();
        }

        public List<EmployeeDocumentImagesDto> GetEmployeeDocuments(Guid employeeId)
        {
            var result = _employeeService_DL.GetEmployeeDocumentsbyEmployeeId(employeeId);

            var documentList = result.Select(emp => new EmployeeDocumentImagesDto
            {
                EmployeeId = emp.EmployeeId,
                CreatedDate = emp.CreatedDate,

                EmployeeMarksheetImages = emp.EmployeeEducationDetails?
                                            .Where(e => !string.IsNullOrEmpty(e.EmployeeMarksheetImage))
                                            .Select(e => e.EmployeeMarksheetImage).ToList() ?? new List<string?>(),

                EmployeeQualification = emp.EmployeeEducationDetails?
                                            .Where(e => !string.IsNullOrEmpty(e.EmployeeQualification))
                                            .Select(e => e.EmployeeQualification).ToList() ?? new List<string?>(),

                EmployeeIdentificationImages = emp.EmployeeIdentificationProofs?
                                            .Where(p => !string.IsNullOrEmpty(p.EmployeeIdentificationProofImage))
                                            .Select(p => p.EmployeeIdentificationProofImage).ToList() ?? new List<string?>(),

                EmployeeIdentificationType = emp.EmployeeIdentificationProofs?
                                            .Where(p => !string.IsNullOrEmpty(p.EmployeeIdentificationType))
                                            .Select(p => p.EmployeeIdentificationType).ToList() ?? new List<string?>(),

                EmployeeFamilyIdentificationType = emp.EmployeeFamilyDetails?
                                            .SelectMany(f => f.EmployeeFamilyIdentificationProofs)
                                            .Where(f => !string.IsNullOrEmpty(f.EmployeeFamilyIdentificationType))
                                            .Select(f => f.EmployeeFamilyIdentificationType).ToList() ?? new List<string?>(),

                EmployeeFamilyIdentificationProofImage = emp.EmployeeFamilyDetails?
                                            .SelectMany(f => f.EmployeeFamilyIdentificationProofs)
                                            .Where(f => !string.IsNullOrEmpty(f.EmployeeFamilyIdentificationProofImage))
                                            .Select(f => f.EmployeeFamilyIdentificationProofImage).ToList() ?? new List<string?>()

            }).ToList();

            return documentList;
        }




        public async Task<List<EmployeeFamilyDetail>> BulkInsertFamilyDetails(List<EmployeeFamilyBulkDto> employeeFamilies)
        {
            List<EmployeeFamilyDetail> allFamilies = new();

            foreach (var empFamily in employeeFamilies)
            {
                foreach (var f in empFamily.FamilyDetails)
                {
                    var familyEntity = new EmployeeFamilyDetail
                    {
                        EmployeeFamilyId = Guid.NewGuid(),
                        MemberName = f.MemberName,
                        MemberRelation = f.MemberRelation,
                        MemberDob = f.MemberDob,
                        Status = f.Status
                    };
                    allFamilies.Add(familyEntity);
                }
            }

            return await _employeeService_DL.BulkInsertFamilyDetails(allFamilies);
        }







        public async Task<List<NomineeWithContactDto>> GetNomineesWithContactsAsync(Guid employeeId)
        {
            var nominees = await _employeeService_DL.GetAllNomineeTypesAsync();
            var contacts = await _employeeService_DL.GetAllContactDetailsAsync();

            var filteredNominees = nominees
                .Where(n => n.NomineeType == "Friend")
                .ToList();

            var result = filteredNominees.Select(n => new NomineeWithContactDto
            {
                EmployeeNomineeTypeId = n.EmployeeNomineeTypeId,
                NomineeType = n.NomineeType,
                Contacts = contacts
                    .Where(c => c.EmployeeFamilyDetail.EmployeeBasicDetail.EmployeeId == employeeId) 
                    .Select(c => new NomineeContactDto
                    {
                        PrimaryMobileNo = c.PrimaryMobileNo,
                        SecondaryMobileNo = c.SecondaryMobileNo,
                        WorkEmailId = c.WorkEmailId,
                        PersonalEmailId = c.PersonalEmailId
                    }).ToList()
            }).ToList();

            return result;
        }

        public async Task<ActiveEmployeeIdsDto> GetActiveEmployeeIdsAsync(Guid employeeId)
        {
            return await _employeeService_DL.GetActiveEmployeeIdsAsync(employeeId);
        }

        public async Task<List<ActiveEmployeeIdsDto>> GetAllActiveEmployeeIdsAsync()
        {
            return await _employeeService_DL.GetAllActiveEmployeeIdsAsync();
        }








    }
}
