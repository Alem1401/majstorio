import 'package:flutter/material.dart';
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:majstorio_mobile/providers/notification/live_notifications.dart';
import 'package:majstorio_mobile/providers/notification/notification_provider.dart';
import 'package:majstorio_mobile/screens/account/account_screen.dart';
import 'package:majstorio_mobile/screens/appointment/appointments_screen.dart';
import 'package:majstorio_mobile/screens/home_screen.dart';
import 'package:majstorio_mobile/screens/notification/notifications_screen.dart';
import 'package:majstorio_mobile/screens/offer/offers_screen.dart';
import 'package:majstorio_mobile/screens/service_request/open_requests_screen.dart';
import 'package:majstorio_mobile/screens/service_request/service_requests_screen.dart';
import 'package:majstorio_mobile/screens/tradesperson_profile/tradesperson_profiles_screen.dart';
import 'package:provider/provider.dart';

class _Tab {
  const _Tab(this.label, this.icon, this.selectedIcon, this.screen);

  final String label;
  final IconData icon;
  final IconData selectedIcon;
  final Widget screen;
}

class MainNavigation extends StatefulWidget {
  const MainNavigation({super.key, this.initialIndex = 0});

  final int initialIndex;

  @override
  State<MainNavigation> createState() => _MainNavigationState();
}

class _MainNavigationState extends State<MainNavigation> {
  late var index = widget.initialIndex;

  final _customerTabs = const [
    _Tab("Home", Icons.home_outlined, Icons.home, HomeScreen()),
    _Tab("Search", Icons.search, Icons.search, TradespersonProfilesScreen()),
    _Tab("Requests", Icons.assignment_outlined, Icons.assignment, ServiceRequestsScreen()),
    _Tab("Profile", Icons.person_outline, Icons.person, AccountScreen()),
  ];

  final _tradespersonTabs = const [
    _Tab("Workspace", Icons.work_outline, Icons.work, OpenRequestsScreen()),
    _Tab("Offers", Icons.request_quote_outlined, Icons.request_quote, OffersScreen()),
    _Tab("Appointments", Icons.event_outlined, Icons.event, AppointmentsScreen()),
    _Tab("Profile", Icons.person_outline, Icons.person, AccountScreen()),
  ];

  var unreadCount = 0;

  late NotificationProvider _notificationProvider;
  late LiveNotifications _liveNotifications;

  @override
  void initState() {
    super.initState();
    _notificationProvider = context.read<NotificationProvider>();
    _notificationProvider.changes.addListener(loadUnreadCount);
    _liveNotifications = LiveNotifications(() => _notificationProvider.changes.value++);
    _liveNotifications.start();
    loadUnreadCount();
  }

  @override
  void dispose() {
    _liveNotifications.stop();
    _notificationProvider.changes.removeListener(loadUnreadCount);
    super.dispose();
  }

  Future<void> loadUnreadCount() async {
    try {
      var count = await _notificationProvider.getUnreadCount();
      if (!mounted) return;
      setState(() {
        unreadCount = count;
      });
    } catch (e) {
      return;
    }
  }

  Future<void> openNotifications() async {
    await Navigator.push(
      context,
      MaterialPageRoute(builder: (context) => const NotificationsScreen()),
    );
    if (!mounted) return;
    loadUnreadCount();
  }

  @override
  Widget build(BuildContext context) {
    var tabs = AuthSession.isTradesperson ? _tradespersonTabs : _customerTabs;

    return Scaffold(
      body: IndexedStack(
        index: index,
        children: [for (var tab in tabs) tab.screen],
      ),
      bottomNavigationBar: NavigationBar(
        selectedIndex: index,
        onDestinationSelected: (value) {
          if (value == tabs.length) {
            openNotifications();
            return;
          }
          setState(() {
            index = value;
          });
        },
        destinations: [
          for (var tab in tabs)
            NavigationDestination(
              icon: Icon(tab.icon),
              selectedIcon: Icon(tab.selectedIcon),
              label: tab.label,
            ),
          NavigationDestination(
            icon: Badge(
              isLabelVisible: unreadCount > 0,
              label: Text("$unreadCount"),
              child: const Icon(Icons.notifications_outlined),
            ),
            label: "Notifications",
          ),
        ],
      ),
    );
  }
}
