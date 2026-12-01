using Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Mentoring;

[ApiController]
[Route("mentoring")]
public sealed class MentoringController(MentoringService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<MentoringResponse>> List()
    {
        var responses = service.List().Select(entity => entity.ToResponse()).ToList();
        return Ok(responses);
    }

    [HttpPost]
    public ActionResult Create([FromBody] MentoringRequest request)
    {
        var result = service.Create(request);
        if (result.Status == ServiceStatus.Invalid)
        {
            return UnprocessableEntity(ErrorResponse.Validation(result.Errors!));
        }

        return CreatedAtAction(nameof(Get), new { uuid = result.Value!.Uuid }, null);
    }

    [HttpGet("{uuid:guid}")]
    public ActionResult<MentoringResponse> Get(Guid uuid)
    {
        var entity = service.Get(uuid);
        return entity is null
            ? NotFound(ErrorResponse.NotFound())
            : Ok(entity.ToResponse());
    }

    [HttpPut("{uuid:guid}")]
    public ActionResult Update(Guid uuid, [FromBody] MentoringRequest request)
    {
        var result = service.Update(uuid, request);
        return result.Status switch
        {
            ServiceStatus.Ok => NoContent(),
            ServiceStatus.NotFound => NotFound(ErrorResponse.NotFound()),
            _ => UnprocessableEntity(ErrorResponse.Validation(result.Errors!)),
        };
    }

    [HttpDelete("{uuid:guid}")]
    public ActionResult Delete(Guid uuid)
    {
        return service.Delete(uuid)
            ? NoContent()
            : NotFound(ErrorResponse.NotFound());
    }
}
