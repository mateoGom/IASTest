using System.Text.Json.Serialization;

namespace Brio.Activaciones.Api.Contracts;

public sealed class RegisterProspectRequest
{
    [JsonPropertyName("tipoDocumento")]
    public string? DocumentType { get; init; }

    [JsonPropertyName("numeroDocumento")]
    public string? DocumentNumber { get; init; }

    [JsonPropertyName("nombres")]
    public string? FirstName { get; init; }

    [JsonPropertyName("apellidos")]
    public string? LastName { get; init; }

    [JsonPropertyName("fechaNacimiento")]
    public DateOnly BirthDate { get; init; }

    [JsonPropertyName("celular")]
    public string? PhoneNumber { get; init; }

    [JsonPropertyName("correo")]
    public string? Email { get; init; }

    [JsonPropertyName("ciudad")]
    public string? City { get; init; }

    [JsonPropertyName("canalesAutorizados")]
    public IReadOnlyCollection<string>? AuthorizedChannels { get; init; }

    [JsonPropertyName("aceptaPolitica")]
    public bool AcceptsPolicy { get; init; }

    [JsonPropertyName("versionPolitica")]
    public string? PolicyVersion { get; init; }
}

public sealed record RegistrationResponse(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("entregarObsequio")] bool DeliverGift,
    [property: JsonPropertyName("inscritoEn")] DateTimeOffset RegisteredAt,
    [property: JsonPropertyName("yaInscrito")] bool AlreadyRegistered = false);

public sealed record ListingResponse(
    [property: JsonPropertyName("campana")] CampaignResponse Campaign,
    [property: JsonPropertyName("elementos")] IReadOnlyList<ProspectResponse> Items,
    [property: JsonPropertyName("paginacion")] PaginationResponse Pagination);

public sealed record CampaignResponse(
    [property: JsonPropertyName("codigo")] string Code,
    [property: JsonPropertyName("nombre")] string Name,
    [property: JsonPropertyName("edadMinima")] int MinimumAge,
    [property: JsonPropertyName("edadMaxima")] int? MaximumAge,
    [property: JsonPropertyName("versionPolitica")] string PolicyVersion,
    [property: JsonPropertyName("cupoDisponible")] int AvailableGiftCount);

public sealed record ProspectResponse(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("nombre")] string Name,
    [property: JsonPropertyName("documento")] string Document,
    [property: JsonPropertyName("celular")] string PhoneNumber,
    [property: JsonPropertyName("correo")] string Email,
    [property: JsonPropertyName("canalesAutorizados")] IReadOnlyList<string> AuthorizedChannels,
    [property: JsonPropertyName("obsequioEntregado")] bool GiftDelivered,
    [property: JsonPropertyName("inscritoEn")] DateTimeOffset RegisteredAt);

public sealed record PaginationResponse(
    [property: JsonPropertyName("pagina")] int Page,
    [property: JsonPropertyName("tamano")] int PageSize,
    [property: JsonPropertyName("haySiguiente")] bool HasNextPage);

public sealed record ApiErrorResponse(
    [property: JsonPropertyName("codigo")] string Code,
    [property: JsonPropertyName("mensaje")] string Message,
    [property: JsonPropertyName("campos")] IReadOnlyList<ApiFieldError> Fields);

public sealed record ApiFieldError(
    [property: JsonPropertyName("campo")] string Field,
    [property: JsonPropertyName("mensaje")] string Message);
