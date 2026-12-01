using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Webinar;

public sealed class WebinarService(InMemoryStore<Webinar> store, InMemoryStore<PegawaiRingkas> pegawaiStore)
{
    public IReadOnlyList<Webinar> List() => store.List();

    public Webinar? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Webinar> Create(WebinarRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Webinar>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Webinar>.Ok(store.Add(entity));
    }

    public ServiceResult<Webinar> Update(Guid uuid, WebinarRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Webinar>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Webinar>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id);
        entity.Pegawai = pegawai;
        return ServiceResult<Webinar>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
