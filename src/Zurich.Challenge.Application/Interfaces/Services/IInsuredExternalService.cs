using Zurich.Challenge.Application.DTOs;

namespace Zurich.Challenge.Application.Interfaces.Services
{
    public interface IInsuredExternalService
    {
        Task<InsuredDto?> GetByCpfAsync(string cpf, CancellationToken ct);
    }
}
