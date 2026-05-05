using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SovereignWealth.Application.Interfaces;
using System.Threading.Tasks;

namespace SovereignWealth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class ExchangeController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeService;

        public ExchangeController(IExchangeRateService exchangeService)
        {
            _exchangeService = exchangeService;
        }

        [HttpGet("rate")]
        public async Task<IActionResult> GetRate([FromQuery] string from = "BRL", [FromQuery] string to = "CAD")
        {
            var rate = await _exchangeService.GetExchangeRateAsync(from, to);

            return Ok(new
            {
                From = from,
                To = to,
                Rate = rate
            });
        }
    }
}