using TaskFlow.Interfaces;
using WebApiTaskManager.DTOs;
using WebApiTaskManager.Models;

namespace TaskFlow.Services
{
    // Excepción personalizada para un manejo de errores más claro en el controlador
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string message) : base(message) { }
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User> CreateUserAsync(CreateUserDto userDto)
        {
            // --- LÓGICA DE VALIDACIÓN ---
            // 1. Verificar si el email ya existe antes de intentar crear.
            var emailExists = await _userRepository.ExistsByEmailAsync(userDto.Email);
            if (emailExists)
            {
                // Lanzamos una excepción específica para que el controlador la atrape.
                throw new DuplicateEmailException($"El correo electrónico '{userDto.Email}' ya está en uso.");
            }

            // 2. Si la validación pasa, llamamos al repositorio para crear el usuario.
            var newUserId = await _userRepository.CreateAsync(userDto);

            // 3. Devolvemos el objeto de usuario recién creado.
            var createdUser = await _userRepository.GetByIdAsync(newUserId);
            return createdUser;
        }
    }
}
