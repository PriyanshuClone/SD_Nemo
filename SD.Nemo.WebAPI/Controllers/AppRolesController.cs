using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SD.Nemo.DAL.Models;
using Microsoft.AspNetCore.Rewrite;

namespace SD.Nemo.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AppRolesController : Controller
    {
        //private readonly UserManager<ApplicationUser> _userManager;
        //private readonly RoleManager<IdentityRole> _roleManager;
        //private readonly IRoles _roles;

        //public AppRolesController(RoleManager<IdentityRole> roleManager)
        //{
        //    _roleManager = roleManager;
        //}

        //// List all the Roles created by Users
        ////[HttpGet]
        ////public IActionResult Index()
        ////{
        ////    var roles = _roleManager.Roles;
        ////    return View(roles);
        ////}

        //[HttpGet]
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> Create(IdentityRole model)
        //{
        //    // avoid duplicate role
        //    if(!_roleManager.RoleExistsAsync(model.Name).GetAwaiter().GetResult())
        //    {
        //        _roleManager.CreateAsync(new IdentityRole(model.Name)).GetAwaiter().GetResult();
        //    }
        //    return RedirectToAction("Index");
        //}

        //// GET: api/Role
        //[HttpGet]
        //public async Task<IActionResult> GetRole()
        //{
        //    await _roles.GenerateRolesFromPagesAsync();

        //    List<IdentityRole> Items = new List<IdentityRole>();
        //    Items = _roleManager.Roles.ToList();
        //    int Count = Items.Count();
        //    return Ok(new { Items, Count });
        //}

        //// GET: api/Role
        //[HttpGet("[action]/{id}")]
        //public async Task<IActionResult> GetRoleByApplicationUserId([FromRoute] string id)
        //{
        //    await _roles.GenerateRolesFromPagesAsync();
        //    var user = await _userManager.FindByIdAsync(id);
        //    var roles = _roleManager.Roles.ToList();
        //    List<UserRoleViewModel> Items = new List<UserRoleViewModel>();
        //    int count = 1;
        //    foreach (var item in roles)
        //    {
        //        bool isInRole = (await _userManager.IsInRoleAsync(user, item.Name)) ? true : false;
        //        Items.Add(new UserRoleViewModel { CounterId = count, ApplicationUserId = id, RoleName = item.Name, IsHaveAccess = isInRole });
        //        count++;
        //    }

        //    int Count = Items.Count();
        //    return Ok(new { Items, Count });
        //}

        //[HttpPost("[action]")]
        //public async Task<IActionResult> UpdateUserRole([FromBody] CrudViewModel<UserRoleViewModel> payload)
        //{
        //    UserRoleViewModel userRole = payload.value;
        //    if (userRole != null)
        //    {
        //        var user = await _userManager.FindByIdAsync(userRole.ApplicationUserId);
        //        if (user != null)
        //        {
        //            if (userRole.IsHaveAccess)
        //            {
        //                await _userManager.AddToRoleAsync(user, userRole.RoleName);
        //            }
        //            else
        //            {
        //                await _userManager.RemoveFromRoleAsync(user, userRole.RoleName);
        //            }
        //        }
        //    }
        //    return Ok(userRole);
        //}
    }
}

