# TicketHub 🎫

Sistema web para registro e acompanhamento de chamados de suporte interno, desenvolvido como desafio técnico para vaga de Desenvolvedor Backend .NET.

## Visão Geral

O TicketHub permite que colaboradores abram chamados de suporte e que a equipe de TI visualize e atualize o status de cada chamado em tempo real.

**Stack:**

- **Backend:** C# / .NET 8 · ASP.NET Core Web API · Entity Framework Core · SQLite
- **Frontend:** Angular 18 · TypeScript
- **Testes:** xUnit · EF Core InMemory
- **Infra:** Docker + Docker Compose · Nginx

## Estrutura do Projeto

```
TicketHub/
├── TicketHub.API/
│   ├── Controllers/
│   │   └── TicketsController.cs      # Camada HTTP
│   ├── Services/
│   │   ├── ITicketService.cs         # Contrato da camada de negócio
│   │   └── TicketService.cs          # Implementação das regras de negócio
│   ├── Models/
│   │   └── Ticket.cs                 # Entidade + Enum TicketStatus
│   ├── DTOs/
│   │   └── TicketDtos.cs             # CreateTicketDto, UpdateTicketStatusDto
│   ├── Data/
│   │   └── AppDbContext.cs           # EF Core + SQLite
│   ├── Program.cs
│   └── Dockerfile
├── frontend-angular/                 # Frontend Angular 18
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── ticket-form/      # Formulário de criação
│   │   │   │   └── ticket-list/      # Listagem e ações
│   │   │   ├── models/
│   │   │   │   └── ticket.model.ts   # Interfaces e Enum
│   │   │   └── services/
│   │   │       └── ticket.service.ts # Consumo da API via HttpClient
│   ├── Dockerfile
│   └── nginx.conf
├── TicketHub.Tests/
│   └── Services/
│       └── TicketServiceTests.cs     # Testes unitários xUnit
├── docker-compose.yml
└── README.md
```

## Como Rodar

### Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e Docker Compose instalados.

### 1. Clone o repositório

```bash
git clone https://github.com/ncs-devx/tickethub.git
cd tickethub
```

### 2. Suba os containers

```bash
docker compose up --build
```

### 3. Acesse

| Serviço  | URL                           |
| -------- | ----------------------------- |
| Frontend | http://localhost:3000         |
| API      | http://localhost:8080         |
| Swagger  | http://localhost:8080/swagger |

> O banco SQLite é criado automaticamente na primeira inicialização.

## Rodando Localmente (sem Docker)

**Backend:**

```bash
cd TicketHub.API
dotnet run
# API disponível em http://localhost:5000
# Swagger em http://localhost:5000/swagger
```

**Frontend:**

```bash
cd frontend-angular
npm install
ng serve
# Disponível em http://localhost:4200
```

## Endpoints da API

| Método | Rota          | Descrição                       |
| ------ | ------------- | ------------------------------- |
| GET    | /tickets      | Lista todos os chamados         |
| GET    | /tickets/{id} | Busca um chamado por ID         |
| POST   | /tickets      | Cria um novo chamado            |
| PUT    | /tickets/{id} | Atualiza o status de um chamado |

### Exemplos

**Criar chamado**

```http
POST /tickets
Content-Type: application/json

{
  "titulo": "Erro no relatório X",
  "descricao": "O relatório não carrega ao filtrar por data."
}
```

**Atualizar status**

```http
PUT /tickets/1
Content-Type: application/json

{
  "status": 1
}
```

Status: `0` = Aberto · `1` = Em Andamento · `2` = Concluído

## Testes

```bash
cd TicketHub.Tests
dotnet test
```

**Cobertura:**

- Criação de ticket
- Listagem de tickets
- Busca por ID
- Atualização de status
- Cenários de ticket não encontrado

## Decisões Técnicas

- **Arquitetura em camadas:** Separei Controller, Service e Data desde o início. O controller só lida com HTTP ele recebe a requisição e devolve a resposta. Toda a lógica de negócio fica no `TicketService`, que é injetado via interface. Isso facilita testar, manter e evoluir o código sem precisar mexer em tudo ao mesmo tempo.
- **SQLite:** Sei que a stack da empresa usa SQL Server, e é o banco com o qual tenho mais familiaridade no dia a dia. Escolhi SQLite aqui por uma razão prática: queria que qualquer pessoa conseguisse rodar o projeto com um único `docker compose up --build`, sem precisar configurar senha, variável de ambiente ou esperar um container pesado subir. A troca para SQL Server seria só a connection string e o pacote do EF Core a estrutura do projeto não mudaria nada.
- **Data Annotations + Fluent API:** Validações no model com `[Required]` e `[MaxLength]`, com valores alinhados no `AppDbContext`.
- **DTOs separados:** Não vejo como algo viavél expor o model de domínio diretamente na API.Por isso decidi DTOs separados, consigo controlar exatamente o que entra e o que sai, e qualquer mudança interna na entidade não quebra o contrato da API.
- **Angular 18 standalone:** O desafio pedia uma interface simples que consumisse a API. Poderia ter feito em JavaScript puro e funciona muito bem mas optei pelo Angular porque é o que faz mais sentido para o contexto de uma empresa com stack .NET. Quis mostrar como organizo o consumo de API em componentes separados, com um service centralizado usando HttpClient, da forma que usaria num projeto real.
- **Testes no Service:**
  Testei a camada de negócio porque é onde as coisas podem dar errado de verdade. Usei EF Core InMemory para manter os testes rápidos e sem dependência de banco real.
- **Docker multi-stage:** Build otimizado para API (.NET) e frontend (Node → Nginx).

## Autor

Nathan Correia Silva
[LinkedIn](https://linkedin.com/in/nathan-correia-silva-devx/) · [GitHub](https://github.com/ncs-devx)
