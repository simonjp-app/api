using Api.Shared;
using Api.Domains.Pegawai;
using Api.Domains.JenisPelatihan;
using JenisPelatihanEntity = Api.Domains.JenisPelatihan.JenisPelatihan;

namespace Api.Domains.Diklat;

public sealed class DiklatService(DiklatRepository repository, PegawaiRepository pegawaiRepository, JenisPelatihanRepository jenisPelatihanRepository)
{
    public Task<List<Diklat>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<Diklat?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<Diklat>> CreateAsync(DiklatInput input, CancellationToken cancellationToken)
    {
        var (errors, pegawai, jenisPelatihan) = await ValidateAsync(input, cancellationToken);
        if (errors is not null)
        {
            return ServiceResult<Diklat>.Invalid(errors);
        }

        var entity = new Diklat
        {
            PegawaiId = pegawai!.Id,
            JenisPelatihanId = jenisPelatihan!.Id,
            NomorSurat = input.NomorSurat!,
            MateriPengembangan = input.MateriPengembangan!,
            DariTanggalPelaksanaan = input.DariTanggalPelaksanaan!.Value,
            SampaiTanggalPelaksanaan = input.SampaiTanggalPelaksanaan!.Value,
            JumlahJamPelatihan = input.JumlahJamPelatihan!.Value,
            Filename = input.Filename,
        };

        repository.Add(entity);
        await repository.SaveChangesAsync(cancellationToken);

        var created = await repository.GetAsync(entity.Uuid, cancellationToken);
        return ServiceResult<Diklat>.Ok(created!);
    }

    public async Task<ServiceResult<Diklat>> UpdateAsync(Guid uuid, DiklatInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<Diklat>.Missing();
        }

        var (errors, pegawai, jenisPelatihan) = await ValidateAsync(input, cancellationToken);
        if (errors is not null)
        {
            return ServiceResult<Diklat>.Invalid(errors);
        }

        entity.PegawaiId = pegawai!.Id;
        entity.JenisPelatihanId = jenisPelatihan!.Id;
        entity.NomorSurat = input.NomorSurat!;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.DariTanggalPelaksanaan = input.DariTanggalPelaksanaan!.Value;
        entity.SampaiTanggalPelaksanaan = input.SampaiTanggalPelaksanaan!.Value;
        entity.JumlahJamPelatihan = input.JumlahJamPelatihan!.Value;
        entity.Filename = input.Filename;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<Diklat>.Ok(updated!);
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

    private async Task<(Dictionary<string, string[]>? Errors, PegawaiRingkas? Pegawai, JenisPelatihanEntity? JenisPelatihan)> ValidateAsync(
        DiklatInput input,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return (errors, null, null);
        }

        var validationErrors = new Dictionary<string, string[]>();

        if (input.SampaiTanggalPelaksanaan < input.DariTanggalPelaksanaan)
        {
            validationErrors["sampai_tanggal_pelaksanaan"] =
                ["Tidak boleh lebih awal dari dari_tanggal_pelaksanaan."];
        }

        var pegawai = await pegawaiRepository.FindAsync(input.PegawaiUuid!.Value, cancellationToken);
        if (pegawai is null)
        {
            validationErrors["pegawai_uuid"] = ["Pegawai tidak ditemukan."];
        }

        var jenisPelatihan = await jenisPelatihanRepository.FindAsync(input.JenisPelatihanUuid!.Value, cancellationToken);
        if (jenisPelatihan is null)
        {
            validationErrors["jenis_pelatihan_uuid"] = ["Jenis pelatihan tidak ditemukan."];
        }

        return validationErrors.Count == 0
            ? (null, pegawai, jenisPelatihan)
            : (validationErrors, null, null);
    }
}
