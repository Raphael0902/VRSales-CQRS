# ABAC Authorization Policies

This directory contains the authorization policies for the platform's Attribute-Based Access Control (ABAC) system.

## Policy Language

The policies are written in **Rego**, the policy language used by the **Open Policy Agent (OPA)**. Rego is a declarative language designed specifically for expressing policies over complex hierarchical data structures.

## `main.rego`

The `main.rego` file contains the core set of authorization rules. These rules are evaluated by the `IPolicyDecisionPoint` service to make fine-grained access control decisions. The policies define the `allow` and `deny` rules based on attributes of the user (`principal`), the resource being accessed, the action being performed, and the broader context of the request.

Key policies enforced here include:

-   **Data Residency**: Denying access if the user's home region does not match the region where the data is stored.
-   **Role-Based Access**: Granting permissions based on the user's roles and the required permissions for an action.
-   **Data Classification**: Controlling access to cryptographic keys and encrypted data based on its `classification` property.

## Evaluation

The `IPolicyDecisionPoint.EvaluateAsync` method takes a structured input object containing the principal, action, resource, and context. It passes this input to the Rego engine, which evaluates the policies in this directory and returns a decision. The application code then enforces this decision.