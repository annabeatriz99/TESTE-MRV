# Lead Management: Desafio Full Stack .NET

SPA para gerenciamento de leads com duas abas, **Invited** e **Accepted**, sobre uma Web API .NET com SQL Server.

- **Accept** muda o lead para aceito, aplica 10% de desconto quando o preço passa de $500 e envia uma notificação (falsa) para `vendas@test.com`.
- **Decline** muda o lead para recusado.
- **New lead** (extra): cadastra um lead com validação dos campos. O lead entra na aba Invited e o contato recebe um e-mail (falso) de convite.

## Tecnologias

| Camada | Tecnologias |
| --- | --- |
| Front-end | React 19, TypeScript, Vite, TanStack Query, lucide-react (ícones SVG) |
| Back-end | .NET 10 (LTS), ASP.NET Core Minimal APIs, MediatR (CQRS), FluentValidation, EF Core 10 |
| Banco de dados | SQL Server |
| Testes | xUnit, NSubstitute, SQLite em memória, Vitest, Testing Library |

O enunciado cita o .NET Core 6, que está sem suporte da Microsoft desde novembro de 2024. Por isso usei o .NET 10, a versão LTS atual.

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) 22 ou superior
- SQL Server: **LocalDB** (já vem com o Visual Studio) **ou** Docker

## Como executar

Siga a ordem abaixo. O front-end busca os dados na API, então ela precisa estar no ar antes. Se a API não estiver rodando, a tela mostra *"Could not load leads"* com o botão **Try again**.

### 1. Banco de dados

**LocalDB:** não precisa fazer nada. A connection string padrão aponta para `(localdb)\MSSQLLocalDB`, e o banco é criado e populado automaticamente na primeira execução da API.

**Docker:** suba o SQL Server e aponte a API para ele.

```bash
docker compose up -d
```

```powershell
# PowerShell
$env:ConnectionStrings__LeadManagement = "Server=localhost,1433;Database=LeadManagement;User Id=sa;Password=LeadManagement#2026;TrustServerCertificate=True"
```

```bash
# bash
export ConnectionStrings__LeadManagement="Server=localhost,1433;Database=LeadManagement;User Id=sa;Password=LeadManagement#2026;TrustServerCertificate=True"
```

### 2. API

```bash
cd backend
dotnet run --project src/LeadManagement.Api
```

- API: http://localhost:5080
- Swagger: http://localhost:5080/swagger

**Pelo Visual Studio** (versão com suporte ao .NET 10, como o Visual Studio 2026):

1. Abra `backend/LeadManagement.sln`.
2. Clique com o botão direito em `LeadManagement.Api` e escolha **Definir como Projeto de Inicialização** (*Set as Startup Project*).
3. Aperte **F5**. O navegador abre no Swagger.

### 3. Front-end

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

O `npm install` só é necessário na primeira vez, ou quando as dependências mudarem. Nas próximas, basta `npm run dev`.

Acesse http://localhost:5173. O Vite encaminha as chamadas `/api` para `http://localhost:5080`. Para usar outra URL, defina a variável `API_URL`.

## Testes

