String errorMessage(String name, int statusCode, {String? conflict}) {
  if (statusCode == 400) {
    return "The data entered for the $name is not valid.";
  }
  if (statusCode == 403) {
    return "You are not allowed to do this.";
  }
  if (statusCode == 404) {
    return "The $name was not found.";
  }
  if (statusCode == 409) {
    return conflict ?? "This $name already exists or is still in use.";
  }
  return "Something went wrong with the $name. Try again.";
}
