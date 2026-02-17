# 🔧 Guia de Expansão do CRM

Este documento mostra como adicionar novos módulos e funcionalidades ao sistema.

## 📝 Como Adicionar um Novo Módulo

Vamos usar **Customers** como exemplo prático.

### 1. Backend - Camada Domain

Já existe! A entidade `Customer` está em:
```
backend/src/CRM.Domain/Entities/Customer.cs
```

### 2. Backend - DTOs (Application Layer)

Já existe! Os DTOs estão em:
```
backend/src/CRM.Application/DTOs/CustomerDtos.cs
```

### 3. Backend - Service Interface

Criar interface em `CRM.Application/Interfaces/ICustomerService.cs`:

```csharp
public interface ICustomerService
{
    Task<CustomerDto> GetByIdAsync(Guid id);
    Task<IEnumerable<CustomerListDto>> GetAllAsync();
    Task<CustomerDto> CreateAsync(CreateCustomerRequest request);
    Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task DeleteAsync(Guid id);
}
```

### 4. Backend - Service Implementation

Criar em `CRM.Application/Services/CustomerService.cs`:

```csharp
public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> GetByIdAsync(Guid id)
    {
        var customer = await _repository.GetByIdAsync(id);
        if (customer == null)
            throw new KeyNotFoundException($"Customer not found");
        
        return MapToDto(customer);
    }

    // Implementar outros métodos...
    
    private CustomerDto MapToDto(Customer customer) 
    {
        return new CustomerDto(
            customer.Id,
            customer.Name,
            customer.CompanyName,
            customer.Email.Value,
            customer.Phone?.Value,
            // ... demais campos
        );
    }
}
```

### 5. Backend - Controller

Criar em `CRM.API/Controllers/CustomersController.cs`:

```csharp
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerListDto>>> GetAll()
    {
        var customers = await _customerService.GetAllAsync();
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetById(Guid id)
    {
        try
        {
            var customer = await _customerService.GetByIdAsync(id);
            return Ok(customer);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerRequest request)
    {
        var customer = await _customerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerDto>> Update(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        var customer = await _customerService.UpdateAsync(id, request);
        return Ok(customer);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _customerService.DeleteAsync(id);
        return NoContent();
    }
}
```

### 6. Backend - Registrar no DI Container

Em `CRM.API/Program.cs`, adicionar:

```csharp
builder.Services.AddScoped<ICustomerService, CustomerService>();
```

### 7. Frontend - Service

Criar `frontend/src/services/customerService.ts`:

```typescript
import api from './api';
import { Customer, CreateCustomerRequest, UpdateCustomerRequest } from '@/types';

export const customerService = {
  async getAll(): Promise<Customer[]> {
    const response = await api.get<Customer[]>('/customers');
    return response.data;
  },

  async getById(id: string): Promise<Customer> {
    const response = await api.get<Customer>(`/customers/${id}`);
    return response.data;
  },

  async create(data: CreateCustomerRequest): Promise<Customer> {
    const response = await api.post<Customer>('/customers', data);
    return response.data;
  },

  async update(id: string, data: UpdateCustomerRequest): Promise<Customer> {
    const response = await api.put<Customer>(`/customers/${id}`, data);
    return response.data;
  },

  async delete(id: string): Promise<void> {
    await api.delete(`/customers/${id}`);
  },
};
```

### 8. Frontend - Page

Criar `frontend/src/pages/CustomersPage.tsx`:

```typescript
import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { customerService } from '@/services/customerService';
import { Card } from '@/components/common/Card';
import { Button } from '@/components/common/Button';

export const CustomersPage: React.FC = () => {
  const { data: customers, isLoading } = useQuery({
    queryKey: ['customers'],
    queryFn: customerService.getAll,
  });

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-3xl font-bold">Customers</h1>
        <Button variant="primary">Add Customer</Button>
      </div>

      <Card>
        {isLoading ? (
          <div>Loading...</div>
        ) : (
          <table className="min-w-full">
            {/* Tabela aqui */}
          </table>
        )}
      </Card>
    </div>
  );
};
```

### 9. Frontend - Adicionar Rota

Em `frontend/src/App.tsx`, atualizar:

```typescript
import { CustomersPage } from './pages/CustomersPage';

// Dentro de <Routes>
<Route path="customers" element={<CustomersPage />} />
```

## 🎯 Exemplos de Features Avançadas

### A. Adicionar Filtros e Busca

**Backend Controller:**
```csharp
[HttpGet]
public async Task<ActionResult> GetAll(
    [FromQuery] string? search,
    [FromQuery] CustomerStatus? status,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20)
{
    var customers = await _customerService.SearchAsync(search, status, page, pageSize);
    return Ok(customers);
}
```

**Frontend:**
```typescript
const [search, setSearch] = useState('');
const [status, setStatus] = useState<CustomerStatus>();

const { data } = useQuery({
  queryKey: ['customers', search, status],
  queryFn: () => customerService.getAll({ search, status }),
});
```

### B. Adicionar Modal de Criação

