using Api.Common;

namespace Api.Features.PangkatGolongan;

public sealed class PangkatGolonganService(InMemoryStore<PangkatGolongan> store)
{
    public IReadOnlyList<PangkatGolongan> List() => store.List();

    public PangkatGolongan? Get(Guid uuid) => store.Find(uuid);

    public PangkatGolongan Create(PangkatGolonganRequest request) => store.Add(request.ToEntity());

    public bool Update(Guid uuid, PangkatGolonganRequest request)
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
