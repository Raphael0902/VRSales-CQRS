// sales_workflow.dart
//
// Simula um fluxo completo de venda para testes de integração e performance básica.
//
// Workflow:
// 1. Autentica e obtém JWT.
// 2. Cria uma cotação (Quote).
// 3. Aceita a cotação.
// 4. Cria uma ordem de venda (Sales Order) a partir da cotação.
// 5. Fatura a ordem, gerando fatura (Invoice).
//
// Requer ambiente limpo e API funcional.
//

import 'dart:convert';
import 'dart:io';
import 'package:http/http.dart' as http;

// --- Configuração ---
const API_BASE_URL = 'http://storia-api-perf:8080';
const USER_EMAIL = 'admin@storia.com';
const USER_PASSWORD = 'Password123!';
const TENANT_ID = 'c2e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a';
const CUSTOMER_ID = 'a1e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a';
const ITEM_ID = 'b1e9b0b0-0b0a-4b0a-8b0a-0b0a0b0a0b0a';

const shippingAddress = {
  'street': '123 Main St',
  'city': 'Anytown',
  'state': 'CA',
  'postalCode': '12345',
  'country': 'USA',
};

Future<void> main() async {
  String authToken = '';
  String quoteId = '';
  String salesOrderId = '';

  Future<void> step(String name, Future<void> Function() fn) async {
    final start = DateTime.now();
    stdout.writeln('\n=== $name ===');
    try {
      await fn();
      final dur = DateTime.now().difference(start);
      stdout.writeln('✔ $name concluído (${dur.inMilliseconds} ms)');
    } catch (e, st) {
      stdout.writeln('✖ Erro em $name: $e');
      stdout.writeln(st);
      exit(1);
    }
  }

  await step('01. Authenticate', () async {
    final res = await http.post(
      Uri.parse('$API_BASE_URL/api/auth/login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'email': USER_EMAIL, 'password': USER_PASSWORD}),
    );
    _check(res.statusCode == 200, 'login status 200');
    final data = jsonDecode(res.body);
    _check(data['accessToken'] != null, 'token presente');
    authToken = data['accessToken'];
  });

  await Future.delayed(Duration(seconds: 1));

  await step('02. Create Quote', () async {
    final url = Uri.parse('$API_BASE_URL/api/sales/quotes');
    final payload = {
      'tenantId': TENANT_ID,
      'customerId': CUSTOMER_ID,
      'validUntil': DateTime.now().add(Duration(days: 7)).toIso8601String(),
      'lineItems': [
        {
          'itemId': ITEM_ID,
          'description': 'Test Item',
          'quantity': 2,
          'unitPrice': 50.0,
        }
      ],
    };
    final res = await http.post(
      url,
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $authToken',
      },
      body: jsonEncode(payload),
    );
    _check(res.statusCode == 201, 'status 201');
    quoteId = jsonDecode(res.body);
    _check(quoteId is String, 'quoteId retornado');
  });

  await Future.delayed(Duration(seconds: 1));

  await step('03. Accept Quote', () async {
    final url = Uri.parse('$API_BASE_URL/api/sales/quotes/$quoteId/accept');
    final res = await http.put(url, headers: {'Authorization': 'Bearer $authToken'});
    _check(res.statusCode == 204, 'status 204');
  });

  await Future.delayed(Duration(seconds: 1));

  await step('04. Create Sales Order', () async {
    final url = Uri.parse('$API_BASE_URL/api/sales/orders/from-quote/$quoteId');
    final payload = {
      'tenantId': TENANT_ID,
      'shippingAddress': shippingAddress,
      'billingAddress': shippingAddress,
    };
    final res = await http.post(
      url,
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $authToken',
      },
      body: jsonEncode(payload),
    );
    _check(res.statusCode == 201, 'status 201');
    salesOrderId = jsonDecode(res.body);
    _check(salesOrderId is String, 'salesOrderId retornado');
  });

  await Future.delayed(Duration(seconds: 1));

  await step('05. Bill Sales Order', () async {
    final url = Uri.parse('$API_BASE_URL/api/sales/orders/$salesOrderId/bill');
    final res = await http.post(url, headers: {'Authorization': 'Bearer $authToken'});
    _check(res.statusCode == 204, 'status 204');
  });

  stdout.writeln('\n✅ Fluxo de venda completo executado com sucesso.');
}

void _check(bool condition, String message) {
  if (!condition) throw Exception('Falha: $message');
}
