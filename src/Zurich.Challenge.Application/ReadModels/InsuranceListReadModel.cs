using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Application.ReadModels
{
    public sealed record InsuranceListReadModel(
        Guid Id,
        decimal VehicleValue,
        decimal RiskRate,
        decimal Premium,
        string InsuredCpf,
        DateTime CreatedAt
);
}
