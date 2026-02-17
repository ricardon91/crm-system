# CRM System

Sistema de CRM (Customer Relationship Management) completo construído com .NET 8 e React.

## 🏗️ Arquitetura

### Backend (.NET 8)
- **Clean Architecture** / DDD (Domain-Driven Design)
- **Camadas:**
  - `CRM.Domain` - Entidades, Value Objects, Enums
  - `CRM.Application` - DTOs, Services, Interfaces
  - `CRM.Infrastructure` - Repositórios, DbContext, Implementações
  - `CRM.API` - Controllers, Middleware, Program.cs

### Frontend (React + TypeScript)
- **Stack:**
  - React 18
  - TypeScript
  - Vite (build tool)
  - TanStack Query (server state)
  - Zustand (client state)
  - React Hook Form + Zod (forms & validation)
  - Tailwind CSS (styling)
  - React Router (routing)

## 📦 Funcionalidades

### ✅ Implementadas
- **Autenticação** - JWT com ASP.NET Identity
- **Leads** - CRUD completo, conversão para cliente
- **Dashboard** - Visão geral com estatísticas
- **Layout responsivo** - Sidebar, navegação

### 🚧 A Implementar
- Customers (CRUD completo)
- Opportunities (Pipeline de vendas)
- Activities (Tarefas, reuniões, chamadas)
- Contacts (Contatos dos clientes)
- Reports & Analytics
- Search & Filters
- Campos customizáveis

## 🚀 Como Rodar

### Pré-requisitos
- .NET 8 SDK
- Node.js 18+
- PostgreSQL (ou SQL Server)

### Backend

1. **Configurar o banco de dados**
   ```bash
   cd backend/src/CRM.API
   # Editar appsettings.json com sua connection string
   ```

2. **Criar migrations**
   ```bash
   dotnet ef migrations add InitialCreate --project ../CRM.Infrastructure --startup-project .
   dotnet ef database update --project ../CRM.Infrastructure --startup-project .
   ```

3. **Rodar a API**
   ```bash
   dotnet run
   ```
   
   API estará disponível em: `http://localhost:5000`
   Swagger: `http://localhost:5000/swagger`

### Frontend

1. **Instalar dependências**
   ```bash
   cd frontend
   npm install
   ```

2. **Configurar variáveis de ambiente**
   ```bash
   cp .env.example .env
   # Editar .env se necessário
   ```

3. **Rodar o app**
   ```bash
   npm run dev
   ```
   
   App estará disponível em: `http://localhost:3000`

## 📝 Estrutura do Projeto

```
crm-system/
├── backend/
│   ├── src/
│   │   ├── CRM.Domain/
│   │   │   ├── Entities/
│   │   │   ├── ValueObjects/
│   │   │   ├── Enums/
│   │   │   └── Interfaces/
│   │   ├── CRM.Application/
│   │   │   ├── DTOs/
│   │   │   ├── Services/
│   │   │   └── Interfaces/
│   │   ├── CRM.Infrastructure/
│   │   │   └── Data/
│   │   │       ├── Context/
│   │   │       └── Repositories/
│   │   └── CRM.API/
│   │       └── Controllers/
│   └── tests/
└── frontend/
    └── src/
        ├── components/
        ├── pages/
        ├── services/
        ├── stores/
        └── types/
```

## 🔐 Autenticação

O sistema usa JWT (JSON Web Tokens) para autenticação:

1. **Registro**: POST `/api/auth/register`
2. **Login**: POST `/api/auth/login`
3. **Token** é armazenado no localStorage
4. **Rotas protegidas** requerem o token no header: `Authorization: Bearer {token}`

## 🗄️ Banco de Dados

### Entidades Principais

- **User** - Usuários do sistema
- **Lead** - Leads de vendas
- **Customer** - Clientes
- **Opportunity** - Oportunidades de venda
- **Contact** - Contatos dos clientes
- **Activity** - Atividades (tarefas, reuniões, etc)

### Value Objects

- **Email** - Validação de email
- **Phone** - Validação de telefone
- **Address** - Endereço completo

## 🎨 Design System

O frontend usa Tailwind CSS com uma paleta de cores customizada:

- **Primary**: Blue (usado para CTAs e elementos importantes)
- **Gray**: Para textos e backgrounds
- **Success**: Green
- **Danger**: Red
- **Warning**: Yellow

## 📚 Próximos Passos

1. Implementar CRUD de Customers
2. Implementar Pipeline de Opportunities
3. Sistema de Activities completo
4. Dashboard com gráficos (Recharts)
5. Filtros e busca avançada
6. Exports (PDF, Excel)
7. Email integration
8. Notificações em tempo real (SignalR)

## 🤝 Contribuindo

Este é um projeto de exemplo/estudo. Sinta-se livre para usar como base para seus próprios projetos!

## 📄 Licença

MIT License
