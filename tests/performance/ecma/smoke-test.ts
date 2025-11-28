/*
 * This is the initial smoke test for the StorIA-Lite API.
 * It targets a simple, high-availability endpoint to ensure the system
 * is responsive and meets basic performance criteria under a light load.
 *
 * Test Target: GET /api/system/version
 *
 * To run this test locally:
 * 1. Ensure the performance environment is running:
 *    docker-compose -f docker/docker-compose.perf.yml up -d --build
 * 2. Execute the k6 runner:
 *    docker-compose -f docker/docker-compose.perf.yml run --rm k6-runner run /scripts/smoke-test.ts
 */
import http from 'k6/http';
import { check, sleep } from 'k6';

// Test options
export const options = {
  // Define the load profile
  vus: 5, // 5 virtual users
  duration: '20s', // for 20 seconds

  // Define the Service Level Objectives (SLOs) as thresholds
  thresholds: {
    // 95% of requests should complete below 200ms
    http_req_duration: ['p(95)<200'],
    // Error rate should be less than 1%
    http_req_failed: ['rate<0.01'],
  },
};

// Default function (the test scenario)
export default function () {
  // Define the target URL within the Docker network
  const url = 'http://storia-api-perf:8080/api/system/version';

  // Send a GET request
  const res = http.get(url);

  // Check if the response was successful (status code 200)
  check(res, {
    'status is 200': (r) => r.status === 200,
  });

  // Add a short pause between iterations to simulate realistic user behavior
  sleep(1);
}
