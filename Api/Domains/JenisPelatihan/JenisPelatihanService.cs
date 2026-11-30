using Api.Shared;

namespace Api.Domains.JenisPelatihan;

public sealed class JenisPelatihanService(JenisPelatihanRepository repository)
{
    public Task<List<JenisPelatihan>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<JenisPelatihan?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<JenisPelatihan>> CreateAsync(JenisPelatihanInput input, CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<JenisPelatihan>.Invalid(errors);
        }

        var entity = new JenisPelatihan
        {
            NamaJenisPelatihan = input.JenisPelatihan!,
        };

        repository.Add(entity);
        await repository.SaveChangesAsync(cancellationToken);

        var created = await repository.GetAsync(entity.Uuid, cancellationToken);
        return ServiceResult<JenisPelatihan>.Ok(created!);
    }

    public async Task<ServiceResult<JenisPelatihan>> UpdateAsync(Guid uuid, JenisPelatihanInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<JenisPelatihan>.Missing();
        }

        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<JenisPelatihan>.Invalid(errors);
        }

        entity.NamaJenisPelatihan = input.JenisPelatihan!;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<JenisPelatihan>.Ok(updated!);
    }

    public async Task<bool> DeleteAsync(Guid uuid, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        repository.Remove(entity);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
