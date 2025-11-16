using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using ServiceAbstractionLayer;
using Shared.DTOS.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PersentaitonLayer.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AuthenticationController(IServiceManger _serviceManger) : ControllerBase
    {
        //Login Post BaseUrl/api/AuthenticationController/Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _serviceManger.AuthenticationService.LoginAsync(loginDto);
            return Ok(user);
        }

        //Login Post BaseUrl/api/AuthenticationController/Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var user = await _serviceManger.AuthenticationService.RegisterAsync(registerDto);
            return Ok(user);
        }

        [HttpGet("CheckEmail")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var res = await _serviceManger.AuthenticationService.CheckEmailAsync(email);
            return Ok(res);
        }

        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUSer()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var appUser = await _serviceManger.AuthenticationService.GetCurrentUserAsync(email!);
            return Ok(appUser);
        }

        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUSerAddress()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var address = await _serviceManger.AuthenticationService.GetCurrentUserAddress(email!);
            return Ok(address);
        }

        [Authorize]
        [HttpPost("Address")]
        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(AddressDto address)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var updatedAddress = await _serviceManger.AuthenticationService.UpdateUserAddress(email! , address);
            return Ok(updatedAddress);
        }
    }
}
