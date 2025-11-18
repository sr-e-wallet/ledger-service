# Ledger Service - E-Wallet System

A comprehensive double-entry bookkeeping ledger service built with .NET 8, implementing Domain-Driven Design (DDD) and CQRS patterns for managing financial transactions in an e-wallet microservices ecosystem.

## 🏗️ Architecture

### Clean Architecture Layers
```
┌─────────────────────────────────────────────┐
│              Ledger.API                     │
│         (Controllers, Middleware)           │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│          Ledger.Application                 │
│    (Commands, Queries, Handlers, DTOs)      │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│            Ledger.Domain                    │
│   (Entities, Value Objects, Interfaces)     │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│         Ledger.Infrastructure               │
│  (EF Core, Kafka, Redis, Elasticsearch)     │
└─────────────────────────────────────────────┘
```

## 🎯 Key Features

### Core Functionality
✅ **Double-Entry Bookkeeping** - Every transaction maintains balanced debit/credit entries  
✅ **ACID Compliance** - Full transactional integrity using PostgreSQL  
✅ **Real-time Balance Management** - Current, available, and hold amounts  
✅ **Transaction Types** - Transfer, Deposit, Withdrawal, Payment, Adjustment  
✅ **Audit Trail** - Complete immutable ledger entries for all operations  

### Technical Features
✅ **CQRS Pattern** - Separate command and query models using MediatR  
✅ **Domain Events** - Event-driven architecture with domain event handlers  
✅ **Event Streaming** - Kafka integration for publishing ledger events  
✅ **Caching** - Redis for balance caching and performance  
✅ **Distributed Locking** - Redis-based locks for concurrent transactions  
✅ **Search** - Elasticsearch for transaction history queries  
✅ **Monitoring** - Prometheus metrics and health checks  

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Docker & Docker Compose
- PostgreSQL 16
- Redis 7
- Kafka 7.5
- Elasticsearch 8.11

### Quick Start with Docker

1. **Start all services:**
```powershell
docker-compose up -d
```

This starts:
- PostgreSQL (port 5432)
- Redis (port 6379)
- Kafka + Zookeeper (port 9092)
- Elasticsearch (port 9200)
- Prometheus (port 9090)
- Grafana (port 3000)
- Ledger API (port 5000)

2. **Run database migrations:**
```powershell
# Connect to PostgreSQL and run migrations
docker exec -i ledger-postgres psql -U postgres -d ledger_db < database/migrations/001_initial_schema.sql
docker exec -i ledger-postgres psql -U postgres -d ledger_db < database/migrations/002_seed_data.sql
```

3. **Access services:**
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Prometheus: http://localhost:9090
- Grafana: http://localhost:3000 (admin/admin)

### Local Development

1. **Restore packages:**
```powershell
dotnet restore
```

2. **Build solution:**
```powershell
dotnet build
```

3. **Run tests:**
```powershell
dotnet test
```

4. **Run API:**
```powershell
cd src/Ledger.API
dotnet run
```

## 📡 API Endpoints

### Accounts
```http
POST   /api/accounts              # Create new account
GET    /api/accounts/{id}         # Get account details
GET    /api/accounts/{id}/balance # Get account balance
```

### Transactions
```http
POST   /api/transactions/transfer    # Transfer between accounts
POST   /api/transactions/deposit     # Deposit funds
POST   /api/transactions/withdrawal  # Withdraw funds
GET    /api/transactions/{id}        # Get transaction details
GET    /api/transactions?accountId={id} # Get transaction history
```

### Example Requests

**Create Account:**
```json
POST /api/accounts
{
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "accountType": "USER",
  "currency": "USD"
}
```

**Transfer Funds:**
```json
POST /api/transactions/transfer
{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "destinationAccountId": "33333333-3333-3333-3333-333333333333",
  "amount": 100.00,
  "currency": "USD",
  "description": "Payment for services",
  "referenceId": "INV-12345"
}
```

