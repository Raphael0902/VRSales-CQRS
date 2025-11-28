
# VERSIONING.md  
Official Versioning Specification for **Storia-API**

---

## Version Format

Storia-API uses the following semantic and pre-release structure:

```

MAJOR.MINOR.PATCH[-PRE]

```

Examples:

```

1.2.405
1.3.0-rc1
2.0.0-alpha3

```

---

## 1. Version Components

### **MAJOR**
Increment when introducing breaking changes or architectural shifts that require client adaptation.  
Examples of MAJOR changes:
- Incompatible API contract updates (removed/renamed endpoints, breaking payload variations).
- Architectural rewrites or redesigns.
- Feature overhauls that break backward compatibility.

---

### **MINOR**
Increment when adding new features that are fully backward-compatible.  
Examples:
- New endpoints.
- Optional flow extensions.
- Backward-compatible payload enrichment.
- Internal improvements that do not change the contract.

---

### **PATCH**
Increment when applying small, safe modifications that do not affect the public API.  
Examples:
- Bug fixes.
- Performance optimizations.
- Non-breaking refactors.
- Validation adjustments.
- Edge-case corrections.

---

## 2. Pre-Release Identifiers

Pre-release versions are used for development, testing, and release preparation:

```

MAJOR.MINOR.PATCH-PRE

```

### **alpha**
Early and unstable. Introduces experimental or incomplete features.

Example:  
`1.3.0-alpha2`

### **beta**
Feature-complete but still under testing. Can contain known issues.

Example:  
`1.3.0-beta1`

### **rc** (Release Candidate)
Stabilization phase. No feature additions. Only critical fixes.

Example:  
`1.3.0-rc3`

### **Final Release**
Pre-release suffix removed:

```

1.3.0

```

---

## 3. Release Promotion Workflow

```

MAJOR.MINOR.PATCH-alphaN
→ -betaN
→ -rcN
→ MAJOR.MINOR.PATCH (stable)

```

Rules:
- Features are introduced only in alpha/beta.
- RC versions are feature-frozen.
- Only bug fixes may occur between RC iterations.

---

## 4. Example Release Cycle (Storia-API)

Current stable version: `1.2.405`

- Authentication bug fix → `1.2.406`
- New endpoint `/finance/forecast` → `1.3.0`
- Inventory subsystem redesign → `2.0.0-alpha1`
- Stabilization → `2.0.0-beta1`
- Feature freeze → `2.0.0-rc1`
- Production-ready → `2.0.0`

---

## 5. Operational Rules

1. PATCH increments are strictly sequential.  
2. Any breaking change requires a MAJOR increment.  
3. MINOR versions must remain backward-compatible.  
4. RC versions must not introduce new features.  
5. Pre-release versions do not replace existing stable releases.  
6. Every release must be tagged in Git using the format:

```

vMAJOR.MINOR.PATCH[-PRE]

```

Example:  
`v1.3.0-rc1`

---

## 6. Optional Branching Model (Recommended)

```

main        → always stable releases
develop     → integration branch for upcoming MINOR and PATCH
release/*   → temporary branches for RC stabilization
hotfix/*    → urgent fixes applied directly on main

```

---

