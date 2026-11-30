using Api.Shared;
using Api.Domains.Pegawai;

namespace Api.Domains.Workshop;

public sealed class WorkshopService(WorkshopRepository repository, PegawaiRepository pegawaiRepository)
{
    public Task<List<Workshop>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<Workshop?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<Workshop>> CreateAsync(WorkshopInput input, CancellationToken cancellationToken)
    {
        var (errors, pegawai) = await ValidateAsync(input, cancellationToken);
        if (errors is not null)
        {
            return ServiceResult<Workshop>.Invalid(errors);
        }

        var entity = new Workshop
        {
            PegawaiId = pegawai!.Id,
            MateriPengembangan = input.MateriPengembangan!,
            TanggalPelaksanaan = input.TanggalPelaksanaan!.Value,
            JumlahJam = input.JumlahJam!.Value,
            Filename = input.Filename,
        };

        repository.Add(entity);
        await repository.SaveChangesAsync(cancellationToken);

        var created = await repository.GetAsync(entity.Uuid, cancellationToken);
        return ServiceResult<Workshop>.Ok(created!);
    }

    public async Task<ServiceResult<Workshop>> UpdateAsync(Guid uuid, WorkshopInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<Workshop>.Missing();
        }

        var (errors, pegawai) = await ValidateAsync(input, cancellationToken);
        if (errors is not null)
        {
            return ServiceResult<Workshop>.Invalid(errors);
        }

        entity.PegawaiId = pegawai!.Id;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
        entity.JumlahJam = input.JumlahJam!.Value;
        entity.Filename = input.Filename;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<Workshop>.Ok(updated!);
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

    private async Task<(Dictionary<string, string[]>? Errors, PegawaiRingkas? Pegawai)> ValidateAsync(
        WorkshopInput input,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return (errors, null);
        }

        var pegawai = await pegawaiRepository.FindAsync(input.PegawaiUuid!.Value, cancellationToken);
        if (pegawai is null)
        {
            return (new Dictionary<string, string[]>
            {
                ["pegawai_uuid"] = ["Pegawai tidak ditemukan."]
            }, null);
        }

        return (null, pegawai);
    }
}
