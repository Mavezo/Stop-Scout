using StopScout.Domain.Entities;
using StopScout.Domain.ValueObjects;

namespace StopScout.Tests.Domain;

public sealed class StopGroupTests
{
    [Fact]
    public void FromStops_JoinsPolesOfOneNameAndZone()
    {
        var groups = StopGroup.FromStops(
        [
            new Stop { Id = 2002, Name = "Dworzec Główny", Zone = "Gdańsk", PoleCode = "02", Modes = TransportMode.Tram },
            new Stop { Id = 1023, Name = "Dworzec Główny", Zone = "Gdańsk", PoleCode = "01", Modes = TransportMode.Bus }
        ]);

        var group = Assert.Single(groups);
        Assert.Equal([1023, 2002], group.Poles.Select(pole => pole.Id));
        Assert.Equal(TransportMode.Bus | TransportMode.Tram, group.Modes);
    }

    [Fact]
    public void FromStops_KeepsSameNameInDifferentZonesApart()
    {
        var groups = StopGroup.FromStops(
        [
            new Stop { Id = 1, Name = "Dworcowa", Zone = "Gdańsk" },
            new Stop { Id = 2, Name = "Dworcowa", Zone = "Sopot" }
        ]);

        Assert.Equal(2, groups.Count);
    }
}
