using FileProcessorApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FileProcessorApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UploadedFile> UploadedFiles => Set<UploadedFile>();
    public DbSet<DataRecord> DataRecords => Set<DataRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UploadedFile>()
            .Property(f => f.FileType)
            .HasConversion<string>();

        modelBuilder.Entity<UploadedFile>()
            .Property(f => f.Status)
            .HasConversion<string>();

        modelBuilder.Entity<DataRecord>()
            .Property(r => r.Data)
            .HasColumnType("TEXT");

        modelBuilder.Entity<DataRecord>()
            .HasOne(r => r.UploadedFile)
            .WithMany(f => f.Records)
            .HasForeignKey(r => r.UploadedFileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
