namespace HackerRank1.Application.DTOs;

public class BookDto { public int Id { get; set; } public string Name { get; set; } = string.Empty; public string Category { get; set; } = string.Empty; public int LibraryId { get; set; } }
public class BookRequest { public int Id { get; set; } public string Name { get; set; } = string.Empty; public string Category { get; set; } = string.Empty; public int LibraryId { get; set; } }