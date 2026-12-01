using Api.Common;

namespace Api.Features.JenisPelatihan;

public sealed class JenisPelatihanService(InMemoryStore<JenisPelatihan> store)
{
    public IReadOnlyList<JenisPelatihan> List() => store.List();

    public JenisPelatihan? Get(Guid uuid) => store.Find(uuid);

    public JenisPelatihan Create(JenisPelatihanRequest request) => store.Add(request.ToEntity());

    public bool Update(Guid uuid, JenisPelatihanRequest request)
    {
        var entity = store.Find(uuid);
        if (entity is null)
        {
            return false;
        }

        request.Apply(entity);
        return true;
    }

    public bool Delete(Guid uuid)
    {
        var entity = store.Find(uuid);
        return entity is not null && store.Remove(entity);
    }
}
