# Chapter.WebApi

API para gerenciamento de livros do aplicativo Chapter, desenvolvida em ASP.NET Core com SQL Server.

## Tecnologias
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core + SQL Server
- Autenticação com JWT
- Swagger (documentação dos endpoints)

## Arquitetura em camadas
```
Chapter.WebApi/
├── Controllers/    -> recebem as requisições HTTP e devolvem os status codes
├── Interfaces/     -> contratos dos repositórios
├── Repositories/   -> acesso aos dados
├── Contexts/       -> ChapterContext (Entity Framework)
└── Models/         -> Livro, Usuario, LoginViewModel
```

## Como executar
1. Execute o script `db.sql` no SQL Server (SSMS ou Azure Data Studio) para criar o banco `Chapter`.
2. Ajuste a string de conexão `ChapterConnection` em `Chapter.WebApi/appsettings.json`, se necessário.
3. Na pasta `Chapter.WebApi`, rode:
   ```
   dotnet run
   ```
4. Acesse `https://localhost:{porta}/swagger` para ver a documentação e testar a API.

## Autenticação
1. Faça `POST /api/login` com o usuário do `db.sql`:
   ```json
   { "email": "email@sp.br", "senha": "1234" }
   ```
2. Copie o token retornado.
3. No Swagger, clique em **Authorize** e cole o token.

## Endpoints
| Método | Rota | Descrição | Autenticação | Status |
|--------|------|-----------|--------------|--------|
| POST | /api/login | Gera o token JWT | Não | 200, 400, 401 |
| GET | /api/livros | Lista os livros | Não | 200 |
| GET | /api/livros/{id} | Busca um livro | Não | 200, 404 |
| POST | /api/livros | Cadastra um livro | Sim | 201, 400, 401 |
| PUT | /api/livros/{id} | Atualiza um livro | Sim | 204, 400, 401, 404 |
| DELETE | /api/livros/{id} | Exclui um livro | Sim | 204, 401, 404 |

Erros inesperados retornam `500` com uma mensagem em JSON.
