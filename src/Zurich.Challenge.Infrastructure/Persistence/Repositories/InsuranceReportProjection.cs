using System;
using System.Collections.Generic;
using System.Text;

namespace Zurich.Challenge.Infrastructure.Persistence.Repositories
{
    public sealed record InsuranceReportProjection(
        decimal AverageVehicleValue,
        decimal AveragePremium,
        decimal AverageRiskPremium,
        int TotalInsurances
    );
}
