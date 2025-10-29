# Order Processing Service

Asynchronous order processing microservice built with .NET 8, PostgreSQL, and RabbitMQ.

## How to Run

1. Clone the repository and navigate to the project directory:
```bash
git clone https://github.com/vcherevko/order-service.git
cd order-service
```

2. Start all services:
```bash
docker-compose up --build
```
3. Access the services:
- **API**: http://localhost:8080/swagger
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

## How It Works

1. Client sends order creation request to `/api/orders`
2. API creates order in database and publishes message to RabbitMQ
3. Background processor consumes message and processes order (applies discount, updates status)
4. Client retrieves order status from `/api/orders/{id}`

## Tech Stack

- **.NET 8** - API and background service
- **PostgreSQL** - Order data storage
- **RabbitMQ** - Async message queue
- **Entity Framework Core** - Database ORM
- **Clean Architecture** - Separation of concerns

## Design Decisions

### 1. **RabbitMQ vs Redis**
- **Chosen**: RabbitMQ
- Message persistence ensures no data loss on crashes
- Industry-standard message broker
- Supports dead-letter queues for future enhancements
- Better for reliable async processing

### 2. **Clean Architecture**
- Clear separation of concerns (Domain → Application → Infrastructure)
- Easy to test (mocked dependencies)
- Domain logic isolated from infrastructure
- But more initial complexity

## Key Assumptions

- Orders cannot be cancelled
- No payment or inventory processing
- No authentication required (demo only)

## Key Trade-Offs
- Main bottleneck is DB - all workers will hit the same PostgreSQL instance - in production add read replicas for GET endpoints, add database Indexes
- Background Worker runs in the same process as the API - in production separate worker service for independent. But it's still possible to scale application if deploy multiple worker instances
- The 5-second delay serves an important startup synchronization purpose in the background worker. In production, I'd use retry logic or health checks instead.
