using Api.Common;
using Api.Features.Pegawai;
using JenisPelatihanEntity = Api.Features.JenisPelatihan.JenisPelatihan;

namespace Api.Features.Diklat;

public sealed class DiklatService(
    InMemoryStore<Diklat> store,
    InMemoryStore<PegawaiRingkas> pegawaiStore,
    InMemoryStore<JenisPelatihanEntity> jenisPelatihanStore)
{
    public IReadOnlyList<Diklat> List() => store.List();

    public Diklat? Get(Guid uuid) => store.Find(uuid);

    public ServiceResult<Diklat> Create(DiklatRequest request)
    {
        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Diklat>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var jenisPelatihan = jenisPelatihanStore.Find(request.JenisPelatihanUuid);
        if (jenisPelatihan is null)
        {
            return ServiceResult<Diklat>.Invalid("jenisPelatihanUuid", "Jenis pelatihan tidak ditemukan.");
        }

        var entity = request.ToEntity(pegawai.Id, jenisPelatihan.Id);
        entity.Pegawai = pegawai;
        entity.JenisPelatihan = jenisPelatihan;
        return ServiceResult<Diklat>.Ok(store.Add(entity));
    }

    public ServiceResult<Diklat> Update(Guid uuid, DiklatRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return ServiceResult<Diklat>.NotFound();
        }

        var pegawai = pegawaiStore.Find(request.PegawaiUuid);
        if (pegawai is null)
        {
            return ServiceResult<Diklat>.Invalid("pegawaiUuid", "Pegawai tidak ditemukan.");
        }

        var jenisPelatihan = jenisPelatihanStore.Find(request.JenisPelatihanUuid);
        if (jenisPelatihan is null)
        {
            return ServiceResult<Diklat>.Invalid("jenisPelatihanUuid", "Jenis pelatihan tidak ditemukan.");
        }

        request.Apply(entity, pegawai.Id, jenisPelatihan.Id);
        entity.Pegawai = pegawai;
        entity.JenisPelatihan = jenisPelatihan;
        return ServiceResult<Diklat>.Ok(entity);
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
