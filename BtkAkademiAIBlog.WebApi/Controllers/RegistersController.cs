using BtkAkademiAIBlog.WebApi.Dtos.RegisterDtos;
using BtkAkademiAIBlog.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BtkAkademiAIBlog.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistersController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public RegistersController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> FormUser(UserRegisterDto userRegisterDto)
        {
            AppUser appUser = new AppUser()
            {
                Name = userRegisterDto.Name,
                Surname = userRegisterDto.Surname,
                Email = userRegisterDto.Email,
                UserName = userRegisterDto.Username,
                Title = "test",
                ImageUrl = "test",
                Description = "test"
            };

            await _userManager.CreateAsync(appUser, userRegisterDto.Password);
            return Ok("Kullanıcı ekleme başarılı");

        }
    }
}
