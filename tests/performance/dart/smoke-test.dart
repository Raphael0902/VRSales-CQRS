import 'dart:async';
import 'dart:convert';
import 'dart:io';
import 'dart:math';

/// Smoke test for StorIA-Lite API in Dart.
/// Mirrors the logic of the k6 script: concurrent GETs with performance checks.
///
/// Usage:
///   dart smoke_test.dart
///
/// Adjust parameters as needed for your environment.
Future<void> main() async {
  const url = 'http://storia-api-perf:8080/api/system/version';
  const virtualUsers = 5;
  const duration = Duration(seconds: 20);
  const requestInterval = Duration(seconds: 1);

  final stats = <int>[];
  final stopwatch = Stopwatch()..start();

  print('Starting smoke test for $duration with $virtualUsers users...');
  final endTime = DateTime.now().add(duration);

  final completers = <Future<void>>[];
  for (var i = 0; i < virtualUsers; i++) {
    completers.add(_userTask(url, requestInterval, endTime, stats));
  }

  await Future.wait(completers);
  stopwatch.stop();

  // --- Metrics summary ---
  final total = stats.length;
  final failed = stats.where((s) => s == -1).length;
  final success = total - failed;
  final durations = stats.where((s) => s > 0).toList()..sort();

  final p95 = durations.isNotEmpty
      ? durations[(durations.length * 0.95).floor()]
      : 0;

  print('\n=== Smoke Test Summary ===');
  print('Total requests: $total');
  print('Successful: $success');
  print('Failed: $failed (${(failed / max(total, 1) * 100).toStringAsFixed(2)}%)');
  print('95th percentile latency: ${p95}ms');
  print('Duration: ${stopwatch.elapsed}');
}

Future<void> _userTask(
    String url, Duration interval, DateTime endTime, List<int> stats) async {
  final client = HttpClient();
  while (DateTime.now().isBefore(endTime)) {
    final start = DateTime.now();
    try {
      final request = await client.getUrl(Uri.parse(url));
      final response = await request.close();
      await response.drain();

      if (response.statusCode == 200) {
        final latency = DateTime.now().difference(start).inMilliseconds;
        stats.add(latency);
      } else {
        stats.add(-1);
      }
    } catch (_) {
      stats.add(-1);
    }
    await Future.delayed(interval);
  }
  client.close();
}