```bash
cd backend && dotnet test
cd frontend && npm test
```

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/api/leads/invited` | Leads com status novo, sem dados de contato |
| `GET` | `/api/leads/accepted` | Leads aceitos, com nome completo, telefone e e-mail |
| `POST` | `/api/leads` | Cadastra um lead e envia o e-mail de convite ao contato; retorna `201` com o Job ID |
| `POST` | `/api/leads/{id}/accept` | Aceita o lead: aplica o desconto e notifica vendas |
| `POST` | `/api/leads/{id}/decline` | Recusa o lead |

Os erros seguem o padrão `ProblemDetails`:

- `400` traz os erros de validação separados por campo;
- `404` indica lead inexistente;
- `409` indica lead que já foi aceito ou recusado.

Exemplo de cadastro:

```json
{
  "contactFirstName": "Laura",
  "contactLastName": "Smith",
  "contactPhoneNumber": "0412 000 111",
  "contactEmail": "laura.smith@example.com",
  "suburb": "Bondi 2026",
  "category": "Electricians",
  "description": "Install 6 LED downlights in the living room",
  "price": 180
}
```

## Arquitetura

```
backend/
├── src/
│   ├── LeadManagement.Domain          Agregado Lead, regras de negócio e eventos de domínio
│   ├── LeadManagement.Application     Commands, queries e handlers (MediatR) e notificação de vendas
│   ├── LeadManagement.Infrastructure  EF Core, event store, read model, e-mail falso e seed
│   └── LeadManagement.Api             Minimal APIs, tratamento de erros e OpenAPI
└── tests/LeadManagement.Tests
frontend/src/
├── features/leads   Tipos, chamadas à API, hooks e componentes das abas e cards
├── components       Componentes genéricos (Tabs, FormField)
└── utils            Formatação de data e preço
```

### Domínio (DDD)

O agregado [`Lead`](backend/src/LeadManagement.Domain/Leads/Lead.cs) concentra as regras de negócio:

- só um lead com status novo pode ser aceito ou recusado;
- ao aceitar, um preço acima de $500 recebe 10% de desconto;
- cada mudança de estado gera um evento de domínio: `LeadCreated`, `LeadAccepted` ou `LeadDeclined`.

### CQRS com MediatR

- **Commands** (`CreateLeadCommand`, `AcceptLeadCommand`, `DeclineLeadCommand`) carregam ou criam o agregado, executam a regra e salvam.
- **Queries** (`GetInvitedLeadsQuery`, `GetAcceptedLeadsQuery`) leem direto do modelo de leitura e retornam DTOs específicos para cada aba.
- **Validação**: um pipeline behavior do MediatR (`ValidationBehavior`) roda os validadores do FluentValidation antes de qualquer handler. As regras de formato, como e-mail, telefone, tamanho dos campos e casas decimais, ficam no `CreateLeadCommandValidator`. As invariantes de negócio continuam no agregado.

### Event Sourcing

- A fonte da verdade é a tabela `LeadEvents`. Ela só recebe inserções: cada evento é gravado em JSON com a versão do agregado.
- O estado do `Lead` é reconstruído reproduzindo seus eventos (`Lead.FromHistory`).
- A projeção `LeadReadModelProjection` atualiza a tabela `Leads`, que é o modelo de leitura, na mesma transação em que os eventos são gravados.
- Um índice único em `(AggregateId, Version)` garante a concorrência otimista. Se duas operações gravarem no mesmo lead ao mesmo tempo, a segunda recebe `409`.
- Depois do commit, os eventos são publicados pelo MediatR:
  - `SendInvitationEmailWhenLeadCreated` reage a `LeadCreated` e envia o convite ao contato;
  - `NotifySalesTeamWhenLeadAccepted` reage a `LeadAccepted` e avisa vendas.
- Os Job IDs de leads novos vêm da sequence `LeadIds` do SQL Server, que começa em 6000000 para não colidir com os dados iniciais.

### O que acontece ao clicar em Accept

1. O front-end envia `POST /api/leads/{id}/accept`.
2. O endpoint envia um `AcceptLeadCommand` pelo MediatR.
3. O handler reconstrói o `Lead` a partir dos eventos e chama `lead.Accept()`, que aplica o desconto.
4. O repositório grava o evento `LeadAccepted`, atualiza o modelo de leitura e faz o commit.
5. O evento é publicado e o e-mail para `vendas@test.com` é gravado como arquivo `.txt`.
6. O front-end invalida o cache: o card sai da aba Invited e aparece na aba Accepted.

## Decisões

- **Dados de contato só depois do aceite:** a aba Invited mostra apenas o primeiro nome. Telefone, e-mail e nome completo aparecem só na aba Accepted, como nas telas do enunciado. A própria API aplica essa regra, não só a interface.
- **E-mail falso:** `FileEmailSender` grava cada e-mail, de convite ou de vendas, em `backend/src/LeadManagement.Api/emails/`. A pasta pode ser trocada em `Email:OutputDirectory` e o destinatário de vendas em `SalesTeam:Email`. Os leads dos dados iniciais não geram e-mails, porque o seed grava os eventos sem publicá-los.
- **Cadastro de leads (extra):** o enunciado não pede cadastro, mas o evento `LeadCreated` já fazia parte do domínio, então o fluxo de criação reaproveita o mesmo agregado, o event store e a projeção.
- **MediatR 12.5:** é a última versão com licença open source (Apache 2.0). Da versão 13 em diante, o MediatR exige licença comercial.
- **Dados iniciais:** 4 leads convidados (2 acima de $500, para demonstrar o desconto) e 2 aceitos, com os dados das telas do enunciado. As migrations e o seed rodam automaticamente apenas no ambiente de desenvolvimento.
- **Recriar o banco do zero:**

  ```bash
  cd backend
  dotnet tool restore
  dotnet ef database drop -p src/LeadManagement.Infrastructure -s src/LeadManagement.Api
  ```
