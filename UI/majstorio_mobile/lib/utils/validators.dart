String? requiredText(String? value, String message) {
  if (value == null || value.trim().isEmpty) return message;
  return null;
}

String? money(String? value, {double? max}) {
  var text = (value ?? "").trim().replaceAll(",", ".");
  if (text.isEmpty) return "Amount is required";
  if (!RegExp(r"^\d+(\.\d{1,2})?$").hasMatch(text)) {
    return "Enter an amount with at most two decimals";
  }
  var amount = double.parse(text);
  if (amount <= 0) return "The amount must be greater than 0";
  if (max != null && amount > max) return "The amount cannot be higher than the budget (${max.toStringAsFixed(2)} €)";
  return null;
}

double parseMoney(String value) => double.parse(value.trim().replaceAll(",", "."));

String? email(String? value) {
  var text = (value ?? "").trim();
  if (text.isEmpty) return "E-mail is required";
  if (!RegExp(r"^[^@\s]+@[^@\s]+\.[^@\s]+$").hasMatch(text)) return "Enter a valid e-mail, for example name@example.com";
  return null;
}

String? phone(String? value) {
  var text = (value ?? "").trim();
  if (text.isEmpty) return null;
  var digits = RegExp(r"[0-9]").allMatches(text).length;
  if (text.length > 32 || !RegExp(r"^\+?[0-9 /-]+$").hasMatch(text) || digits < 6 || digits > 20) {
    return "Enter 6 to 20 digits (spaces, / and - are allowed), for example +387 61 123 456";
  }
  return null;
}

String? password(String? value) {
  if (value == null || value.isEmpty) return "Password is required";
  if (value.length < 4) return "Password must have at least 4 characters";
  return null;
}
