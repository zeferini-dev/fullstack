# Zeferini Fullstack

Projeto fullstack com backend em .NET (Minimal API) e bibliotecas `Domain` e `Repository`.

Estrutura relevante:
- `2-back/net/api/cmd` — Minimal API (entrada)
- `2-back/net/api/Domain` — Entities, DTOs, interfaces
- `2-back/net/api/Repository` — Repositórios e implementação genérica

Como rodar a API localmente:

```bash
cd 2-back/net/api/cmd
dotnet run --urls "http://localhost:5000"
```

Testes rápidos com curl (exemplo):

```bash
curl "http://localhost:5000/"
```

Se quiser que eu crie um remoto e faça push, envie a URL do repositório remoto.
