using Brio.Activaciones.Api.Authentication;
using Brio.Activaciones.Api.Contracts;
using Brio.Activaciones.Application.Common;
using Brio.Activaciones.Application.Prospects.ListProspects;
using Brio.Activaciones.Application.Prospects.RegisterProspect;
using Brio.Activaciones.Application.Prospects.DeleteProspect;
using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Api.Endpoints;

public static class ProspectEndpoints
{
    public static IEndpointRouteBuilder MapProspectEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(
            "/api/v1/campaigns/{campaignCode}/prospects",
            RegisterProspectAsync);

        endpoints.MapGet(
            "/api/v1/campaigns/{campaignCode}/prospects",
            ListProspectsAsync);

        endpoints.MapDelete(
            "/api/v1/campaigns/{campaignCode}/prospects/{prospectId:guid}",
            DeleteProspectAsync);

        return endpoints;
    }

    private static async Task<IResult> DeleteProspectAsync(
        string campaignCode,
        Guid prospectId,
        HttpContext httpContext,
        DeleteProspectHandler handler,
        CancellationToken cancellationToken)
    {
        if (!TryGetPromoter(httpContext, out var promoterId, out var unauthorizedResult))
        {
            return unauthorizedResult!;
        }

        try
        {
            var result = await handler.HandleAsync(
                new DeleteProspectCommand(campaignCode, promoterId, prospectId), cancellationToken);
            return result.Deleted ? Results.NoContent() : Results.NotFound();
        }
        catch (CampaignAccessDeniedException exception)
        {
            return Results.Json(Error("CAMPAIGN_NOT_ASSIGNED", exception.Message), statusCode: StatusCodes.Status403Forbidden);
        }
        catch (CampaignNotFoundException exception)
        {
            return Results.Json(Error("CAMPAIGN_NOT_FOUND", exception.Message), statusCode: StatusCodes.Status404NotFound);
        }
        catch (DomainException exception)
        {
            return ValidationError(exception.Message);
        }
    }

    private static async Task<IResult> RegisterProspectAsync(
        string campaignCode,
        RegisterProspectRequest? request,
        HttpContext httpContext,
        RegisterProspectHandler handler,
        CancellationToken cancellationToken)
    {
        if (!TryGetPromoter(httpContext, out var promoterId, out var unauthorizedResult))
        {
            return unauthorizedResult!;
        }

        if (request is null)
        {
            return ValidationError("Request body is required.", "body");
        }

        try
        {
            var command = new RegisterProspectCommand(
                campaignCode,
                promoterId,
                ParseDocumentType(request.DocumentType),
                request.DocumentNumber ?? string.Empty,
                request.FirstName ?? string.Empty,
                request.LastName ?? string.Empty,
                request.BirthDate,
                request.PhoneNumber ?? string.Empty,
                request.Email ?? string.Empty,
                request.City ?? string.Empty,
                ParseChannels(request.AuthorizedChannels),
                request.AcceptsPolicy,
                request.PolicyVersion ?? string.Empty);

            var result = await handler.HandleAsync(command, cancellationToken);
            var statusCode = result.AlreadyRegistered ? StatusCodes.Status200OK : StatusCodes.Status201Created;

            return Results.Json(
                new RegistrationResponse(
                    result.ProspectId,
                    result.GiftDelivered,
                    result.RegisteredAt,
                    result.AlreadyRegistered),
                statusCode: statusCode);
        }
        catch (CampaignAccessDeniedException exception)
        {
            return Results.Json(Error("CAMPAIGN_NOT_ASSIGNED", exception.Message), statusCode: StatusCodes.Status403Forbidden);
        }
        catch (CampaignNotFoundException exception)
        {
            return Results.Json(Error("CAMPAIGN_NOT_FOUND", exception.Message), statusCode: StatusCodes.Status404NotFound);
        }
        catch (PersistenceConcurrencyException exception)
        {
            return Results.Json(Error("CONCURRENCY", exception.Message), statusCode: StatusCodes.Status409Conflict);
        }
        catch (DomainException exception)
        {
            return ValidationError(exception.Message);
        }
        catch (FormatException exception)
        {
            return ValidationError(exception.Message);
        }
    }

    private static async Task<IResult> ListProspectsAsync(
        string campaignCode,
        HttpContext httpContext,
        ListProspectsHandler handler,
        CancellationToken cancellationToken,
        int page = 1,
        int pageSize = 20)
    {
        if (!TryGetPromoter(httpContext, out var promoterId, out var unauthorizedResult))
        {
            return unauthorizedResult!;
        }

        try
        {
            var result = await handler.HandleAsync(
                new ListProspectsQuery(campaignCode, promoterId, page, pageSize),
                cancellationToken);

            return Results.Ok(new ListingResponse(
                new CampaignResponse(
                    result.Campaign.Code,
                    result.Campaign.Name,
                    result.Campaign.MinimumAge,
                    result.Campaign.MaximumAge,
                    result.Campaign.PolicyVersion,
                    result.Campaign.AvailableGiftCount),
                result.Items.Select(item => new ProspectResponse(
                    item.Id,
                    item.Name,
                    item.Document,
                    item.PhoneNumber,
                    item.Email,
                    item.AuthorizedChannels.Select(ToContractChannel).ToArray(),
                    item.GiftDelivered,
                    item.RegisteredAt)).ToArray(),
                new PaginationResponse(
                    result.Pagination.Page,
                    result.Pagination.PageSize,
                    result.Pagination.HasNextPage)));
        }
        catch (CampaignAccessDeniedException exception)
        {
            return Results.Json(Error("CAMPAIGN_NOT_ASSIGNED", exception.Message), statusCode: StatusCodes.Status403Forbidden);
        }
        catch (CampaignNotFoundException exception)
        {
            return Results.Json(Error("CAMPAIGN_NOT_FOUND", exception.Message), statusCode: StatusCodes.Status404NotFound);
        }
        catch (DomainException exception)
        {
            return ValidationError(exception.Message);
        }
    }

    private static bool TryGetPromoter(
        HttpContext httpContext,
        out string promoterId,
        out IResult? unauthorizedResult)
    {
        if (TestPromoterTokenResolver.TryResolve(
                httpContext.Request.Headers.Authorization,
                out promoterId))
        {
            unauthorizedResult = null;
            return true;
        }

        unauthorizedResult = Results.Json(
            Error("UNAUTHORIZED", "A valid bearer token is required."),
            statusCode: StatusCodes.Status401Unauthorized);
        return false;
    }

    private static DocumentType ParseDocumentType(string? value)
    {
        return value?.Trim().ToUpperInvariant() switch
        {
            "CC" => DocumentType.Cc,
            "CE" => DocumentType.Ce,
            "PPT" => DocumentType.Ppt,
            "PA" => DocumentType.Pa,
            _ => throw new DomainException("Document type must be CC, CE, PPT, or PA.")
        };
    }

    private static IReadOnlyCollection<CommunicationChannel> ParseChannels(
        IReadOnlyCollection<string>? values)
    {
        return (values ?? Array.Empty<string>())
            .Select(value => value.Trim().ToUpperInvariant() switch
            {
                "CORREO" => CommunicationChannel.Email,
                "SMS" => CommunicationChannel.Sms,
                "WHATSAPP" => CommunicationChannel.WhatsApp,
                _ => throw new DomainException("Communication channels must be CORREO, SMS, or WHATSAPP.")
            })
            .Distinct()
            .ToArray();
    }

    private static string ToContractChannel(CommunicationChannel channel) => channel switch
    {
        CommunicationChannel.Email => "CORREO",
        CommunicationChannel.Sms => "SMS",
        CommunicationChannel.WhatsApp => "WHATSAPP",
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, null)
    };

    private static IResult ValidationError(string message, string field = "") =>
        Results.Json(
            Error("VALIDATION", message, field),
            statusCode: StatusCodes.Status422UnprocessableEntity);

    private static ApiErrorResponse Error(
        string code,
        string message,
        string field = "") =>
        new(
            code,
            message,
            string.IsNullOrWhiteSpace(field)
                ? Array.Empty<ApiFieldError>()
                : new[] { new ApiFieldError(field, message) });
}
