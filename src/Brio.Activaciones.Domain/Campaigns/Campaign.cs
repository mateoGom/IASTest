using Brio.Activaciones.Domain.Common;

namespace Brio.Activaciones.Domain.Campaigns;

public sealed class Campaign
{
    private Campaign(
        Guid id,
        string code,
        string brandName,
        string name,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        int minimumAge,
        int? maximumAge,
        int giftQuota,
        int giftsClaimed,
        string policyVersion)
    {
        Id = id;
        Code = code;
        BrandName = brandName;
        Name = name;
        StartsAt = startsAt;
        EndsAt = endsAt;
        MinimumAge = minimumAge;
        MaximumAge = maximumAge;
        GiftQuota = giftQuota;
        GiftsClaimed = giftsClaimed;
        PolicyVersion = policyVersion;
    }

    public Guid Id { get; }

    public string Code { get; }

    public string BrandName { get; }

    public string Name { get; }

    public DateTimeOffset StartsAt { get; }

    public DateTimeOffset EndsAt { get; }

    public int MinimumAge { get; }

    public int? MaximumAge { get; }

    public int GiftQuota { get; }

    public int GiftsClaimed { get; private set; }

    public string PolicyVersion { get; }

    public int AvailableGiftCount => GiftQuota - GiftsClaimed;

    public static Campaign Create(
        string code,
        string brandName,
        string name,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        int minimumAge,
        int? maximumAge,
        int giftQuota,
        string policyVersion,
        int giftsClaimed = 0,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Campaign code is required.");
        }

        if (string.IsNullOrWhiteSpace(brandName))
        {
            throw new DomainException("Campaign brand name is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Campaign name is required.");
        }

        if (endsAt < startsAt)
        {
            throw new DomainException("Campaign end must be after its start.");
        }

        if (minimumAge is < 0 or > 120)
        {
            throw new DomainException("Campaign minimum age must be between 0 and 120.");
        }

        if (maximumAge is < 0 or > 120 || (maximumAge.HasValue && maximumAge < minimumAge))
        {
            throw new DomainException("Campaign maximum age is invalid.");
        }

        if (giftQuota < 0 || giftsClaimed < 0 || giftsClaimed > giftQuota)
        {
            throw new DomainException("Campaign gift quota values are invalid.");
        }

        if (string.IsNullOrWhiteSpace(policyVersion))
        {
            throw new DomainException("Campaign policy version is required.");
        }

        return new Campaign(
            id ?? Guid.NewGuid(),
            code.Trim().ToUpperInvariant(),
            brandName.Trim(),
            name.Trim(),
            startsAt,
            endsAt,
            minimumAge,
            maximumAge,
            giftQuota,
            giftsClaimed,
            policyVersion.Trim().ToUpperInvariant());
    }

    public bool IsActiveAt(DateTimeOffset instant) => instant >= StartsAt && instant <= EndsAt;

    public bool AcceptsAge(DateOnly birthDate, DateOnly today)
    {
        if (birthDate > today)
        {
            return false;
        }

        var age = today.Year - birthDate.Year;
        if (birthDate > today.AddYears(-age))
        {
            age--;
        }

        return age >= MinimumAge && (!MaximumAge.HasValue || age <= MaximumAge.Value);
    }

    public bool TryClaimGift()
    {
        if (AvailableGiftCount == 0)
        {
            return false;
        }

        GiftsClaimed++;
        return true;
    }
}
