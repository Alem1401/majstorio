import 'package:flutter/material.dart';
import 'package:majstorio_mobile/constants.dart';
import 'package:majstorio_mobile/layouts/master_screen.dart';
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:majstorio_mobile/models/user/user_profile.dart';
import 'package:majstorio_mobile/providers/account/account_provider.dart';
import 'package:majstorio_mobile/providers/auth/auth_provider.dart';
import 'package:majstorio_mobile/screens/account/profile_edit_screen.dart';
import 'package:majstorio_mobile/screens/appointment/appointments_screen.dart';
import 'package:majstorio_mobile/screens/news_post/news_post_screen.dart';
import 'package:majstorio_mobile/screens/password/change_password_screen.dart';
import 'package:majstorio_mobile/screens/service_request/service_requests_screen.dart';
import 'package:majstorio_mobile/screens/tradesperson_profile/tradesperson_application_screen.dart';
import 'package:majstorio_mobile/theme/app_theme.dart';
import 'package:majstorio_mobile/widgets/common.dart';
import 'package:majstorio_mobile/widgets/dialogs.dart';
import 'package:provider/provider.dart';

class AccountScreen extends StatefulWidget {
  const AccountScreen({super.key});

  @override
  State<AccountScreen> createState() => _AccountScreenState();
}

class _AccountScreenState extends State<AccountScreen> {
  late AccountProvider _accountProvider;
  UserProfile? profile;

  @override
  void initState() {
    _accountProvider = context.read<AccountProvider>();
    _accountProvider.addListener(loadProfile);
    loadProfile();
    super.initState();
  }

  @override
  void dispose() {
    _accountProvider.removeListener(loadProfile);
    super.dispose();
  }

  Future<void> loadProfile() async {
    try {
      var result = await _accountProvider.getMine();
      if (!mounted) return;
      setState(() {
        profile = result;
      });
    } catch (e) {
      return;
    }
  }

  String get roleName => AuthSession.isTradesperson ? "Tradesperson" : "Customer";

  void open(BuildContext context, Widget screen) {
    Navigator.push(context, MaterialPageRoute(builder: (context) => screen));
  }

  void signOut(BuildContext context) async {
    var confirmed = await showConfirmDialog(context, "Do you want to sign out?");
    if (!confirmed || !context.mounted) return;

    var navigator = Navigator.of(context);
    var messenger = ScaffoldMessenger.of(context);
    var serverConfirmed = await context.read<AuthProvider>().logout();
    if (!serverConfirmed) {
      messenger.showSnackBar(
        const SnackBar(content: Text("You are signed out on this device, but the server did not confirm the sign out.")),
      );
    }
    navigator.pushNamedAndRemoveUntil(loginRoute, (route) => false);
  }

  Widget tile(IconData icon, String title, VoidCallback onTap, {Color? color}) {
    return ListTile(
      minTileHeight: 56,
      leading: Icon(icon, color: color ?? AppTheme.ink),
      title: Text(title, style: TextStyle(color: color)),
      trailing: const Icon(Icons.chevron_right),
      onTap: onTap,
    );
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: "Profile",
      child: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Card(
            child: Padding(
              padding: const EdgeInsets.all(20),
              child: Row(
                children: [
                  NetworkPicture(url: profile?.profileImageUrl, size: 64),
                  const SizedBox(width: 16),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          profile?.fullName ?? AuthSession.userName ?? "",
                          style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w700, color: AppTheme.ink),
                        ),
                        const SizedBox(height: 2),
                        Text(
                          "${profile?.userName ?? AuthSession.userName ?? ""} · $roleName",
                          style: const TextStyle(color: AppTheme.textMuted),
                        ),
                      ],
                    ),
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 16),
          Card(
            child: Column(
              children: [
                tile(Icons.edit_outlined, "Edit profile", () {
                  open(context, const ProfileEditScreen());
                }),
                const Divider(),
                if (AuthSession.isCustomer) ...[
                  tile(Icons.history, "Request history", () {
                    open(context, const ServiceRequestsScreen(history: true));
                  }),
                  const Divider(),
                  tile(Icons.event_outlined, "My appointments", () {
                    open(context, const AppointmentsScreen());
                  }),
                  const Divider(),
                  tile(Icons.handyman_outlined, "Become a tradesperson", () {
                    open(context, const TradespersonApplicationScreen());
                  }),
                ],
                if (AuthSession.isTradesperson)
                  tile(Icons.history, "Job history", () {
                    open(context, const AppointmentsScreen(history: true));
                  }),
                const Divider(),
                tile(Icons.article_outlined, "News", () {
                  open(context, const NewsPostScreen());
                }),
                const Divider(),
                tile(Icons.lock_outline, "Change password", () {
                  open(context, const ChangePasswordScreen());
                }),
              ],
            ),
          ),
          const SizedBox(height: 16),
          Card(
            child: tile(Icons.logout, "Sign out", () => signOut(context), color: AppTheme.danger),
          ),
        ],
      ),
    );
  }
}
