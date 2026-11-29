import 'package:flutter/material.dart';
import 'package:majstorio_mobile/layouts/master_screen.dart';
import 'package:majstorio_mobile/models/appointment/appointment.dart';
import 'package:majstorio_mobile/models/auth/auth_session.dart';
import 'package:majstorio_mobile/models/offer/offer.dart';
import 'package:majstorio_mobile/models/payment/payment_checkout.dart';
import 'package:majstorio_mobile/models/reviews/review.dart';
import 'package:majstorio_mobile/models/service_request/service_request.dart';
import 'package:majstorio_mobile/providers/appointment/appointment_provider.dart';
import 'package:majstorio_mobile/providers/offer/offer_provider.dart';
import 'package:majstorio_mobile/providers/payment/payment_provider.dart';
import 'package:majstorio_mobile/providers/review/review_provider.dart';
import 'package:majstorio_mobile/providers/service_request/service_request_provider.dart';
import 'package:majstorio_mobile/screens/offer/offer_details_screen.dart';
import 'package:majstorio_mobile/screens/offer/offers_compare_screen.dart';
import 'package:majstorio_mobile/screens/payment/paypal_screen.dart';
import 'package:majstorio_mobile/screens/review/review_form.dart';
import 'package:majstorio_mobile/theme/app_theme.dart';
import 'package:majstorio_mobile/utils/error_message.dart';
import 'package:majstorio_mobile/utils/formatters.dart';
import 'package:majstorio_mobile/widgets/common.dart';
import 'package:majstorio_mobile/widgets/dialogs.dart';
import 'package:majstorio_mobile/widgets/load_state.dart';
import 'package:provider/provider.dart';

class ServiceRequestDetailsScreen extends StatefulWidget {
  const ServiceRequestDetailsScreen({super.key, required this.requestId});

  final int requestId;

  @override
  State<ServiceRequestDetailsScreen> createState() => _ServiceRequestDetailsScreenState();
}

class _ServiceRequestDetailsScreenState extends State<ServiceRequestDetailsScreen> {
  late ServiceRequestProvider _serviceRequestProvider;
  late OfferProvider _offerProvider;
  late AppointmentProvider _appointmentProvider;
  late ReviewProvider _reviewProvider;
  late PaymentProvider _paymentProvider;

  ReviewResponse? review;
  var isReviewLoaded = false;

  ServiceRequestDetail? detail;
  String? error;
  var isBusy = false;
  var _loadNumber = 0;

  @override
  void initState() {
    _serviceRequestProvider = context.read<ServiceRequestProvider>();
    _offerProvider = context.read<OfferProvider>();
    _appointmentProvider = context.read<AppointmentProvider>();
    _reviewProvider = context.read<ReviewProvider>();
    _paymentProvider = context.read<PaymentProvider>();
    _serviceRequestProvider.addListener(loadDetail);
    _offerProvider.addListener(loadDetail);
    _appointmentProvider.addListener(loadDetail);
    loadDetail();
    super.initState();
  }

  @override
  void dispose() {
    _serviceRequestProvider.removeListener(loadDetail);
    _offerProvider.removeListener(loadDetail);
    _appointmentProvider.removeListener(loadDetail);
    super.dispose();
  }

  Future<void> loadDetail() async {
    var loadNumber = ++_loadNumber;
    setState(() {
      error = null;
    });
    try {
      var result = await _serviceRequestProvider.getById(widget.requestId);
      if (!mounted || loadNumber != _loadNumber) return;
      setState(() {
        detail = result;
      });
      if (canBeRated(result)) loadReview(result.appointment!.id);
    } catch (e) {
      if (!mounted || loadNumber != _loadNumber) return;
      setState(() {
        error = e is ApiException && e.statusCode == 404 ? "This request is not available." : exceptionText(e);
        if (e is ApiException && e.statusCode == 404) detail = null;
      });
    }
  }

