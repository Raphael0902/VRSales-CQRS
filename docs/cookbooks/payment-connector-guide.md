# Cookbook: Building a Payment Connector Plugin

This guide provides a step-by-step recipe for building a script-based plugin that connects StorIA to an external payment gateway. We will use JavaScript for this example.

The goal is to create a plugin that listens for an `InvoicePaidEvent`, communicates with a payment provider's API, and then dispatches a new command back to StorIA to record the transaction details.

### 1. The `plugin.json` Manifest

Every plugin starts with a manifest. This file defines what your plugin does and what permissions it needs to do it.

Create a `plugin.json` file in the root of your plugin's directory:

```json
{
  "manifestVersion": 1,
  "id": "storia-payment-gateway-connector",
  "version": "1.0.0",
  "type": "Script",
  "engine": "JavaScript",
  "main": "dist/main.js",

  "hooks": {
    "events": [ "InvoicePaidEvent" ],
    "commands": []
  },

  "permissions": {
    "commands": [ "RegisterPaymentAttemptCommand" ],
    "queries": [ "GetCustomerQuery" ],
    "egress": [
      "https://api.mypaymentgateway.com"
    ]
  }
}
```

**Explanation:**
- **`hooks.events`**: We are telling StorIA to execute our script whenever an `InvoicePaidEvent` occurs.
- **`permissions.commands`**: Our script is granted permission to dispatch the `RegisterPaymentAttemptCommand`.
- **`permissions.queries`**: Our script can execute `GetCustomerQuery` to get more details about the customer.
- **`permissions.egress`**: Our script is only allowed to make outbound HTTP requests to `api.mypaymentgateway.com`.

### 2. The Main Script (`dist/main.js`)

This is the entry point for your plugin's logic. The `handle` function will be executed by StorIA.

```javascript
// The 'storia' and 'context' objects are injected by the runtime.
// 'context' contains the event payload.

async function handle(context) {
    storia.info(`Processing InvoicePaidEvent for invoice: ${context.aggregateId}`);

    try {
        // 1. Get additional customer details using the secure SDK
        const customer = await storia.queryBus.execute('GetCustomerQuery', { id: context.customerId });
        storia.info(`Customer found: ${customer.name}`);

        // 2. Prepare payload and call the external payment gateway
        const payload = {
            amount: context.amount,
            currency: context.currency,
            customer_details: {
                name: customer.name,
                tax_id: customer.taxId
            }
        };

        const response = await storia.httpClient.post('https://api.mypaymentgateway.com/charges', JSON.stringify(payload));
        const paymentResult = JSON.parse(response);

        // 3. Dispatch a command back to StorIA with the result
        await storia.commandBus.dispatch('RegisterPaymentAttemptCommand', {
            invoiceId: context.aggregateId,
            success: true,
            transactionId: paymentResult.id,
            gatewayResponse: response
        });

        storia.info(`Successfully processed payment for invoice: ${context.aggregateId}`);

    } catch (error) {
        storia.info(`Failed to process payment for invoice ${context.aggregateId}: ${error.message}`);

        await storia.commandBus.dispatch('RegisterPaymentAttemptCommand', {
            invoiceId: context.aggregateId,
            success: false,
            gatewayResponse: error.message
        });
    }

    // This script doesn't modify the original event, so we don't return anything.
}
```

### 3. Signing Your Plugin Manifest

Before packaging, you must sign your `plugin.json` manifest. This is a security measure to ensure the integrity and authenticity of the plugin.

Use the `sign-plugin.js` script from the core StorIA repository:

```bash
# Set the secret key provided by the StorIA Marketplace administrator
export PLUGIN_SIGNING_KEY="your-super-secret-key-here"

# Run the signing script against your manifest
node /path/to/storia-lite/scripts/sign-plugin.js /path/to/your/plugin.json
```

This will generate a `plugin.sig` file in the same directory as your manifest.

### 4. Packaging Your Plugin

To install the plugin, create a zip archive containing your `plugin.json`, the generated `plugin.sig`, and the `dist/main.js` file. The zip file should be named after your plugin's ID: `storia-payment-gateway-connector.zip`.

You can now upload and activate this plugin through the StorIA API.
