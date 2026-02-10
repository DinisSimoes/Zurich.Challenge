using Microsoft.AspNetCore.Mvc;
using Zurich.Challenge.Application.UseCases.CreateInsurance;

namespace Zurich.Challenge.Api.Controllers
{
    [ApiController]
    [Route("policies")]
    public class PoliciesController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateInsuranceCommand command,
            [FromServices] CreateInsuranceHandler handler,
            CancellationToken ct)
        {
            var id = await handler.Handle(command, ct);

            return Created($"/policies/{id}", new { id });
        }
    }
}
