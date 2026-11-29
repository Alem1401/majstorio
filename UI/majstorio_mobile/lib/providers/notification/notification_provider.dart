import 'package:flutter/foundation.dart';
import 'package:majstorio_mobile/models/notification/notification.dart';
import 'package:majstorio_mobile/models/notification/notification_search_request.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class NotificationProvider extends BaseProvider<AppNotification> {
  NotificationProvider() : super("Notifications", AppNotification.fromJson);

  final changes = ValueNotifier<int>(0);

  Future<int> getUnreadCount() async {
    var page = await get(NotificationSearchRequest(isRead: false, pageSize: 1));
    return page.totalCount;
  }

  Future<void> markAsRead(int id) async {
    await command("PUT", "Notifications/$id/read");
  }

  Future<void> markAllAsRead() async {
    await command("PUT", "Notifications/read-all");
  }
}
