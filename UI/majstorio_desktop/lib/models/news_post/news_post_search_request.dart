import 'package:majstorio_desktop/models/base_search_request.dart';

class NewsPostSearchRequest extends BaseSearchRequest {
  final String? title;

  NewsPostSearchRequest({super.page, super.pageSize, this.title});

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (title != null && title!.trim().isNotEmpty) 'title': title!.trim(),
  };
}
