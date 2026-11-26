using System.ComponentModel.DataAnnotations;
namespace FlowBoard.Api.Domain;
public enum WorkItemStatus { Todo, InProgress, Blocked, Done }
public sealed class WorkItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(160)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string Description { get; set; } = "";
    public WorkItemStatus Status { get; set; } = WorkItemStatus.Todo;
    [MaxLength(120)] public string Owner { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    [Timestamp] public byte[] RowVersion { get; set; } = [];
    public List<WorkItemComment> Comments { get; set; } = [];
}
public sealed class WorkItemComment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkItemId { get; set; }
    [MaxLength(120)] public string Author { get; set; } = "";
    [MaxLength(1000)] public string Body { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public WorkItem WorkItem { get; set; } = null!;
}

