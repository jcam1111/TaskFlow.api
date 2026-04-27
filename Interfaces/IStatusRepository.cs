namespace TaskFlow.Interfaces
{
    public interface IStatusRepository
    {
        Task<int?> GetStatusIdByNameAsync(string name);
        Task<IEnumerable<TaskFlow.Models.TaskStatus>> GetAllAsync();
    }

}
