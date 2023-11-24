using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService_BL _employeeService_BL;
        public EmployeeController(IEmployeeService_BL employeeService_BL)
        {
            _employeeService_BL = employeeService_BL;
        }


        [HttpPost("CreateEmployeeBasicDetail")]
        public async Task<IActionResult> CreateEmployeeBasicDetail([FromBody] EmployeeBasicDetailRequestDto obj_EmployeeBasicDetailRequestDto)
        {
            if (obj_EmployeeBasicDetailRequestDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeBasicDetail(obj_EmployeeBasicDetailRequestDto);


            if (!result.IsSuccessfulEmployeeBasicDetail)
            {

                return BadRequest(new EmployeeBasicDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeBasicDetailList")]
        public List<EmployeeBasicDetailRequestDto> EmployeeBasicDetailList()
        {
            return _employeeService_BL.EmployeeBasicDetailList();
        }


        [HttpGet("EmployeeBasicDetailById")]

        public async Task<ActionResult<EmployeeBasicDetailRequestDto>> EmployeeBasicDetailById(Guid GuidEmployeeId)
        {
            var employeeBasicDetailRequestDto = await _employeeService_BL.EmployeeBasicDetailById(GuidEmployeeId);
            if (employeeBasicDetailRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeBasicDetailRequestDto);
        }


        [HttpPut("EmployeeBasicDetailUpdate")]
        public async Task<ActionResult> EmployeeBasicDetailUpdate([FromBody] EmployeeBasicDetailRequestDto employeeBasicDetailRequestDto)
        {
            if (employeeBasicDetailRequestDto.Id == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeBasicDetailUpdate(employeeBasicDetailRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeBasicDetail")]
        public async Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId)
        {
            var employeeBasicDetailToDelet = await _employeeService_BL.DeleteEmployeeBasicDetail(GuidEmployeeId);

            return employeeBasicDetailToDelet;

        }


        //// Employe Contact Detail.................x......x...........x..............x......x.........x..





        [HttpPost("CreateEmployeeContactDetail")]
        public async Task<IActionResult> CreateEmployeeContactDetail([FromBody] EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            if (obj_EmployeeContactDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeContactDetail(obj_EmployeeContactDetailDto);


            if (!result.IsSuccessfulEmployeeContactDetail)
            {

                return BadRequest(new EmployeeContactDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeContactDetailList")]
        public List<EmployeeContactDetailDto> EmployeeContactDetailList()
        {
            return _employeeService_BL.EmployeeContactDetailList();
        }


        [HttpGet("EmployeeContactDetailById")]

        public async Task<ActionResult<EmployeeContactDetailDto>> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId)
        {
            var employeeContactDetailDto = await _employeeService_BL.EmployeeContactDetailById(GuidEmployeeContactDetailsId);
            if (employeeContactDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeContactDetailDto);
        }


        [HttpPut("EmployeeContactDetailUpdate")]
        public async Task<ActionResult> EmployeeContactDetailUpdate([FromBody] EmployeeContactDetailDto employeeContactDetailDto)
        {
            if (employeeContactDetailDto.Id == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeContactDetailUpdate(employeeContactDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeContactDetail")]
        public async Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId)
        {
            var employeeContactDetailToDelet = await _employeeService_BL.DeleteEmployeeContactDetail(GuidEmployeeContactDetailsId);

            return employeeContactDetailToDelet;

        }



        //// Employe Family Contact Detail.................x......x...........x..............x......x.........x..





        [HttpPost("CreateEmployeeFamilyDetail")]
        public async Task<IActionResult> CreateEmployeeFamilyDetail([FromBody] EmployeeContactDetailsFamilyDto obj_EmployeeContactDetailsFamilyDto)
        {
            if (obj_EmployeeContactDetailsFamilyDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeFamilyDetail(obj_EmployeeContactDetailsFamilyDto);


            if (!result.IsSuccessfulEmployeeFamilyContactDetail)
            {

                return BadRequest(new EmployeeContactDetailsFamilyResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeFamilyDetailList")]
        public List<EmployeeContactDetailsFamilyDto> EmployeeFamilyDetailList()
        {
            return _employeeService_BL.EmployeeFamilyDetailList();
        }


        [HttpGet("EmployeeFamilyDetailById")]

        public async Task<ActionResult<EmployeeContactDetailsFamilyDto>> EmployeeFamilyDetailById(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var employeeContactDetailsFamilyDto = await _employeeService_BL.EmployeeFamilyDetailById(GuidEmployeeContactDetailsFamilyId);
            if (employeeContactDetailsFamilyDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeContactDetailsFamilyDto);
        }


        [HttpPut("EmployeeFamilyDetailUpdate")]
        public async Task<ActionResult> EmployeeFamilyDetailUpdate([FromBody] EmployeeContactDetailsFamilyDto employeeContactDetailsFamilyDto)
        {
            if (employeeContactDetailsFamilyDto.Id == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeFamilyDetailUpdate(employeeContactDetailsFamilyDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeFamilyDetail")]
        public async Task<bool> DeleteEmployeeFamilyDetail(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var employeeFamilyDetailToDelet = await _employeeService_BL.DeleteEmployeeFamilyDetail(GuidEmployeeContactDetailsFamilyId);

            return employeeFamilyDetailToDelet;

        }


        //// Employe Bank Detail.................x......x...........x..............x......x.........x..

         

        [HttpPost("CreateEmployeeBankDetail")]
        public async Task<IActionResult> CreateEmployeeBankDetail([FromBody] EmployeeBankDetailDto obj_EmployeeBankDetailDto)
        {
            if (obj_EmployeeBankDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeBankDetail(obj_EmployeeBankDetailDto);


            if (!result.IsSuccessfulEmployeeBankDetail)
            {

                return BadRequest(new EmployeeBankDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeBankDetailList")]
        public List<EmployeeBankDetailDto> EmployeeBankDetailList()
        {
            return _employeeService_BL.EmployeeBankDetailList();
        }


        [HttpGet("EmployeeBankDetailById")]

        public async Task<ActionResult<EmployeeBankDetailDto>> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId)
        {
            var employeeBankDetailDto = await _employeeService_BL.EmployeeBankDetailById(GuidEmployeeBankDetailsId);
            if (employeeBankDetailDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeBankDetailDto);
        }


        [HttpPut("EmployeeBankDetailUpdate")]
        public async Task<ActionResult> EmployeeBankDetailUpdate([FromBody] EmployeeBankDetailDto employeeBankDetailDto)
        {
            if (employeeBankDetailDto.Id == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeBankDetailUpdate(employeeBankDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeBankDetail")]
        public async Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId)
        {
            var employeeBankDetailToDelet = await _employeeService_BL.DeleteEmployeeBankDetail(GuidEmployeeBankDetailsId);

            return employeeBankDetailToDelet;

        }

        //// Employe Family  Detail.................x......x...........x..............x......x.........x..

        [HttpPost("CreateEmployeeFamily")]
        public async Task<IActionResult> CreateEmployeeFamily([FromBody] EmployeeFamilyDetailDto obj_EmployeeFamilyDetailDto)
        {
            if (obj_EmployeeFamilyDetailDto == null || !ModelState.IsValid)
                return BadRequest();
            var result = await _employeeService_BL.CreateEmployeeFamily(obj_EmployeeFamilyDetailDto);


            if (!result.IsSuccessfulEmployeeFamily)
            {

                return BadRequest(new EmployeeFamilyDetailResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }

        [HttpGet("EmployeeFamilyList")]
        public List<EmployeeFamilyDetailDto> EmployeeFamilyList()
        {
            return _employeeService_BL.EmployeeFamilyList();
        }


        [HttpGet("EmployeeFamilyById")]

        public async Task<ActionResult<EmployeeFamilyDetailDto>> EmployeeFamilyById(Guid Id)
        {
            var employeeDto = await _employeeService_BL.EmployeeFamilyById(Id);
            if (employeeDto == null)
            {
                return NotFound("invalid Id");
            }
            return (employeeDto);
        }


        [HttpPut("EmployeeFamilyUpdate")]
        public async Task<ActionResult> EmployeeFamilyUpdate([FromBody] EmployeeFamilyDetailDto employeeFamilyDetailDto)
        {
            if (employeeFamilyDetailDto.Id == null)
            {
                return BadRequest();
            }
            await _employeeService_BL.EmployeeFamilyUpdate(employeeFamilyDetailDto);
            return NoContent();
        }


        [HttpDelete("DeleteEmployeeFamily")]
        public async Task<bool> DeleteEmployeeFamily(Guid Id)
        {
            var employeeBankDetailToDelet = await _employeeService_BL.DeleteEmployeeFamily(Id);

            return employeeBankDetailToDelet;

        }


    }

}
