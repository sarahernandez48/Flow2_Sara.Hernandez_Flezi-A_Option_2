using Microsoft.EntityFrameworkCore;

namespace TaskToDo.Api.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options);
