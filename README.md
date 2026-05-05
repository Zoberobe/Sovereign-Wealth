# SovereignWealth 🏛️

A robust, domain-driven financial planning dashboard designed for tracking long-term capital allocation, managing international financial goals, and monitoring real-time exchange rates. 

Built as a proof of concept for modern architectural patterns, this application separates complex business rules from the presentation layer, ensuring high maintainability and scalability.

## 🎯 System Overview

SovereignWealth allows users to forge long-term financial directives (e.g., funding an international Master's degree, building an emergency transition fund) and track their progress through consistent capital injections. It features real-time currency conversion to project the global purchasing power of the accumulated capital.

## 🏗️ Architecture & Patterns

This project was strictly designed following enterprise-level engineering standards:

*   **Domain-Driven Design (DDD):** The core business logic is isolated at the center of the application. Financial calculations and rules are encapsulated within rich Domain Entities and Value Objects (e.g., the `Money` object).
*   **CQRS (Command and Query Responsibility Segregation):** Implemented via **MediatR**. State-mutating operations (Commands) are strictly separated from data-retrieval operations (Queries), creating a predictable and scalable data flow.
*   **Clean Architecture:** Strict dependency rules. The UI depends on the Application layer, which orchestrates the Domain. Infrastructure (database access) is kept at the outermost edge.
*   **Domain Events:** The core entities emit events upon reaching specific states (e.g., `MilestoneAchievedEvent`), allowing decoupled side-effects across the system.

## 💻 Tech Stack

**Backend (Core API)**
*   C# / .NET
*   Entity Framework Core (SQLite for local development)
*   MediatR (CQRS Implementation)
*   JWT Authentication

**Frontend (Client Presentation)**
*   React + TypeScript
*   Tailwind CSS (For a clean, tactical UI)
*   Axios (HTTP Client)

**Integrations**
*   AwesomeAPI (Real-time CAD/BRL currency conversion data)

## 🚀 Getting Started

### Prerequisites
*   [.NET SDK](https://dotnet.microsoft.com/download)
*   [Node.js](https://nodejs.org/)

### Running the Backend (API)
1. Navigate to the backend directory:
   ```bash
   cd SovereignWealth.API

dotnet restore
dotnet run

*The API will typically run on `https://localhost:7xxx` or `http://localhost:5xxx`.*

### Running the Frontend (React)
1. Navigate to the frontend directory:
   ```bash
   cd SovereignWealth.Web

npm install

*The frontend will typically run on `http://localhost:5173`.*

## 📂 Project Structure

*   **SovereignWealth.Web:** The React frontend.
*   **SovereignWealth.API:** The .NET backend and domain logic.

👤 Author

Alex Augusto

Software Developer specializing in C#, .NET, and React.