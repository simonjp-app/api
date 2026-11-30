using Api.Shared;

namespace Api.Domains.Bidang;

public sealed class BidangService(BidangRepository repository)
{
    public Task<List<Bidang>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<Bidang?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<Bidang>> CreateAsync(BidangInput input, CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<Bidang>.Invalid(errors);
        }

        var entity = new Bidang
        {
            NamaBidang = input.Bidang!,
        };

        repository.Add(entity);
        await repository.SaveChangesAsync(cancellationToken);

        var created = await repository.GetAsync(entity.Uuid, cancellationToken);
        return ServiceResult<Bidang>.Ok(created!);
    }

    public async Task<ServiceResult<Bidang>> UpdateAsync(Guid uuid, BidangInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<Bidang>.Missing();
        }

        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<Bidang>.Invalid(errors);
        }

        entity.NamaBidang = input.Bidang!;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<Bidang>.Ok(updated!);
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
