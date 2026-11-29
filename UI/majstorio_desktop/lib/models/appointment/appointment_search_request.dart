import 'package:majstorio_desktop/models/base_search_request.dart';

class AppointmentSearchRequest extends BaseSearchRequest {
  final int? status;

  AppointmentSearchRequest({super.page, super.pageSize, this.status});

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (status != null) 'status': status.toString(),
  };
}
