using System.ComponentModel.DataAnnotations;

namespace WebApiTaskManager.DTOs
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "El título de la tarea es obligatorio.")] // Validación
        [StringLength(200)]
        public string Title { get; set; }

        // Validación para el UserId
        [Required(ErrorMessage = "Debe asignar la tarea a un usuario.")]
        [Range(1, int.MaxValue, ErrorMessage = "El Id del usuario no es válido.")]
        public int UserId { get; set; }

        public string AdditionalInfo { get; set; } // El JSON es opcional
    }
}
