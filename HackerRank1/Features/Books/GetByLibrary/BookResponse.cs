namespace HackerRank1.Features.Books.GetByLibrary;

public sealed record BookResponse(int Id, string Name, string Category, int LibraryId, object? Library);