using Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Bidang;

[ApiController]
[Route("bidang")]
public sealed class BidangController(BidangService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<BidangResponse>> List()
    {
        var responses = service.List().Select(entity => entity.ToResponse()).ToList();
        return Ok(responses);
    }

    [HttpPost]
    public ActionResult Create([FromBody] BidangRequest request)
    {
        var entity = service.Create(request);
        return CreatedAtAction(nameof(Get), new { uuid = entity.Uuid }, null);
    }

    [HttpGet("{uuid:guid}")]
    public ActionResult<BidangResponse> Get(Guid uuid)
    {
        var entity = service.Get(uuid);
        return entity is null
            ? NotFound(ErrorResponse.NotFound())
            : Ok(entity.ToResponse());
    }

    [HttpPut("{uuid:guid}")]
    public ActionResult Update(Guid uuid, [FromBody] BidangRequest request)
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
