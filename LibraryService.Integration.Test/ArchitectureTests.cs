using System.Reflection;
using LibraryService.WebAPI;
using LibraryService.WebAPI.Data;
using Xunit;

namespace LibraryService.Tests;

public sealed class ArchitectureTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Startup).Assembly;

    private static readonly string[] RequiredSliceTypes =
    {
        "HackerRank1.Features.Auth.Login.LoginController",
        "HackerRank1.Features.Auth.Login.LoginRequest",
        "HackerRank1.Features.Auth.Login.LoginResponse",
        "HackerRank1.Features.Auth.Login.LoginHandler",
        "HackerRank1.Features.Auth.Login.AuthenticatedUser",
        "HackerRank1.Features.Libraries.GetAll.GetAllLibrariesController",
        "HackerRank1.Features.Libraries.GetAll.GetAllLibrariesHandler",
        "HackerRank1.Features.Libraries.GetAll.LibraryResponse",
        "HackerRank1.Features.Libraries.GetById.GetLibraryByIdController",
        "HackerRank1.Features.Libraries.GetById.GetLibraryByIdHandler",
        "HackerRank1.Features.Libraries.GetById.LibraryResponse",
        "HackerRank1.Features.Libraries.Create.CreateLibraryController",
        "HackerRank1.Features.Libraries.Create.CreateLibraryHandler",
        "HackerRank1.Features.Libraries.Create.CreateLibraryRequest",
        "HackerRank1.Features.Libraries.Create.CreateLibraryResponse",
        "HackerRank1.Features.Libraries.Update.UpdateLibraryController",
        "HackerRank1.Features.Libraries.Update.UpdateLibraryHandler",
        "HackerRank1.Features.Libraries.Update.UpdateLibraryRequest",
        "HackerRank1.Features.Books.GetByLibrary.GetBooksByLibraryController",
        "HackerRank1.Features.Books.GetByLibrary.GetBooksByLibraryHandler",
        "HackerRank1.Features.Books.GetByLibrary.BookResponse"
    };

    [Fact]
    public void Required_vertical_slices_are_present()
    {
        var missing = RequiredSliceTypes
            .Where(typeName => ApplicationAssembly.GetType(typeName) is null)
            .ToArray();

        Assert.Empty(missing);
    }

    [Fact]
    public void Slice_handlers_do_not_depend_on_other_slices()
    {
        var violations = ApplicationAssembly.GetTypes()
            .Where(type => type.Name.EndsWith("Handler", StringComparison.Ordinal))
            .SelectMany(handler => handler.GetConstructors()
                .SelectMany(constructor => constructor.GetParameters())
                .Select(parameter => (Handler: handler, Dependency: parameter.ParameterType)))
            .Where(pair => pair.Dependency.Namespace?.Contains(".Features.", StringComparison.Ordinal) == true)
            .Where(pair => SliceRoot(pair.Handler) != SliceRoot(pair.Dependency))
            .Select(pair => $"{pair.Handler.FullName} -> {pair.Dependency.FullName}")
            .ToArray();

        Assert.Empty(violations);
    }

    [Fact]
    public void Slice_contracts_are_not_persistence_entities()
    {
        var persistenceTypes = new[] { typeof(Library), typeof(Book) };
        var contractTypes = RequiredSliceTypes
            .Where(typeName => typeName.EndsWith("Request", StringComparison.Ordinal)
                || typeName.EndsWith("Response", StringComparison.Ordinal))
            .Select(typeName => ApplicationAssembly.GetType(typeName))
            .Where(type => type is not null)
            .Cast<Type>()
            .ToArray();

        Assert.NotEmpty(contractTypes);
        Assert.DoesNotContain(contractTypes, persistenceTypes.Contains);
    }

    [Fact]
    public void Common_contains_only_shared_persistence_and_security_types()
    {
        var violations = ApplicationAssembly.GetTypes()
            .Where(type => type.Namespace?.StartsWith("HackerRank1.Common", StringComparison.Ordinal) == true)
            .Where(type => type.Namespace is not "HackerRank1.Common.Persistence"
                and not "HackerRank1.Common.Security")
            .Select(type => type.FullName)
            .ToArray();

        Assert.Empty(violations);
    }

    private static string SliceRoot(Type type)
    {
        var parts = (type.Namespace ?? string.Empty).Split('.');
        var featuresIndex = Array.IndexOf(parts, "Features");
        return featuresIndex >= 0 && parts.Length > featuresIndex + 3
            ? string.Join('.', parts.Take(featuresIndex + 4))
            : type.Namespace ?? string.Empty;
    }
}