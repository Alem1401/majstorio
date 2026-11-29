import 'package:flutter/material.dart';

// Asks the admin to confirm an action. Open it with showDialog<bool>: the result is true only for "Yes".
// "No" gives false, and closing the dialog by clicking outside it gives null.
class ConfirmDialog extends StatelessWidget {
  const ConfirmDialog({super.key, required this.title, required this.description});

  final String title;
  final String description;

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: Text(title),
      content: Text(description),
      actions: [
        TextButton(
          onPressed: () {
            Navigator.pop(context, false);
          },
          child: const Text("No"),
        ),
        TextButton(
          onPressed: () {
            Navigator.pop(context, true);
          },
          child: const Text("Yes"),
        ),
      ],
    );
  }
}
