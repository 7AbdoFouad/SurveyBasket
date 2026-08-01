namespace SurveyBasket.Controllers;

[ApiVersion(1, Deprecated = true)]
[ApiVersion(2)]
[Route("[controller]")]
[ApiController]
[EnableRateLimiting(RateLimiters.IpLimiter)]
[Produces("application/json")]

public class AuthController(IAuthService authService, ILogger<AuthController> logger/*,IOptions<JwtOptions> jwtOptions)*/) : ControllerBase
{
    private readonly IAuthService _authService = authService;
    private readonly ILogger<AuthController> _logger = logger;

    //private readonly JwtOptions jwtOptions = jwtOptions.Value; 

    //XMl comments for swagger documentation
    /// <summary>
    /// Allow users to get Jwt token
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>Return Jwt token if credentials were valid</returns>

    [HttpPost("")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    //[ResponseCache(Duration = 60)]
    //[OutputCache(Duration = 60)]
    //[OutputCache(PolicyName = "Polls")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        //_logger.LogCritical(message: "Hello from auth controller");
        _logger.LogInformation("Logging with email: {email} and password: {password}", request.Email, request.Password);

        //throw new Exception("AuthController is disabled for demo purposes.");

        var authResult = await _authService.GetTokenAsync(request.Email, request.Password, cancellationToken);

        //return authResult.IsSuccess ? Ok(authResult.Value) : Problem(statusCode: StatusCodes.Status401Unauthorized, title: authResult.Error.Code, detail: authResult.Error.Description);
        return authResult.IsSuccess
           ? Ok(authResult.Value)
           : authResult.ToProblem(/*StatusCodes.Status401Unauthorized*/);

        //return authResult.Match(
        //    Ok,
        //    error => Problem(statusCode: StatusCodes.Status401Unauthorized, title: error.Code, detail: error.Description)
        //);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var authResult = await _authService.GetRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

        //return authResult.IsSuccess ? Ok(authResult.Value) : Problem(statusCode: StatusCodes.Status401Unauthorized, title: authResult.Error.Code, detail: authResult.Error.Description);
        return authResult.IsSuccess ? Ok(authResult.Value) : authResult.ToProblem(/*StatusCodes.Status401Unauthorized*/);
    }

    [HttpPost("revoke-refresh-token")]
    public async Task<IActionResult> RevokeRefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.RevokeRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

        //return result.IsSuccess ? Ok() : Problem(statusCode: StatusCodes.Status401Unauthorized, title: result.Error.Code, detail: result.Error.Description);
        return result.IsSuccess ? Ok() : result.ToProblem(/*StatusCodes.Status401Unauthorized*/);
    }

    [HttpPost("register")]
    [DisableRateLimiting]

    ///public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    ///{
    ///    var result = await _authService.RegisterAsync(request, cancellationToken);
    ///    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    ///}
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request, cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.ConfirmEmailAsync(request);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("resend-confirmation-email")]
    public async Task<IActionResult> ResendConfirmationEmail([FromBody] ResendConfirmationEmailRequest request, CancellationToken cancellationToken)
    {
        var result = await _authService.ResendConfirmationEmailAsync(request);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordRequest request)
    {
        var result = await _authService.SendResetPasswordCodeAsync(request.Email);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _authService.ResetPasswordAsync(request);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    //[HttpGet(template: "test")]
    //[EnableRateLimiting(policyName: "sliding")]
    //public IActionResult Test()
    //{
    //    Thread.Sleep(6000);
    //    return Ok();
    //}
}