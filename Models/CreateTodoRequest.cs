using System.ComponentModel.DataAnnotations;

namespace SampleApi.Models;

public class CreateTodoRequest
{
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;
}
