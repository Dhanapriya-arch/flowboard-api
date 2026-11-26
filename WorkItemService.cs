using FlowBoard.Api.Data;
using FlowBoard.Api.Domain;
using FlowBoard.Api.DTOs;
using Microsoft.EntityFrameworkCore;
namespace FlowBoard.Api.Services;
public sealed class WorkItemService(FlowBoardDbContext db)
{
    public async Task<(IReadOnlyList<WorkItem> Items, int Total)> ListAsync(WorkItemStatus? status, string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.WorkItems.AsNoTracking().AsQueryable();
        if (status is not null) query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Title.Contains(search) || x.Description.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }
    public Task<WorkItem?> GetAsync(Guid id, CancellationToken ct) => db.WorkItems.AsNoTracking().Include(x => x.Comments.OrderBy(c => c.CreatedAt)).FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task<WorkItem> CreateAsync(CreateWorkItemRequest request, CancellationToken ct)
    {
        var item = new WorkItem { Title = request.Title.Trim(), Description = request.Description?.Trim() ?? "", Owner = request.Owner.Trim() };
        db.WorkItems.Add(item); await db.SaveChangesAsync(ct); return item;
    }
    public async Task<WorkItem?> UpdateAsync(Guid id, UpdateWorkItemRequest request, CancellationToken ct)
    {
        var item = await db.WorkItems.FindAsync([id], ct); if (item is null) return null;
        item.Title = request.Title.Trim(); item.Description = request.Description?.Trim() ?? ""; item.Owner = request.Owner.Trim(); item.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct); return item;
    }
    public async Task<WorkItem?> ChangeStatusAsync(Guid id, WorkItemStatus status, CancellationToken ct)
    {
        var item = await db.WorkItems.FindAsync([id], ct); if (item is null) return null;
        item.Status = status; item.UpdatedAt = DateTimeOffset.UtcNow; await db.SaveChangesAsync(ct); return item;
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var item = await db.WorkItems.FindAsync([id], ct); if (item is null) return false;
        db.WorkItems.Remove(item); await db.SaveChangesAsync(ct); return true;
    }
    public async Task<WorkItemComment?> AddCommentAsync(Guid id, AddCommentRequest request, CancellationToken ct)
    {
        if (!await db.WorkItems.AnyAsync(x => x.Id == id, ct)) return null;
        var comment = new WorkItemComment { WorkItemId = id, Author = request.Author.Trim(), Body = request.Body.Trim() };
        db.Comments.Add(comment); await db.SaveChangesAsync(ct); return comment;
    }
}

