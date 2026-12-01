using Api.Common;

namespace Api.Features.MateriPpm;

public sealed class MateriPpmService(InMemoryStore<MateriPpm> store)
{
    public IReadOnlyList<MateriPpm> List() => store.List();

    public MateriPpm? Get(Guid uuid) => store.Find(uuid);

    public MateriPpm Create(MateriPpmRequest request) => store.Add(request.ToEntity());

    public bool Update(Guid uuid, MateriPpmRequest request)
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
