namespace LibraryService.Api.DTOs;

public class LibraryDto { public int Id { get; set; } public string Name { get; set; } = string.Empty; public string Location { get; set; } = string.Empty; }
public class BookDto { public int Id { get; set; } public string Name { get; set; } = string.Empty; public string Category { get; set; } = string.Empty; public int LibraryId { get; set; } }
public class UserDto { public int Id { get; set; } public string Email { get; set; } = string.Empty; public string Password { get; set; } = string.Empty; public string Role { get; set; } = string.Empty; }
public record TokenResponse(string Token);