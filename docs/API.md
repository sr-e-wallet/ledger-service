# Ledger Service - API Documentation

## Table of Contents
1. [Authentication](#authentication)
2. [Account Management](#account-management)
3. [Transactions](#transactions)
4. [Error Handling](#error-handling)
5. [Rate Limiting](#rate-limiting)

## Authentication

Currently, the API does not implement authentication. In production, you should add:
- JWT Bearer tokens
- API keys
- OAuth 2.0

## Account Management

### Create Account

Creates a new ledger account for a user.

**Endpoint:** `POST /api/accounts`

**Request Body:**
```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "accountType": "USER",
  "currency": "USD"
}
```

**Account Types:**
- `USER` - Regular user account
- `MERCHANT` - Merchant account
- `SYSTEM` - System account
- `ESCROW` - Escrow account

**Response:** `201 Created`
```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "accountType": "USER",
  "currency": "USD",
  "createdAt": "2025-11-18T10:30:00Z"
}
```

### Get Account

Retrieves account details including current balance.

**Endpoint:** `GET /api/accounts/{id}`

**Response:** `200 OK`
```json
{
  "id": "11111111-1111-1111-1111-111111111111",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "accountType": "USER",
  "currentBalance": 1000.00,
  "availableBalance": 950.00,
  "currency": "USD",
  "isActive": true,
  "createdAt": "2025-11-18T10:30:00Z"
}
```

### Get Account Balance

Retrieves detailed balance information.

**Endpoint:** `GET /api/accounts/{id}/balance`

**Response:** `200 OK`
```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "currentBalance": 1000.00,
  "availableBalance": 950.00,
  "holdAmount": 50.00,
  "currency": "USD",
  "asOfDate": "2025-11-18T10:30:00Z"
}
```

## Transactions

### Transfer

Transfer funds between two accounts.

**Endpoint:** `POST /api/transactions/transfer`

**Request Body:**
```json
{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "destinationAccountId": "33333333-3333-3333-3333-333333333333",
  "amount": 100.00,
  "currency": "USD",
  "description": "Payment for services",
  "referenceId": "INV-12345"
}
```

**Response:** `201 Created`
```json
{
  "transactionId": "77777777-7777-7777-7777-777777777777",
  "type": "TRANSFER",
  "status": "COMPLETED",
  "amount": 100.00,
  "currency": "USD",
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "destinationAccountId": "33333333-3333-3333-3333-333333333333",
  "createdAt": "2025-11-18T10:30:00Z"
}
```

### Deposit

Add funds to an account.

**Endpoint:** `POST /api/transactions/deposit`

**Request Body:**
```json
{
  "destinationAccountId": "11111111-1111-1111-1111-111111111111",
  "amount": 500.00,
  "currency": "USD",
  "description": "Account top-up",
  "referenceId": "DEP-67890"
}
```

**Response:** `201 Created`
```json
{
  "transactionId": "88888888-8888-8888-8888-888888888888",
  "type": "DEPOSIT",
  "status": "COMPLETED",
  "amount": 500.00,
  "currency": "USD",
  "sourceAccountId": null,
  "destinationAccountId": "11111111-1111-1111-1111-111111111111",
  "createdAt": "2025-11-18T10:30:00Z"
}
```

### Withdrawal

Remove funds from an account.

**Endpoint:** `POST /api/transactions/withdrawal`

**Request Body:**
```json
{
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "amount": 200.00,
  "currency": "USD",
  "description": "ATM withdrawal",
  "referenceId": "WDR-11111"
}
```

**Response:** `201 Created`
```json
{
  "transactionId": "99999999-9999-9999-9999-999999999999",
  "type": "WITHDRAWAL",
  "status": "COMPLETED",
  "amount": 200.00,
  "currency": "USD",
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "destinationAccountId": null,
  "createdAt": "2025-11-18T10:30:00Z"
}
```

### Get Transaction

Retrieve transaction details including ledger entries.

**Endpoint:** `GET /api/transactions/{id}`

**Response:** `200 OK`
```json
{
  "id": "77777777-7777-7777-7777-777777777777",
  "type": "TRANSFER",
  "status": "COMPLETED",
  "amount": 100.00,
  "currency": "USD",
  "sourceAccountId": "11111111-1111-1111-1111-111111111111",
  "destinationAccountId": "33333333-3333-3333-3333-333333333333",
  "description": "Payment for services",
  "referenceId": "INV-12345",
  "createdAt": "2025-11-18T10:30:00Z",
  "completedAt": "2025-11-18T10:30:01Z",
  "ledgerEntries": [
    {
      "id": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
      "accountId": "11111111-1111-1111-1111-111111111111",
      "entryType": "DEBIT",
      "amount": 100.00,
      "currency": "USD",
      "balanceAfter": 900.00,
      "createdAt": "2025-11-18T10:30:01Z"
    },
    {
      "id": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
      "accountId": "33333333-3333-3333-3333-333333333333",
      "entryType": "CREDIT",
      "amount": 100.00,
      "currency": "USD",
      "balanceAfter": 600.00,
      "createdAt": "2025-11-18T10:30:01Z"
    }
  ]
}
```

### Get Transaction History

Retrieve transaction history for an account.

**Endpoint:** `GET /api/transactions?accountId={id}&pageNumber=1&pageSize=50`

**Query Parameters:**
- `accountId` (required) - Account UUID
- `pageNumber` (optional) - Page number, default: 1
- `pageSize` (optional) - Items per page, default: 50, max: 100

**Response:** `200 OK`
```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "pageNumber": 1,
  "pageSize": 50,
  "totalCount": 3,
  "transactions": [
    {
      "id": "77777777-7777-7777-7777-777777777777",
      "type": "TRANSFER",
      "status": "COMPLETED",
      "amount": 100.00,
      "currency": "USD",
      "direction": "DEBIT",
      "createdAt": "2025-11-18T10:30:00Z"
    },
    {
      "id": "88888888-8888-8888-8888-888888888888",
      "type": "DEPOSIT",
      "status": "COMPLETED",
      "amount": 500.00,
      "currency": "USD",
      "direction": "CREDIT",
      "createdAt": "2025-11-18T09:15:00Z"
    }
  ]
}
```

## Error Handling

### Error Response Format

All errors return a consistent format:

```json
{
  "error": "Error message describing what went wrong"
}
```

### HTTP Status Codes

- `200 OK` - Request succeeded
- `201 Created` - Resource created successfully
- `400 Bad Request` - Invalid request data
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

### Common Error Scenarios

**Insufficient Balance:**
```json
{
  "error": "Transfer failed: Insufficient available balance. Available: 50.00, Required: 100.00"
}
```

**Account Not Found:**
```json
{
  "error": "Account not found"
}
```

**Currency Mismatch:**
```json
{
  "error": "Currency mismatch"
}
```

**Duplicate Account:**
```json
{
  "error": "Account already exists for this user"
}
```

## Rate Limiting

Not currently implemented. Recommended limits for production:
- 100 requests per minute per IP
- 1000 requests per hour per API key
- Burst allowance: 20 requests

## Health Check

**Endpoint:** `GET /health`

**Response:** `200 OK`
```json
{
  "status": "Healthy",
  "checks": {
    "postgres": "Healthy",
    "redis": "Healthy"
  }
}
```

## Prometheus Metrics

**Endpoint:** `GET /metrics`

Exposes metrics in Prometheus format for monitoring.
