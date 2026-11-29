import 'package:flutter/material.dart';
import 'package:majstorio_mobile/models/payment/payment_checkout.dart';
import 'package:majstorio_mobile/theme/app_theme.dart';
import 'package:webview_flutter/webview_flutter.dart';

class PayPalScreen extends StatefulWidget {
  const PayPalScreen({super.key, required this.checkout});

  final PaymentCheckout checkout;

  @override
  State<PayPalScreen> createState() => _PayPalScreenState();
}

class _PayPalScreenState extends State<PayPalScreen> {
  late final WebViewController _controller;
  var isLoading = true;
  var isClosed = false;

  @override
  void initState() {
    super.initState();
    _controller = WebViewController()
      ..setJavaScriptMode(JavaScriptMode.unrestricted)
      ..setNavigationDelegate(
        NavigationDelegate(
          onNavigationRequest: (request) {
            if (request.url.startsWith(widget.checkout.returnUrl)) {
              close(true);
              return NavigationDecision.prevent;
            }
            if (request.url.startsWith(widget.checkout.cancelUrl)) {
              close(false);
              return NavigationDecision.prevent;
            }
            return NavigationDecision.navigate;
          },
          onPageFinished: (_) {
            if (!mounted) return;
            setState(() {
              isLoading = false;
            });
          },
        ),
      )
      ..loadRequest(Uri.parse(widget.checkout.approvalUrl));
  }

  void close(bool approved) {
    if (isClosed) return;
    isClosed = true;
    Navigator.pop(context, approved);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text("PayPal payment"),
        automaticallyImplyLeading: false,
        actions: [
          IconButton(
            tooltip: "Close",
            icon: const Icon(Icons.close),
            onPressed: () => close(false),
          ),
        ],
      ),
      body: Stack(
        children: [
          WebViewWidget(controller: _controller),
          if (isLoading) const LinearProgressIndicator(color: AppTheme.gold),
        ],
      ),
    );
  }
}
