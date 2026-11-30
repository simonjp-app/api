using Api.Shared;

namespace Api.Domains.MateriPpm;

public sealed class MateriPpmService(MateriPpmRepository repository)
{
    public Task<List<MateriPpm>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<MateriPpm?> GetAsync(Guid uuid, CancellationToken cancellationToken)
        => repository.GetAsync(uuid, cancellationToken);

    public async Task<ServiceResult<MateriPpm>> CreateAsync(MateriPpmInput input, CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<MateriPpm>.Invalid(errors);
        }

        var entity = new MateriPpm
        {
            NomorSurat = input.NomorSurat,
            NamaPemateri = input.NamaPemateri,
            MateriPengembangan = input.MateriPengembangan!,
            TanggalPelaksanaan = input.TanggalPelaksanaan!.Value,
            LinkMateri = input.LinkMateri,
            LinkDokumentasi = input.LinkDokumentasi,
        };

        repository.Add(entity);
        await repository.SaveChangesAsync(cancellationToken);

        var created = await repository.GetAsync(entity.Uuid, cancellationToken);
        return ServiceResult<MateriPpm>.Ok(created!);
    }

    public async Task<ServiceResult<MateriPpm>> UpdateAsync(Guid uuid, MateriPpmInput input, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(uuid, cancellationToken);
        if (entity is null)
        {
            return ServiceResult<MateriPpm>.Missing();
        }

        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return ServiceResult<MateriPpm>.Invalid(errors);
        }

        entity.NomorSurat = input.NomorSurat;
        entity.NamaPemateri = input.NamaPemateri;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
        entity.LinkMateri = input.LinkMateri;
        entity.LinkDokumentasi = input.LinkDokumentasi;
        await repository.SaveChangesAsync(cancellationToken);

        var updated = await repository.GetAsync(uuid, cancellationToken);
        return ServiceResult<MateriPpm>.Ok(updated!);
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
