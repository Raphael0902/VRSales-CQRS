#
# Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
# Original File Author: Pedro Henrique (phkaiser13)
#
# License:
#   Licensed under the Apache License, Version 2.0 (the "License");
#   you may not use this file except in compliance with the License.
#   You may obtain a copy of the License at:
#       http://www.apache.org/licenses/LICENSE-2.0
#   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
#   OF ANY KIND, either express or implied. See the License for the specific language
#   governing permissions and limitations under the License.
#
# Distribution & Contribution:
#   This project is open-source and contributions are welcome. Please visit
#   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
#
# SPDX-License-Identifier: Apache-2.0
#
package storia.authz

# By default, deny all requests.
# The 'allow' rule will only be true if one of the subsequent 'allow' rules with a body evaluates to true.
default allow = false

# --- Primary ABAC Rule ---
# Allow if the principal (user) has the required permission AND data residency rules are met.
allow {
    # Check if the required permission exists in the set of the principal's permissions.
    input.principal.permissions[_] == input.permission.required
    regions_match(input.principal, input.resource)
}

# --- Special Role-Based Overrides ---

# Allow users with the 'Auditor' role to read audit trails, respecting data residency.
allow {
    input.permission.required == "audit:read"
    input.principal.roles[_] == "Auditor"
    regions_match(input.principal, input.resource)
}

# --- Policy Management Permissions ---
# These rules grant full control over the policy lifecycle to users with the appropriate permissions.

# Allow creation of new policies
allow {
    input.permission.required == "policies:create"
    input.principal.permissions[_] == "policies:create"
}

# Allow reading/listing policies
allow {
    input.permission.required == "policies:read"
    input.principal.permissions[_] == "policies:read"
}

# Allow updating existing policies
allow {
    input.permission.required == "policies:update"
    input.principal.permissions[_] == "policies:update"
}

# Allow deleting policies
allow {
    input.permission.required == "policies:delete"
    input.principal.permissions[_] == "policies:delete"
}

# --- Key Management Service (KMS) Permissions ---

# Rule: Allow users with the 'DataSteward' role to perform any KMS operation on DP-Level-3 data.
allow {
    input.action == "kms:encrypt"
    input.resource.classification == "DP-Level-3"
    input.principal.roles[_] == "DataSteward"
    regions_match(input.principal, input.resource)
}

allow {
    input.action == "kms:decrypt"
    input.resource.classification == "DP-Level-3"
    input.principal.roles[_] == "DataSteward"
    regions_match(input.principal, input.resource)
}

# Rule: Allow users with the 'Finance' role to encrypt/decrypt data classified as 'Financial'.
allow {
    input.action == "kms:encrypt"
    input.resource.classification == "Financial"
    input.principal.roles[_] == "Finance"
    regions_match(input.principal, input.resource)
}

allow {
    input.action == "kms:decrypt"
    input.resource.classification == "Financial"
    input.principal.roles[_] == "Finance"
    regions_match(input.principal, input.resource)
}

# Rule: By default, allow any authenticated user to perform crypto on data with no classification.
allow {
    input.action == "kms:encrypt"
    input.resource.classification == "Unclassified"
    is_authenticated(input.principal)
}

allow {
    input.action == "kms:decrypt"
    input.resource.classification == "Unclassified"
    is_authenticated(input.principal)
}

# Helper function to check if a user is authenticated.
is_authenticated(principal) {
    principal.userId != "00000000-0000-0000-0000-000000000000"
}

# Helper function to check if a field is defined on an object.
is_defined(obj, field) {
    _ = obj[field]
}

# --- Data Residency Helper Function ---
# Returns true if:
# 1. The resource does not have a HomeRegion (i.e., it's a global resource).
# 2. The principal's HomeRegion matches the resource's HomeRegion.
regions_match(principal, resource) {
    not is_defined(resource, "HomeRegion")
}
regions_match(principal, resource) {
    is_defined(principal, "HomeRegion")
    is_defined(resource, "HomeRegion")
    principal.HomeRegion == resource.HomeRegion
}
