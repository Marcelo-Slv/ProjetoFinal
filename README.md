# OffFoodApi — base do Projeto Final (Aula 15/16)

Base da API da entidade **Oferta** do TCC OffFood (dupla Marcelo e Ryan).

## O que já está pronto

- Projeto ASP.NET Core Web API (`net10.0`) com controllers.
- `Models/Oferta.cs` com os 9 campos do diagrama de classes.
- `Models/Enuns/StatusOfertaEnum.cs` (`Ativa`, `Pausada`, `Encerrada`).
- `Data/DataContext.cs` mapeando `TB_OFERTAS`.
- `appsettings.json` com as chaves `ConexaoLocal` e `ConexaoSomee`.
- Migração `InitialCreate` gerada em `Migrations/`.

Ainda **não** há controller/CRUD — isso vem nas próximas instruções.

## Falta fazer (depende de vocês)

1. Criar uma **conta nova no SomeE** exclusiva para este projeto e um banco de dados vazio.
2. Copiar a string de conexão do SomeE e substituir o valor de `ConnectionStrings:ConexaoSomee` em `appsettings.json`.
3. Aplicar a migração no banco:

```powershell
dotnet ef database update
```

4. Rodar a API:

```powershell
dotnet run
```
