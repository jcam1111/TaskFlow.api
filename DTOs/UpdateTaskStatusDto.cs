using System.ComponentModel.DataAnnotations;

namespace WebApiTaskManager.DTOs
{
    public class UpdateTaskStatusDto
    {
        [Required]
        public int NewStatusId { get; set; }
    }
}
