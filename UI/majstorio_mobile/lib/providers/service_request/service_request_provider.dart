import 'package:majstorio_mobile/models/service_request/service_request.dart';
import 'package:majstorio_mobile/models/service_request/service_request_search_request.dart';
import 'package:majstorio_mobile/models/service_request/service_request_upsert_request.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class ServiceRequestProvider extends BaseProvider<ServiceRequest> {
  ServiceRequestProvider() : super("ServiceRequests", ServiceRequest.fromJson);

  Future<ServiceRequestDetail> getById(int id) async {
    return ServiceRequestDetail.fromJson(await getJson("ServiceRequests/$id"));
  }

  Future<ServiceRequest?> getLatestActive() async {
    var pages = await Future.wait([
      for (var status in [ServiceRequest.created, ServiceRequest.offerAccepted, ServiceRequest.appointmentConfirmed])
        get(ServiceRequestSearchRequest(status: status, page: 1, pageSize: 1)),
    ]);
    ServiceRequest? newest;
    for (var page in pages) {
      for (var request in page.items) {
        if (newest == null ||
            request.createdAtUtc.isAfter(newest.createdAtUtc) ||
            (request.createdAtUtc == newest.createdAtUtc && request.id > newest.id)) {
          newest = request;
        }
      }
    }
    return newest;
  }

  Future<void> insert(ServiceRequestUpsertRequest request) async {
    await command("POST", "ServiceRequests", request.toJson());
  }

  Future<void> cancel(int id, String? reason) async {
    await command("POST", "ServiceRequests/$id/cancel", {
      if (reason != null && reason.isNotEmpty) "reason": reason,
    });
  }
}
