using AutoFixture;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using ReceivableAdvance.Aggreegates.ReceivableAdvanceRequests;
using ReceivableAdvance.Infra.Data;
using ReceivableAdvance.Infra.Data.ReceivableAdvanceRequests;
using System.Data.Common;

namespace ReceivableAdvance.Tests.Infra.Data;

public class ReceivableAdvanceRequestRepositoryTests
{
    private readonly Fixture _fixture = new();
    private DataContext CreateInMemoryContext()
    {
        DbConnection connection = InMemoryDatabaseFactory.CreateAndInitialize();
        Setup.DapperHandllers.SqlMapperHelper.MapTypesForSqlite();

        return new DataContext(connection, SqliteFactory.Instance, []);
    }

    [Fact]
    public async Task InsertAndGetByIdAsync_ShouldReturnInsertedEntity()
    {
        // Arrange
        DataContext context = CreateInMemoryContext();
        ReceivableAdvanceRequestRepository repository = new(context);
        ReceivableAdvanceRequest request = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            1000m,
            950m,
            DateTime.UtcNow,
            RequestStatus.Pending,
            null);

        // Act
        await repository.InsertAsync(request);
        ReceivableAdvanceRequest? result = await repository.GetByIdAsync(request.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(request.Id);
        result.CreatorId.Should().Be(request.CreatorId);
        result.RequestValue.Should().Be(request.RequestValue);
        result.NetValue.Should().Be(request.NetValue);
        result.Status.Should().Be(request.Status);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateStatusAndFinishData_WhenApproveReques()
    {
        // Arrange
        DataContext context = CreateInMemoryContext();
        ReceivableAdvanceRequestRepository repository = new(context);
        ReceivableAdvanceRequest request = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            1000m,
            950m,
            DateTime.UtcNow,
            RequestStatus.Pending,
            null);

        await repository.InsertAsync(request);
        // Act

        request.Approve(DateTime.UtcNow);
        await repository.UpdateAsync(request);

        ReceivableAdvanceRequest? updated = await repository.GetByIdAsync(request.Id);

        // Assert
        updated.Should().NotBeNull();
        updated.Status.Should().Be(RequestStatus.Approved);
        updated.FinishDate.Should().NotBeNull();
    }

    [Fact]
    public async Task ListByCreatorIdAsync_ShouldReturnRequestsForCreator()
    {
        // Arrange
        DataContext context = CreateInMemoryContext();
        ReceivableAdvanceRequestRepository repository = new(context);
        Guid creatorId = Guid.NewGuid();

        IEnumerable<ReceivableAdvanceRequest> requests = _fixture
            .Build<ReceivableAdvanceRequest>()
            .With(r => r.CreatorId, creatorId)
            .CreateMany();

        foreach (ReceivableAdvanceRequest? request in requests)
        {
            await repository.InsertAsync(request);
        }

        // Act
        IEnumerable<ReceivableAdvanceRequest> list = await repository.ListByCreatorIdAsync(creatorId);

        // Assert
        list.Should().NotBeNull();
        list.Count().Should().Be(requests.Count());
    }
}
