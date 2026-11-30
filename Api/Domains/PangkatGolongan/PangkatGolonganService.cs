using Api.Shared;

namespace Api.Domains.PangkatGolongan;

public sealed class PangkatGolonganService(PangkatGolonganRepository repository)
{
    public Task<List<PangkatGolongan>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<PangkatGolongan?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<PangkatGolongan>> CreateAsync(PangkatGolonganInput input, CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<PangkatGolongan>.Invalid(errors);
        }

        var entity = new PangkatGolongan
        {
            Jenjang = input.Jenjang!,
            Pangkat = input.Pangkat!,
            Golongan = input.Golongan!,
            Ruang = input.Ruang!,
        };

        repository.Add(entity);
        await repository.SaveChangesAsync(cancellationToken);

        var created = await repository.GetAsync(entity.Uuid, cancellationToken);
        return ServiceResult<PangkatGolongan>.Ok(created!);
    }

    public async Task<ServiceResult<PangkatGolongan>> UpdateAsync(Guid uuid, PangkatGolonganInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<PangkatGolongan>.Missing();
        }

        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<PangkatGolongan>.Invalid(errors);
        }

        entity.Jenjang = input.Jenjang!;
        entity.Pangkat = input.Pangkat!;
        entity.Golongan = input.Golongan!;
        entity.Ruang = input.Ruang!;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<PangkatGolongan>.Ok(updated!);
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
