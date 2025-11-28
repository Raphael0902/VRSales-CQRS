# StorIA-Lite Project Roadmap

This document outlines the high-level goals and planned features for StorIA-Lite. Our vision is to evolve from a specialized application into a comprehensive, open-source ERP solution.

## Guiding Principles

-   **Modularity:** New functionality will be developed in self-contained modules (Plugins).
-   **Extensibility:** The core system will provide a robust framework for developers to build upon.
-   **Database Agnostic:** Continue to build out support for multiple database providers.
-   **Community-Driven:** Encourage community contributions for new features and modules.

## Phase 1: Core Platform Stabilization (Current)

-   [x] Establish Clean Architecture foundation.
-   [x] Implement CQRS and Event Sourcing patterns.
-   [x] Develop a robust Plugin architecture.
-   [x] Implement core User Management and Authentication.
-   [x] Initial Sales module (Quotes, Sales Orders).
-   [ ] Enhance CI/CD pipelines for automated testing and deployment.
-   [ ] Finalize the initial version of the Go-based CLI.
-   [ ] Improve developer documentation and contribution guides.

## Phase 2: Financial Module Expansion

-   [ ] **Accounts Payable/Receivable:** Manage bills and invoices.
-   [ ] **General Ledger:** Complete accounting journal and financial reporting.
-   [ ] **Bank Reconciliation:** Tools to reconcile bank statements with system records.
-   [ ] **Multi-Currency Support:** Handle transactions in different currencies.

## Phase 3: CRM and Sales Enhancement

-   [ ] **Customer Management:** A dedicated module for tracking leads, contacts, and customer interactions.
-   [ ] **Sales Pipeline:** Visualize and manage the sales process from lead to close.
-   [ ] **Advanced Quoting:** More complex product configurations and pricing rules.
-   [ ] **Commission Tracking:** Calculate and manage sales commissions.

## Phase 4: Purchasing and Inventory

-   [ ] **Purchase Orders:** Create and manage orders with suppliers.
-   [ ] **Inventory Management:** Track stock levels, manage warehouses, and handle stock movements.
-   [ ] **Supplier Management:** A directory of suppliers and their associated information.
-   [ ] **Landed Cost Tracking:** Accurately calculate the total cost of imported goods.

## Phase 5: Human Resources (HR) Module

-   [ ] **Employee Management:** Central repository for employee information.
-   [ ] **Payroll:** Basic payroll processing capabilities.
-   [ ] **Leave Management:** Track employee vacation and sick leave.

## Long-Term Vision

-   **Manufacturing Module:** Bills of materials, work orders, and production planning.
-   **Project Management Module:** Track tasks, timelines, and resources for internal or customer projects.
-   **Advanced Analytics:** A dedicated analytics and business intelligence interface.
-   **Marketplace:** A community-driven marketplace for third-party plugins and extensions.

This roadmap is a living document and will evolve based on community feedback and project priorities. Your contributions and suggestions are welcome!
Email: phgarcia2008@icloud.com