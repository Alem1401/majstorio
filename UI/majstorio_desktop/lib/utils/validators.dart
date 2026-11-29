// Checks used by the forms. Each returns the message to show under the field, or null when the value is fine.
// The limits are the same as on the API.

String? requiredText(String? value, String field, {int? maxLength}) {
  var text = (value ?? "").trim();
  if (text.isEmpty) return "$field is required.";
  if (maxLength != null && text.length > maxLength) {
    return "$field can have at most $maxLength characters.";
  }
  return null;
}

String? email(String? value) {
  var text = (value ?? "").trim();
  if (text.isEmpty) return "Email is required.";
  if (text.length > 256 || !RegExp(r"^[^@\s]+@[^@\s]+\.[^@\s]+$").hasMatch(text)) {
    return "Enter a valid email, for example name@example.com.";
  }
  return null;
}

// The phone number is optional.
String? phone(String? value) {
  var text = (value ?? "").trim();
  if (text.isEmpty) return null;
  if (!RegExp(r"^\+?[0-9 /-]{6,20}$").hasMatch(text)) {
    return "Use 6 to 20 digits, spaces, / or -, for example +387 61 123 456.";
  }
  return null;
}

String? imageUrl(String? value) {
  var text = (value ?? "").trim();
  if (text.isEmpty) return "Image URL is required.";
  var uri = Uri.tryParse(text);
  if (text.length > 2048 || uri == null || !(uri.isScheme("http") || uri.isScheme("https")) || uri.host.isEmpty) {
    return "Enter a full image address, for example https://example.com/image.jpg.";
  }
  return null;
}
