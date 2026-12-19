using StopScout.Application.Abstractions;
using StopScout.Application.UseCases;
using StopScout.Domain.Entities;

namespace StopScout.Tests.Application;

public sealed class StopGroupUseCasesTests
{
    private readonly StubRepository _repository = new(
        new Stop { Id = 1, Name = "Żabi Kruk", Zone = "Gdańsk", PoleCode = "01" },
        new Stop { Id = 2, Name = "Łostowice", Zone = "Gdańsk", PoleCode = "01" },
        new Stop { Id = 3, Name = "Zaspa", Zone = "Gdańsk", PoleCode = "02" },
        new Stop { Id = 4, Name = "Zaspa", Zone = "Gdańsk", PoleCode = "01" },
        new Stop { Id = 5, Name = "Lipce", Zone = "Gdańsk", PoleCode = "01" });

    [Fact]
    public async Task GetStopGroups_SortsByPolishAlphabet()
    {
        var groups = await new GetStopGroupsUseCase(_repository).ExecuteAsync();

        Assert.Equal(["Lipce", "Łostowice", "Zaspa", "Żabi Kruk"], groups.Select(group => group.Name));
    }

    [Fact]
    public async Task FindStopGroup_ReturnsSiblingPoles()
    {
        var group = await new FindStopGroupUseCase(_repository).ExecuteAsync(3);

        Assert.Equal([4, 3], group!.Poles.Select(pole => pole.Id));
    }

    [Fact]
    public async Task FindStopGroup_UnknownStop_ReturnsNull()
    {
        Assert.Null(await new FindStopGroupUseCase(_repository).ExecuteAsync(404));
    }

    private sealed class StubRepository(params Stop[] stops) : IStopRepository
    {
        public Task<IReadOnlyList<Stop>> GetAllAsync(bool forceRefresh = false, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Stop>>(stops);
    }
}
