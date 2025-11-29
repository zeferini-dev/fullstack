using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.Interfaces;

public interface IPessoa
{
		Task<Pessoa?> GetByIdAsync(int Id);

	Task<IEnumerable<Pessoa>> GetAllAsync();

	Task<Pessoa> CreateAsync(Pessoa pessoa);

	Task<Pessoa?> UpdateAsync(Pessoa pessoa);

		Task<bool> DeleteAsync(int Id);
}
