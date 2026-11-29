import 'package:majstorio_desktop/models/base_search_request.dart';

class ServiceRequestSearchRequest extends BaseSearchRequest {
  final int? status;
  final int? cityId;
  final int? serviceCategoryId;
  final DateTime? from;
  final DateTime? to;

  ServiceRequestSearchRequest({
    super.page,
    super.pageSize,
    this.status,
    this.cityId,
    this.serviceCategoryId,
    this.from,
    this.to,
  });

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (status != null) 'status': status.toString(),
    if (cityId != null) 'cityId': cityId.toString(),
    if (serviceCategoryId != null) 'serviceCategoryId': serviceCategoryId.toString(),
    if (from != null) 'fromUtc': from!.toUtc().toIso8601String(),
    if (to != null) 'toUtc': to!.add(const Duration(days: 1)).toUtc().toIso8601String(),
  };
}
