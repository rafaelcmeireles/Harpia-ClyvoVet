# 1. ClyvoVet API

API RESTful desenvolvida em **ASP.NET Core 8** como parte do **Challenge FIAP 2026** em parceria com a **Clyvo Vet**.

# 1.1 Descrição do projeto

O **ClyvoVet** é uma plataforma de **cuidado contínuo para pets**, conectando tutores e médicos veterinários em um ecossistema digital. Esta API serve como back-end da solução, gerenciando o cadastro de usuários (Tutores e Veterinários), pets e consultas veterinárias.

# 1.1.1 Problema de negócio

O mercado pet hoje sofre com uma jornada fragmentada e reativa. Os tutores só levam os pets à clínica em emergências, o que gera esquecimento do cuidado preventivo e diminui a qualidade de vida do animal. O ClyvoVet transforma essa relação, promovendo a continuidade do cuidado de forma proativa, preventiva e personalizada.

# 2. Tecnologias utilizadas

| Tecnologia | Versão |
|---|---|
| .NET SDK | 8.0 |
| ASP.NET Core Web API | 8.0 |
| Entity Framework Core | 8.0.12 |
| Oracle Database | 19c+ |
| Oracle.EntityFrameworkCore | 8.23.60 |
| Swashbuckle (Swagger) | 6.9.0 |

# 2.1 Arquitetura do projeto

```
ClyvoVetApi/
├── Controllers/
│   ├── UsersController.cs          # CRUD de Usuários (Tutores e Veterinários)
│   ├── PetsController.cs           # CRUD de Pets
│   └── ConsultationsController.cs  # CRUD de Consultas Veterinárias
├── Data/
│   └── AppDbContext.cs             # Contexto do EF Core (DbContext)
├── DTOs/
│   └── Dtos.cs                     # Data Transfer Objects (entrada de dados)
├── Models/
│   ├── User.cs                     # Entidade Usuário
│   ├── Pet.cs                      # Entidade Pet
│   └── Consultation.cs             # Entidade Consulta
├── Program.cs                      # Configuração dos serviços e middlewares
├── appsettings.json                # Connection String (Oracle)
└── README.md
```

# 2.2 Modelo de dados

# 2.2.1 Entidades e relacionamentos

```
┌──────────────────┐       ┌──────────────────┐       ┌──────────────────────┐
│      USERS       │       │       PETS       │       │   CONSULTATIONS      │
├──────────────────┤       ├──────────────────┤       ├──────────────────────┤
│ ID (PK)          |─1:N─▶ │ ID (PK)          │◀─N:1─│ ID (PK)              │
│ NAME             │       │ NAME             │       │ PET_ID (FK)          │
│ EMAIL (UNIQUE)   │       │ SPECIES          │       │ VET_ID (FK)          │
│ ROLE             │       │ BREED            │       │ CONSULTATION_DATE    │
│ PHONE            │       │ BIRTH_DATE       │       │ DESCRIPTION          │
│ CPF              │       │ WEIGHT_KG        │       │ PRESCRIPTION         │
│ CRMV             │       │ TUTOR_ID (FK)    │       │ STATUS               │
│ CREATED_AT       │       │ CREATED_AT       │       │ CREATED_AT           │
└──────────────────┘       └──────────────────┘       └──────────────────────┘
```

- **User** → pode ser **Tutor** ou **Veterinário** (campo `Role`).
- **Pet** → pertence a um **Tutor** (`TutorId` → `User.Id`).
- **Consultation** → vincula um **Pet** e um **Veterinário**.

# 2.3 Como Executar

# 2.3.1 Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Acesso a um banco de dados **Oracle 19c+**
- (Opcional) [EF Core CLI Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

# 2.3.2 Passo 1 - Clone o repositório

```bash
git clone <URL_DO_REPOSITORIO>
cd ClyvoVetApi
```

# 2.3.3 Passo 2 - Configure a Connection String

Edite o arquivo `appsettings.json` e substitua os valores de conexão:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.fiap.com.br)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCL)));User Id=SEU_RM;Password=SUA_SENHA;"
  }
}
```

# 2.3.4 Passo 3 - Gere as Migrations e atualize o banco

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

# 2.3.5 Passo 4 - Execute a aplicação

```bash
dotnet run
```

# 2.3.6 Passo 5 - Acesse a documentação Swagger

Abra o navegador em: **http://localhost:5000** (ou a porta configurada).

A interface do Swagger estará na página inicial, permitindo testar todos os endpoints.

# 2.4 Documentação dos Endpoints (Rotas)

# 2.4.1 Users (`/api/users`)

| Método | Rota | Descrição | Status Codes |
|--------|------|-----------|--------------|
| `GET` | `/api/users` | Lista todos os usuários | `200 OK` |
| `GET` | `/api/users/{id}` | Busca usuário por ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/users/role/{role}` | Filtra por papel (Tutor/Veterinario) | `200 OK` |
| `GET` | `/api/users/search/{name}` | Busca por nome (parcial) | `200 OK` |
| `GET` | `/api/users/email/{email}` | Busca por e-mail | `200 OK` / `404 Not Found` |
| `POST` | `/api/users` | Cria um novo usuário | `201 Created` / `400 Bad Request` |
| `PUT` | `/api/users/{id}` | Atualiza um usuário | `200 OK` / `400` / `404` |
| `DELETE` | `/api/users/{id}` | Remove um usuário | `204 No Content` / `404 Not Found` |

