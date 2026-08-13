using LibraryService.Entities;
using Microsoft.EntityFrameworkCore;
namespace LibraryService.DataAccess.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Library> Libraries => Set<Library>(); public DbSet<Book> Books => Set<Book>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Library>(e => { e.ToTable("Libraries"); e.HasKey(x => x.Id).HasName("PK_Libraries"); e.Property(x => x.Id).HasColumnName("Id"); e.Property(x => x.Name).HasColumnName("Name").HasColumnType("text").IsRequired(); e.Property(x => x.Location).HasColumnName("Location").HasColumnType("text").IsRequired(); });
        b.Entity<Book>(e => { e.ToTable("Books"); e.HasKey(x => x.Id).HasName("PK_Books"); e.Property(x => x.Id).HasColumnName("Id"); e.Property(x => x.Name).HasColumnName("Name").HasColumnType("text").IsRequired(); e.Property(x => x.Category).HasColumnName("Category").HasColumnType("text").IsRequired(); e.Property(x => x.LibraryId).HasColumnName("LibraryId"); e.HasIndex(x => x.LibraryId).HasDatabaseName("IX_Books_LibraryId"); e.HasOne(x => x.Library).WithMany(x => x.Books).HasForeignKey(x => x.LibraryId).HasConstraintName("FK_Books_Libraries_LibraryId").OnDelete(DeleteBehavior.Cascade); });
    }
}