using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TaskFlow.Interfaces;
using WebApiTaskManager.DTOs;

namespace WebApiTaskManager.Controllers
{
    //public class UsersController : Controller
    //{
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }
    //}

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepository.GetAllAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var newUserId = await _userRepository.CreateAsync(userDto);
                return CreatedAtAction(nameof(GetUsers), new { id = newUserId }, new { id = newUserId });
            }
            catch (SqlException ex) when (ex.Number == 50409) // Conflicto de Email
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
    }
}
