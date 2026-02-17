# 🔧 Troubleshooting & FAQ

Soluções para problemas comuns e perguntas frequentes.

## 🐛 Problemas Comuns

### Backend

#### 1. "Connection to database failed"

**Sintomas:**
```
Npgsql.NpgsqlException: Connection to database failed
```

**Soluções:**
```bash
# Verificar se PostgreSQL está rodando
docker ps

# Se não estiver, iniciar:
docker-compose up -d

# Verificar logs:
docker-compose logs postgres

# Testar conexão manual:
psql -h localhost -U postgres -d crm_db
```

**Verificar connection string:**
```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=crm_db;Username=postgres;Password=postgres"
  }
}
```

#### 2. "A migration has already been applied"

**Sintomas:**
```
The migration '20240101000000_InitialCreate' has already been applied to the database
```

**Solução:**
```bash
# Opção 1: Remover a migration
dotnet ef migrations remove --project ../CRM.Infrastructure

# Opção 2: Drop database e recriar
dotnet ef database drop --project ../CRM.Infrastructure --force
dotnet ef database update --project ../CRM.Infrastructure

# Opção 3: Criar nova migration com outro nome
dotnet ef migrations add UpdateSchema --project ../CRM.Infrastructure
```

#### 3. "Port 5000 is already in use"

**Sintomas:**
```
Unable to bind to https://localhost:5000
```

**Soluções:**
```bash
# Windows - Encontrar processo usando a porta:
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# Linux/Mac - Encontrar e matar processo:
lsof -i :5000
kill -9 <PID>

# Ou mudar a porta em launchSettings.json:
"applicationUrl": "https://localhost:5001;http://localhost:5002"
```

#### 4. "JWT Bearer error"

**Sintomas:**
```
Authorization failed for user
```

**Checklist:**
1. Token foi incluído no header? `Authorization: Bearer <token>`
2. Token não expirou?
3. Secret key está correta no appsettings.json?
4. User existe no banco?

**Debugar:**
```csharp
// Adicionar logging no Program.cs
builder.Services.AddAuthentication(options =>
{
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("Auth failed: " + context.Exception.Message);
            return Task.CompletedTask;
        }
    };
});
```

#### 5. "CORS policy error"

**Sintomas:**
```
Access to XMLHttpRequest has been blocked by CORS policy
```

**Solução:**
```csharp
// Verificar Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// E usar antes de UseAuthorization:
app.UseCors("AllowReactApp");
```

### Frontend

#### 1. "Cannot find module '@/components/...'"

**Sintomas:**
```
Module not found: Error: Can't resolve '@/components/common/Button'
```

**Solução:**
```bash
# Verificar tsconfig.json:
{
  "compilerOptions": {
    "baseUrl": ".",
    "paths": {
      "@/*": ["./src/*"]
    }
  }
}

# Verificar vite.config.ts:
import path from 'path'

export default defineConfig({
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
    },
  },
})

# Instalar @types/node se necessário:
npm install -D @types/node
```

#### 2. "API calls returning 401"

**Checklist:**
1. Usuário fez login?
2. Token está no localStorage?
3. Interceptor do axios está configurado?
4. Backend está rodando?

**Debug:**
```typescript
// Verificar token no console:
console.log('Token:', localStorage.getItem('token'));

// Adicionar log no interceptor:
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    console.log('Request:', config.url, 'Token:', token ? 'exists' : 'missing');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  }
);
```

#### 3. "React Query not refetching"

**Sintomas:**
Data não atualiza após mutation

**Solução:**
```typescript
const mutation = useMutation({
  mutationFn: leadService.create,
  onSuccess: () => {
    // Invalidar queries relacionadas
    queryClient.invalidateQueries({ queryKey: ['leads'] });
  },
});

// Ou refetch manualmente:
const { refetch } = useQuery({
  queryKey: ['leads'],
  queryFn: leadService.getAll,
});

// Depois da mutation:
await mutation.mutateAsync(data);
refetch();
```

#### 4. "Zustand state not updating"

**Sintomas:**
State muda mas componente não re-renderiza

**Solução:**
```typescript
// ❌ Errado - mutação direta
const store = useAuthStore();
store.user = newUser; // Não funciona!

// ✅ Correto - usar ação
const setUser = useAuthStore((state) => state.setUser);
setUser(newUser);

// Ou criar action no store:
export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  setUser: (user) => set({ user }), // ✅
}));
```

#### 5. "Tailwind classes not working"

**Sintomas:**
Classes não aplicam estilos

**Checklist:**
1. CSS importado no main.tsx?
2. tailwind.config.js aponta para arquivos corretos?
3. PostCSS configurado?

**Solução:**
```typescript
// main.tsx deve ter:
import './styles/index.css'

// index.css deve ter:
@tailwind base;
@tailwind components;
@tailwind utilities;

// tailwind.config.js:
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}", // ✅
  ],
}

// Se ainda não funcionar, limpar cache:
rm -rf node_modules/.vite
npm run dev
```

## ❓ FAQ - Perguntas Frequentes

### Arquitetura

**Q: Por que Clean Architecture?**
A: Separação de responsabilidades, testabilidade, manutenibilidade e independência de frameworks.

