# Desafio Sprint 3 - Desenvolvimento de API .NET

## Sobre o Projeto

Este projeto consiste em uma API REST desenvolvida em ASP.NET Core para gerenciamento acadêmico.
A aplicação permite cadastrar, listar, atualizar e excluir alunos, professores, disciplinas e notas.

O projeto também possui um front-end em HTML, CSS e JavaScript na pasta `wwwroot`, consumindo os endpoints da própria API.

## Tecnologias Utilizadas

- .NET 10.0
- ASP.NET Core Web API
- Entity Framework Core
- Pomelo EntityFrameworkCore MySQL
- MySQL
- JWT Bearer Authentication
- Swagger / Swashbuckle
- HTML
- CSS
- JavaScript

## Arquitetura

O projeto segue uma arquitetura em camadas:

- `Controllers`: recebem as requisições HTTP e retornam as respostas da API.
- `Services`: concentram as regras de negócio.
- `Repositories`: realizam o acesso aos dados com Entity Framework Core.
- `DTOs`: transportam dados entre API e cliente.
- `Models`: representam as entidades do sistema.
- `Data`: contém o `AppDbContext` e as configurações do banco.
- `wwwroot`: contém o front-end.

## Funcionalidades

- Cadastro, listagem, edição e exclusão de alunos.
- Cadastro, listagem, edição e exclusão de professores.
- Cadastro, listagem, edição e exclusão de disciplinas.
- Cadastro, listagem, edição e exclusão de notas.
- Cálculo de média e situação do aluno.
- Autenticação com JWT.
- Controle de acesso por perfil.
- Documentação dos endpoints com Swagger.
- Front-end integrado à API.

## Melhorias Implementadas

- Vínculos entre entidades usando `Id` em vez de nome.
- `OnModelCreating` configurado com índices únicos e relacionamentos.
- Índice único para e-mail de aluno e professor.
- Tratamento para impedir e-mail duplicado.
- Tratamento para impedir exclusão de registros com dependências.
- Formulários ocultos no front-end quando o usuário não tem permissão.
- Migration inicial limpa.
- Remoção de arquivos desnecessários como `bin`, `obj`, `.vs`, `.idea` e arquivos de usuário.
- README revisado.
- Front-end com visual mais profissional.

## Perfis de Acesso

| Perfil | Permissões |
|---|---|
| Admin | Pode acessar todas as funcionalidades do sistema. |
| Professor | Pode consultar dados e gerenciar disciplinas e notas. |
| Aluno | Possui acesso limitado para consulta. |

## Login de Teste

A autenticação é simulada para fins acadêmicos. Use um dos usuários abaixo:

| Perfil | E-mail | Senha |
|---|---|---|
| Admin | `admin@sprint3.com` | `123456` |
| Professor | `professor@sprint3.com` | `123456` |
| Aluno | `aluno@sprint3.com` | `123456` |

## Como Rodar o Projeto

### 1. Pré-requisitos

Antes de executar o projeto, é necessário ter instalado:

- .NET SDK compatível com o projeto.
- MySQL Server.
- Visual Studio, JetBrains Rider ou VS Code.
- Ferramenta `dotnet-ef`.

Caso ainda não tenha o `dotnet-ef`, instale com:

```bash
dotnet tool install --global dotnet-ef
```

### 2. Configurar o Banco de Dados

No arquivo `appsettings.json`, ajuste a string de conexão conforme o seu MySQL local:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=escola;user=root;password=SUA_SENHA;"
}
```

Se o seu MySQL não usa senha no usuário `root`, deixe `password=;`.

### 3. Abrir o terminal na pasta correta

Abra o terminal na pasta onde está localizado o arquivo `Sprint3.csproj`.

Exemplo:

```text
Sprint3/Sprint3/Sprint3
```

### 4. Restaurar pacotes

```bash
dotnet restore
```

### 5. Compilar o projeto

```bash
dotnet build
```

### 6. Criar ou atualizar o banco de dados

```bash
dotnet ef database update
```

### 7. Executar o projeto

```bash
dotnet run
```

A aplicação será executada em uma URL semelhante a:

```text
http://localhost:5168
```

## Acessar o Swagger

Com o projeto em execução, acesse:

```text
http://localhost:5168/swagger
```

O Swagger permite visualizar e testar os endpoints da API diretamente pelo navegador.

## Acessar o Front-end

Com o projeto em execução, acesse:

```text
http://localhost:5168
```

## Observações Importantes

- A autenticação utilizada no projeto é simulada para fins acadêmicos.
- A chave JWT presente no `appsettings.json` deve ser alterada em ambiente real.
- A senha do banco deve ser configurada conforme o MySQL local.
- As pastas `bin`, `obj`, `.vs` e `.idea` não devem ser enviadas para o repositório.
- Caso o comando `dotnet ef database update` dê erro de acesso negado, confira usuário, senha e porta no `appsettings.json`.

## Comandos úteis

Limpar arquivos gerados:

```bash
dotnet clean
```

Recriar o banco do zero, caso não precise preservar dados:

```bash
dotnet ef database drop
dotnet ef database update
```

## Autor

Pedro Henrique
