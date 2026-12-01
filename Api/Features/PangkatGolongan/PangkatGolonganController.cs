using Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.PangkatGolongan;

[ApiController]
[Route("pangkat-golongan")]
public sealed class PangkatGolonganController(PangkatGolonganService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<PangkatGolonganResponse>> List()
    {
        var responses = service.List().Select(entity => entity.ToResponse()).ToList();
        return Ok(responses);
    }

    [HttpPost]
    public ActionResult Create([FromBody] PangkatGolonganRequest request)
    {
        var entity = service.Create(request);
        return CreatedAtAction(nameof(Get), new { uuid = entity.Uuid }, null);
    }

    [HttpGet("{uuid:guid}")]
    public ActionResult<PangkatGolonganResponse> Get(Guid uuid)
    {
        var entity = service.Get(uuid);
        return entity is null
            ? NotFound(ErrorResponse.NotFound())
            : Ok(entity.ToResponse());
    }

    [HttpPut("{uuid:guid}")]
    public ActionResult Update(Guid uuid, [FromBody] PangkatGolonganRequest request)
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
