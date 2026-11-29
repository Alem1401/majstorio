import 'package:majstorio_mobile/utils/formatters.dart';

class Offer {
  static const int pending = 0;
  static const int accepted = 1;
  static const int withdrawn = 3;
  static const int closed = 4;
  static const Map<int, String> statusNames = {
    0: 'Pending',
    1: 'Accepted',
    3: 'Withdrawn',
    4: 'Closed',
  };

  final int id;
  final int serviceRequestId;
  final int tradespersonProfileId;
  final String customerName;
  final String tradespersonName;
  final String serviceCategoryName;
  final double price;
  final DateTime proposedStartUtc;
  final int durationMinutes;
  final int status;
  final String? decisionReason;

  Offer({
    required this.id,
    required this.serviceRequestId,
    required this.tradespersonProfileId,
    required this.customerName,
    required this.tradespersonName,
    required this.serviceCategoryName,
    required this.price,
    required this.proposedStartUtc,
    required this.durationMinutes,
    required this.status,
    this.decisionReason,
  });

  String get statusName => statusNames[status] ?? 'Unknown';
  bool get isPending => status == pending;

  factory Offer.fromJson(Map<String, dynamic> json) {
    return Offer(
      id: json['id'],
      serviceRequestId: json['serviceRequestId'],
      tradespersonProfileId: json['tradespersonProfileId'],
      customerName: json['customerName'] ?? '',
      tradespersonName: json['tradespersonName'] ?? '',
      serviceCategoryName: json['serviceCategoryName'] ?? '',
      price: (json['price'] as num).toDouble(),
      proposedStartUtc: parseUtc(json['proposedStartUtc']),
      durationMinutes: json['durationMinutes'],
      status: json['status'],
      decisionReason: json['decisionReason'],
    );
  }
}
