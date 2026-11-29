class TradespersonProfileUpsertRequest {
  final int cityId;
  final String description;

  TradespersonProfileUpsertRequest({required this.cityId, required this.description});

  Map<String, dynamic> toJson() => {
    'cityId': cityId,
    'description': description,
  };
}
