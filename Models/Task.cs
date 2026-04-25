namespace WebApiTaskManager.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int UserId { get; set; }
        public int StatusId { get; set; } // Cambiado de string a int
        public DateTime CreatedAt { get; set; }
        public string AdditionalInfo { get; set; }

        // Propiedades de navegación opcionales (si usas EF Core)
        public User User { get; set; }
        public TaskStatus Status { get; set; }
    }
}
