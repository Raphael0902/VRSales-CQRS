# **Contributing to Storia API**

First and foremost, thank you for considering contributing to **Storia**. We are building a giant, robust, and real-world application engineered to solve complex problems. Because of this, we maintain high standards for code quality, architecture fidelity, and testing.

We value every contribution, from small fixes to major architectural components. However, to maintain the stability of such a large ecosystem, we require all contributors to align with our engineering philosophy.

## **1\. First Principles: Understanding the Architecture**

**Storia is NOT a CRUD.**

If you are approaching this project with a traditional CRUD mindset, please take a moment to study our architecture. Storia is based entirely on a **Full-CQRS (Command Query Responsibility Segregation)** and **Event Sourcing** model.

Before writing a single line of code, we strongly recommend you:

1. **Read the Documentation:** Check the docs/ folder (specifically ARCHITECTURE.md and GOVERNANCE.md if available) to understand the thought process behind the project.  
2. **Study the Code:** Look at src/Application/Commands and src/Domain/Events. Understand how an intention (Command) translates into a fact (Event) and how that fact creates a state (Projection).  
3. **Understand the Stack:** We use diverse technologies, but they are orchestrated specifically.

## **2\. Infrastructure & External Services**

Storia is technologically rich, but we strictly adhere to a **"Use as you prefer"** philosophy. We aim to be modular and flexible, allowing the application to run in diverse environments ranging from a local developer machine to a massive Kubernetes cluster.

### **Services & Modularity (Zeebe, Kafka, Redis, etc.)**

We integrate with powerful external services like **Zeebe** (for BPMN orchestration) and distributed message brokers. However, strictly implementing these services creates dependencies that increase infrastructure costs, maintenance overhead, and operational complexity.

* **Configuration via TOML:** All services must be configurable via human-readable **TOML** files.  
* **Optionality:** When contributing a feature that relies on an external service (e.g., a workflow engine), ensure the application can gracefully degrade or function without it if configured to do so.  
* **Cost vs. Value:** Remember that every external service implies a higher "price" (resource usage and maintenance). Only introduce new heavy dependencies if the engineering value drastically outweighs the implementation cost. Not all users of the story backend will use some services.

### **Docker & Kubernetes**

* **Docker:** We use Docker extensively for development and integration testing. Ensure your contributions include updated Dockerfile or docker-compose configurations if you are modifying infrastructure requirements.  
* **Kubernetes:** While we provide K8s manifests for production-grade deployments, contributors are not expected to be K8s experts. However, code should be "cloud-native" friendly (stateless API nodes, configuration via Environment Variables/files, proper logging).

### **Database Agnosticism**

**We do not enforce a specific database engine.** Storia is designed to run on SQL Server, PostgreSQL, Oracle, MongoDB, and potentially others.

* **Abstractions:** Never write database-specific logic inside the Application or Domain layers. Use the Repository Pattern and our abstraction layers.  
* **Migrations:** If you modify an Entity, you must provide the necessary logic/scripts for supported providers, or at least ensure the abstraction allows for easy implementation of those migrations.

## **3\. Source Code & Language Guidelines**

We follow a conservative model regarding the core API source code to ensure maintainability and performance.

### **The API Core (src/API, src/Core, src/Infrastructure)**

* **C\# is King:** The API source code must be strictly written in **C\#**.  
* **No Bindings/Exports:** Native bindings or exports that compromise the purity of the .NET ecosystem are strictly forbidden.  
* **Exceptions (Strictly Controlled):**  
  * **F\# & Go:** Accepted only for specific micro-services, high-performance gRPC components, or auxiliary clients. These are rare and must be intrinsic to the solution.  
  * **BPMN:** Used for workflow and machine learning configurations.  
* **Experimental Builds:** You may find TypeScript/JS in the source code (e.g., src/wasm), but these are for experimental WebAssembly/NodeJS builds of the API. Do not use JS for core logic.

### **Client Tools (Client/)**

* **Go (Golang):** We prefer Go for client-side tools (CLI, Setup wizards). We value Go for its syntax similarity to C\# and its ability to generate lightweight, dependency-free binaries.  
  * **Setupper:** Written using the **Wails** framework (Go \+ Web Frontend).  
  * **CLI:** Written in Go.

### **Web & Examples**

* **TypeScript Only:** We do not use raw Javascript. Storia has a steep learning curve, and we rely on the type safety of TypeScript to maintain familiarity across C\# and Go developers.  
* **No Frontend in Core:** This repository focuses on the Backend and Client Tools. We provide examples, but specific Front-end applications are maintained in separate repositories.

## **4\. Project Structure & Namespaces**

A clear namespace strategy is vital for a project of this size. We follow a strict convention that mirrors the folder structure.

### **General Rules**

* **Namespace Matching:** The namespace must strictly match the directory path.  
  * *Correct:* namespace Storia.Infrastructure.Persistence.PostgreSql.Repositories  
  * *Incorrect:* namespace Storia.Repositories (inside a Postgres folder)  
* **Project Isolation:**  
  * Domain: Pure C\#. No external dependencies. Contains Entities, Value Objects, and Events.  
  * Application: Contains Use Cases (CQRS Handlers), Interfaces, and DTOs. Depends only on Domain.  
  * Infrastructure: External concerns (Database, File System, Bus). Implements interfaces defined in Application.  
  * API: The entry point (Controllers/Workers).

### **Adding New Infrastructure Projects**

If you are adding support for a new technology (e.g., a new Database provider), follow this standard:

1. **Folder:** src/Infrastructure.\<YourProjectName\>/  
2. **Project File:** src/Infrastructure.\<YourProjectName\>/Infrastructure.\<YourProjectName\>.csproj  
3. **Tests:** tests/Infrastructure.\<YourProjectName\>.Tests/  
4. **Documentation:** You **must** create a README.md inside your new project folder detailing its vision, configuration, and usage.

## **5\. Coding Standards**

### **Clean & Practical Code**

* **Clarity over Cleverness:** Write code that is easy to understand. We prefer verbose and clear code over "clever" one-liners that are hard to debug.  
* **Comments:** Use comments to explain *why* you did something, not *what* the code does. The code should tell us what it does.  
  * *Bad:* // Increments i by 1  
  * *Good:* // We increment here to offset the array index because the legacy parser is 1-based.  
* **Documentation:** Public APIs and complex algorithms must be documented using XML comments (/// \<summary\>).

### **Testing**

**Untested code is broken code.**

* **Mandatory Tests:** New features must come with unit tests.  
* **Location:** Tests strictly follow the tests/ folder structure mirroring the src/ folder.  
* **Responsibility:** You are responsible for ensuring your code works. The Maintainer team handles integration with the Client CLI, but the core logic must be verified by you.

## **6\. Workflow & Pull Requests**

1. **Branching:** Create a feature branch from develop. Do not push directly to main.  
2. **Commits:** Use clear, descriptive commit messages.  
3. **Copyright:** Your code is your copyright, but by contributing, you license it under the project's license.  
4. **Headers:** Ensure all new files include the standard license header.  
5. **License:** We use **Apache-2.0**. We cannot accept code comprising licenses incompatible with Apache-2.0 (e.g., GPL) or proprietary code.

## **7\. Attitude & Collaboration**

Storia is a giant project, and no single person knows everything about it.

* **Be Humble:** Approach code reviews as a learning opportunity.  
* **Be Helpful:** If you see a gap in documentation, fix it.  
* **Be Professional:** We are solving real problems. Keep discussions focused on engineering and solutions.

**Happy Coding\!** The Storia Team
