using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspNetApiProject.Services.Interfaces;

using AspNetApiProject.Models;


namespace AspNetApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase

    {
        
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserService _userService;

        public HelloController(UserManager<ApplicationUser> userManager, IUserService userService)
        {
            _userManager = userManager;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult TestGet()
        {

            return Ok("Hello from the HelloController!");
        }

        [HttpGet("testget")]
        public IActionResult TestGetWithRoute()
        {
            return Ok("Hello from the TestGetWithRoute!");
        }


        [HttpGet("alluser")]
        public async Task<IActionResult> GetAllUsers()
        {
            //#info: await doesnt makes sense here... but at least I learned
            var users = await _userService.GetAllUsersAsync();

            return Ok(new
            {
                Message = "Users fetched successfully",
                Users = users,
                Count = users.Count()
            });
        }
    }
}