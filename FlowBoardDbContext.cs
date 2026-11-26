using FlowBoard.Api.Domain;
using Microsoft.EntityFrameworkCore;
namespace FlowBoard.Api.Data;
public sealed class FlowBoardDbContext(DbContextOptions<FlowBoardDbContext> options) : DbContext(options)
{
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
    public DbSet<WorkItemComment> Comments => Set<WorkItemComment>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<WorkItem>().HasIndex(x => new { x.Status, x.CreatedAt });
        model.Entity<WorkItem>().Property(x => x.RowVersion).IsRowVersion();
        model.Entity<WorkItemComment>().HasOne(x => x.WorkItem).WithMany(x => x.Comments).HasForeignKey(x => x.WorkItemId).OnDelete(DeleteBehavior.Cascade);
    }
}

