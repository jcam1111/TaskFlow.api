namespace WebApiTaskManager.DTOs
{
    //public class TaskDto
    //{
    //    public int Id { get; set; }
    //    public string Title { get; set; }
    //    public string Status { get; set; }
    //    public int UserId { get; set; }
    //}

    // Este DTO ahora refleja la salida del SP 'usp_GetTasksFiltered'
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int UserId { get; set; }
        public string AssignedUserName { get; set; } // Añadido
        public int StatusId { get; set; }            // Añadido
        public string StatusName { get; set; }        // Añadido
        public DateTime CreatedAt { get; set; }      // Añadido
        public string? AdditionalInfo { get; set; }   // Añadido
        public string? Priority { get; set; }         // Añadido
        public DateTime? EstimatedEndDate { get; set; } // Usamos DateTime? para permitir nulos
        public string? Tags { get; set; }             // Añadido Tags se recibirá como un string con formato de array JSON: "[\"UI\", \"Design\"]"
    }
}