# 2.4.2 Pets (`/api/pets`)

| Método | Rota | Descrição | Status Codes |
|--------|------|-----------|--------------|
| `GET` | `/api/pets` | Lista todos os pets | `200 OK` |
| `GET` | `/api/pets/{id}` | Busca pet por ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/pets/tutor/{tutorId}` | Lista pets de um tutor | `200 OK` |
| `GET` | `/api/pets/species/{species}` | Filtra por espécie | `200 OK` |
| `GET` | `/api/pets/breed/{breed}` | Filtra por raça | `200 OK` |
| `GET` | `/api/pets/search/{name}` | Busca por nome (parcial) | `200 OK` |
| `POST` | `/api/pets` | Cadastra um novo pet | `201 Created` / `400 Bad Request` |
| `PUT` | `/api/pets/{id}` | Atualiza um pet | `200 OK` / `400` / `404` |
| `DELETE` | `/api/pets/{id}` | Remove um pet | `204 No Content` / `404 Not Found` |

# 2.4.3 Consultations (`/api/consultations`)

| Método | Rota | Descrição | Status Codes |
|--------|------|-----------|--------------|
| `GET` | `/api/consultations` | Lista todas as consultas | `200 OK` |
| `GET` | `/api/consultations/{id}` | Busca consulta por ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/consultations/pet/{petId}` | Lista consultas de um pet | `200 OK` |
| `GET` | `/api/consultations/vet/{vetId}` | Lista consultas de um vet | `200 OK` |
| `GET` | `/api/consultations/status/{status}` | Filtra por status | `200 OK` |
| `GET` | `/api/consultations/period?startDate=...&endDate=...` | Filtra por período | `200 OK` / `400` |
| `POST` | `/api/consultations` | Agenda uma nova consulta | `201 Created` / `400 Bad Request` |
| `PUT` | `/api/consultations/{id}` | Atualiza uma consulta | `200 OK` / `400` / `404` |
| `DELETE` | `/api/consultations/{id}` | Remove uma consulta | `204 No Content` / `404 Not Found` |

# 2.5 Exemplos de requisição (JSON)

# 2.5.1 Criar um tutor

```json
POST /api/users
{
  "name": "Maria Silva",
  "email": "maria@email.com",
  "role": "Tutor",
  "phone": "(11) 99999-0000",
  "cpf": "123.456.789-00"
}
```

# 2.5.2 Criar um veterinário

```json
POST /api/users
{
  "name": "Dr. Carlos Souza",
  "email": "carlos.vet@email.com",
  "role": "Veterinario",
  "phone": "(11) 98888-1111",
  "crmv": "SP-12345"
}
```

# 2.5.3 Cadastrar um pet

```json
POST /api/pets
{
  "name": "Rex",
  "species": "Cachorro",
  "breed": "Labrador",
  "birthDate": "2022-03-15",
  "weightKg": 28.5,
  "tutorId": 1
}
```

# 2.5.4 Agendar uma consulta

```json
POST /api/consultations
{
  "petId": 1,
  "vetId": 2,
  "consultationDate": "2026-06-10T14:00:00",
  "description": "Consulta de rotina e vacinação anual"
}
```

# 2.5.5 Integrantes do grupo

Ana Clara de Oliveira Nascimento | RM 561957
Isis Macedo                      | RM 561497
Henrique Pereira                 | RM 565608
Pedro Mariutti                   | RM 75999
Rafael Carvalho Meireles         | RM 563413

# 2.6 Licença

Projeto acadêmico desenvolvido para o **Challenge FIAP 2026** — Clyvo Vet pela Equipe Harpia.