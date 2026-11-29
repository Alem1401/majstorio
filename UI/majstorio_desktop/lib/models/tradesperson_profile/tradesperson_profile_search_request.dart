import 'package:majstorio_desktop/models/base_search_request.dart';

class TradespersonProfileSearchRequest extends BaseSearchRequest {
  final String? name;
  final bool? isApproved;

  TradespersonProfileSearchRequest({super.page, super.pageSize, this.name, this.isApproved});

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (name != null && name!.trim().isNotEmpty) 'name': name!.trim(),
    if (isApproved != null) 'isApproved': isApproved.toString(),
  };
}
