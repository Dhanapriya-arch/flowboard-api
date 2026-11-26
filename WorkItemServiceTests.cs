using FlowBoard.Api.Data;
using FlowBoard.Api.Domain;
using FlowBoard.Api.DTOs;
using FlowBoard.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace FlowBoard.Api.Tests;
public sealed class WorkItemServiceTests
{
    private static (FlowBoardDbContext Db, WorkItemService Service) CreateService()
    {
        var options = new DbContextOptionsBuilder<FlowBoardDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new FlowBoardDbContext(options); return (db, new WorkItemService(db));
    }
    [Fact]
    public async Task CreateAsync_TrimsTextAndUsesTodoStatus()
    {
        var (_, service) = CreateService();
        var item = await service.CreateAsync(new CreateWorkItemRequest("  Ship API ", "  First release ", " Morgan "), CancellationToken.None);
        Assert.Equal("Ship API", item.Title); Assert.Equal("First release", item.Description); Assert.Equal("Morgan", item.Owner); Assert.Equal(WorkItemStatus.Todo, item.Status);
    }
    [Fact]
    public async Task ListAsync_FiltersByStatusAndSearch()
    {
        var (_, service) = CreateService();
        await service.CreateAsync(new CreateWorkItemRequest("API docs", null, "A"), CancellationToken.None);
        var other = await service.CreateAsync(new CreateWorkItemRequest("Database", null, "B"), CancellationToken.None);
        await service.ChangeStatusAsync(other.Id, WorkItemStatus.Done, CancellationToken.None);
        var result = await service.ListAsync(WorkItemStatus.Done, "Data", 1, 10, CancellationToken.None);
        Assert.Equal(1, result.Total); Assert.Equal("Database", Assert.Single(result.Items).Title);
    }
}

