using KvizWebServer.DTO.User.Request;
using KvizWebServer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace KvizWebServer.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("registration")]
        public IActionResult Registration([FromForm] RegistrationRequestDTO registrationRequestDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string token = _userService.Registration(registrationRequestDTO);

            return Ok(new { Token = token });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string token = _userService.Login(loginRequestDTO);

            return Ok(new { Token = token });
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public IActionResult GetUsers()
        {
            List<string> users = _userService.GetUsers();

            return Ok(users);
        }

        [HttpGet("image")]
        [Authorize]
        public IActionResult GetProfileImage()
        {
            string username = User?.Identity?.Name;

            string response = _userService.GetProfileImage(username);

            return Ok(new { ImageName = response });
        }
    }
}
