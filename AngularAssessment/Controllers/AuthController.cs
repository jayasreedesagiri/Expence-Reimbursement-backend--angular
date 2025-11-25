using AngularAssessment.DTO;
using AngularAssessment.Interface;
using AngularAssessment.Models;
using AngularAssessment.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AngularAssessment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly AuthService _authService;

        public AuthController(UserService userService, AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _userService.LoginAsync(loginDto);
            if (user == null)
                return Unauthorized("Invalid email or password");

            var fullUser = await _userService.GetUserByEmailAsync(loginDto.Email);
            var token = _authService.GenerateJwtToken(fullUser);

            return Ok(new
            {
                User = user,
                Token = token
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var user = await _userService.RegisterAsync(registerDto);
            if (user == null)
                return BadRequest("User with this email already exists");

            return Ok(user);
        }
    }
}