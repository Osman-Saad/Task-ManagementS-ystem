using System.ComponentModel.DataAnnotations;
using TaskManagementSystem.DAL.Models;

namespace TaskManagementSystem.PL.ViewModels
{
    public class TaskViewModel
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Title { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        public IFormFile? Cover { get; set; }
        public string? CoverUrl { get; set; }
        
        public string? Status { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime Deadline { get; set; }

    }
}
