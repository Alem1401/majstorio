import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:majstorio_desktop/layouts/master_screen.dart';
import 'package:majstorio_desktop/utils/validators.dart' as validate;
import 'package:majstorio_desktop/widgets/confirm_dialog.dart';
import 'package:majstorio_desktop/widgets/name_with_picture.dart';

void main() {
  test('validators name the field and the limit', () {
    expect(validate.requiredText("  ", "City name"), "City name is required.");
    expect(validate.requiredText("a" * 101, "City name", maxLength: 100),
        "City name can have at most 100 characters.");
    expect(validate.requiredText("Mostar", "City name", maxLength: 100), isNull);
    expect(validate.email("ana@majstorio"), isNotNull);
    expect(validate.email("ana@majstorio.test"), isNull);
    expect(validate.phone(""), isNull);
    expect(validate.phone("abc"), isNotNull);
    expect(validate.phone("+387 61 123 456"), isNull);
    expect(validate.imageUrl("picture.jpg"), isNotNull);
    expect(validate.imageUrl("https://example.com/image.jpg"), isNull);
  });

  testWidgets('the confirmation dialog returns true only for Yes', (tester) async {
    bool? result;
    await tester.pumpWidget(MaterialApp(
      home: Builder(
        builder: (context) => TextButton(
          onPressed: () async {
            result = await showDialog<bool>(
              context: context,
              builder: (context) => const ConfirmDialog(title: "Delete city", description: "Delete Mostar?"),
            );
          },
          child: const Text("Open"),
        ),
      ),
    ));

    for (var answer in ["No", "Yes"]) {
      await tester.tap(find.text("Open"));
      await tester.pumpAndSettle();
      expect(find.text("Delete Mostar?"), findsOneWidget);
      await tester.tap(find.text(answer));
      await tester.pumpAndSettle();
      expect(result, answer == "Yes");
    }
  });

  testWidgets('a screen opened on top of another has Back and the menu', (tester) async {
    await tester.pumpWidget(const MaterialApp(
      home: MasterScreen(title: "First", child: Text("first")),
    ));
    expect(find.byType(BackButton), findsNothing);

    Navigator.push(
      tester.element(find.text("first")),
      MaterialPageRoute(builder: (context) => const MasterScreen(title: "Second", child: Text("second"))),
    );
    await tester.pumpAndSettle();
    expect(find.byType(DrawerButton), findsOneWidget);

    await tester.tap(find.byType(BackButton));
    await tester.pumpAndSettle();
    expect(find.text("first"), findsOneWidget);
  });

  testWidgets('a name without a picture shows the placeholder icon', (tester) async {
    await tester.pumpWidget(const MaterialApp(
      home: Scaffold(body: NameWithPicture(name: "Emir", imageUrl: null)),
    ));

    expect(find.text("Emir"), findsOneWidget);
    expect(find.byIcon(Icons.person_outline), findsOneWidget);
    expect(find.byType(Image), findsNothing);
  });
}
