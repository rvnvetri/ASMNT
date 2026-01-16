using ASMNT.Server.Models;
using ASMNT.Server.Services.Student;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ASMNT.Server.Controllers
{
    public class StudentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly UserManager<ApplicationUser> _userManager;
        public StudentController(IStudentService studentService, UserManager<ApplicationUser> userManager) {
            _studentService = studentService;
            _userManager = userManager;
        }
        [Authorize(Roles = "Admin,Student,Staff")]
        [HttpGet("getspecialities")]
        public async Task<IActionResult> GetSpecialitiesList()
        {
            var objItem = await _studentService.GetSpecialitiesList();
            var result = new List<object>();
            foreach (var item in objItem)
            {
                result.Add(new
                {
                    item.SpecialitiesId,
                    item.SpecialitiesName,
                    item.IsActive                    
                });
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Student,Staff")]
        [HttpGet("getspecialitiesq/{sid:int}")]
        public async Task<IActionResult> GetSpecialitiesListQues([FromRoute] int sid)
        {
            var sItem = await _studentService.GetSpecialitiesById(sid);
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            //var user = await _userManager.FindByIdAsync(userId);

            var objItem = await _studentService.GetSpecialitiesQList(user.UniversityId);
            var result = new List<object>();
            foreach (var item in objItem)
            {
                result.Add(new
                {
                    sItem.SpecialitiesName,
                    item.EpaInfoId,
                    item.EpaId,
                    item.EpaDescription,
                    item.OrderIndex,
                    item.IsActive
                });
            }
            return Ok(result);
        }
    }
}