**Deposit:**
```json
POST /api/transactions/deposit
{
  "destinationAccountId": "11111111-1111-1111-1111-111111111111",
  "amount": 500.00,
  "currency": "USD",
  "description": "Account top-up"
}
```

## 🔧 Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "LedgerDatabase": "Host=localhost;Port=5432;Database=ledger_db;Username=postgres;Password=postgres"
  },
  "Kafka": {
    "BootstrapServers": "localhost:9092"
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  },
  "Elasticsearch": {
    "Url": "http://localhost:9200"
  }
}
```

## 📊 Database Schema

### Core Tables
- **accounts** - User/merchant account records
- **transactions** - Financial transaction records
- **ledger_entries** - Double-entry bookkeeping entries
- **account_balances** - Current balance snapshots

### Key Indexes
- `accounts(user_id)` - Fast user account lookup
- `transactions(reference_id)` - External reference tracking
- `ledger_entries(account_id, created_at)` - Transaction history queries

## 🔐 Business Rules

1. **Balance Constraints:**
   - No negative balances for USER accounts
   - Available balance = Current balance - Hold amount
   - All balances stored with 2 decimal precision

2. **Transaction Rules:**
   - All transactions must be balanced (debits = credits)
   - Completed transactions are immutable
   - Failed transactions can be queried but not modified

3. **Concurrency:**
   - Distributed locks prevent race conditions
   - Optimistic concurrency via EF Core
   - Transaction-level isolation

## 📈 Kafka Events

### Published Topics
- `ledger.transaction.completed` - Transaction successfully processed
- `ledger.balance.updated` - Account balance changed
- `ledger.transaction.failed` - Transaction processing failed

### Event Schema Example
```json
{
  "transactionId": "uuid",
  "type": "TRANSFER",
  "amount": 100.00,
  "currency": "USD",
  "sourceAccountId": "uuid",
  "destinationAccountId": "uuid",
  "completedAt": "2025-11-18T10:30:00Z"
}
```

## 🧪 Testing

Run all tests:
```powershell
dotnet test
```

Run specific test project:
```powershell
dotnet test tests/Ledger.Tests/Ledger.Tests.csproj
```

Test coverage includes:
- Domain entity logic
- Value object behavior
- Command handlers
- Transaction validation
- Balance calculations

## 📦 Project Structure

```
ledger-service/
├── src/
│   ├── Ledger.API/              # Web API layer
│   ├── Ledger.Application/      # Use cases & CQRS
│   ├── Ledger.Domain/           # Domain models & logic
│   └── Ledger.Infrastructure/   # Data & external services
├── tests/
│   └── Ledger.Tests/            # Unit & integration tests
├── database/
│   └── migrations/              # SQL migration scripts
├── docker-compose.yml           # Container orchestration
├── Dockerfile                   # API container image
└── README.md                    # This file
```

## 🔍 Monitoring

### Prometheus Metrics
Available at `/metrics`:
- Request duration
- Request count by endpoint
- Error rates
- Database connection pool stats

### Health Checks
Available at `/health`:
- PostgreSQL connectivity
- Redis connectivity
- Overall system health

## 🤝 Contributing

1. Follow Domain-Driven Design principles
2. Maintain CQRS separation
3. Write unit tests for business logic
4. Update documentation for API changes

## 📄 License

This project is part of an e-wallet microservices system.

## 🎓 Design Patterns Used

- **Domain-Driven Design (DDD)** - Entities, Value Objects, Aggregates
- **CQRS** - Command Query Responsibility Segregation
- **Mediator Pattern** - MediatR for request handling
- **Repository Pattern** - Data access abstraction
- **Unit of Work** - Transaction management
- **Observer Pattern** - Domain event handlers
- **Strategy Pattern** - Transaction type handling

## 📚 Additional Resources

- [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [MediatR](https://github.com/jbogard/MediatR)
- [Domain-Driven Design](https://martinfowler.com/tags/domain%20driven%20design.html)

---

**Built with ❤️ using .NET 8 and Clean Architecture**
