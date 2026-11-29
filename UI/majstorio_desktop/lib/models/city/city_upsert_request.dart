class CityUpsertRequest {
  final String name;
  final bool isActive;

  CityUpsertRequest({required this.name, this.isActive = true});

  Map<String, dynamic> toJson() => {
    'name': name,
    'isActive': isActive,
  };
}
