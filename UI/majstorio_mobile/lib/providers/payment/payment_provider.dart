import 'package:majstorio_mobile/models/payment/payment_checkout.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class PaymentProvider extends BaseProvider<PaymentCheckout> {
  PaymentProvider() : super("Payments", PaymentCheckout.fromJson);

  Future<PaymentCheckout> start(int appointmentId) async {
    return PaymentCheckout.fromJson(await postJson("Payments", {"appointmentId": appointmentId}));
  }

  Future<void> capture(int paymentId) async {
    await command("POST", "Payments/$paymentId/capture");
  }
}
