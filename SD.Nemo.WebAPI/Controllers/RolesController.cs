using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
using Microsoft.AspNetCore.Rewrite;
using SD.Nemo.DAL.Data;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;

namespace SD.Nemo.WebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoles_BL _roles_BL;
        public RolesController(IRoles_BL roles_BL)
        {
            _roles_BL = roles_BL;
        }

        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole([FromBody] RolesRequestDto role)
        {
            if (role == null || !ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _roles_BL.CreateRole(role);


            if (!result.IsSuccessfulRoles)
            {

                return BadRequest(new RolesResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("RoleList")]
        public List<RolesRequestDto> RoleList()
        {
            return _roles_BL.RoleList();
        }

        [HttpGet("RoleById")]

        public async Task<ActionResult<RolesRequestDto>> RoleById(string RoleById)
        {
            var roleById = await _roles_BL.RoleById(RoleById);
            if (roleById == null)
            {
                return NotFound("invalid Id");
            }
            return (roleById);
        }


        [HttpPut("RoleUpdate")]
        public async Task<ActionResult> RoleUpdate([FromBody] RolesRequestDto role)
        {
            if (role.Id == null || !ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _roles_BL.RoleUpdate(role);
            return NoContent();
        }


        [HttpDelete("DeleteRole")]
        public async Task<bool> DeleteRole(string RoleById)
        {
            var RoleToDelete = await _roles_BL.DeleteRole(RoleById);

            return RoleToDelete;

        }
        //[Route("api/[controller]/[action]")]
        //[ApiController]
        //public class RolesController : Controller
        //{
        //    private readonly UserManager<TblEmployee> _userManager;
        //    private readonly SD_NemoDbContext _SD_NemoDbContext;
        //    private readonly RoleManager<IdentityRole> _roleManager;

        //    public RolesController(UserManager<TblEmployee> userManager, SD_NemoDbContext SD_NemoDbContext, 
        //        RoleManager<IdentityRole> roleManager)
        //    {
        //        _userManager = userManager;
        //        _SD_NemoDbContext = SD_NemoDbContext;
        //        _roleManager = roleManager;
        //    }

        //    // List all the Roles created by Users
        //    //[HttpGet]
        //    //public IActionResult Index()
        //    //{
        //    //    var roles = _roleManager.Roles;
        //    //    return View(roles);
        //    //}

        //    [HttpGet]
        //    public IActionResult Create()
        //    {
        //        return View();
        //    }

        //    [HttpPost]
        //    public async Task<IActionResult> Create(IdentityRole model)
        //    {
        //        // avoid duplicate role
        //        if (!_roleManager.RoleExistsAsync(model.Name).GetAwaiter().GetResult())
        //        {
        //            _roleManager.CreateAsync(new IdentityRole(model.Name)).GetAwaiter().GetResult();
        //        }
        //        return RedirectToAction("Index");
        //    }

        //    // GET: api/Role
        //    [HttpGet]
        //    public async Task<IActionResult> GetRole()
        //    {
        //        await _roles.GenerateRolesFromPagesAsync();

        //        List<IdentityRole> Items = new List<IdentityRole>();
        //        Items = _roleManager.Roles.ToList();
        //        int Count = Items.Count();
        //        return Ok(new { Items, Count });
        //    }

        //    // GET: api/Role
        //    [HttpGet("[action]/{id}")]
        //    public async Task<IActionResult> GetRoleByApplicationUserId([FromRoute] string id)
        //    {
        //        await _roles.GenerateRolesFromPagesAsync();
        //        var user = await _userManager.FindByIdAsync(id);
        //        var roles = _roleManager.Roles.ToList();
        //        List<UserRoleViewModel> Items = new List<UserRoleViewModel>();
        //        int count = 1;
        //        foreach (var item in roles)
        //        {
        //            bool isInRole = (await _userManager.IsInRoleAsync(user, item.Name)) ? true : false;
        //            Items.Add(new UserRoleViewModel { CounterId = count, ApplicationUserId = id, RoleName = item.Name, IsHaveAccess = isInRole });
        //            count++;
        //        }

        //        int Count = Items.Count();
        //        return Ok(new { Items, Count });
        //    }

        //    [HttpPost("[action]")]
        //    public async Task<IActionResult> UpdateUserRole([FromBody] CrudViewModel<UserRoleViewModel> payload)
        //    {
        //        UserRoleViewModel userRole = payload.value;
        //        if (userRole != null)
        //        {
        //            var user = await _userManager.FindByIdAsync(userRole.ApplicationUserId);
        //            if (user != null)
        //            {
        //                if (userRole.IsHaveAccess)
        //                {
        //                    await _userManager.AddToRoleAsync(user, userRole.RoleName);
        //                }
        //                else
        //                {
        //                    await _userManager.RemoveFromRoleAsync(user, userRole.RoleName);
        //                }
        //            }
        //        }
        //        return Ok(userRole);
        //    }


        //RoleMaster........................x.............................x..............................x...........................x................................x



        [HttpPost("CreateRoleMaster")]
        public async Task<IActionResult> CreateRoleMaster([FromBody] RoleMasterDto roleMasterDto)
        {
            if (roleMasterDto == null || !ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _roles_BL.CreateRoleMaster(roleMasterDto);


            if (!result.IsSuccessfulRoleMaster)
            {

                return BadRequest(new RoleMasterResponseDto { Errors = result.Errors });
            }

            return StatusCode(200);

        }


        [HttpGet("RoleMasterList")]
        public List<RoleMasterDto> RoleMasterList()
        {
            return _roles_BL.RoleMasterList();
        }

        [HttpGet("RoleMasterById")]

        public async Task<ActionResult<RoleMasterDto>> RoleMasterById(Guid RoleMasterByID)
        {
            var Role = await _roles_BL.RoleMasterById(RoleMasterByID);
            if (Role == null)
            {
                return NotFound("invalid Id");
            }
            return (Role);
        }


        [HttpPut("RoleMasterUpdate")]
        public async Task<ActionResult> RoleMasterUpdate([FromBody] RoleMasterDto roleMasterDto)
        {
            if (roleMasterDto.RoleID == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _roles_BL.RoleMasterUpdate(roleMasterDto);
            return NoContent();
        }



        [HttpDelete("DeleteRoleMaster")]
        public async Task<bool> DeleteRoleMaster(Guid RoleMasterByID)
        {
            var RoleToDelete = await _roles_BL.DeleteRoleMaster(RoleMasterByID);

            return RoleToDelete;

        }






        ///MenuRoleMapping.......................x................................x...............................x.................................x.................................x




        //[HttpPost("CreateMenuRoleMapping")]
        //public async Task<IActionResult> CreateMenuRoleMapping([FromBody] MenuRoleMappingDto menuRoleMappingDto)
        //{
        //    if (menuRoleMappingDto == null || !ModelState.IsValid)
        //        return BadRequest(ModelState);
        //    var result = await _roles_BL.CreateMenuRoleMapping(menuRoleMappingDto);


        //    if (!result.IsSuccessfulMenuMaster)
        //    {

        //        return BadRequest(new MenuMasterResponseDto { Errors = result.Errors });
        //    }

        //    return StatusCode(200);

        //}


        //[HttpGet("MenuMasterList")]
        //public List<MenuRoleMappingDto> MenuMasterRoleMappingList()
        //{
        //    return _roles_BL.MenuMasterRoleMappingList();
        //}

        //[HttpGet("MenuMasterById")]

        //public async Task<ActionResult<MenuRoleMappingDto>> MenuMasterRoleMappingById(Guid MenuRoleMappingId)
        //{
        //    var Menu = await _roles_BL.MenuMasterRoleMappingById(MenuRoleMappingId);
        //    if (Menu == null)
        //    {
        //        return NotFound("invalid Id");
        //    }
        //    return (Menu);
        //}


        //[HttpPut("MenuMasterUpdate")]
        //public async Task<ActionResult> MenuMasterRoleMappingUpdate([FromBody] MenuRoleMappingDto menuRoleMappingDto)
        //{
        //    if (menuRoleMappingDto.MenuRoleMappingId == null || !ModelState.IsValid)
        //    {
        //        return BadRequest();
        //    }
        //    await _roles_BL.MenuMasterRoleMappingUpdate(menuRoleMappingDto);
        //    return NoContent();
        //}



        //[HttpDelete("DeleteMenuMasterRoleMapping")]
        //public async Task<bool> DeleteMenuMasterRoleMapping(Guid MenuRoleMappingId)
        //{
        //    var MenuRoleToDelete = await _roles_BL.DeleteMenuMasterRoleMapping(MenuRoleMappingId);

        //    return MenuRoleToDelete;

        //}







    }
}

