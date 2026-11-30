import 'package:flutter/material.dart';
import 'package:majstorio_desktop/constants.dart';
import 'package:majstorio_desktop/theme/app_theme.dart';

class NameWithPicture extends StatelessWidget {
  const NameWithPicture({
    super.key,
    required this.name,
    required this.imageUrl,
    this.icon = Icons.person_outline,
  });

  static const double size = 40;

  final String name;
  final String? imageUrl;
  final IconData icon;

  @override
  Widget build(BuildContext context) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        ClipRRect(borderRadius: BorderRadius.circular(8), child: _picture()),
        const SizedBox(width: 12),
        Text(name),
      ],
    );
  }

  Widget _picture() {
    var placeholder = Container(
      width: size,
      height: size,
      color: AppTheme.goldSoft,
      child: Icon(icon, color: AppTheme.ink),
    );
    var link = imageUrl;
    if (link == null || link.isEmpty) return placeholder;
    var isApiPhoto = !link.startsWith("http://") && !link.startsWith("https://");
    return Image.network(
      isApiPhoto ? "$baseUrl/$link" : link,
      headers: isApiPhoto ? authHeaders() : null,
      width: size,
      height: size,
      fit: BoxFit.cover,
      errorBuilder: (context, error, stackTrace) => placeholder,
    );
  }
}
