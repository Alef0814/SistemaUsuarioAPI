# SistemaUsuariosAPI

API REST de gerenciamento de usuários desenvolvida com C# e SQL Server.

## Tecnologias
- C# / ASP.NET Core
- SQL Server
- Swagger

## Funcionalidades
- Cadastrar usuário
- Listar usuários
- Remover usuário
- Alterar senha
- Fazer login

## Arquitetura
- Controllers → recebe as requisições
- Services → regras de negócio
- Repositories → acesso ao banco
- Models → classes

- ## Segurança
- Autenticação JWT
- Rotas protegidas com Bearer Token
- Token com expiração de 1 hora
