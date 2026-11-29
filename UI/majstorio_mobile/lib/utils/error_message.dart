import 'dart:convert';

import 'package:http/http.dart' as http;

class ApiException implements Exception {
  ApiException(this.statusCode, this.message, {this.fieldErrors = const {}});

  final int? statusCode;
  final String message;
  final Map<String, String> fieldErrors;

  @override
  String toString() => message;
}

String errorMessage(http.Response response) {
  try {
    var body = json.decode(response.body);
    if (body is Map) {
      if (body["message"] is String && (body["message"] as String).isNotEmpty) {
        return body["message"];
      }
      if (body["errors"] is Map) {
        var errors = (body["errors"] as Map).values
            .expand((value) => value is List ? value : [value])
            .map((value) => value.toString())
            .toList();
        if (errors.isNotEmpty) return errors.join("\n");
      }
    }
  } catch (e) {
    return statusMessage(response.statusCode);
  }
  return statusMessage(response.statusCode);
}

Map<String, String> fieldErrors(http.Response response) {
  try {
    var body = json.decode(response.body);
    if (body is Map && body["errors"] is Map) {
      var result = <String, String>{};
      (body["errors"] as Map).forEach((key, value) {
        var name = key.toString();
        name = name.isEmpty ? name : name[0].toLowerCase() + name.substring(1);
        result[name] = value is List ? value.join("\n") : value.toString();
      });
      return result;
    }
  } catch (e) {
    return {};
  }
  return {};
}

String statusMessage(int statusCode) {
  if (statusCode == 400) return "The entered data is not valid.";
  if (statusCode == 401) return "Your session has expired. Please sign in again.";
  if (statusCode == 403) return "You are not allowed to do this.";
  if (statusCode == 404) return "The record is not available.";
  if (statusCode == 409) return "The data has changed in the meantime. Refresh and try again.";
  if (statusCode == 413) return "The file is too large.";
  return "Something went wrong on the server. Try again.";
}

String exceptionText(Object error) {
  if (error is ApiException) return error.message;
  var text = error.toString();
  return text.startsWith("Exception: ") ? text.substring(11) : text;
}
