import 'package:flutter/material.dart';

// A short message at the bottom of the screen, for the result of an action.
void showMessage(BuildContext context, String message) {
  ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(message)));
}
