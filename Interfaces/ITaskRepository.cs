using WebApiTaskManager.DTOs;

namespace TaskFlow.Interfaces
{
    public interface ITaskRepository
    {
        Task<int> CreateTaskAsync(CreateTaskDto task);
        Task<IEnumerable<TaskDto>> GetTasksFilteredAsync(int? userId, int? statusId, string? priority, string? tag);
        Task UpdateTaskStatusAsync(int taskId, int newStatusId);
        Task UpdateTaskJsonFieldAsync(int taskId, string jsonPath, string newValue);
        Task<TaskDto?> GetTaskByIdAsync(int taskId); // Método añadido
    }
}
