using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Application.DTOs
{
    public sealed record InsuranceListItemDto(
        Guid Id,
        decimal VehicleValue,
        decimal RiskRate,
        decimal Premium,
        string InsuredCpf,
        DateTime CreatedAt
    );
}
