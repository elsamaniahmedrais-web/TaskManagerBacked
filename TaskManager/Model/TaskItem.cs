using System.ComponentModel.DataAnnotations;

namespace TaskManager.Model
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        [Required]
        public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public enum PriorityLevel
    {
        Low = 0,
        Medium = 1,
        High = 2
    }
}
