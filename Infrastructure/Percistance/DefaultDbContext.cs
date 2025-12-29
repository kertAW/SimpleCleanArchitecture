using Infrastructure.Percistance.Configurations;
using Infrastructure.Percistance.DbModels;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Percistance;

internal class DefaultDbContext(DbContextOptions<DefaultDbContext> options) : DbContext(options)
{
    public DbSet<TaskModelDbModel> TaskModels { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        new TaskModelConfiguration().Configure(modelBuilder.Entity<TaskModelDbModel>());
    }
}
