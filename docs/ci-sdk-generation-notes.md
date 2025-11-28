# CI/CD Integration Notes for Automated SDK Generation

This document outlines the required changes to the `.github/workflows/release.yml` workflow to automate the generation and publication of client SDKs as release artifacts.

### 1. New Job: `generate-sdks`

A new job named `generate-sdks` should be added to the release workflow. This job will be responsible for executing the SDK generation script.

- It should run on an `ubuntu-latest` runner.
- It needs to check out the repository's code.
- It must have Node.js installed to use `npx`.
- It will execute the `scripts/generate-sdk.sh` script.
- After generation, it should archive the entire `sdks/` directory as an artifact named `client-sdks`.

### 2. Job Dependency

The existing jobs that publish release artifacts should be made dependent on the successful completion of the `generate-sdks` job. This ensures that the SDK generation happens before the release is finalized.

### 3. Example Workflow Snippet

Below is an example of how the `generate-sdks` job could be configured in the `release.yml` file:

```yaml
jobs:
  # (Other jobs like 'build', 'test', etc.)

  generate-sdks:
    name: Generate Client SDKs
    needs: [build] # Assuming a 'build' job exists
    runs-on: ubuntu-latest
    steps:
      - name: Checkout repository
        uses: actions/checkout@v3

      - name: Setup Node.js
        uses: actions/setup-node@v3
        with:
          node-version: '20'

      - name: Generate SDKs
        run: |
          chmod +x scripts/generate-sdk.sh
          ./scripts/generate-sdk.sh

      - name: Upload SDKs as Artifact
        uses: actions/upload-artifact@v3
        with:
          name: client-sdks
          path: sdks/

  # (The 'publish-release' or equivalent job should have 'needs: [generate-sdks]')
```

### 4. Release Artifacts

After these changes, each new release on GitHub will include a `client-sdks.zip` artifact containing the generated SDKs for TypeScript, Python, and Go, ready for download and use by developers.
