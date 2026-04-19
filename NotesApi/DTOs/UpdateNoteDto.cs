using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs;

public class UpdateNoteDto
{
    [Required]
    [MinLength(1)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string Content { get; set; } = string.Empty;
}
