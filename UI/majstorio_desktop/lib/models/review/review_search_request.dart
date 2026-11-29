import 'package:majstorio_desktop/models/base_search_request.dart';

class ReviewSearchRequest extends BaseSearchRequest {
  final int? rating;

  ReviewSearchRequest({super.page, super.pageSize, this.rating});

  @override
  Map<String, String> toQueryParameters() => {
    ...super.toQueryParameters(),
    if (rating != null) 'rating': rating.toString(),
  };
}
