using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Zurich.Challenge.Application.DTOs;
using Zurich.Challenge.Application.UseCases.CreateInsurance;
using Zurich.Challenge.Application.UseCases.GetInsuranceById;
using Zurich.Challenge.Application.UseCases.GetInsurancePremiumBreakdown;
using Zurich.Challenge.Application.UseCases.GetInsuranceReport;
using Zurich.Challenge.Application.UseCases.ListInsurances;

namespace Zurich.Challenge.Api.Controllers
{
    /// <summary>
    /// Manages insurance policies including creation, retrieval,
    /// reporting and premium breakdown.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/insurances")]
    public sealed class InsurancesController : ControllerBase
    {
        private readonly CreateInsuranceHandler _createHandler;
        private readonly GetInsuranceByIdHandler _getHandler;
        private readonly GetInsuranceReportHandler _reportHandler;
        private readonly ListInsurancesHandler _listHandler;
        private readonly GetPremiumBreakdownHandler _breakdownHandler;

        public InsurancesController(
            CreateInsuranceHandler createHandler,
            GetInsuranceByIdHandler getHandler,
            GetInsuranceReportHandler reportHandler,
            ListInsurancesHandler listHandler,
            GetPremiumBreakdownHandler breakdownHandler)
        {
            _createHandler = createHandler;
            _getHandler = getHandler;
            _reportHandler = reportHandler;
            _listHandler = listHandler;
            _breakdownHandler = breakdownHandler;
        }

        /// <summary>
        /// Creates a new insurance policy.
        /// </summary>
        /// <remarks>
        /// Registers a new insurance policy based on the provided vehicle and insured data.
        ///
        /// **Request example:**
        ///
        /// ```json
        /// {
        ///   "brand": "Ford",
        ///   "model": "Mustang",
        ///   "vehicleValue": "250000",
        ///   "insuredCpf": "12345678900"
        /// }
        /// ```
        ///
        /// **Response example (201):**
        /// ```json
        /// {
        ///   "insurance": {
        ///     "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
        ///     "commercialPremium": 200,
        ///     "createdAt": "2026-01-01T00:00:00.0000000Z"
        ///   }
        /// }
        /// ```
        /// </remarks>
        /// <response code="201">Insurance successfully created.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Create(
            CreateInsuranceCommand command,
            CancellationToken ct)
        {
            var response = await _createHandler.Handle(command, ct);

            return Created($"/api/v1/insurances/{response.Id}", new { insurance = response });
        }

        /// <summary>
        /// Retrieves an insurance policy by its identifier.
        /// </summary>
        /// <remarks>
        /// Returns detailed information about a specific insurance policy.
        ///
        /// **Response example (200):**
        /// ```json
        /// {
        ///    "id": "2807b7ee-7713-4876-98c4-e59406be22ee",
        ///    "vehicleValue": 23344440,
        ///    "riskRate": 0.025,
        ///    "premium": 631175.3,
        ///    "insured": {
        ///       "name": "João da Silva",
        ///       "cpf": "12345",
        ///       "birthDate": "2026-02-12T01:40:27.15699Z"
        ///    }
        /// }
        /// ```
        /// </remarks>
        /// <response code="200">Insurance found.</response>
        /// <response code="404">Insurance not found.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(InsuranceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<InsuranceDto>> GetById(
            Guid id,
            CancellationToken ct)
        {
            var insurance = await _getHandler.Handle(
                new GetInsuranceByIdQuery(id), ct);

            if (insurance is null)
                return NotFound();

            return Ok(insurance);
        }

        /// <summary>
        /// Lists insurance policies with pagination.
        /// </summary>
        /// <remarks>
        /// Retrieves a paginated list of insurance policies.
        ///
        /// **Response example:**
        /// ```json
        /// [
        ///    {
        ///       "id": "2807b7ee-7713-4876-98c4-e59406be22ee",
        ///       "vehicleValue": 23344440,
        ///       "riskRate": 0.025,
        ///       "premium": 631175.3,
        ///       "insuredCpf": "12345",
        ///       "createdAt": "2026-02-12T01:40:27.15699Z"
        ///    }
        /// ]
        /// ```
        /// </remarks>
        /// <response code="200">Paged list returned successfully.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<InsuranceListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IReadOnlyList<InsuranceListItemDto>>> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var result = await _listHandler.Handle(
                new ListInsurancesQuery(page, pageSize), ct);

            return Ok(result);
        }

        /// <summary>
        /// Generates an insurance portfolio report.
        /// </summary>
        /// <remarks>
        /// Returns aggregated metrics including total policies,
        /// active policies and total premium value.
        ///
        /// **Response example:**
        /// ```json
        /// {
        ///   "averageVehicleValue": 25000,
        ///   "averageCommercialPremium": 1000,
        ///   "averageRiskPremium": 100,
        ///   "totalPolicies": 1
        /// }
        /// ```
        /// </remarks>
        /// <response code="200">Report generated successfully.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("report")]
        [ProducesResponseType(typeof(InsuranceReportResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<InsuranceReportResponse>> GetReport(
            CancellationToken ct)
        {
            var report = await _reportHandler.Handle(
                new GetInsuranceReportQuery(), ct);

            return Ok(report);
        }

        /// <summary>
        /// Retrieves the premium breakdown for an insurance policy.
        /// </summary>
        /// <remarks>
        /// Provides a detailed breakdown of how the insurance premium
        /// was calculated.
        ///
        /// **Response example:**
        /// ```json
        /// {
        ///   "riskRate": 0.025,
        ///   "riskPremium": 583611,
        ///   "purePremium": 601119.33
        ///   "commercialPremium": 631175.3
        /// }
        /// ```
        /// </remarks>
        /// <response code="200">Breakdown returned successfully.</response>
        /// <response code="404">Insurance not found.</response>
        /// <response code="500">Unexpected server error.</response>
        [HttpGet("{id:guid}/premium-breakdown")]
        [ProducesResponseType(typeof(PremiumBreakdownDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PremiumBreakdownDto>> GetPremiumBreakdown(
            Guid id,
            CancellationToken ct)
        {
            var result = await _breakdownHandler.Handle(
                new GetPremiumBreakdownQuery(id), ct);

            if (result is null)
                return NotFound();

            return Ok(result);
        }
    }
}