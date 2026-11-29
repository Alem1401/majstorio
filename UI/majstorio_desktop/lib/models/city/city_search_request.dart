import 'package:majstorio_desktop/models/base_search_request.dart';

class CitySearchRequest extends BaseSearchRequest {
  final String? name;
  final bool? isActive;

  CitySearchRequest({super.page, super.pageSize, this.name, this.isActive});

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (name != null && name!.trim().isNotEmpty) 'name': name!.trim(),
    if (isActive != null) 'isActive': isActive.toString(),
  };
}
