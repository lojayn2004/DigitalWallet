# DigitalWallet

DigitalWallet is a .NET Web API for managing wallet users and bank accounts, sending money, and processing incoming bank transactions through provider webhooks.

## Features

- User registration and login with JWT authentication.
- Add a bank account to the authenticated user's wallet.
- Send money between registered wallet accounts.
- Receive incoming transactions through bank webhooks, with idempotency keys and background processing.
- Retrieve the authenticated user's transactions.

## Diagrams

### Incoming payment flow

The diagram shows the intended webhook processing flow. Webhook signature verification is not currently implemented.

![Incoming payment processing flow](docs/imgs/digital_wallet_receive_money.png)

### Data model

![DigitalWallet entity relationship diagram](docs/imgs/erdplus.png)

## Technology

- ASP.NET Core Web API on .NET 10
- PostgreSQL
- Entity Framework Core
- JWT bearer authentication
- MediatR and Hangfire

## Run locally

### Prerequisites

- .NET 10 SDK
- PostgreSQL



## API endpoints

Routes marked **Bearer token required** must include the JWT returned by `/auth/login`:

```http
Authorization: Bearer <token>
```

| Method | Endpoint | Authentication | Description |
| --- | --- | --- | --- |
| `POST` | `/auth/register` | Not required | Register a user. |
| `POST` | `/auth/login` | Not required | Log in and receive a JWT. |
| `POST` | `/bank-accounts` | **Bearer token required** | Add a bank account to the signed-in user's wallet. |
| `POST` | `/send` | **Bearer token required** | Send money from one of the user's accounts. |
| `GET` | `/transactions/me` | **Bearer token required** | Get the signed-in user's transactions. |
| `POST` | `/acme` | Not required (webhook) | Receive an incoming payment from the Acme bank integration. |
| `POST` | `/pay-tech` | Not required (webhook) | Receive an incoming payment from the Pay-Tech integration. |

### Request bodies

All request bodies use JSON.

**Register — `POST /auth/register`**

```json
{
  "name": "Alex Example",
  "email": "alex@example.com",
  "phoneNumber": "15551234567",
  "password": "your-password"
}
```

**Login — `POST /auth/login`**

```json
{
  "email": "alex@example.com",
  "password": "your-password"
}
```

**Add a bank account — `POST /bank-accounts`**

```json
{
  "bankId": "00000000-0000-0000-0000-000000000001",
  "initialBalanace": 100.0,
  "currency": "USD"
}
```

The API's current request property is spelled `initialBalanace`.

**Receive money — `POST /acme` or `POST /pay-tech`**

```http
X-Idempotency-key: 00000000-0000-0000-0000-000000000002
Content-Type: application/json
```

```json
{
  "accountId": "00000000-0000-0000-0000-000000000001",
  "data": "provider transaction data"
}
```

`X-Idempotency-key` must contain a GUID. The webhook routes do not require a user JWT, but provider signature verification is currently a TODO; protect these endpoints before using them with real bank integrations.

**Send money — `POST /send`**

```json
{
  "senderAccountId": "00000000-0000-0000-0000-000000000001",
  "price": 25.0,
  "currency": "USD",
  "receiver": {
    "accountId": "00000000-0000-0000-0000-000000000003",
    "beneficiaryName": "Taylor Example",
    "bankCode": "BANK"
  },
  "notes": [],
  "paymentType": 0,
  "chargeDetails": ""
}
```

## Project structure

The solution is organized into separate API, application, domain, and infrastructure projects:

- `backend/DigitalWallet/DigitalWallet.API` — HTTP controllers, request DTOs, authentication, and Swagger.
- `backend/DigitalWallet/DigitalWallet.Application` — use cases, commands, queries, and application contracts.
- `backend/DigitalWallet/DigitalWallet.Domain` — domain models and result types.
- `backend/DigitalWallet/DigitalWallet.Infrastructure` — persistence and external-service implementations.
- `backend/DigitalWallet/DigitalWallet.ApplicationTests` — application-level tests.

The application follows Clean Architecture to separate business rules from infrastructure, and uses CQRS to separate commands (writes) from queries (reads).

## Disclaimer

- This README was better formatted with AI assistance.
- some fluent assertions where done with ai
- The authentication implementation was adapted from a previous project.
