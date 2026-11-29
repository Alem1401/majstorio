// A service category as the API returns it. Mirrors ServiceCategoryResponse on the backend.
class Category {
  final int id;
  final String name;
  final bool isActive;
  final int tradespersonCount;

  Category({required this.id, required this.name, this.isActive = true, this.tradespersonCount = 0});

  factory Category.fromJson(Map<String, dynamic> json) {
    return Category(
      id: json['id'],
      name: json['name'],
      isActive: json['isActive'],
      tradespersonCount: json['tradespersonCount'] ?? 0,
    );
  }
}
