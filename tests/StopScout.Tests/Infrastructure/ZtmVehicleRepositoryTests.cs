using StopScout.Application.UseCases;

namespace StopScout.Tests.Infrastructure;

public sealed class ZtmVehicleRepositoryTests
{
    [Fact]
    public async Task GetFleet_MapsEquipmentAndTidiesNames()
    {
        using var server = new ZtmServer().Returns(
            """
            {"count":2,"results":[
            {"vehicleCode":"1011","brand":"Pesa Bydgoszcz  S.A.","model":"120NaG","productionYear":2011,"patron":"Jan Heweliusz","airConditioning":true,"wheelchairsRamp":true,"bikeHolders":1,"usb":false,"length":30.12},
            {"vehicleCode":"2301","brand":"Solaris","model":"Urbino 18","productionYear":2009,"patron":"brak","airConditioning":false,"wheelchairsRamp":false,"bikeHolders":0,"usb":true,"length":18}]}
            """);

        var fleet = await server.Vehicles.GetFleetAsync();

        var tram = fleet["1011"];
        Assert.Equal("Pesa 120NaG", tram.Model);
        Assert.Equal(2011, tram.ProductionYear);
        Assert.Equal("Jan Heweliusz", tram.Patron);
        Assert.True(tram.HasAirConditioning);
        Assert.True(tram.HasWheelchairRamp);
        Assert.True(tram.HasBikeSpace);
        Assert.False(tram.HasUsb);

        var bus = fleet["2301"];
        Assert.Null(bus.Patron);
        Assert.False(bus.HasBikeSpace);
    }

    [Fact]
    public async Task GetFleetUseCase_Offline_YieldsEmptyFleet()
    {
        using var server = new ZtmServer().Fails(new HttpRequestException(), times: 3);

        Assert.Empty(await new GetFleetUseCase(server.Vehicles).ExecuteAsync());
    }
}
