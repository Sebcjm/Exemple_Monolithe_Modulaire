using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api")]
public class IdentityController : ControllerBase
{
    private readonly IAccountService _accountService;

    public IdentityController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AccountResponse>> Register(RegisterRequest request)
    {
        AccountResponse response = await _accountService.RegisterAsync(request);
        return Ok(response);
    }
}