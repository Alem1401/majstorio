class BaseSearchRequest {
  final int page;
  final int pageSize;

  BaseSearchRequest({this.page = 1, this.pageSize = 10});

  Map<String, String> toQueryParameters() => {
    'page': page.toString(),
    'pageSize': pageSize.toString(),
  };
}