**Q: Preciso seguir exatamente essa estrutura?**
A: Não! É um template. Adapte às suas necessidades.

**Q: Posso usar SQL Server ao invés de PostgreSQL?**
A: Sim! Apenas mude o pacote NuGet:
```bash
# Remover
dotnet remove package Npgsql.EntityFrameworkCore.PostgreSQL

# Adicionar
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# Atualizar Program.cs:
builder.Services.AddDbContext<CRMDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
```

### Desenvolvimento

**Q: Como adicionar um novo campo a uma entidade?**
A: 
1. Adicionar propriedade na entidade (Domain)
2. Adicionar no DTO (Application)
3. Criar migration
4. Atualizar banco
5. Atualizar frontend (types)

```bash
# Backend
cd backend/src/CRM.API
dotnet ef migrations add AddPhoneToCustomer --project ../CRM.Infrastructure
dotnet ef database update --project ../CRM.Infrastructure

# Frontend - atualizar types/index.ts
```

**Q: Como fazer paginação?**
A: Veja o guia de expansão (EXPANSION_GUIDE.md) - seção "Adicionar Paginação"

**Q: Como adicionar upload de arquivos?**
A:
```csharp
// Backend
[HttpPost("upload")]
public async Task<IActionResult> Upload(IFormFile file)
{
    var path = Path.Combine("uploads", file.FileName);
    using var stream = new FileStream(path, FileMode.Create);
    await file.CopyToAsync(stream);
    return Ok(new { path });
}

// Frontend
const handleUpload = async (file: File) => {
  const formData = new FormData();
  formData.append('file', file);
  
  await api.post('/customers/upload', formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  });
};
```

### Deployment

**Q: Como fazer deploy?**
A:

**Backend (Azure):**
```bash
# Publicar
dotnet publish -c Release -o ./publish

# Deploy via Azure CLI
az webapp deployment source config-zip --resource-group myRG --name myApp --src publish.zip
```

**Frontend (Vercel):**
```bash
# Instalar Vercel CLI
npm i -g vercel

# Deploy
cd frontend
vercel --prod
```

**Q: Como configurar variáveis de ambiente em produção?**
A:

**Backend:** User Secrets / Azure Key Vault
```bash
dotnet user-secrets set "JwtSettings:Secret" "production-secret-key"
```

**Frontend:** Variáveis de ambiente da plataforma (Vercel, Netlify)

### Segurança

**Q: Como proteger a API de ataques?**
A:
1. Rate limiting
2. Input validation
3. CORS restrito
4. HTTPS only
5. SQL Injection protection (EF Core já faz)
6. XSS protection (React já faz)

**Q: JWT é seguro?**
A: Sim, se usado corretamente:
- HTTPS obrigatório
- Token expiration curto (1-7 dias)
- Refresh tokens
- Não guardar dados sensíveis no token
- Validar sempre no backend

### Performance

**Q: Como otimizar queries do banco?**
A:
```csharp
// Usar Include para eager loading
var customers = await _context.Customers
    .Include(c => c.Contacts)
    .Include(c => c.Opportunities)
    .ToListAsync();

// Select apenas campos necessários
var customers = await _context.Customers
    .Select(c => new { c.Id, c.Name, c.Email })
    .ToListAsync();

// Indexar campos frequentemente buscados
modelBuilder.Entity<Customer>()
    .HasIndex(c => c.Email);
```

**Q: Como fazer cache no frontend?**
A:
```typescript
// TanStack Query já faz cache!
const { data } = useQuery({
  queryKey: ['customers'],
  queryFn: customerService.getAll,
  staleTime: 5 * 60 * 1000, // 5 minutos
  cacheTime: 10 * 60 * 1000, // 10 minutos
});
```

### Testes

**Q: Como testar componentes React?**
A:
```bash
# Instalar
npm install -D @testing-library/react @testing-library/jest-dom vitest

# Criar test
import { render, screen } from '@testing-library/react';
import { Button } from './Button';

test('renders button', () => {
  render(<Button>Click me</Button>);
  expect(screen.getByText('Click me')).toBeInTheDocument();
});
```

**Q: Como testar API endpoints?**
A:
```csharp
public class LeadsControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        
        var response = await client.GetAsync("/api/leads");
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

## 🆘 Ainda com Problemas?

1. **Verifique logs:**
   - Backend: console do terminal
   - Frontend: Developer Tools > Console
   - Database: `docker-compose logs postgres`

2. **Limpe caches:**
   ```bash
   # Backend
   dotnet clean
   dotnet build
   
   # Frontend
   rm -rf node_modules .vite
   npm install
   ```

3. **Restart tudo:**
   ```bash
   # Pare tudo
   docker-compose down
   # Ctrl+C nos terminais do backend e frontend
   
   # Inicie novamente
   docker-compose up -d
   dotnet run (no backend)
   npm run dev (no frontend)
   ```

4. **Versões:**
   ```bash
   dotnet --version  # 8.0.x
   node --version    # v18+
   npm --version     # 9+
   ```

---

**Não encontrou a solução? Abra uma issue no repositório com:**
- Descrição do problema
- Mensagem de erro completa
- O que você já tentou
- Versões (dotnet, node, etc)