  bool canBeRated(ServiceRequestDetail detail) =>
      isCustomerOwner(detail.request) && detail.appointment?.status == Appointment.completed;

  Future<void> loadReview(int appointmentId) async {
    try {
      var result = await _reviewProvider.getForAppointment(appointmentId);
      if (!mounted) return;
      setState(() {
        review = result;
        isReviewLoaded = true;
      });
    } catch (e) {
      if (!mounted) return;
      showMessage(context, exceptionText(e));
    }
  }

  void openReviewForm(Appointment appointment) async {
    var saved = await Navigator.push<bool>(
      context,
      MaterialPageRoute(builder: (context) => ReviewForm(appointment: appointment)),
    );
    if (saved == true) loadReview(appointment.id);
  }

  Future<void> runAction(Future<void> Function() action, String successMessage, {bool closeAfter = false}) async {
    setState(() {
      isBusy = true;
    });
    try {
      await action();
      if (!mounted) return;
      showMessage(context, successMessage);
      if (closeAfter) {
        Navigator.pop(context, true);
        return;
      }
    } catch (e) {
      if (!mounted) return;
      showMessage(context, exceptionText(e));
    }
    if (!mounted) return;
    setState(() {
      isBusy = false;
    });
    loadDetail();
  }

  bool isCustomerOwner(ServiceRequest request) =>
      AuthSession.isCustomer && request.customerId == AuthSession.userId;

  Offer? myOffer(ServiceRequestDetail detail) =>
      AuthSession.isTradesperson && detail.offers.isNotEmpty ? detail.offers.first : null;

  bool isAssignedTradesperson(ServiceRequestDetail detail) =>
      AuthSession.isTradesperson && myOffer(detail)?.status == Offer.accepted;

  void cancelRequest(ServiceRequest request) async {
    var reason = await showReasonDialog(
      context,
      "The request will be cancelled. Open offers are closed and the agreed appointment is cancelled. Cancel the request?",
    );
    if (reason == null) return;
    await runAction(() => _serviceRequestProvider.cancel(request.id, reason), "The request was cancelled.");
  }

  void openCompare(ServiceRequestDetail detail) async {
    var accepted = await Navigator.push<bool>(
      context,
      MaterialPageRoute(builder: (context) => OffersCompareScreen(detail: detail)),
    );
    if (accepted == true) loadDetail();
  }

  void openOfferForm(ServiceRequest request, {Offer? toUpdate}) async {
    var saved = await Navigator.push<bool>(
      context,
      MaterialPageRoute(builder: (context) => OfferDetailsScreen(request: request, toUpdate: toUpdate)),
    );
    if (saved == true) loadDetail();
  }

  void withdrawOffer(Offer offer) async {
    var confirmed = await showConfirmDialog(
      context,
      "The offer will be withdrawn and stays recorded as withdrawn. A new offer for this request cannot be sent. Withdraw the offer?",
    );
    if (!confirmed) return;
    await runAction(() => _offerProvider.withdraw(offer.id), "The offer was withdrawn.");
  }

  void payAppointment(ServiceRequestDetail detail) async {
    var price = detail.acceptedOffer?.price ?? 0;
    var confirmed = await showConfirmDialog(context, "Pay ${formatMoney(price)} with PayPal?", title: "Payment");
    if (!confirmed || !mounted) return;

    PaymentCheckout checkout;
    try {
      checkout = await _paymentProvider.start(detail.appointment!.id);
    } catch (e) {
      if (mounted) showMessage(context, exceptionText(e));
      return;
    }
    if (!mounted) return;
    var approved = await Navigator.push<bool>(
      context,
      MaterialPageRoute(builder: (context) => PayPalScreen(checkout: checkout)),
    );
    if (approved != true) {
      if (mounted) showMessage(context, "The payment was cancelled.");
      return;
    }
    await runAction(() => _paymentProvider.capture(checkout.paymentId), "The payment was successful. Thank you!");
  }

