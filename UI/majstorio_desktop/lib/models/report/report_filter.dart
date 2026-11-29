class ReportFilter {
  final DateTime? fromDate;
  final DateTime? toDate;
  final int? cityId;
  final int? serviceCategoryId;
  final int? status;

  ReportFilter({
    this.fromDate,
    this.toDate,
    this.cityId,
    this.serviceCategoryId,
    this.status,
  });

  Map<String, String> toQueryParameters() => {
    if (fromDate != null) 'fromUtc': fromDate!.toUtc().toIso8601String(),
    if (toDate != null)
      'toUtc': toDate!.add(const Duration(days: 1)).toUtc().toIso8601String(),
    if (cityId != null) 'cityId': cityId.toString(),
    if (serviceCategoryId != null)
      'serviceCategoryId': serviceCategoryId.toString(),
    if (status != null) 'status': status.toString(),
  };
}
