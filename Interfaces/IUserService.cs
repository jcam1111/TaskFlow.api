using WebApiTaskManager.DTOs;
using WebApiTaskManager.Models;

namespace TaskFlow.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> CreateUserAsync(CreateUserDto userDto);
    }
}
