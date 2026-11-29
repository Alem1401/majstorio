import 'package:majstorio_desktop/models/base_search_request.dart';

class UserSearchRequest extends BaseSearchRequest {
  final String? name;

  UserSearchRequest({super.page, super.pageSize, this.name});

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (name != null && name!.trim().isNotEmpty) 'name': name!.trim(),
  };
}
