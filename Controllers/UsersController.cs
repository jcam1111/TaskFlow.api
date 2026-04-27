using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TaskFlow.Interfaces;
using TaskFlow.Services;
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
        //private readonly IUserRepository _userRepository;

        //public UsersController(IUserRepository userRepository)
        //{
        //    _userRepository = userRepository;
        //}

        // El controlador ahora depende de la capa de servicio, no del repositorio.
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        //[HttpGet]
        //public async Task<IActionResult> GetUsers()
        //{
        //    var users = await _userRepository.GetAllAsync();
        //    return Ok(users);
        //}

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost]
        //public async Task<IActionResult> CreateUser([FromBody] CreateUserDto userDto)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    try
        //    {
        //        var newUserId = await _userRepository.CreateAsync(userDto);
        //        return CreatedAtAction(nameof(GetUsers), new { id = newUserId }, new { id = newUserId });
        //    }
        //    catch (SqlException ex) when (ex.Number == 50409) // Conflicto de Email
        //    {
        //        return Conflict(new { message = ex.Message });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error interno: {ex.Message}");
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                // La llamada ahora es al servicio, que contiene la lógica de validación.
                var newUser = await _userService.CreateUserAsync(userDto);
                return CreatedAtAction(nameof(GetUsers), new { id = newUser.Id }, newUser);
            }
            catch (DuplicateEmailException ex)
            {
                // Capturamos la excepción específica de la capa de servicio
                // y devolvemos un código de estado HTTP 409 Conflict.
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Captura para otros errores inesperados.
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}
