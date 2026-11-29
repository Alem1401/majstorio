import 'dart:async';
import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:majstorio_mobile/constants.dart';
import 'package:majstorio_mobile/models/base_search_request.dart';
import 'package:majstorio_mobile/models/paged_result.dart';
import 'package:majstorio_mobile/utils/error_message.dart';

class BaseProvider<T> extends ChangeNotifier {
  BaseProvider(this.route, this.fromJson);

  String route;
  final T Function(Map<String, dynamic>) fromJson;

  static http.Client client = http.Client();

  Uri url(String path, [Map<String, String>? query]) {
    var uri = Uri.parse("$baseUrl/$path");
    return query == null ? uri : uri.replace(queryParameters: query);
  }

  Future<PagedResult<T>> get(BaseSearchRequest request) async {
    var body = await getJson(route, request.toQueryParameters());
    var listJson = body['items'] as List;
    var list = <T>[];
    for (var i = 0; i < listJson.length; i++) {
      list.add(fromJson(listJson[i]));
    }
    int itemCount = body["totalCount"];
    return PagedResult<T>(items: list, totalCount: itemCount);
  }

  Future<dynamic> getJson(String path, [Map<String, String>? query]) async {
    var response = await send(client.get(url(path, query), headers: authHeaders()));
    checkResponse(response);
    return json.decode(response.body);
  }

  Future<void> command(String method, String path, [Object? body]) async {
    var request = http.Request(method, url(path))..headers.addAll(authHeaders());
    if (body != null || method == "POST") request.body = json.encode(body ?? {});
    var response = await send(
      client.send(request).then(http.Response.fromStream),
      isCommand: true,
    );
    checkResponse(response);
    notifyListeners();
  }

  Future<dynamic> postJson(String path, [Object? body]) async {
    var response = await send(
      client.post(url(path), headers: authHeaders(), body: json.encode(body ?? {})),
      isCommand: true,
    );
    checkResponse(response);
    notifyListeners();
    return json.decode(response.body);
  }

  Future<http.Response> send(Future<http.Response> call, {bool isCommand = false}) async {
    try {
      return await call.timeout(requestTimeout);
    } on TimeoutException {
      throw ApiException(
        null,
        isCommand
            ? "The server did not answer in time. Refresh the data before trying again."
            : "The server did not answer in time. Try again.",
      );
    } on ApiException {
      rethrow;
    } catch (e) {
      throw ApiException(
        null,
        isCommand
            ? "The connection to the server was lost. Refresh the data before trying again."
            : "The server is not available. Check your internet connection.",
      );
    }
  }
}
