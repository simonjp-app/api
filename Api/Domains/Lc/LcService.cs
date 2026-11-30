using Api.Shared;
using Api.Domains.Pegawai;

namespace Api.Domains.Lc;

public sealed class LcService(LcRepository repository, PegawaiRepository pegawaiRepository)
{
    public Task<List<Lc>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<Lc?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<Lc>> CreateAsync(LcInput input, CancellationToken cancellationToken)
    {
        var (errors, pegawai) = await ValidateAsync(input, cancellationToken);
        if (errors is not null)
        {
            return ServiceResult<Lc>.Invalid(errors);
        }

        var entity = new Lc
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
        return ServiceResult<Lc>.Ok(created!);
    }

    public async Task<ServiceResult<Lc>> UpdateAsync(Guid uuid, LcInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<Lc>.Missing();
        }

        var (errors, pegawai) = await ValidateAsync(input, cancellationToken);
        if (errors is not null)
        {
            return ServiceResult<Lc>.Invalid(errors);
        }

        entity.PegawaiId = pegawai!.Id;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
        entity.JumlahJam = input.JumlahJam!.Value;
        entity.Filename = input.Filename;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<Lc>.Ok(updated!);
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
        LcInput input,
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
