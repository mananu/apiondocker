using System.ComponentModel.DataAnnotations;

namespace SampleApi.Models;

public class UpdateTodoRequest
{
    [MaxLength(500)]
    public string? Title { get; set; }
    public bool? IsComplete { get; set; }
}
