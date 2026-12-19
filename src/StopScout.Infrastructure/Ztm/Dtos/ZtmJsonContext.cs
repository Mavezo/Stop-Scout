using System.Text.Json.Serialization;

namespace StopScout.Infrastructure.Ztm.Dtos;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ZtmDeparturesDto))]
[JsonSerializable(typeof(ZtmStopsDto))]
[JsonSerializable(typeof(ZtmVehiclesDto))]
internal sealed partial class ZtmJsonContext : JsonSerializerContext;
