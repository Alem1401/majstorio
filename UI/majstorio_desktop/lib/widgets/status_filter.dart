import 'package:flutter/material.dart';

class StatusFilter extends StatelessWidget {
  const StatusFilter({
    super.key,
    required this.label,
    required this.names,
    required this.value,
    required this.onChanged,
  });

  final String label;
  final Map<int, String> names;
  final int? value;
  final ValueChanged<int?> onChanged;

  @override
  Widget build(BuildContext context) {
    return ConstrainedBox(
      constraints: const BoxConstraints(maxWidth: 260),
      child: DropdownButtonFormField<int?>(
        initialValue: value,
        decoration: InputDecoration(
          labelText: label,
          prefixIcon: const Icon(Icons.filter_list),
        ),
        items: [
          const DropdownMenuItem<int?>(value: null, child: Text("All")),
          for (var entry in names.entries)
            DropdownMenuItem<int?>(value: entry.key, child: Text(entry.value)),
        ],
        onChanged: onChanged,
      ),
    );
  }
}
