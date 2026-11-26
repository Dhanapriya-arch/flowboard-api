using System.ComponentModel.DataAnnotations;
using FlowBoard.Api.Domain;
namespace FlowBoard.Api.DTOs;
public sealed record CreateWorkItemRequest([Required, MaxLength(160)] string Title, [MaxLength(2000)] string? Description, [Required, MaxLength(120)] string Owner);
public sealed record UpdateWorkItemRequest([Required, MaxLength(160)] string Title, [MaxLength(2000)] string? Description, [Required, MaxLength(120)] string Owner);
public sealed record ChangeStatusRequest(WorkItemStatus Status);
public sealed record AddCommentRequest([Required, MaxLength(120)] string Author, [Required, MaxLength(1000)] string Body);
public sealed record CommentResponse(Guid Id, string Author, string Body, DateTimeOffset CreatedAt);
public sealed record WorkItemResponse(Guid Id, string Title, string Description, WorkItemStatus Status, string Owner, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, IReadOnlyList<CommentResponse> Comments);

