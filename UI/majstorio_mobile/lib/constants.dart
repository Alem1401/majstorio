import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:majstorio_mobile/utils/error_message.dart';

const String baseUrl = String.fromEnvironment(
  "API_BASE_URL",
  defaultValue: "http://10.0.2.2:5100",
);

const Duration requestTimeout = Duration(seconds: 20);

final navigatorKey = GlobalKey<NavigatorState>();

const String loginRoute = "/login";

Map<String, String> authHeaders() {
  return {
    "content-type": "application/json",
    if (AuthSession.token != null) "Authorization": "Bearer ${AuthSession.token}",
  };
}

void checkUnauthorized(http.Response response) {
  if (response.statusCode != 401) return;

  var sentToken = response.request?.headers["Authorization"];
  if (sentToken != null && sentToken != "Bearer ${AuthSession.token}") {
    throw ApiException(401, "Your session has expired. Please sign in again.");
  }

  var wasSignedIn = AuthSession.isLoggedIn;
  AuthSession.clear();
  if (wasSignedIn) {
    navigatorKey.currentState?.pushNamedAndRemoveUntil(loginRoute, (route) => false);
  }
  throw ApiException(401, "Your session has expired. Please sign in again.");
}

void checkResponse(http.Response response) {
  checkUnauthorized(response);
  if (response.statusCode < 200 || response.statusCode > 299) {
    throw ApiException(
      response.statusCode,
      errorMessage(response),
      fieldErrors: fieldErrors(response),
    );
  }
}
