using Api.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Api.Domains.PangkatGolongan;

[ApiController]
[Route("pangkat-golongan")]
public sealed class PangkatGolonganController(PangkatGolonganService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PangkatGolongan>>> List(CancellationToken cancellationToken)
    {
        return Ok(await service.ListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PangkatGolonganInput input, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(input, cancellationToken);
        if (result.Errors is not null)
        {
            return ApiResults.Validation(result.Errors);
        }

        return Created($"/pangkat-golongan/{result.Value!.Uuid}", result.Value);
    }

    [HttpGet("{uuid:guid}")]
    public async Task<IActionResult> Get(Guid uuid, CancellationToken cancellationToken)
    {
        var entity = await service.GetAsync(uuid, cancellationToken);
        return entity is null ? ApiResults.NotFound() : Ok(entity);
    }

    [HttpPut("{uuid:guid}")]
    public async Task<IActionResult> Update(Guid uuid, [FromBody] PangkatGolonganInput input, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(uuid, input, cancellationToken);
        if (result.NotFound)
        {
            return ApiResults.NotFound();
        }

        if (result.Errors is not null)
        {
            return ApiResults.Validation(result.Errors);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{uuid:guid}")]
    public async Task<IActionResult> Delete(Guid uuid, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(uuid, cancellationToken);
        return deleted ? NoContent() : ApiResults.NotFound();
    }
}
