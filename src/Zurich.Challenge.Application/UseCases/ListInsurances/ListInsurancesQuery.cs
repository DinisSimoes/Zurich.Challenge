namespace Zurich.Challenge.Application.UseCases.ListInsurances
{
    public sealed record ListInsurancesQuery(int Page = 1, int PageSize = 10);
}
