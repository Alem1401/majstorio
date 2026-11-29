import 'package:flutter/material.dart';

class StatusFilter extends StatelessWidget {
  const StatusFilter({
    super.key,
    required this.label,
    required this.names,
    required this.value,
    required this.onChanged,
    this.allLabel = "All",
  });

  final String label;
  final Map<int, String> names;
  final int? value;
  final ValueChanged<int?> onChanged;
  final String allLabel;

  @override
  Widget build(BuildContext context) {
    return DropdownButtonFormField<int?>(
      initialValue: value,
      isExpanded: true,
      decoration: InputDecoration(
        labelText: label,
        prefixIcon: const Icon(Icons.filter_list),
      ),
      items: [
        DropdownMenuItem<int?>(value: null, child: Text(allLabel)),
        for (var entry in names.entries)
          DropdownMenuItem<int?>(value: entry.key, child: Text(entry.value)),
      ],
      onChanged: onChanged,
    );
  }
}
