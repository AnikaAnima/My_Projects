using FE55332Api.Data;
using FE55332Api.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FE55332Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(RealStateDevDbContext _context) : ControllerBase
    {
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO model)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var ui = _context.UserInfos.FirstOrDefault(e => e.UserName == model.UserName
                                                       && e.Password == model.Password);
            if (ui == null)
            {
                ModelState.AddModelError("Email", "Invaild UserName and Password");
                return BadRequest(ModelState);
            }

            var claims = new List<Claim>();
            
            
            claims.Add(new Claim(ClaimTypes.Role, ui.Role));

            var identity = new ClaimsIdentity(claims, "MyApp");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyApp", principal);
            return Ok("Ls");

        }
        [HttpPost("LogOut")]
        public async Task<IActionResult> Logout()
        {
            //HttpContext.Session.Clear();
            await HttpContext.SignOutAsync("MyApp");
            return Ok("Ls");
        }


    }
}
