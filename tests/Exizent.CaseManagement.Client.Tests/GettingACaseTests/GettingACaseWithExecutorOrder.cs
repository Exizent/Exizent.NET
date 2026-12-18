using System.Text.Json.Nodes;
using Exizent.CaseManagement.Client.Models;
using Exizent.CaseManagement.Client.Tests.JsonBuilders;
using FluentAssertions;
using Xunit;

namespace Exizent.CaseManagement.Client.Tests.GettingACaseTests;

public sealed class GettingACaseWithExecutorOrder : IClassFixture<Harness>
{
    private readonly Harness _harness;

    public GettingACaseWithExecutorOrder(Harness harness) => _harness = harness;

    [Fact]
    public async Task ShouldReturnTheExecutorIdsInTheOrderSent()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var third = Guid.NewGuid();
        var caseResourceRepresentation = new CaseResourceRepresentationBuilder()
            .WithExecutorOrder(second, third, first)
            .Build();

        var caseDetails = await GetCase(CaseJsonBuilder.Build(caseResourceRepresentation), caseResourceRepresentation.Id);

        caseDetails.ExecutorOrder.Should().Equal(second, third, first);
    }

    [Fact]
    public async Task ShouldReturnNoExecutorIdsWhenExecutorOrderIsNotSent()
    {
        var caseResourceRepresentation = new CaseResourceRepresentationBuilder()
            .Build();
        var body = CaseJsonBuilder.Build(caseResourceRepresentation);

        body.ContainsKey("executorOrder").Should().BeFalse();
        var caseDetails = await GetCase(body, caseResourceRepresentation.Id);

        caseDetails.ExecutorOrder.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldReturnNoExecutorIdsWhenExecutorOrderIsNull()
    {
        var caseResourceRepresentation = new CaseResourceRepresentationBuilder()
            .Build();
        var body = CaseJsonBuilder.Build(caseResourceRepresentation);
        body.Add("executorOrder", null);

        var caseDetails = await GetCase(body, caseResourceRepresentation.Id);

        caseDetails.ExecutorOrder.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldReturnNoExecutorIdsWhenExecutorOrderIsEmpty()
    {
        var caseResourceRepresentation = new CaseResourceRepresentationBuilder()
            .Build();
        var body = CaseJsonBuilder.Build(caseResourceRepresentation);
        body.Add("executorOrder", new JsonArray());

        var caseDetails = await GetCase(body, caseResourceRepresentation.Id);

        caseDetails.ExecutorOrder.Should().BeEmpty();
    }

    private async Task<CaseResourceRepresentation> GetCase(JsonObject body, Guid caseId)
    {
        _harness.ClientHandler.AddGetCaseResponse(caseId, body.ToJsonString());

        var caseDetails = await _harness.Client.GetCase(caseId);

        caseDetails.Should().NotBeNull();
        return caseDetails!;
    }
}
