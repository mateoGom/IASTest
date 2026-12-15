namespace Brio.Activaciones.Api.Authentication;

public static class TestPromoterTokenResolver
{
    private static readonly IReadOnlyDictionary<string, string> PromotersByToken =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["tok-prm-014"] = "PRM-014",
            ["tok-prm-022"] = "PRM-022",
            ["tok-prm-031"] = "PRM-031"
        };

    public static bool TryResolve(string? authorizationHeader, out string promoterId)
    {
        promoterId = string.Empty;

        if (string.IsNullOrWhiteSpace(authorizationHeader))
        {
            return false;
        }

        const string bearerPrefix = "Bearer ";
        if (!authorizationHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var token = authorizationHeader[bearerPrefix.Length..].Trim();
        return PromotersByToken.TryGetValue(token, out promoterId!);
    }
}
