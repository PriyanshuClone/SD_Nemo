using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LeavesController : ControllerBase
    {
        private readonly ILeaves_BL _leaves_BL;
        public LeavesController(ILeaves_BL leaves_BL)
        {
            _leaves_BL = leaves_BL;
        }
        //LeavesType

        [HttpGet("LeavesTypeList")]
        public List<LeavesTypeRequestDto> LeavesTypeList()
        {
            return _leaves_BL.LeavesTypeList();
        }


        [HttpGet("LeavesTypeById")]
        public async Task<ActionResult<LeavesTypeRequestDto>> LeavesTypeById(Guid leavesTypeId)
        {
            var leavesTypeRequestDto = await _leaves_BL.LeavesTypeById(leavesTypeId);
            if (leavesTypeRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (leavesTypeRequestDto);
        }

        [HttpPut("LeavesTypeUpdate")]
        public async Task<ActionResult> LeavesTypeUpdate([FromBody] LeavesTypeRequestDto leavesTypeRequestDto)
        {

            await _leaves_BL.LeavesTypeUpdate(leavesTypeRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteLeavesType")]
        public async Task<bool> DeleteLeavesType(Guid leavesTypeId)
        {
            var leavesTypeToDelete = await _leaves_BL.DeleteLeavesType(leavesTypeId);

            return leavesTypeToDelete;
        }


        // LeavesPolicy

        [HttpGet("LeavesPolicyList")]
        public List<LeavesPolicyRequestDto> LeavesPolicyList()
        {
            return _leaves_BL.LeavesPolicyList();
        }


        [HttpGet("LeavesPolicyById")]
        public async Task<ActionResult<LeavesPolicyRequestDto>> LeavesPolicyById(Guid leavesPolicyId)
        {
            var leavesPolicyRequestDto = await _leaves_BL.LeavesPolicyById(leavesPolicyId);
            if (leavesPolicyRequestDto == null)
            {
                return NotFound("invalid Id");
            }
            return (leavesPolicyRequestDto);
        }

        [HttpPut("LeavesPolicyUpdate")]
        public async Task<ActionResult> LeavesPolicyUpdate([FromBody] LeavesPolicyRequestDto leavesPolicyRequestDto)
        {

            await _leaves_BL.LeavesPolicyUpdate(leavesPolicyRequestDto);
            return NoContent();
        }


        [HttpDelete("DeleteLeavesPolicy")]
        public async Task<bool> DeleteLeavesPolicy(Guid leavesPolicyId)
        {
            var leavesPolicyToDelete = await _leaves_BL.DeleteLeavesPolicy(leavesPolicyId);

            return leavesPolicyToDelete;
        }

    }
}
