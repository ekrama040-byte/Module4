using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentProvider _paymentProvider;

    public PaymentsController(IPaymentProvider paymentProvider)
    {
        _paymentProvider = paymentProvider;
    }

    [HttpPost("charge")]
    public IActionResult Charge([FromQuery] decimal amountEtb = 250)
    {
        return Ok(_paymentProvider.Charge(amountEtb));
    }
}