using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {

        private readonly IMenu_BL _Menu_BL;
        public MenuController(IMenu_BL Menu_BL)
        {
            _Menu_BL = Menu_BL;
        }

        [HttpPost("CreateMenuMaster")]
        public async Task<IActionResult> CreateMenuMaster([FromBody] MenuMasterDto menuMasterDto)
        {
            if (menuMasterDto == null || !ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _Menu_BL.CreateMenuMaster(menuMasterDto);


            if (!result.IsSuccessfulMenuMaster)
            {

                return BadRequest(new MenuMasterResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("MenuMasterList")]
        public List<MenuMasterFieldDto> MenuMasterList()
        {
            return _Menu_BL.MenuMasterList();
        }

        [HttpGet("MenuMasterById")]

        public async Task<ActionResult<MenuMasterFieldDto>> MenuMasterById(Guid MenubyId)
        {
            var Menu = await _Menu_BL.MenuMasterById(MenubyId);
            if (Menu == null)
            {
                return NotFound("invalid Id");
            }
            return (Menu);
        }


        [HttpPut("MenuMasterUpdate")]
        public async Task<ActionResult> MenuMasterUpdate([FromBody] MenuMasterDto menuMasterDto)
        {
            if (menuMasterDto.MenuID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _Menu_BL.MenuMasterUpdate(menuMasterDto);
            return NoContent();
        }



        [HttpDelete("DeleteMenuMaster")]
        public async Task<bool> DeleteMenuMaster(Guid MenubyId)
        {
            var MenuToDelete = await _Menu_BL.DeleteMenuMaster(MenubyId);

            return MenuToDelete;

        }



    }
}
