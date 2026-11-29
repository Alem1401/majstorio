class NewsPostUpsertRequest {
  final String title;
  final String content;
  final String imageUrl;

  NewsPostUpsertRequest({required this.title, required this.content, required this.imageUrl});

  Map<String, dynamic> toJson() => {
    'title': title,
    'content': content,
    'imageUrl': imageUrl,
  };
}
