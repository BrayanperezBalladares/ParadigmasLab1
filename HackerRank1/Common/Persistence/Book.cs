using System.ComponentModel.DataAnnotations;

namespace LibraryService.WebAPI.Data;

public class Book
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int LibraryId { get; set; }
    public virtual Library Library { get; set; } = null!;
}