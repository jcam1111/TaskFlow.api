using Microsoft.AspNetCore.Mvc;
using TaskFlow.Interfaces;
using TaskFlow.Services;
using WebApiTaskManager.DTOs;

namespace WebApiTaskManager.Controllers
{
    //public class TasksController : Controller
    //{
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }
    //}
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _taskService;
        private readonly ITaskRepository _taskRepository;
        // Inyectamos la abstracción, no la implementación concreta.
        public TasksController(TaskService taskService, ITaskRepository taskRepository)
        {
            _taskService = taskService; // Aquí es donde ASP.NET Core debería entregar el objeto
            _taskRepository = taskRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks([FromQuery] int? userId, [FromQuery] int? statusId, [FromQuery] string? priority, [FromQuery] string? tag)
        {
            try
            {
                var tasks = await _taskRepository.GetTasksFilteredAsync(userId, statusId, priority, tag);
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto taskDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                int newTaskId = await _taskRepository.CreateTaskAsync(taskDto);
                // Devolvemos una respuesta 201 Created con la ubicación del nuevo recurso.
                return CreatedAtAction(nameof(GetTasks), new { id = newTaskId }, new { id = newTaskId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        //[HttpPut("{id}/status")]
        //public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto statusDto)
        //{
        //    try
        //    {
        //        await _taskRepository.UpdateTaskStatusAsync(id, statusDto.NewStatusId);
        //        return NoContent(); // Respuesta estándar para un UPDATE exitoso.
        //    }
        //    catch (Exception ex)
        //    {
        //        // El SP puede lanzar errores (ej: 50404 si la tarea no existe)
        //        // Aquí podrías capturar SqlException y revisar el número de error para dar respuestas más específicas (404, 400).
        //        return StatusCode(500, ex.Message);
        //    }
        //}

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto statusDto)
        {
            try
            {
                // Ahora llamamos a la lógica a través del TaskService
                await _taskService.UpdateStatusAsync(id, statusDto.NewStatusId);
                return NoContent();
            }
            // ERROR CORREGIDO: Capturar las excepciones específicas del servicio
            catch (KeyNotFoundException ex)
            {
                // Si el servicio no encuentra la tarea, devuelve 404 Not Found
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Si se rompe la regla de negocio (Pending -> Done), devuelve 400 Bad Request
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Para cualquier otro error inesperado, devuelve 500
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}
