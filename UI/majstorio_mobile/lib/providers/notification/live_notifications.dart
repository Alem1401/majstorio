import 'dart:async';

import 'package:majstorio_mobile/constants.dart';
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:signalr_netcore/signalr_client.dart';

class LiveNotifications {
  LiveNotifications(this.onNews);

  final void Function() onNews;

  HubConnection? _connection;
  Timer? _reconnectTimer;

  void start() {
    var connection = HubConnectionBuilder()
        .withUrl(
          "$baseUrl/hubs/notifications",
          options: HttpConnectionOptions(accessTokenFactory: () async => AuthSession.token ?? ""),
        )
        .build();
    connection.on("notificationCreated", (_) => onNews());
    _connection = connection;

    _connect();
    _reconnectTimer = Timer.periodic(const Duration(seconds: 5), (_) => _connect());
  }

  Future<void> _connect() async {
    if (_connection?.state != HubConnectionState.Disconnected) return;
    try {
      await _connection?.start();
      onNews();
    } catch (e) {
      return;
    }
  }

  void stop() {
    _reconnectTimer?.cancel();
    _connection?.stop();
  }
}
