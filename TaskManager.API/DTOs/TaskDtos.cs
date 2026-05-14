namespace TaskManager.API.DTOs
{
    public class TaskCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Priority { get; set; } = 1;
        public DateTime? DueDate { get; set; }
        public int? CategoryId { get; set; }
    }

    public class TaskUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Priority { get; set; } = 1;
        public DateTime? DueDate { get; set; }
        public int? CategoryId { get; set; }
    }

    public class TaskStatusDto
    {
        public byte Status { get; set; }
    }

    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public byte Status { get; set; }
        public byte Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}