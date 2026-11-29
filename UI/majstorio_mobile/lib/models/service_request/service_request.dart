import 'package:majstorio_mobile/models/appointment/appointment.dart';
import 'package:majstorio_mobile/models/offer/offer.dart';
import 'package:majstorio_mobile/utils/formatters.dart';

class ServiceRequest {
  static const int created = 0;
  static const int offerAccepted = 1;
  static const int appointmentConfirmed = 2;
  static const int completed = 3;
  static const int cancelled = 4;
  static const Map<int, String> statusNames = {
    0: 'Created',
    1: 'Offer accepted',
    2: 'Appointment confirmed',
    3: 'Completed',
    4: 'Cancelled',
  };

  final int id;
  final int customerId;
  final String customerName;
  final int cityId;
  final String cityName;
  final int serviceCategoryId;
  final String serviceCategoryName;
  final int? targetTradespersonProfileId;
  final String description;
  final String? address;
  final DateTime desiredStartUtc;
  final double maximumBudget;
  final int status;
  final DateTime createdAtUtc;

  ServiceRequest({
    required this.id,
    required this.customerId,
    required this.customerName,
    required this.cityId,
    required this.cityName,
    required this.serviceCategoryId,
    required this.serviceCategoryName,
    this.targetTradespersonProfileId,
    required this.description,
    this.address,
    required this.desiredStartUtc,
    required this.maximumBudget,
    required this.status,
    required this.createdAtUtc,
  });

  String get statusName => statusNames[status] ?? 'Unknown';
  bool get isKnownStatus => statusNames.containsKey(status);

  bool get isFinished => status == completed || status == cancelled;
  bool get canBeCancelled => isKnownStatus && !isFinished;

  factory ServiceRequest.fromJson(Map<String, dynamic> json) {
    return ServiceRequest(
      id: json['id'],
      customerId: json['customerId'],
      customerName: json['customerName'] ?? '',
      cityId: json['cityId'],
      cityName: json['cityName'] ?? '',
      serviceCategoryId: json['serviceCategoryId'],
      serviceCategoryName: json['serviceCategoryName'] ?? '',
      targetTradespersonProfileId: json['targetTradespersonProfileId'],
      description: json['description'] ?? '',
      address: json['address'],
      desiredStartUtc: parseUtc(json['desiredStartUtc']),
      maximumBudget: (json['maximumBudget'] as num).toDouble(),
      status: json['status'],
      createdAtUtc: parseUtc(json['createdAtUtc']),
    );
  }
}

class StatusHistoryEntry {
  final int id;
  final String changedByName;
  final DateTime changedAtUtc;
  final int? previousStatus;
  final int newStatus;
  final String? note;

  StatusHistoryEntry({
    required this.id,
    required this.changedByName,
    required this.changedAtUtc,
    this.previousStatus,
    required this.newStatus,
    this.note,
  });

  String get newStatusName => ServiceRequest.statusNames[newStatus] ?? 'Unknown';

  factory StatusHistoryEntry.fromJson(Map<String, dynamic> json) {
    return StatusHistoryEntry(
      id: json['id'],
      changedByName: json['changedByName'] ?? '',
      changedAtUtc: parseUtc(json['changedAtUtc']),
      previousStatus: json['previousStatus'],
      newStatus: json['newStatus'],
      note: json['note'],
    );
  }
}

class ServiceRequestDetail {
  final ServiceRequest request;
  final List<Offer> offers;
  final Appointment? appointment;
  final List<StatusHistoryEntry> statusHistory;

  ServiceRequestDetail({
    required this.request,
    required this.offers,
    this.appointment,
    required this.statusHistory,
  });

  Offer? get acceptedOffer {
    for (var offer in offers) {
      if (offer.status == Offer.accepted) return offer;
    }
    return null;
  }

  List<Offer> get pendingOffers => offers.where((offer) => offer.isPending).toList();

  factory ServiceRequestDetail.fromJson(Map<String, dynamic> json) {
    var history = ((json['statusHistory'] ?? []) as List)
        .map((entry) => StatusHistoryEntry.fromJson(entry))
        .toList();
    history.sort((a, b) => a.id.compareTo(b.id));
    return ServiceRequestDetail(
      request: ServiceRequest.fromJson(json),
      offers: ((json['offers'] ?? []) as List).map((offer) => Offer.fromJson(offer)).toList(),
      appointment: json['appointment'] == null ? null : Appointment.fromJson(json['appointment']),
      statusHistory: history,
    );
  }
}
