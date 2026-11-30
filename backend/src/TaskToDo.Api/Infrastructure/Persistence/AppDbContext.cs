using Microsoft.EntityFrameworkCore;
using TaskToDo.Api.Domain;
using DomainTaskStatus = TaskToDo.Api.Domain.TaskStatus;

namespace TaskToDo.Api.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var task = modelBuilder.Entity<TaskItem>();

        task.HasKey(item => item.Id);
        task.Property(item => item.Id)
            .ValueGeneratedNever();

        task.Property(item => item.OwnerId)
            .IsRequired();

        task.Property(item => item.Title)
            .IsRequired()
            .HasMaxLength(200);

        task.Property(item => item.Description)
            .HasMaxLength(2_000);

        task.Property(item => item.Status)
            .HasConversion(
                status => status == DomainTaskStatus.Open ? "open" : "done",
                value => value == "open" ? DomainTaskStatus.Open : DomainTaskStatus.Done)
            .HasDefaultValue(DomainTaskStatus.Open)
            .IsRequired();

        task.ToTable(table => table.HasCheckConstraint(
            "CK_Tasks_Status",
            "Status IN ('open', 'done')"));

        task.Property(item => item.CreatedAtUtc)
            .IsRequired();

        task.Property(item => item.UpdatedAtUtc)
            .IsRequired();

        task.HasIndex(item => item.OwnerId);
        task.HasIndex(item => new { item.OwnerId, item.CreatedAtUtc, item.Id });
    }
}
