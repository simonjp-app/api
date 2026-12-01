using Api.Common;

namespace Api.Features.Bidang;

public sealed class BidangService(InMemoryStore<Bidang> store)
{
    public IReadOnlyList<Bidang> List() => store.List();

    public Bidang? Get(Guid uuid) => store.Find(uuid);

    public Bidang Create(BidangRequest request) => store.Add(request.ToEntity());

    public bool Update(Guid uuid, BidangRequest request)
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
