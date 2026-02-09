namespace Zurich.Challenge.Application.DTOs
{
    public sealed record InsuranceResponse(
        Guid Id,
        decimal CommercialPremium,
        DateTime CreatedAt)
    {
        public static InsuranceResponse FromEntity(Domain.Entities.Insurance insurance)
            => new(
                insurance.Id,
                insurance.CommercialPremium.Amount,
                insurance.CreatedAt
            );
    }
}
