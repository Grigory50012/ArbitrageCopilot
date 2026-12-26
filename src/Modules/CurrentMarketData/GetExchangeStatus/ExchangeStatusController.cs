using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace ArbitrageCopilot.CurrentMarketData.GetExchangeStatus;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public sealed class ExchangeStatusController : ControllerBase
{
    /// <summary>State of every supported exchange: it is not responding after 30 seconds without a successful poll.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ExchangeStatusDto>), StatusCodes.Status200OK)]
    public ActionResult<List<ExchangeStatusDto>> GetExchangeStatus()
    {
        // The store is internal, so it cannot be a parameter of a public action.
        var store = HttpContext.RequestServices.GetRequiredService<CurrentMarketDataStore>();
        return Ok(store.GetStatuses()
            .Select(status => new ExchangeStatusDto(
                status.Exchange.Value, status.Responding, status.LastSuccessOnUtc?.UtcDateTime, status.ErrorCode))
            .ToList());
    }
}
