# 📚 Storia Documentation

Welcome to the official technical documentation for **Storia**.

This repository adopts a **domain-layered documentation strategy**. To maintain clarity across such a complex distributed system (ERP), documentation is segregated by functional responsibility and technical abstraction level.

Please select the layer that corresponds to your current interaction with the system:

---

## 📂 Documentation Layers

### 🟢 [01-manual](./01-manual) · Product & Usage
**Scope:** Functional interaction with the User Interface.
**Target:** Business Owners, End-Users, Product Managers.
**Origin:** Manually maintained guides.

* **Focus:** Plug-and-play usage, "Setupper" flows, and business domain explanations.
* **Content:**
    * Installation via Setupper (No-Code).
    * Modules usage (Sales, Inventory, HRM).
    * Business Glossary (What is a Tenant? What is a Fiscal Flow?).

### 🟡 [02-operations](./02-operations) · Infrastructure & Configuration
**Scope:** Service orchestration, deployment, and external connectivity.
**Target:** SysAdmins, DevOps, Integrators.
**Origin:** Manually maintained guides & Infrastructure-as-Code comments.

* **Focus:** How to run, configure, and monitor the ecosystem.
* **Content:**
    * **Service Orchestration:** Docker Compose, Kubernetes configurations.
    * **Connectivity:** Enabling ML Services, connecting external ERPs via API.
    * **Observability:** Prometheus metrics, Grafana dashboards, and Logs.
    * **Disaster Recovery:** Backup and Restore procedures.

### 🔵 [03-architecture](./03-architecture) · Logical Architecture & Patterns
**Scope:** System design, data flow, and technological decisions.
**Target:** Software Architects, Systems Engineers, Advanced Users.
**Origin:** Architectural Decision Records (ADR) & Design Documents.

* **Focus:** Understanding the logical connections without delving into line-by-line code implementation.
* **Content:**
    * **Core Patterns:** Event Sourcing (ES) & CQRS applied explanations.
    * **Macro-Engineering:** How Services (Zeebe, ElasticSearch) interact with the Core API.
    * **Data Topology:** Read vs. Write models, Projections flow.
    * **Decision Log:** Why specific technologies were chosen.

### 🔴 [04-engineering](./04-engineering) · Software Engineering & Internals
**Scope:** Engineering & Development implementation, kestrel logic, and source code analysis.
**Target:** Contributors, Maintainers, Core Developers.
**Origin:** Software Engineering, Source code Technical Specifications, and others.

* **Focus:** The atomic unit of the application. How the code creates the logic.
* **Content:**
    * **Core (C#):** Namespaces, Middlewares, Attributes, and internal piping.
    * **Client Logic (Go/TS):** CLI internals, TUI rendering logic, Wails bindings.
    * **Communication Protocols:** gRPC contracts, binary formats, internal bus routing.
    * **Contribution Standards:** Code style, testing harness, and compilation rules.

---

## ℹ️ Documentation Sources

In Storia, we believe the code should document itself whenever possible to avoid staleness.

1.  **Code Reference:** The authoritative source for **04-engineering** is the source code itself. We utilize extensive inline documentation (`/// <summary>` in C#, comments in Go).
2.  **API Contracts:** Swagger/OpenAPI specifications are generated directly from the API Controllers.
3.  **Guides:** High-level guides (01, 02, 03) are maintained as Markdown files in this directory.

## 🤝 Contributing to Docs

Improvements to documentation are welcome.
- If you are updating **manuals or guides**, please edit the Markdown files directly in `docs/`.
- If you are updating **engineering details**, please locate the relevant class/method in `src/` and update the code comments there.

Refer to `CONTRIBUTING.md` for more details on our review process.
