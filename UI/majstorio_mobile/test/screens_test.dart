import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:majstorio_mobile/providers/account/account_provider.dart';
import 'package:majstorio_mobile/providers/appointment/appointment_provider.dart';
import 'package:majstorio_mobile/providers/auth/auth_provider.dart';
import 'package:majstorio_mobile/providers/category/category_provider.dart';
import 'package:majstorio_mobile/providers/city/city_provider.dart';
import 'package:majstorio_mobile/providers/news_post/news_provider.dart';
import 'package:majstorio_mobile/providers/offer/offer_provider.dart';
import 'package:majstorio_mobile/providers/review/review_provider.dart';
import 'package:majstorio_mobile/providers/payment/payment_provider.dart';
import 'package:majstorio_mobile/providers/service_request/service_request_provider.dart';
import 'package:majstorio_mobile/providers/tradesperson_profile/tradesperson_profile_provider.dart';
import 'package:majstorio_mobile/screens/login_screen.dart';
import 'package:majstorio_mobile/screens/offer/offer_details_screen.dart';
import 'package:majstorio_mobile/screens/service_request/service_request_details_screen.dart';
import 'package:majstorio_mobile/models/service_request/service_request.dart';
import 'package:majstorio_mobile/theme/app_theme.dart';
import 'package:provider/provider.dart';

import 'test_data.dart';

Widget app(Widget screen) {
  return MultiProvider(
    providers: [
      ChangeNotifierProvider(create: (ctx) => AuthProvider()),
      ChangeNotifierProvider(create: (ctx) => CityProvider()),
      ChangeNotifierProvider(create: (ctx) => CategoryProvider()),
      ChangeNotifierProvider(create: (ctx) => NewsProvider()),
      ChangeNotifierProvider(create: (ctx) => TradespersonProfileProvider()),
      ChangeNotifierProvider(create: (ctx) => ServiceRequestProvider()),
      ChangeNotifierProvider(create: (ctx) => OfferProvider()),
      ChangeNotifierProvider(create: (ctx) => ReviewProvider()),
      ChangeNotifierProvider(create: (ctx) => PaymentProvider()),
      ChangeNotifierProvider(create: (ctx) => AppointmentProvider()),
        ChangeNotifierProvider(create: (ctx) => AccountProvider()),
    ],
    child: MaterialApp(theme: AppTheme.light, home: screen),
  );
}

void signInAs(String role, {int userId = 5}) {
  AuthSession.token = 'abc';
  AuthSession.role = role;
  AuthSession.userId = userId;
  AuthSession.userName = 'test';
}

void main() {
  setUp(() {
    AuthSession.clear();
  });

  testWidgets('login checks the fields before calling the API', (tester) async {
    var api = FakeApi((request) => http.Response('', 401));
    await tester.pumpWidget(app(const LoginScreen()));

    await tester.tap(find.text('Sign in'));
    await tester.pump();

    expect(find.text('User name is required'), findsOneWidget);
    expect(find.text('Password is required'), findsOneWidget);
    expect(api.calls, isEmpty);
  });

  testWidgets('owner can only cancel a request, never edit or delete it', (tester) async {
    signInAs(AuthSession.customer);
    FakeApi((request) => jsonResponse(requestDetailJson()));

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();

    expect(find.text('Cancel request'), findsOneWidget);
    expect(find.textContaining('Edit'), findsNothing);
    expect(find.textContaining('Delete'), findsNothing);
    expect(find.textContaining('Compare offers'), findsNothing);
  });

  testWidgets('owner with pending offers can compare them', (tester) async {
    signInAs(AuthSession.customer);
    FakeApi((request) => jsonResponse(requestDetailJson(offers: [offerJson(id: 1), offerJson(id: 2, price: 70)])));

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();

    expect(find.text('Compare offers (2)'), findsOneWidget);
  });

  testWidgets('another customer sees no actions on a request', (tester) async {
    signInAs(AuthSession.customer, userId: 99);
    FakeApi((request) => jsonResponse(requestDetailJson()));

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();

    expect(find.text('Cancel request'), findsNothing);
  });

  testWidgets('a hidden request shows a neutral message', (tester) async {
    signInAs(AuthSession.customer);
    FakeApi((request) => http.Response('', 404));

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();

    expect(find.text('This request is not available.'), findsOneWidget);
  });

  testWidgets('cancel sends the entered reason and shows the result', (tester) async {
    signInAs(AuthSession.customer);
    var status = 0;
    var api = FakeApi((request) {
      if (request.method == 'POST') {
        status = 4;
        return http.Response('', 200);
      }
      return jsonResponse(requestDetailJson(status: status));
    });

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.text('Cancel request'));
    await tester.tap(find.text('Cancel request'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byType(TextField), 'No longer needed');
    await tester.tap(find.text('Yes'));
    await tester.pumpAndSettle();

    var cancel = api.calls.singleWhere((call) => call.method == 'POST');
    expect(cancel.url.path, '/ServiceRequests/10/cancel');
    expect(cancel.body, '{"reason":"No longer needed"}');
    expect(find.text('The request was cancelled.'), findsOneWidget);
    expect(find.text('Cancel request'), findsNothing);
  });

  testWidgets('tradesperson can send an offer on an open request, and withdraw a pending one', (tester) async {
    signInAs(AuthSession.tradesperson, userId: 8);
    var offers = <Map<String, dynamic>>[];
    FakeApi((request) => jsonResponse(requestDetailJson(offers: offers)));

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();
    expect(find.text('Send offer'), findsOneWidget);

    offers.add(offerJson(id: 1));
    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(key: ValueKey(11), requestId: 11)));
    await tester.pumpAndSettle();
    expect(find.text('Send offer'), findsNothing);
    expect(find.text('Change offer'), findsOneWidget);
    expect(find.text('Withdraw offer'), findsOneWidget);
  });

  testWidgets('assigned tradesperson cannot complete before the start', (tester) async {
    signInAs(AuthSession.tradesperson, userId: 8);
    FakeApi((request) => jsonResponse(requestDetailJson(
      status: ServiceRequest.appointmentConfirmed,
      offers: [offerJson(id: 1, status: 1)],
      appointment: appointmentJson(start: DateTime.now().toUtc().add(const Duration(days: 2))),
    )));

    await tester.pumpWidget(app(const ServiceRequestDetailsScreen(requestId: 10)));
    await tester.pumpAndSettle();

    var button = tester.widget<ElevatedButton>(find.widgetWithText(ElevatedButton, 'Complete job'));
    expect(button.onPressed, isNull);
    expect(find.textContaining('after the appointment starts'), findsOneWidget);
  });

  testWidgets('offer form refuses a price above the budget', (tester) async {
    signInAs(AuthSession.tradesperson, userId: 8);
    var api = FakeApi((request) => http.Response('', 200));
    var request = ServiceRequest.fromJson(requestJson());

    await tester.pumpWidget(app(OfferDetailsScreen(request: request)));
    await tester.enterText(find.widgetWithText(TextFormField, 'Price (EUR)'), '150');
    await tester.enterText(find.widgetWithText(TextFormField, 'Duration (minutes)'), '60');
    await tester.ensureVisible(find.text('Send offer'));
    await tester.tap(find.text('Send offer'));
    await tester.pumpAndSettle();

    expect(find.textContaining('cannot be higher than the budget'), findsOneWidget);
    expect(api.calls, isEmpty);
  });
}
