using Microsoft.AspNetCore.Mvc;
using TaskFlow.Interfaces;

namespace TaskFlow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskStatusesController : ControllerBase
    {
        //private readonly AppDbContext _context;

        //// Inyectamos el contexto de la base de datos
        //public TaskStatusesController(AppDbContext context)
        //{
        //    _context = context;
        //}

        private readonly ITaskRepository _taskRepository;
        // Inyectamos la abstracción, no la implementación concreta.
        public TaskStatusesController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }


        // GET: api/taskstatuses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Models.TaskStatus>>> GetTaskStatuses()
        {
            // Retorna todos los estados de la base de datos
            return await _taskRepository.TaskStatuses.ToListAsync();
        }
    }
}
