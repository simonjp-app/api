namespace Api.Common;

public sealed class InMemoryStore<TEntity> where TEntity : BaseEntity
{
    private readonly object _lock = new();
    private readonly List<TEntity> _items = [];
    private long _nextId = 1;

    public IReadOnlyList<TEntity> List()
    {
        lock (_lock)
        {
            return _items.ToArray();
        }
    }

    public TEntity? Find(Guid uuid)
    {
        lock (_lock)
        {
            return _items.FirstOrDefault(entity => entity.Uuid == uuid);
        }
    }

    public TEntity Add(TEntity entity)
    {
        lock (_lock)
        {
            if (entity.Id == 0)
            {
                entity.Id = _nextId++;
            }

            if (entity.Uuid == Guid.Empty)
            {
                entity.Uuid = Guid.NewGuid();
            }

            _items.Add(entity);
            return entity;
        }
    }

    public bool Remove(TEntity entity)
    {
        lock (_lock)
        {
            return _items.Remove(entity);
        }
    }
}
