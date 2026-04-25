using WebApiTaskManager.DTOs;
using WebApiTaskManager.Models;

namespace TaskFlow.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<int> CreateAsync(CreateUserDto user);
        Task<bool> ExistsAsync(int userId); // <-- AÑADIDO
    }
}