**Component:**
```typescript
const [isModalOpen, setIsModalOpen] = useState(false);

const mutation = useMutation({
  mutationFn: customerService.create,
  onSuccess: () => {
    queryClient.invalidateQueries({ queryKey: ['customers'] });
    setIsModalOpen(false);
  },
});

return (
  <>
    <Button onClick={() => setIsModalOpen(true)}>Add Customer</Button>
    
    {isModalOpen && (
      <Modal onClose={() => setIsModalOpen(false)}>
        <CustomerForm onSubmit={mutation.mutate} />
      </Modal>
    )}
  </>
);
```

### C. Adicionar Validação com Zod

```typescript
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';

const customerSchema = z.object({
  name: z.string().min(2, 'Name is required'),
  email: z.string().email('Invalid email'),
  phone: z.string().optional(),
  companyName: z.string().optional(),
});

type CustomerFormData = z.infer<typeof customerSchema>;

const { register, handleSubmit, formState: { errors } } = useForm<CustomerFormData>({
  resolver: zodResolver(customerSchema),
});
```

### D. Adicionar Paginação

**Backend:**
```csharp
public class PagedResult<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
```

**Frontend:**
```typescript
const [page, setPage] = useState(1);
const pageSize = 20;

const { data } = useQuery({
  queryKey: ['customers', page],
  queryFn: () => customerService.getPaged(page, pageSize),
  keepPreviousData: true,
});

// Componente de paginação
<Pagination
  currentPage={page}
  totalPages={data?.totalPages ?? 0}
  onPageChange={setPage}
/>
```

### E. Adicionar Export para Excel

**Backend:**
```csharp
[HttpGet("export")]
public async Task<IActionResult> Export()
{
    var customers = await _customerService.GetAllAsync();
    var excel = _excelService.GenerateExcel(customers);
    return File(excel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "customers.xlsx");
}
```

### F. Adicionar Gráficos no Dashboard

```typescript
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend } from 'recharts';

const data = [
  { month: 'Jan', leads: 40, customers: 24 },
  { month: 'Feb', leads: 30, customers: 18 },
  // ...
];

<LineChart width={600} height={300} data={data}>
  <CartesianGrid strokeDasharray="3 3" />
  <XAxis dataKey="month" />
  <YAxis />
  <Tooltip />
  <Legend />
  <Line type="monotone" dataKey="leads" stroke="#8884d8" />
  <Line type="monotone" dataKey="customers" stroke="#82ca9d" />
</LineChart>
```

## 🔄 Padrões de Atualização

### Optimistic Updates

```typescript
const mutation = useMutation({
  mutationFn: customerService.update,
  onMutate: async (newData) => {
    // Cancel outgoing refetches
    await queryClient.cancelQueries({ queryKey: ['customers'] });

    // Snapshot previous value
    const previous = queryClient.getQueryData(['customers']);

    // Optimistically update
    queryClient.setQueryData(['customers'], (old: Customer[]) =>
      old.map(c => c.id === newData.id ? { ...c, ...newData } : c)
    );

    return { previous };
  },
  onError: (err, newData, context) => {
    // Rollback on error
    queryClient.setQueryData(['customers'], context?.previous);
  },
});
```

## 🧪 Testes

### Backend - Unit Test

```csharp
public class CustomerServiceTests
{
    [Fact]
    public async Task GetById_WhenCustomerExists_ReturnsCustomer()
    {
        // Arrange
        var mockRepo = new Mock<ICustomerRepository>();
        var customerId = Guid.NewGuid();
        mockRepo.Setup(r => r.GetByIdAsync(customerId))
            .ReturnsAsync(new Customer { Id = customerId });

        var service = new CustomerService(mockRepo.Object);

        // Act
        var result = await service.GetByIdAsync(customerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(customerId, result.Id);
    }
}
```

### Frontend - Component Test

```typescript
import { render, screen, fireEvent } from '@testing-library/react';
import { CustomersPage } from './CustomersPage';

test('renders customers page', () => {
  render(<CustomersPage />);
  expect(screen.getByText('Customers')).toBeInTheDocument();
});
```

## 📚 Recursos Úteis

### Bibliotecas Recomendadas

**Backend:**
- FluentValidation - Validação fluente
- MediatR - CQRS pattern
- Serilog - Logging estruturado
- Hangfire - Background jobs
- SignalR - Real-time

**Frontend:**
- react-table - Tabelas avançadas
- react-select - Selects customizáveis
- react-hot-toast - Notificações
- framer-motion - Animações
- react-dropzone - Upload de arquivos

### Próximos Módulos Sugeridos

1. **Activities** - Sistema completo de tarefas
2. **Reports** - Relatórios e analytics
3. **Email Integration** - Send/receive emails
4. **Calendar** - Integração com calendário
5. **Files** - Upload e gestão de arquivos
6. **Notifications** - Sistema de notificações
7. **Webhooks** - Integrações externas
8. **API Keys** - Para integrações

---

**Dica**: Sempre siga o padrão existente ao adicionar novos módulos. Mantenha a consistência na arquitetura! 🚀
