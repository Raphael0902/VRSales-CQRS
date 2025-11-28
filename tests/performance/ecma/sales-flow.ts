/*
 * This script simulates a realistic, end-to-end sales workflow.
 * It is designed to test the performance of a complex business transaction
 * involving multiple API endpoints and services.
 *
 * Workflow:
 * 1. Authenticate as a user to obtain a JWT.
 * 2. Create a new sales Quote.
 * 3. Mark the Quote as "accepted".
 * 4. Create a Sales Order from the accepted Quote.
 * 5. Bill the Sales Order, which implicitly creates an Invoice.
 *
 * This test is stateful and requires the environment to be clean on each run.
 */
import http from 'k6/http';
import { check, sleep, group } from 'k6';
import { SharedArray } from 'k6/data';

// --- Test Configuration ---
export const options = {
  // A single virtual user will execute the flow sequentially.
  // This is a workflow test, not a load test. For load, you would increase VUs.
  vus: 1,
  iterations: 1,

  // Define performance thresholds for the entire workflow.
  thresholds: {
    'group_duration{group:::01. Authenticate}': ['p(95)<400'], // Login should be fast
    'group_duration{group:::02. Create Quote}': ['p(95)<300'],
    'group_duration{group:::03. Accept Quote}': ['p(95)<250'],
    'group_duration{group:::04. Create Sales Order}': ['p(95)<500'], // More complex, more time
    'group_duration{group:::05. Bill Sales Order}': ['p(95)<600'], // Involves eventing
    'http_req_failed': ['rate<0.01'], // Global error rate should be near zero
  },
};

// --- Test Data ---
// In a real-world scenario, this data would be seeded or come from a dynamic source.
const API_BASE_URL = 'http://storia-api-perf:8080';
const USER_EMAIL = 'admin@storia.com';
const USER_PASSWORD = 'Password123!'; // Default password from seeding
const TENANT_ID = 'c2e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a'; // Placeholder
const CUSTOMER_ID = 'a1e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a'; // Placeholder
const ITEM_ID = 'b1e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a'; // Placeholder

const shippingAddress = {
  street: '123 Main St',
  city: 'Anytown',
  state: 'CA',
  postalCode: '12345',
  country: 'USA',
};

// --- Test Scenario ---
export default function () {
  let authToken = '';
  let quoteId = '';
  let salesOrderId = '';

  group('01. Authenticate', function () {
    const payload = JSON.stringify({ email: USER_EMAIL, password: USER_PASSWORD });
    const params = { headers: { 'Content-Type': 'application/json' } };
    const res = http.post(`${API_BASE_URL}/api/auth/login`, payload, params);

    check(res, {
      'login status is 200': (r) => r.status === 200,
      'auth token is present': (r) => r.json('accessToken') !== null,
    });
    authToken = res.json('accessToken');
  });

  sleep(1);

  group('02. Create Quote', function () {
    const url = `${API_BASE_URL}/api/sales/quotes`;
    const payload = JSON.stringify({
      tenantId: TENANT_ID,
      customerId: CUSTOMER_ID,
      validUntil: new Date(new Date().getTime() + 7 * 24 * 60 * 60 * 1000).toISOString(),
      lineItems: [{
        itemId: ITEM_ID,
        description: 'Test Item',
        quantity: 2,
        unitPrice: 50.0,
      }],
    });
    const params = { headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${authToken}` } };
    const res = http.post(url, payload, params);

    check(res, {
      'create quote status is 201': (r) => r.status === 201,
      'quote ID is returned': (r) => typeof r.json() === 'string',
    });
    quoteId = res.json();
  });

  sleep(1);

  group('03. Accept Quote', function () {
    const url = `${API_BASE_URL}/api/sales/quotes/${quoteId}/accept`;
    const params = { headers: { 'Authorization': `Bearer ${authToken}` } };
    const res = http.put(url, null, params);

    check(res, {
      'accept quote status is 204': (r) => r.status === 204,
    });
  });

  sleep(1);

  group('04. Create Sales Order', function () {
    const url = `${API_BASE_URL}/api/sales/orders/from-quote/${quoteId}`;
    const payload = JSON.stringify({
      tenantId: TENANT_ID,
      shippingAddress: shippingAddress,
      billingAddress: shippingAddress,
    });
    const params = { headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${authToken}` } };
    const res = http.post(url, payload, params);

    check(res, {
      'create sales order status is 201': (r) => r.status === 201,
      'sales order ID is returned': (r) => typeof r.json() === 'string',
    });
    salesOrderId = res.json();
  });

  sleep(1);

  group('05. Bill Sales Order', function () {
    const url = `${API_BASE_URL}/api/sales/orders/${salesOrderId}/bill`;
    const params = { headers: { 'Authorization': `Bearer ${authToken}` } };
    const res = http.post(url, null, params);

    check(res, {
      'bill sales order status is 204': (r) => r.status === 204,
    });
  });
}
