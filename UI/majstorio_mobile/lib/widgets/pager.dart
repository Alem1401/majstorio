import 'package:flutter/material.dart';
import 'package:majstorio_mobile/theme/app_theme.dart';

class Pager extends StatelessWidget {
  const Pager({
    super.key,
    required this.page,
    required this.pageSize,
    required this.totalCount,
    required this.onPageChanged,
  });

  final int page;
  final int pageSize;
  final int totalCount;
  final ValueChanged<int> onPageChanged;

  int get _totalPages {
    final pages = (totalCount + pageSize - 1) ~/ pageSize;
    return pages < 1 ? 1 : pages;
  }

  @override
  Widget build(BuildContext context) {
    final hasPrevious = page > 1;
    final hasNext = page < _totalPages;

    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
      child: Row(
        children: [
          const SizedBox(width: 8),
          Text(
            'Total: $totalCount',
            style: const TextStyle(color: AppTheme.textMuted),
          ),
          const Spacer(),
          IconButton(
            icon: const Icon(Icons.chevron_left),
            tooltip: 'Previous page',
            onPressed: hasPrevious ? () => onPageChanged(page - 1) : null,
          ),
          Text('$page / $_totalPages'),
          IconButton(
            icon: const Icon(Icons.chevron_right),
            tooltip: 'Next page',
            onPressed: hasNext ? () => onPageChanged(page + 1) : null,
          ),
        ],
      ),
    );
  }
}
