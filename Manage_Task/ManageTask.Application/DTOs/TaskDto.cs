using System.ComponentModel.DataAnnotations;

namespace ManageTask.Application.DTOs
{
    public enum TaskStatusFilter
    {
        All,
        Completed,
        Pending
    }

    public enum TaskSortBy
    {
        Created,
        DueDate
    }

    public enum SortOrder
    {
        Asc,
        Desc
    }

    public class TaskQueryDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Page must be at least 1")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

        public TaskStatusFilter Status { get; set; } = TaskStatusFilter.All;

        public TaskSortBy SortBy { get; set; } = TaskSortBy.Created;

        public SortOrder SortOrder { get; set; } = SortOrder.Desc;
    }

    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title must not exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters")]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskDto
    {
        [StringLength(200, ErrorMessage = "Title must not exceed 200 characters")]
        public string? Title { get; set; }

        [StringLength(1000, ErrorMessage = "Description must not exceed 1000 characters")]
        public string? Description { get; set; }

        public bool? IsCompleted { get; set; }

        public DateTime? DueDate { get; set; }
    }

    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public int UserId { get; set; }
    }
}
