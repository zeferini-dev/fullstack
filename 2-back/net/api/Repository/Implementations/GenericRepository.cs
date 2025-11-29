using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Repository.Interfaces;

namespace Repository.Implementations;

/// <summary>
/// Repositório genérico em memória. Não depende de Domain; recebe funções para ler/definir o Id da entidade.
/// </summary>
public class GenericRepository<T> : IRepository<T>
{
    private readonly ConcurrentDictionary<int, T> _store = new();
    private int _nextId;
    private readonly Func<T, int> _getId;
    private readonly Action<T, int> _setId;

    public GenericRepository(Func<T, int> getId, Action<T, int> setId, int initialNextId = 1)
    {
        _getId = getId ?? throw new ArgumentNullException(nameof(getId));
        _setId = setId ?? throw new ArgumentNullException(nameof(setId));
        _nextId = Math.Max(1, initialNextId);
    }

    public Task<T?> GetByIdAsync(int id)
    {
        _store.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<IEnumerable<T>> GetAllAsync()
    {
        var list = _store.Values.ToList().AsReadOnly();
        return Task.FromResult((IEnumerable<T>)list);
    }

    public Task<T> CreateAsync(T entity)
    {
        var id = _getId(entity);
        if (id == 0)
        {
            id = System.Threading.Interlocked.Increment(ref _nextId);
            _setId(entity, id);
        }

        _store[id] = entity;
        return Task.FromResult(entity);
    }

    public Task<T?> UpdateAsync(T entity)
    {
        var id = _getId(entity);
        if (id == 0) return Task.FromResult<T?>(null);
        if (!_store.ContainsKey(id)) return Task.FromResult<T?>(null);

        _store[id] = entity;
        return Task.FromResult<T?>(entity);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(_store.TryRemove(id, out _));
    }
}
