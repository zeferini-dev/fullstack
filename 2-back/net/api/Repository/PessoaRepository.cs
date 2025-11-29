using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;


using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Interfaces;

namespace Repository;

public class PessoaRepository : IPessoa
{
    private readonly ConcurrentDictionary<int, Pessoa> _store = new();
    private int _nextId = 0;

    public Task<Pessoa?> GetByIdAsync(int id)
    {
        _store.TryGetValue(id, out var pessoa);
        return Task.FromResult(pessoa);
    }

    public Task<IEnumerable<Pessoa>> GetAllAsync()
    {
        var list = _store.Values.ToList().AsReadOnly();
        return Task.FromResult((IEnumerable<Pessoa>)list);
    }

    public Task<Pessoa> CreateAsync(Pessoa pessoa)
    {
        if (pessoa.Id == 0)
            pessoa.Id = System.Threading.Interlocked.Increment(ref _nextId);

        _store[pessoa.Id] = pessoa;
        return Task.FromResult(pessoa);
    }

    public Task<Pessoa?> UpdateAsync(Pessoa pessoa)
    {
        if (pessoa.Id == 0) return Task.FromResult<Pessoa?>(null);

        if (!_store.ContainsKey(pessoa.Id)) return Task.FromResult<Pessoa?>(null);

        _store[pessoa.Id] = pessoa;
        return Task.FromResult<Pessoa?>(pessoa);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return Task.FromResult(_store.TryRemove(id, out _));
    }
}
