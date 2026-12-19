namespace StopScout.Infrastructure.Ztm.Dtos;

internal sealed record ZtmVehiclesDto(IReadOnlyList<ZtmVehicleDto>? Results);

internal sealed record ZtmVehicleDto(
    string? VehicleCode,
    string? Brand,
    string? Model,
    int? ProductionYear,
    string? Patron,
    bool? AirConditioning,
    bool? WheelchairsRamp,
    int? BikeHolders,
    bool? Usb);
