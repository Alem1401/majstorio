DateTime parseUtc(String value) {
  var hasZone = value.endsWith("Z") || RegExp(r"[+-]\d\d:?\d\d$").hasMatch(value);
  return DateTime.parse(hasZone ? value : "${value}Z").toUtc();
}

DateTime? parseUtcOrNull(String? value) => value == null ? null : parseUtc(value);

String _two(int number) => number.toString().padLeft(2, "0");

String formatDateTime(DateTime value) {
  var local = value.toLocal();
  return "${_two(local.day)}.${_two(local.month)}.${local.year} "
      "${_two(local.hour)}:${_two(local.minute)}";
}

String formatDate(DateTime value) {
  var local = value.toLocal();
  return "${_two(local.day)}.${_two(local.month)}.${local.year}";
}

String formatMoney(double value) {
  return "${value.toStringAsFixed(2)} €";
}

String formatDuration(int minutes) {
  var hours = minutes ~/ 60;
  var rest = minutes % 60;
  if (hours == 0) return "$rest min";
  if (rest == 0) return "$hours h";
  return "$hours h $rest min";
}

String toApiDate(DateTime value) => value.toUtc().toIso8601String();
