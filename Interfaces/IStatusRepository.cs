namespace TaskFlow.Interfaces
{
    public interface IStatusRepository
    {
        Task<int?> GetStatusIdByNameAsync(string name);
    }

}
