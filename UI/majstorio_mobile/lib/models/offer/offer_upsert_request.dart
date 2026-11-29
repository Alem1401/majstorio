import 'package:majstorio_mobile/utils/formatters.dart';

class OfferUpsertRequest {
  final int? serviceRequestId;
  final double price;
  final DateTime proposedStart;
  final int durationMinutes;

  OfferUpsertRequest({
    this.serviceRequestId,
    required this.price,
    required this.proposedStart,
    required this.durationMinutes,
  });

  Map<String, dynamic> toJson() => {
    if (serviceRequestId != null) 'serviceRequestId': serviceRequestId,
    'price': price,
    'proposedStartUtc': toApiDate(proposedStart),
    'durationMinutes': durationMinutes,
  };
}
