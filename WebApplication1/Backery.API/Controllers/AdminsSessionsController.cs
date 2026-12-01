using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication2.DTO;
using WebApplication2.Properties.Data;
using WebApplication2.Properties.DTOs;
using WebApplication2.Properties.Models;
using WebApplication2.Properties.Services.Interfaces;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminsSessionsController : ControllerBase
    {
        private readonly IAdminsSessionsService _adminsSessionsService;

        public AdminsSessionsController(IAdminsSessionsService adminsSessionsService)
        {
            _adminsSessionsService = adminsSessionsService;
        }

        // GET: api/AdminsSessions
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<AdminSessionReadDto>>> GetAdminSessions()
        {
            var result = await _adminsSessionsService.GetAllAdminSessionsAsync();

            if (result.Success)
                return StatusCode(result.StatusCode, result.Data);

            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        // GET: api/AdminsSessions/list (optimized for listing without full navigation data)
        [HttpGet("list")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<AdminSessionListDto>>> GetAdminSessionsList()
        {
            var result = await _adminsSessionsService.GetAllAdminSessionsListAsync();

            if (result.Success)
                return StatusCode(result.StatusCode, result.Data);

            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

        // GET: api/AdminsSessions/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AdminSessionReadDto>> GetAdminSession(int id)
        {
            var result = await _adminsSessionsService.GetAdminSessionByIdAsync(id);

            if (result.Success)
                return StatusCode(result.StatusCode, result.Data);

            return StatusCode(result.StatusCode, new
            {
                success = false,
                message = result.Message,
                errors = result.Errors
            });
        }

    }
}