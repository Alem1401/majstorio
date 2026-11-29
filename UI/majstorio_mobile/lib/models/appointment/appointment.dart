import 'package:majstorio_mobile/utils/formatters.dart';

class Appointment {
  static const int pending = 0;
  static const int confirmed = 1;
  static const int cancelled = 2;
  static const int completed = 3;
  static const Map<int, String> statusNames = {
    0: 'Pending',
    1: 'Confirmed',
    2: 'Cancelled',
    3: 'Completed',
  };

  final int id;
  final int offerId;
  final String customerName;
  final String tradespersonName;
  final String serviceCategoryName;
  final DateTime startUtc;
  final DateTime endUtc;
  final int status;
  final bool isPaid;
  final bool isRefunded;

  Appointment({
    required this.id,
    required this.offerId,
    required this.customerName,
    required this.tradespersonName,
    required this.serviceCategoryName,
    required this.startUtc,
    required this.endUtc,
    required this.status,
    this.isPaid = false,
    this.isRefunded = false,
  });

  String get statusName => statusNames[status] ?? 'Unknown';
  bool get isFinished => status == cancelled || status == completed;

  bool canBeCompleted(DateTime now) => status == confirmed && !startUtc.isAfter(now.toUtc());

  factory Appointment.fromJson(Map<String, dynamic> json) {
    return Appointment(
      id: json['id'],
      offerId: json['offerId'],
      customerName: json['customerName'] ?? '',
      tradespersonName: json['tradespersonName'] ?? '',
      serviceCategoryName: json['serviceCategoryName'] ?? '',
      startUtc: parseUtc(json['startUtc']),
      endUtc: parseUtc(json['endUtc']),
      status: json['status'],
      isPaid: json['isPaid'] ?? false,
      isRefunded: json['isRefunded'] ?? false,
    );
  }
}
