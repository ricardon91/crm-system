# 🚀 Guia de Início Rápido

Este guia vai te ajudar a rodar o CRM System em minutos.

## 1️⃣ Pré-requisitos

Certifique-se de ter instalado:

- ✅ [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ [Node.js 18+](https://nodejs.org/)
- ✅ [Docker](https://www.docker.com/get-started) (recomendado) ou PostgreSQL

Verificar instalações:
```bash
dotnet --version  # deve mostrar 8.x.x
node --version    # deve mostrar v18.x.x ou superior
docker --version  # opcional
```

## 2️⃣ Clonar/Baixar o Projeto

Se você recebeu o projeto compactado, extraia-o. Se está no Git:
```bash
git clone <url-do-repositorio>
cd crm-system
```

## 3️⃣ Configurar o Banco de Dados

### Opção A: Usando Docker (Recomendado)

```bash
# Na raiz do projeto
docker-compose up -d

# Verificar se está rodando
docker ps
```

O PostgreSQL estará disponível em `localhost:5432`

### Opção B: PostgreSQL Local

Instale o PostgreSQL e crie um banco:
```sql
CREATE DATABASE crm_db;
```

Atualize a connection string em `backend/src/CRM.API/appsettings.json` se necessário.

## 4️⃣ Configurar e Rodar o Backend

```bash
cd backend/src/CRM.API

# Instalar Entity Framework tools (se ainda não tiver)
dotnet tool install --global dotnet-ef

# Criar o banco de dados
dotnet ef migrations add InitialCreate --project ../CRM.Infrastructure
dotnet ef database update --project ../CRM.Infrastructure

# Rodar a API
dotnet run
```

✅ A API estará rodando em: `http://localhost:5000`
✅ Swagger UI em: `http://localhost:5000/swagger`

## 5️⃣ Configurar e Rodar o Frontend

Abra um **novo terminal**:

```bash
cd frontend

# Instalar dependências
npm install

# Criar arquivo .env
cp .env.example .env

# Rodar o app
npm run dev
```

✅ O app estará rodando em: `http://localhost:3000`

## 6️⃣ Primeiro Acesso

1. Abra o navegador em `http://localhost:3000`
2. Clique em "Sign up" para criar uma conta
3. Preencha os dados:
   - Nome: Seu Nome
   - Sobrenome: Seu Sobrenome
   - Email: seu@email.com
   - Senha: SuaSenha123 (mínimo 8 caracteres)
4. Faça login com suas credenciais
5. 🎉 Você está dentro!

## 7️⃣ Testar o Sistema

### Criar um Lead

1. Vá para "Leads" no menu lateral
2. Clique em "Add Lead"
3. Preencha os dados
4. Clique em "Save"

### Converter Lead em Customer

1. Na lista de leads, clique no ícone verde (✓)
2. Confirme a conversão
3. O lead mudará para status "Converted"

## 🛠️ Comandos Úteis

### Backend
```bash
# Rodar testes
cd backend
dotnet test

# Criar nova migration
cd backend/src/CRM.API
dotnet ef migrations add <NomeDaMigration> --project ../CRM.Infrastructure

# Reverter migration
dotnet ef migrations remove --project ../CRM.Infrastructure
```

### Frontend
```bash
# Rodar em modo dev
npm run dev

# Build para produção
npm run build

# Preview do build
npm run preview

# Lint
npm run lint
```

### Docker
```bash
# Parar containers
docker-compose down

# Ver logs
docker-compose logs -f

# Limpar tudo (cuidado: apaga o banco!)
docker-compose down -v
```

## 🐛 Problemas Comuns

### Backend não inicia
- Verifique se a porta 5000 está livre
- Confirme que o PostgreSQL está rodando
- Verifique a connection string no appsettings.json

### Frontend não conecta à API
- Verifique se a API está rodando
- Confirme o VITE_API_URL no arquivo .env
- Limpe o cache: `rm -rf node_modules && npm install`

### Erro de CORS
- Certifique-se de que o frontend está rodando na porta 3000
- Verifique a configuração de CORS no Program.cs

### Erro de Migration
```bash
# Se der erro, tente:
cd backend/src/CRM.API
dotnet ef database drop --project ../CRM.Infrastructure
dotnet ef database update --project ../CRM.Infrastructure
```

## 📚 Próximos Passos

Agora que o sistema está rodando:

1. 📖 Leia o [README.md](README.md) completo
2. 🎨 Explore o código no VS Code / Visual Studio
3. 🧪 Teste as APIs no Swagger
4. 💻 Customize para suas necessidades

## 🆘 Precisa de Ajuda?

- Abra uma issue no repositório
- Verifique os logs: `docker-compose logs`
- Consulte a documentação do .NET e React

---

**Dica**: Use o VS Code com as extensões:
- C# Dev Kit (backend)
- ESLint (frontend)
- Tailwind CSS IntelliSense
- GitLens

Bom desenvolvimento! 🚀
