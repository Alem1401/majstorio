class CategoryUpsertRequest {
  final String name;
  final bool isActive;

  CategoryUpsertRequest({required this.name, this.isActive = true});

  Map<String, dynamic> toJson() => {
    'name': name,
    'isActive': isActive,
  };
}
