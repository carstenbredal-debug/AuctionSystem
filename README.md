# Auction System PoC

Proof of concept for an on-premises auction system with 6 components, built with C# / .NET 8 / Blazor Server.

## Architecture

### Components

1. **Backend** (ASP.NET Core Web API) — Core API with auction/lot management, CRUD endpoints
2. **Auction System** — Auction lifecycle management (create → schedule → in-progress → complete), bid recording, hammer price capture
3. **Buyer Portal** (Blazor) — End customers view allocated goods and purchase history
4. **Broker Portal** (Blazor) — Brokers manage bidding, lot allocation to customers, customer relationships
5. **Seller Portal** (Blazor) — Sellers follow their lots through auctions, view results and settlement status
6. **Payment & Settlement Module** — Invoice generation, payment tracking, seller settlements, Business Central integration ready

### Domain Model

- **Seller** consigns goods → lots are created
- **Backend** creates and manages auctions with lots
- On-prem **auction** happens — **brokers** bid and buy lots
- **Broker** decides which end **customer (buyer)** gets the goods (allocation)
- **Settlement** handles payouts to sellers (minus commission and fees)
- **Invoices** are generated for brokers for won lots

### Tech Stack

- **Backend:** C# / .NET 8 / ASP.NET Core Web API
- **Frontend:** Blazor Server (interactive SSR)
- **Database:** SQLite (PoC) — ready to swap to SQL Server
- **ORM:** Entity Framework Core 8
- **UI:** Bootstrap 5

## Project Structure

```
AuctionSystem/
├── AuctionSystem.sln
├── src/
│   ├── AuctionSystem.Domain/      # Shared domain models, EF DbContext, services
│   │   ├── Entities/              # Auction, Lot, Seller, Broker, Buyer, Bid, etc.
│   │   ├── Enums/                 # Status enums
│   │   ├── Data/                  # EF Core DbContext
│   │   └── Services/              # Business logic services
│   ├── AuctionSystem.Api/         # REST API (standalone)
│   │   └── Controllers/           # API controllers
│   └── AuctionSystem.Web/         # Blazor Server app (all portals)
│       └── Components/Pages/
│           ├── Auction/           # Auction management
│           ├── Broker/            # Broker portal (bidding, allocation, customers)
│           ├── Buyer/             # Buyer portal (purchases)
│           ├── Seller/            # Seller portal (lots, settlements)
│           └── Settlement/        # Payment & settlement
```

## Getting Started

### Prerequisites
- .NET 8 SDK

### Run the Blazor Web App (recommended)
```bash
cd src/AuctionSystem.Web
dotnet run
```
Navigate to `https://localhost:5001` (or the port shown in console).

### Run the API
```bash
cd src/AuctionSystem.Api
dotnet run
```
Swagger UI available at `https://localhost:5000/swagger`.

### Seed Data
The app auto-seeds with sample data on first run:
- 3 Sellers (Nordic Fur Farm, Baltic Pelts, Finnish Quality Skins)
- 3 Brokers (European Fur Trading, Asian Markets Group, Milano Luxury Furs)
- 5 Buyers across the brokers
- 1 Scheduled auction with 5 lots

## Business Central Integration

The Payment & Settlement module is designed to integrate with Microsoft Dynamics 365 Business Central:
- Broker invoices can sync to BC as Sales Invoices
- Seller settlements can sync as BC Purchase Invoices/Payments
- Customer/Vendor master data sync ready via `BcCustomerId` fields

Configuration via environment variables:
- `BC_TENANT_ID` — Azure AD Tenant
- `BC_CLIENT_ID` — App Registration Client ID
- `BC_CLIENT_SECRET` — App Registration Client Secret
- `BC_ENVIRONMENT` — BC environment name
