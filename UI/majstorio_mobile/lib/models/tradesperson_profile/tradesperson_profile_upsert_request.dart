// What a customer sends when applying to become a tradesperson (POST /TradespersonProfiles).
// The user is taken from the token, never sent.
class TradespersonProfileUpsertRequest {
  final int cityId;
  final String description;

  TradespersonProfileUpsertRequest({required this.cityId, required this.description});

  Map<String, dynamic> toJson() => {
    'cityId': cityId,
    'description': description,
  };
}
