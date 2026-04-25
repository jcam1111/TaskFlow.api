using TaskFlow.Interfaces;
using WebApiTaskManager.DTOs;

namespace TaskFlow.Services
{
    public class TaskService
    {

        private readonly ITaskRepository _taskRepository;
        private readonly IUserRepository _userRepository; // Repositorio de usuarios
                                                          // ERROR CORREGIDO: Inyectar y declarar el repositorio de estados que faltaba.
        private readonly IStatusRepository _statusRepository;

        // ERROR CORREGIDO: Añadir el nuevo repositorio al constructor.
        public TaskService(ITaskRepository taskRepository, IUserRepository userRepository, IStatusRepository statusRepository)
        {
            _taskRepository = taskRepository;
            _userRepository = userRepository;
            _statusRepository = statusRepository;
        }

        //public async Task<Task> CreateTaskAsync(CreateTaskDto taskDto)
        //{
        //    // 1. Verificar si el usuario asignado realmente existe
        //    var userExists = await _userRepository.ExistsAsync(taskDto.UserId);
        //    if (!userExists)
        //    {
        //        // Lanzar una excepción específica que el controlador pueda atrapar
        //        // y convertir en una respuesta 404 Not Found o 400 Bad Request.
        //        throw new KeyNotFoundException($"El usuario con Id '{taskDto.UserId}' no fue encontrado.");
        //    }

        //    // 2. Si el usuario existe, proceder con la creación de la tarea
        //    var task = new Task
        //    {
        //        Title = taskDto.Title,
        //        UserId = taskDto.UserId,
        //        // ... resto de propiedades
        //    };

        //    //return await _taskRepository.AddAsync(task);
        //    return await _taskRepository.CreateTaskAsync(task);
        //}

        // El método debe devolver el ID de la nueva tarea (int), no el objeto Task completo.
        public async Task<int> CreateTaskAsync(CreateTaskDto taskDto)
        {
            // ERROR CORREGIDO: Se llama al método correcto 'ExistsAsync' que ahora existe en la interfaz.
            var userExists = await _userRepository.ExistsAsync(taskDto.UserId);
            if (!userExists)
            {
                throw new KeyNotFoundException($"El usuario con Id '{taskDto.UserId}' no fue encontrado.");
            }

            // El servicio ya no necesita crear un objeto 'Task' del modelo.
            // Su trabajo aquí es validar la lógica de negocio y luego pasar el DTO directamente al repositorio.
            // ERROR CORREGIDO: Se llama a CreateTaskAsync con el DTO original.
            return await _taskRepository.CreateTaskAsync(taskDto);
        }
        // ... inyección de dependencias del repositorio/contexto

        //public async Task UpdateStatusAsync(int taskId, int newStatusId)
        //{
        //    var task = await _taskRepository.GetByIdAsync(taskId);
        //    if (task == null) throw new KeyNotFoundException("Tarea no encontrada.");

        //    // Obtener los Ids de los estados 'Pending' y 'Done'
        //    var pendingStatusId = await _statusRepository.GetIdByNameAsync("Pending");
        //    var doneStatusId = await _statusRepository.GetIdByNameAsync("Done");

        //    // Regla de Negocio: No se permite cambiar de 'Pending' a 'Done' directamente.
        //    if (task.StatusId == pendingStatusId && newStatusId == doneStatusId)
        //    {
        //        throw new InvalidOperationException("Una tarea no puede pasar directamente de 'Pendiente' a 'Terminada'.");
        //    }

        //    task.StatusId = newStatusId;
        //    //await _taskRepository.UpdateAsync(task);
        //    await _taskRepository.UpdateAsync(task);
        //}

        public async Task UpdateStatusAsync(int taskId, int newStatusId)
        {
            // ERROR CORREGIDO: Se llama a 'GetTaskByIdAsync' que existe en ITaskRepository.
            var task = await _taskRepository.GetTaskByIdAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException("Tarea no encontrada.");
            }

            // ERROR CORREGIDO: Se usa el '_statusRepository' inyectado para obtener los IDs.
            var pendingStatusId = await _statusRepository.GetStatusIdByNameAsync("Pending");
            var doneStatusId = await _statusRepository.GetStatusIdByNameAsync("Done");

            // Asegúrate de que los estados existen en la BD
            if (pendingStatusId == null || doneStatusId == null)
            {
                throw new InvalidOperationException("Los estados 'Pending' o 'Done' no están configurados en la base de datos.");
            }

            // Regla de Negocio: No se permite cambiar de 'Pending' a 'Done' directamente.
            if (task.StatusId == pendingStatusId.Value && newStatusId == doneStatusId.Value)
            {
                throw new InvalidOperationException("Una tarea no puede pasar directamente de 'Pendiente' a 'Terminada'.");
            }

            // ERROR CORREGIDO: Se llama al método correcto 'UpdateTaskStatusAsync' en lugar del inexistente 'UpdateAsync'.
            await _taskRepository.UpdateTaskStatusAsync(taskId, newStatusId);
        }
    }
}
