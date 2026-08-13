using System.Reflection;
using HackerRank1.Api.Controllers;
using HackerRank1.Application.Services;
using HackerRank1.Domain.Entities;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace HackerRank1.Architecture.Tests;

public class ArchitectureTests
{
    [Fact] public void Domain_has_no_framework_or_outer_layer_dependencies() { var refs = typeof(Library).Assembly.GetReferencedAssemblies().Select(x => x.Name).ToArray(); Assert.DoesNotContain(refs, x => x is not null && (x.StartsWith("Microsoft.AspNetCore") || x.StartsWith("Microsoft.EntityFrameworkCore") || x.StartsWith("HackerRank1.Infrastructure") || x.StartsWith("HackerRank1.Api"))); }
    [Fact] public void Application_has_no_entity_framework_dependency() { var refs = typeof(LibraryService).Assembly.GetReferencedAssemblies().Select(x => x.Name).ToArray(); Assert.DoesNotContain(refs, x => x is not null && x.StartsWith("Microsoft.EntityFrameworkCore")); }
    [Fact] public void Controllers_do_not_reference_library_context_or_ef_types() { var types = typeof(LibrariesController).Assembly.GetTypes().Where(x => x.Namespace == "HackerRank1.Api.Controllers"); Assert.All(types.SelectMany(x => x.GetFields(BindingFlags.Instance | BindingFlags.NonPublic)), field => { Assert.NotEqual(typeof(LibraryContext), field.FieldType); Assert.False(typeof(DbContext).IsAssignableFrom(field.FieldType)); }); }
}