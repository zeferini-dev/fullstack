using System;

namespace Domain.Entities;

public class Pessoa
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }

    public string Email { get; set; } = string.Empty;

    public Pessoa() { }

    public Pessoa(Guid id, string nome, DateTime dataNascimento, string email)
    {
        Id = id;
        Nome = nome;
        DataNascimento = dataNascimento;
        Email = email;
    }

    public Pessoa(Dtos.PessoaDto pessoaDto)
    {
        Id = pessoaDto.Id;
        Nome = pessoaDto.Nome;
        DataNascimento = pessoaDto.DataNascimento;
        Email = pessoaDto.Email;
    }
}