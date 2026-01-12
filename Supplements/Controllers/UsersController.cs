using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Supplements.Models;
using Supplements.Dtos;
namespace Supplements.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            var userId= User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user =await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();
            return Ok(new
            {
                user.FullName,
                user.Email,
                user.CreatedAt
            });
        }
        [HttpPut("Update-Profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto updateProfileDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user=await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            user.FullName = updateProfileDto.FullName;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
            return Ok("Profile updated successfully");
        }
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();
            var result = await _userManager.ChangePasswordAsync(
               user,
               changePasswordDto.CurrentPassword,
               changePasswordDto.NewPassword
           );
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Password changed successfully ");
        }
        [HttpDelete("Delete-Account")]
        public async Task<IActionResult> DeleteAccount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            await _userManager.DeleteAsync(user);

            return Ok("Account deleted successfully");
        }
    }
}


