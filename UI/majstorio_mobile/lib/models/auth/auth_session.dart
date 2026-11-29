class AuthSession {
  static String? token;
  static String? role;
  static int? userId;
  static String? userName;
  static DateTime? expiresAtUtc;

  static const String customer = "Customer";
  static const String tradesperson = "Tradesperson";
  static const String administrator = "Administrator";

  static bool get isLoggedIn => token != null;
  static bool get isCustomer => role == customer;
  static bool get isTradesperson => role == tradesperson;

  static void clear() {
    token = null;
    role = null;
    userId = null;
    userName = null;
    expiresAtUtc = null;
  }
}
