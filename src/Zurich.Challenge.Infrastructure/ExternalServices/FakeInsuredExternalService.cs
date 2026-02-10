using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.Interfaces.Services;

namespace Zurich.Challenge.Infrastructure.ExternalServices
{
    public sealed class FakeInsuredExternalService : IInsuredExternalService
    {
        public Task<InsuredDto?> GetByCpfAsync(string cpf, CancellationToken ct)
        {
            if (cpf == "00000000000")
                return Task.FromResult<InsuredDto?>(null);

            if (cpf == "11111111111")
            {
                var minor = new InsuredDto(
                    "Menor de Idade",
                    cpf,
                    DateTime.UtcNow.AddYears(-15));

                return Task.FromResult<InsuredDto?>(minor);
            }

            var insured = new InsuredDto(
                "João da Silva",
                cpf,
                new DateTime(1990, 1, 1));

            return Task.FromResult<InsuredDto?>(insured);
        }
    }
}