  void completeAppointment(Appointment appointment) async {
    var confirmed = await showConfirmDialog(context, "Mark the job as completed?");
    if (!confirmed) return;
    await runAction(() => _appointmentProvider.complete(appointment.id), "The job was marked as completed.");
  }

  Widget buildSummary(ServiceRequest request) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(
                    request.serviceCategoryName,
                    style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w700, color: AppTheme.ink),
                  ),
                ),
                StatusChip(request.statusName, highlighted: !request.isFinished),
              ],
            ),
            const SizedBox(height: 12),
            Text(request.description, style: const TextStyle(fontSize: 15)),
            const SizedBox(height: 12),
            const Divider(),
            const SizedBox(height: 4),
            InfoRow(icon: Icons.person_outline, label: "Customer", value: request.customerName),
            InfoRow(icon: Icons.place_outlined, label: "City", value: request.cityName),
            if (request.address != null && request.address!.isNotEmpty)
              InfoRow(icon: Icons.home_outlined, label: "Address", value: request.address!),
            InfoRow(icon: Icons.schedule, label: "Desired start", value: formatDateTime(request.desiredStartUtc)),
            InfoRow(icon: Icons.euro, label: "Maximum budget", value: formatMoney(request.maximumBudget)),
            InfoRow(icon: Icons.calendar_today_outlined, label: "Created", value: formatDateTime(request.createdAtUtc)),
            if (request.targetTradespersonProfileId != null)
              const InfoRow(icon: Icons.person_pin_outlined, label: "Type", value: "Request for the chosen tradesperson"),
          ],
        ),
      ),
    );
  }

  Widget buildOfferCard(Offer offer) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(
                    offer.tradespersonName,
                    style: const TextStyle(fontWeight: FontWeight.w700, color: AppTheme.ink),
                  ),
                ),
                StatusChip(offer.statusName, highlighted: offer.isPending || offer.status == Offer.accepted),
              ],
            ),
            const SizedBox(height: 8),
            InfoRow(icon: Icons.euro, label: "Price", value: formatMoney(offer.price)),
            InfoRow(icon: Icons.schedule, label: "Proposed start", value: formatDateTime(offer.proposedStartUtc)),
            InfoRow(icon: Icons.timer_outlined, label: "Duration", value: formatDuration(offer.durationMinutes)),
            if (offer.decisionReason != null && offer.decisionReason!.isNotEmpty)
              InfoRow(icon: Icons.info_outline, label: "Reason", value: offer.decisionReason!),
          ],
        ),
      ),
    );
  }

  Widget buildAppointment(ServiceRequestDetail detail) {
    var appointment = detail.appointment!;
    var agreedOffer = detail.acceptedOffer;
    var canComplete = isAssignedTradesperson(detail) && appointment.canBeCompleted(DateTime.now());
    var waitingForStart = isAssignedTradesperson(detail) &&
        appointment.status == Appointment.confirmed &&
        !appointment.canBeCompleted(DateTime.now());

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                const Expanded(
                  child: Text("Appointment", style: TextStyle(fontWeight: FontWeight.w700, color: AppTheme.ink)),
                ),
                StatusChip(appointment.statusName, highlighted: appointment.status == Appointment.confirmed),
              ],
            ),
            const SizedBox(height: 8),
            InfoRow(icon: Icons.engineering_outlined, label: "Tradesperson", value: appointment.tradespersonName),
            InfoRow(icon: Icons.play_circle_outline, label: "Start", value: formatDateTime(appointment.startUtc)),
            InfoRow(icon: Icons.stop_circle_outlined, label: "End", value: formatDateTime(appointment.endUtc)),
            if (agreedOffer != null)
              InfoRow(icon: Icons.euro, label: "Agreed price", value: formatMoney(agreedOffer.price)),
            if (canComplete) ...[
              const SizedBox(height: 12),
              SizedBox(
                width: double.infinity,
                child: ElevatedButton.icon(
                  onPressed: isBusy ? null : () => completeAppointment(appointment),
                  icon: const Icon(Icons.task_alt),
                  label: const Text("Complete job"),
                ),
              ),
            ],
            if (waitingForStart) ...[
              const SizedBox(height: 12),
              const SizedBox(
                width: double.infinity,
                child: ElevatedButton(onPressed: null, child: Text("Complete job")),
              ),
              const SizedBox(height: 6),
              const Text(
                "The job can be marked as completed after the appointment starts.",
                style: TextStyle(color: AppTheme.textMuted),
              ),
            ],
          ],
        ),
      ),
    );
  }

  Widget buildHistory(List<StatusHistoryEntry> history) {
    if (history.isEmpty) {
      return const Text("No records.", style: TextStyle(color: AppTheme.textMuted));
    }
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          children: [
            for (var i = 0; i < history.length; i++)
              IntrinsicHeight(
                child: Row(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    SizedBox(
                      width: 24,
                      child: Column(
                        children: [
                          Container(
                            width: 12,
                            height: 12,
                            margin: const EdgeInsets.only(top: 4),
                            decoration: BoxDecoration(
                              color: i == history.length - 1 ? AppTheme.gold : AppTheme.ink,
                              shape: BoxShape.circle,
                            ),
                          ),
                          if (i < history.length - 1)
                            Expanded(child: Container(width: 2, color: AppTheme.border)),
                        ],
                      ),
                    ),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Padding(
                        padding: const EdgeInsets.only(bottom: 16),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              history[i].newStatusName,
                              style: const TextStyle(fontWeight: FontWeight.w700, color: AppTheme.ink),
                            ),
                            const SizedBox(height: 2),
                            Text(
                              "${formatDateTime(history[i].changedAtUtc)} · ${history[i].changedByName}",
                              style: const TextStyle(fontSize: 13, color: AppTheme.textMuted),
                            ),
                            if (history[i].note != null && history[i].note!.isNotEmpty) ...[
                              const SizedBox(height: 4),
                              Text(history[i].note!),
                            ],
                          ],
                        ),
                      ),
                    ),
                  ],
                ),
              ),
          ],
        ),
      ),
    );
  }

  List<Widget> buildActions(ServiceRequestDetail detail) {
    var request = detail.request;
    var buttons = <Widget>[];
    if (!request.isKnownStatus) return buttons;

    if (isCustomerOwner(request)) {
      if (request.status == ServiceRequest.created && detail.pendingOffers.isNotEmpty) {
        buttons.add(ElevatedButton.icon(
          onPressed: isBusy ? null : () => openCompare(detail),
          icon: const Icon(Icons.compare_arrows),
          label: Text("Compare offers (${detail.pendingOffers.length})"),
        ));
      }
    }

    if (AuthSession.isTradesperson) {
      var offer = myOffer(detail);
      var isOwnRequest = request.customerId == AuthSession.userId;
      if (offer == null && request.status == ServiceRequest.created && !isOwnRequest) {
        buttons.add(ElevatedButton.icon(
          onPressed: isBusy ? null : () => openOfferForm(request),
          icon: const Icon(Icons.request_quote_outlined),
          label: const Text("Send offer"),
        ));
      }
      if (offer != null && offer.isPending && request.status == ServiceRequest.created) {
        buttons.add(ElevatedButton.icon(
          onPressed: isBusy ? null : () => openOfferForm(request, toUpdate: offer),
          icon: const Icon(Icons.edit_outlined),
          label: const Text("Change offer"),
        ));
        buttons.add(OutlinedButton.icon(
          style: OutlinedButton.styleFrom(foregroundColor: AppTheme.danger),
          onPressed: isBusy ? null : () => withdrawOffer(offer),
          icon: const Icon(Icons.undo),
          label: const Text("Withdraw offer"),
        ));
      }
    }

    if (request.canBeCancelled && (isCustomerOwner(request) || isAssignedTradesperson(detail))) {
      buttons.add(OutlinedButton.icon(
        style: OutlinedButton.styleFrom(foregroundColor: AppTheme.danger),
        onPressed: isBusy ? null : () => cancelRequest(request),
        icon: const Icon(Icons.cancel_outlined),
        label: const Text("Cancel request"),
      ));
    }
    return buttons;
  }

  Widget buildPayment(ServiceRequestDetail detail) {
    var appointment = detail.appointment!;
    if (appointment.isPaid) {
      return Card(
        child: ListTile(
          leading: Icon(
            appointment.isRefunded ? Icons.undo : Icons.verified_outlined,
            color: appointment.isRefunded ? AppTheme.textMuted : AppTheme.gold,
          ),
          title: Text(appointment.isRefunded ? "Refunded" : "Paid"),
          subtitle: Text(
            appointment.isRefunded
                ? "The amount was returned to the customer's PayPal account."
                : "The payment was confirmed through PayPal.",
          ),
        ),
      );
    }
    if (!isCustomerOwner(detail.request)) {
      return const Text("The customer has not paid for the job yet.", style: TextStyle(color: AppTheme.textMuted));
    }
    return SizedBox(
      width: double.infinity,
      child: ElevatedButton.icon(
        onPressed: isBusy ? null : () => payAppointment(detail),
        icon: const Icon(Icons.payment),
        label: const Text("Pay with PayPal"),
      ),
    );
  }

  Widget buildReview(Appointment appointment) {
    var existing = review;
    if (existing == null) {
      return SizedBox(
        width: double.infinity,
        child: ElevatedButton.icon(
          onPressed: () => openReviewForm(appointment),
          icon: const Icon(Icons.star_outline),
          label: const Text("Rate the tradesperson"),
        ),
      );
    }
    var comment = existing.comment;
    return Card(
      child: ListTile(
        leading: const Icon(Icons.star, color: AppTheme.gold),
        title: Text("${existing.rating}/5"),
        subtitle: Text(
          [?comment, "Rated on ${formatDate(existing.createdAtUtc)}"].join("\n"),
        ),
      ),
    );
  }

  Widget buildContent(ServiceRequestDetail detail) {
    var request = detail.request;
    var actions = buildActions(detail);
    var offersTitle = AuthSession.isTradesperson ? "Your offer" : "Offers";

    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        buildSummary(request),
        if (actions.isNotEmpty) ...[
          const SizedBox(height: 16),
          for (var button in actions)
            Padding(
              padding: const EdgeInsets.only(bottom: 8),
              child: SizedBox(width: double.infinity, child: button),
            ),
        ],
        if (detail.appointment != null) ...[
          const SectionTitle("Appointment"),
          buildAppointment(detail),
        ],
        if (detail.appointment?.status == Appointment.completed &&
            (isCustomerOwner(request) || isAssignedTradesperson(detail))) ...[
          const SectionTitle("Payment"),
          buildPayment(detail),
        ],
        if (canBeRated(detail) && isReviewLoaded) ...[
          const SectionTitle("Your rating"),
          buildReview(detail.appointment!),
        ],
        SectionTitle(offersTitle),
        if (detail.offers.isEmpty)
          Text(
            AuthSession.isTradesperson ? "You have not sent an offer for this request." : "There are no offers yet.",
            style: const TextStyle(color: AppTheme.textMuted),
          )
        else
          for (var offer in detail.offers)
            Padding(padding: const EdgeInsets.only(bottom: 8), child: buildOfferCard(offer)),
        const SectionTitle("Status history"),
        buildHistory(detail.statusHistory),
        const SizedBox(height: 24),
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    Widget body;
    if (error != null && detail == null) {
      body = ErrorView(message: error!, onRetry: loadDetail);
    } else if (detail == null) {
      body = const LoadingView();
    } else {
      body = RefreshIndicator(onRefresh: loadDetail, child: buildContent(detail!));
    }
    return MasterScreen(title: "Request", child: body);
  }
}
