import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:majstorio_mobile/models/auth/login_response.dart';
import 'package:majstorio_mobile/models/auth/register_request.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';
import 'package:majstorio_mobile/utils/error_message.dart';

class AuthProvider extends BaseProvider<void> {
  AuthProvider() : super("Auth", (json) {});

  Future<String?> login(String userName, String password) async {
    http.Response response;
    try {
      response = await send(
        BaseProvider.client.post(
          url("Auth/login"),
          headers: {"content-type": "application/json"},
          body: json.encode({"userName": userName, "password": password}),
        ),
      );
    } on ApiException catch (e) {
      return e.message;
    }

    if (response.statusCode != 200) {
      if (response.statusCode == 401) return "Wrong user name or password.";
      return errorMessage(response);
    }

    var login = LoginResponse.fromJson(json.decode(response.body));
    if (login.role == AuthSession.administrator) {
      return "Administrators use the Majstorio desktop app.";
    }
    if (login.role != AuthSession.customer && login.role != AuthSession.tradesperson) {
      return "This account cannot use the mobile app.";
    }

    var claims = _readToken(login.accessToken);
    AuthSession.token = login.accessToken;
    AuthSession.role = login.role;
    AuthSession.expiresAtUtc = login.expiresAtUtc;
    AuthSession.userId = int.tryParse("${claims["sub"] ?? ""}");
    AuthSession.userName = "${claims["unique_name"] ?? claims["name"] ?? userName}";
    return null;
  }

  Future<void> register(RegisterRequest request) async {
    await command("POST", "Auth/register", request.toJson());
  }

  Future<bool> logout() async {
    var confirmed = true;
    try {
      await command("POST", "Auth/logout");
    } on ApiException catch (e) {
      confirmed = e.statusCode == 401;
    }
    AuthSession.clear();
    return confirmed;
  }

  Future<void> changePassword(String oldPassword, String newPassword) async {
    await command("POST", "Auth/change-password", {
      "oldPassword": oldPassword,
      "newPassword": newPassword,
    });
    AuthSession.clear();
  }

  Future<void> forgotPassword(String email) async {
    var response = await send(
      BaseProvider.client.post(
        url("Auth/forgot-password"),
        headers: {"content-type": "application/json"},
        body: json.encode({"email": email}),
      ),
      isCommand: true,
    );
    if (response.statusCode != 200) {
      throw ApiException(response.statusCode, errorMessage(response), fieldErrors: fieldErrors(response));
    }
  }

  Future<void> resetPassword(String email, String token, String newPassword) async {
    await command("POST", "Auth/reset-password", {
      "email": email,
      "token": token,
      "newPassword": newPassword,
    });
  }

  Map<String, dynamic> _readToken(String token) {
    try {
      var parts = token.split(".");
      var payload = utf8.decode(base64Url.decode(base64Url.normalize(parts[1])));
      return json.decode(payload);
    } catch (e) {
      return {};
    }
  }
}
