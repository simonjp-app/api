using Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.MateriPpm;

[ApiController]
[Route("materi-ppm")]
public sealed class MateriPpmController(MateriPpmService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<MateriPpmResponse>> List()
    {
        var responses = service.List().Select(entity => entity.ToResponse()).ToList();
        return Ok(responses);
    }

    [HttpPost]
    public ActionResult Create([FromBody] MateriPpmRequest request)
    {
        var entity = service.Create(request);
        return CreatedAtAction(nameof(Get), new { uuid = entity.Uuid }, null);
    }

    [HttpGet("{uuid:guid}")]
    public ActionResult<MateriPpmResponse> Get(Guid uuid)
    {
        var entity = service.Get(uuid);
        return entity is null
            ? NotFound(ErrorResponse.NotFound())
            : Ok(entity.ToResponse());
    }

    [HttpPut("{uuid:guid}")]
    public ActionResult Update(Guid uuid, [FromBody] MateriPpmRequest request)
    {
        return service.Update(uuid, request)
            ? NoContent()
            : NotFound(ErrorResponse.NotFound());
    }

    [HttpDelete("{uuid:guid}")]
    public ActionResult Delete(Guid uuid)
    {
        return service.Delete(uuid)
            ? NoContent()
            : NotFound(ErrorResponse.NotFound());
    }
}
