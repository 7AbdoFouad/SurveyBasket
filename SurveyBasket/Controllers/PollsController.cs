//using Swashbuckle.AspNetCore.Annotations;
namespace SurveyBasket.Controllers;

[ApiVersion(1, Deprecated = true)]
[ApiVersion(2)]
//[Route(template: "api/v{v: apiVersion}/[controller]")]
[Route("api/[controller]")]
[ApiController]

public class PollsController(IPollService pollService) : ControllerBase
{
    private readonly IPollService _pollService = pollService;

    //[DisableCors]
    //[EnableCors("xyz")]
    [HttpGet("")]
    [HasPermission(Permissions.GetPolls)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        //var polls = await _pollService.GetAllAsync(cancellationToken);
        //var response = polls.Adapt<IEnumerable<PollResponse>>();
        //return Ok(response);


        //var result = await _pollService.GetAllAsync(cancellationToken);
        //return Ok(result.Value);
        return Ok(await _pollService.GetAllAsync(cancellationToken));
    }

    [MapToApiVersion(1)]
    [HttpGet("current")]
    [Authorize(Roles = DefaultRoles.Member.Name)]
    [EnableRateLimiting(RateLimiters.UserLimiter)]
    //[SwaggerIgnore]

    public async Task<IActionResult> GetCurrentV1(CancellationToken cancellationToken)
    {
        return Ok(await _pollService.GetCurrentAsyncV1(cancellationToken));
    }

    [MapToApiVersion(2)]
    [HttpGet("current")]
    [Authorize(Roles = DefaultRoles.Member.Name)]
    [EnableRateLimiting(RateLimiters.UserLimiter)]
    public async Task<IActionResult> GetCurrentV2(CancellationToken cancellationToken)
    {
        return Ok(await _pollService.GetCurrentAsyncV2(cancellationToken));
    }

    [HttpGet("{id}")]
    [HasPermission(Permissions.GetPolls)]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        //var config = new TypeAdapterConfig();
        //config. NewConfig<Poll, PollResponse>()
        //.Map(dest => dest.Notes, src => src.Description);
        //var response = poll.Adapt<PollResponse>(config);

        var result = await _pollService.GetAsync(id, cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            //: Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
            : result.ToProblem(/*StatusCodes.Status404NotFound*/);
    }


    [HttpPost("")]
    [HasPermission(Permissions.AddPolls)]
    public async Task<IActionResult> Add([FromBody] PollRequest request, CancellationToken cancellationToken
       /*, [FromServices] IValidator<CreatePollRequest> validator*/)
    {
        //var validationResult = validator.Validate(request);

        //if (!validationResult.IsValid)
        //{
        //    var modelState = new ModelStateDictionary();
        //    validationResult.Errors.ForEach(x => modelState.AddModelError(x.PropertyName, x.ErrorMessage));
        //    return ValidationProblem(modelState);
        //}

        var result = await _pollService.AddAsync(request, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)// 201
            : result.ToProblem(/*StatusCodes.Status409Conflict*/);
    }

    [HttpPut("{id}")]
    [HasPermission(Permissions.UpdatePolls)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PollRequest request, CancellationToken cancellationToken)
    {
        //var result = await _pollService.UpdateAsync(id, request, cancellationToken);

        //return result.IsSuccess 
        //    ? NoContent() // 204
        //    //: Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
        //    : result.ToProblem(StatusCodes.Status404NotFound);


        var result = await _pollService.UpdateAsync(id, request, cancellationToken);

        //if (result.IsSuccess)
        //    return NoContent();

        //return result.Error.Equals(PollErrors.DuplicatedPollTitle)
        //        ? result.ToProblem(StatusCodes.Status409Conflict)
        //        : result.ToProblem(StatusCodes.Status404NotFound);
        return result.IsSuccess ? NoContent() : result.ToProblem();

        //return result.IsSuccess
        //    ? NoContent()
        //    : result.ToProblem(
        //        result.Error.Equals(PollErrors.DuplicatedPollTitle) 
        //        ? StatusCodes.Status409Conflict 
        //        : StatusCodes.Status404NotFound
        //    );
    }

    [HttpDelete("{id}")]
    [HasPermission(Permissions.DeletePolls)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _pollService.DeleteAsync(id, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            //: Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
            : result.ToProblem(/*StatusCodes.Status404NotFound*/);
    }

    [HttpPut("{id}/toggle-publish")]
    [HasPermission(Permissions.UpdatePolls)]
    public async Task<IActionResult> TogglePublish([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _pollService.TogglePublishStatusAsync(id, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            //: Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
            : result.ToProblem(/*StatusCodes.Status404NotFound*/);
    }

}
