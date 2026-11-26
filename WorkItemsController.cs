using FlowBoard.Api.Domain;
using FlowBoard.Api.DTOs;
using FlowBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace FlowBoard.Api.Controllers;
[ApiController, Route("api/v1/work-items"), Authorize]
public sealed class WorkItemsController(WorkItemService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] WorkItemStatus? status, [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        if (page < 1 || pageSize is < 1 or > 100) return BadRequest(new { error = "page must be positive and pageSize must be between 1 and 100." });
        var result = await service.ListAsync(status, search, page, pageSize, ct);
        Response.Headers.Append("X-Total-Count", result.Total.ToString());
        return Ok(result.Items.Select(Map));
    }
    [HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id, CancellationToken ct) => (await service.GetAsync(id, ct)) is { } item ? Ok(Map(item)) : NotFound();
    [HttpPost] public async Task<IActionResult> Create(CreateWorkItemRequest request, CancellationToken ct)
    { var item = await service.CreateAsync(request, ct); return CreatedAtAction(nameof(Get), new { id = item.Id }, Map(item)); }
    [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, UpdateWorkItemRequest request, CancellationToken ct) => (await service.UpdateAsync(id, request, ct)) is { } item ? Ok(Map(item)) : NotFound();
    [HttpPatch("{id:guid}/status")] public async Task<IActionResult> ChangeStatus(Guid id, ChangeStatusRequest request, CancellationToken ct)
    { if (!Enum.IsDefined(request.Status)) return BadRequest(new { error = "Unknown status." }); return (await service.ChangeStatusAsync(id, request.Status, ct)) is { } item ? Ok(Map(item)) : NotFound(); }
    [HttpPost("{id:guid}/comments")] public async Task<IActionResult> Comment(Guid id, AddCommentRequest request, CancellationToken ct)
    { var comment = await service.AddCommentAsync(id, request, ct); return comment is null ? NotFound() : Created($"/api/v1/work-items/{id}", new CommentResponse(comment.Id, comment.Author, comment.Body, comment.CreatedAt)); }
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id, CancellationToken ct) => await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
    private static WorkItemResponse Map(WorkItem x) => new(x.Id, x.Title, x.Description, x.Status, x.Owner, x.CreatedAt, x.UpdatedAt, x.Comments.Select(c => new CommentResponse(c.Id, c.Author, c.Body, c.CreatedAt)).ToArray());
}

