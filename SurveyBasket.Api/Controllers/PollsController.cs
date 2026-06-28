using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;

namespace SurveyBasket.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class PollsController(IPollService pollService) : ControllerBase
{
    private readonly IPollService _pollService = pollService;

    [HttpGet("")]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var pollsResult = await _pollService.GetAllAsync(cancellationToken);
        return 
            pollsResult.IsSuccess ? 
            Ok(pollsResult.Value) :
            pollsResult.ToProblem(StatusCodes.Status400BadRequest);
    }

    [HttpGet("{id}")]
    //[DisableCors]
    //[EnableCors("AllowSpecificOrigin")]
    public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var pollResult = await _pollService.GetAsync(id, cancellationToken);
        return
            pollResult.IsSuccess ? 
            Ok(pollResult.Value) : 
            pollResult.ToProblem(StatusCodes.Status400BadRequest);
    }

    [HttpPost("")]
    public async Task<IActionResult> Add([FromBody] PollRequest request, CancellationToken cancellationToken)
    {
        var newPollResult = await _pollService.AddAsync(request, cancellationToken);

        return newPollResult.IsSuccess ? 
            CreatedAtAction(nameof(Get),new {id = newPollResult.Value.Id}, newPollResult.Value) :
            newPollResult.ToProblem(StatusCodes.Status400BadRequest);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PollRequest request, CancellationToken cancellationToken)
    {
        var updateResult = await _pollService.UpdateAsync(id, request, cancellationToken);

        return 
            updateResult.IsSuccess ?
            NoContent() :
            updateResult.ToProblem(StatusCodes.Status400BadRequest);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var deleteResult = await _pollService.DeleteAsync(id, cancellationToken);

        return 
            deleteResult.IsSuccess?
            NoContent() : 
            deleteResult.ToProblem(StatusCodes.Status400BadRequest);
    }

    [HttpPut("{id}/toggle-publish")]
    public async Task<IActionResult> TogglePublish([FromRoute] int id, CancellationToken cancellationToken)
    {
        var toggleResult = await _pollService.TogglePublishStatusAsync(id, cancellationToken);
        return 
            toggleResult.IsSuccess?
            NoContent() : 
            toggleResult.ToProblem(StatusCodes.Status400BadRequest);
    }
}
