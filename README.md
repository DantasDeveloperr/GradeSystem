# 🎓 GradeSystem

API REST para gerenciamento acadêmico, desenvolvida com **C# e .NET 8**, com foco em organização arquitetural, persistência de dados e boas práticas no desenvolvimento de aplicações backend.

O **GradeSystem** é um projeto de portfólio desenvolvido para colocar em prática conceitos de desenvolvimento backend utilizando o ecossistema .NET, desde a construção da API até a modelagem e persistência dos dados em banco de dados relacional.

> 🚧 **Status:** Em desenvolvimento
> Novas funcionalidades e melhorias serão adicionadas ao projeto ao longo do desenvolvimento.

---

## 📌 Sobre o projeto

O GradeSystem tem como objetivo fornecer uma estrutura para gerenciamento de informações acadêmicas, incluindo entidades como:

* 👨‍🎓 Alunos
* 🏫 Turmas
* 📝 Notas

A aplicação foi estruturada pensando na **separação de responsabilidades**, facilitando a manutenção, evolução e inclusão de novas funcionalidades.

Atualmente, a API já possui endpoints funcionais para gerenciamento de turmas e integração com banco de dados SQL Server.

---

## 🏗️ Arquitetura

O projeto utiliza uma arquitetura dividida em camadas, buscando manter as responsabilidades bem definidas:

```text
GradeSystem
│
├── src
│   ├── GradeSystem.API
│   ├── GradeSystem.Application
│   ├── GradeSystem.Domain
│   ├── GradeSystem.Infrastructure
│   └── GradeSystem.Persistence
│
└── GradeSystem.sln
```

### 📂 GradeSystem.API

Responsável pela exposição dos endpoints da aplicação através de uma **API REST utilizando ASP.NET Core Web API**.

### 📂 GradeSystem.Application

Camada destinada às regras de aplicação e orquestração dos casos de uso.

### 📂 GradeSystem.Domain

Contém as entidades e regras relacionadas ao domínio da aplicação.

### 📂 GradeSystem.Infrastructure

Responsável por implementações relacionadas à infraestrutura da aplicação.

### 📂 GradeSystem.Persistence

Responsável pela persistência dos dados utilizando **Entity Framework Core** e **SQL Server**.

---

## 🚀 Tecnologias utilizadas

| Tecnologia                | Utilização                              |
| ------------------------- | --------------------------------------- |
| **C#**                    | Linguagem principal                     |
| **.NET 8**                | Plataforma de desenvolvimento           |
| **ASP.NET Core Web API**  | Construção da API REST                  |
| **Entity Framework Core** | ORM e persistência de dados             |
| **SQL Server**            | Banco de dados relacional               |
| **Swagger**               | Documentação e testes da API            |
| **Git/GitHub**            | Versionamento e gerenciamento do código |

---

## 🗄️ Banco de dados

A aplicação utiliza **SQL Server** para persistência dos dados.

A comunicação com o banco é realizada através do **Entity Framework Core**, utilizando a abordagem **Code First**.

O projeto também utiliza **EF Core Migrations** para controlar a evolução do esquema do banco de dados.

### Migration inicial

```bash
dotnet ef migrations add InitialCreate \
  --project src/GradeSystem.Persistence \
  --startup-project src/GradeSystem.API
```

Para aplicar a migration ao banco:

```bash
dotnet ef database update \
  --project src/GradeSystem.Persistence \
  --startup-project src/GradeSystem.API
```

---

## 🔌 API REST

A aplicação disponibiliza endpoints HTTP para gerenciamento dos recursos do sistema.

### Exemplo — Turmas

**GET**

```http
GET /api/Turma
```

Retorna as turmas cadastradas.

**POST**

```http
POST /api/Turma
```

Exemplo de requisição:

```json
{
  "nome": "Turma de Desenvolvimento Backend",
  "descricao": "Turma focada em desenvolvimento de APIs"
}
```

A API retorna os dados da turma criada juntamente com seu identificador.

---

## 📖 Documentação da API

Durante o desenvolvimento, a API pode ser explorada e testada através do **Swagger**.

Após executar o projeto, acesse:

```text
http://localhost:5062/swagger
```

> A porta pode variar de acordo com a configuração do ambiente.

---

## ⚙️ Como executar o projeto

### Pré-requisitos

Antes de executar o projeto, certifique-se de possuir:

* [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* SQL Server
* Git
* IDE ou editor de código de sua preferência

### 1. Clone o repositório

```bash
git clone https://github.com/SEU-USUARIO/GradeSystem.git
```

Entre na pasta:

```bash
cd GradeSystem
```

### 2. Configure a conexão com o banco

Configure a **Connection String** do SQL Server no arquivo de configuração da API:

```text
src/GradeSystem.API/appsettings.json
```

Exemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=GradeSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> Ajuste a connection string de acordo com a configuração do seu ambiente.

### 3. Execute as migrations

```bash
dotnet ef database update \
  --project src/GradeSystem.Persistence \
  --startup-project src/GradeSystem.API
```

### 4. Execute a aplicação

```bash
dotnet run --project src/GradeSystem.API
```

A API estará disponível na URL informada pelo terminal.

---

## 🧪 Testando a API

Após iniciar a aplicação, utilize o Swagger para visualizar os endpoints disponíveis e realizar requisições HTTP.

Exemplo:

```text
GET /api/Turma
```

ou

```text
POST /api/Turma
```

---

## 🎯 Objetivos do projeto

O GradeSystem também funciona como um projeto de aprendizado e portfólio para aprofundar conhecimentos em:

* Desenvolvimento backend com **C# e .NET**
* Construção de **APIs REST**
* Arquitetura e separação de responsabilidades
* **Entity Framework Core**
* Modelagem de dados
* **SQL Server**
* Migrations e Code First
* Organização de projetos .NET
* Versionamento com Git
* Documentação de APIs

---

## 🔮 Próximos passos

O projeto continuará sendo evoluído com novas funcionalidades e melhorias.

Algumas das próximas etapas planejadas incluem:

* [ ] Implementar completamente o gerenciamento de alunos
* [ ] Implementar gerenciamento de notas
* [ ] Criar relacionamentos entre alunos, turmas e notas
* [ ] Evoluir as regras de negócio
* [ ] Implementar DTOs
* [ ] Implementar validações
* [ ] Adicionar tratamento global de exceções
* [ ] Adicionar testes automatizados
* [ ] Melhorar documentação da API
* [ ] Implementar autenticação e autorização
* [ ] Evoluir a arquitetura conforme novas necessidades surgirem

---

## 📚 Conceitos praticados

Durante o desenvolvimento do GradeSystem, são aplicados conceitos importantes do desenvolvimento de software, como:

**Programação Orientada a Objetos (POO)**
**API REST**
**Injeção de Dependência**
**Entity Framework Core**
**Code First**
**Migrations**
**Relacionamentos entre entidades**
**Separação de responsabilidades**
**Arquitetura em camadas**
**Persistência de dados**
**SQL Server**

---

## 👨‍💻 Autor

**Adriano Dantas**

Projeto desenvolvido como parte da minha jornada de aprendizado e desenvolvimento profissional na área de tecnologia, com foco em **Backend, .NET, C# e desenvolvimento de APIs**.

---

⭐ Se este projeto foi útil para você ou despertou interesse, fique à vontade para acompanhar sua evolução!
