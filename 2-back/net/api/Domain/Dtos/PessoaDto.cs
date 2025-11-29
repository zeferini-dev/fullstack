using System;

namespace Domain.Dtos;

public class PessoaDto
{
    public Guid Id { get;  set; }
    public string Nome { get;  set; }
    public DateTime DataNascimento { get;  set; }
    public string Email { get;  set; }

    public PessoaDto(Guid id, string nome, DateTime dataNascimento, string email)
    {
        Id = id;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
    }

    public PessoaDto(Entities.Pessoa pessoa)
    {
        Id = pessoa.Id;
        Nome = pessoa.Nome;
        DataNascimento = pessoa.DataNascimento;
        Email = pessoa.Email;
    }

}
