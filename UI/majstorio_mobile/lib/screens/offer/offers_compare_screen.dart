import 'package:flutter/material.dart';
import 'package:majstorio_mobile/layouts/master_screen.dart';
import 'package:majstorio_mobile/models/offer/offer.dart';
import 'package:majstorio_mobile/models/service_request/service_request.dart';
import 'package:majstorio_mobile/providers/offer/offer_provider.dart';
import 'package:majstorio_mobile/theme/app_theme.dart';
import 'package:majstorio_mobile/utils/error_message.dart';
import 'package:majstorio_mobile/utils/formatters.dart';
import 'package:majstorio_mobile/widgets/common.dart';
import 'package:majstorio_mobile/widgets/dialogs.dart';
import 'package:majstorio_mobile/widgets/load_state.dart';
import 'package:provider/provider.dart';

class OffersCompareScreen extends StatefulWidget {
  const OffersCompareScreen({super.key, required this.detail});

  final ServiceRequestDetail detail;

  @override
  State<OffersCompareScreen> createState() => _OffersCompareScreenState();
}

class _OffersCompareScreenState extends State<OffersCompareScreen> {
  late OfferProvider _offerProvider;

  int? selectedOfferId;
  var isSaving = false;

  List<Offer> get offers => widget.detail.pendingOffers;

  @override
  void initState() {
    _offerProvider = context.read<OfferProvider>();
    super.initState();
  }

  void accept() async {
    var offer = offers.firstWhere((offer) => offer.id == selectedOfferId);
    var confirmed = await showConfirmDialog(
      context,
      "Accept the offer of ${offer.tradespersonName} for ${formatMoney(offer.price)}, "
      "start ${formatDateTime(offer.proposedStartUtc)}? The other offers will be closed.",
      title: "Accept offer",
    );
    if (!confirmed || !mounted) return;

    setState(() {
      isSaving = true;
    });
    try {
      await _offerProvider.accept(offer.id);
      if (!mounted) return;
      showMessage(context, "The offer was accepted. The appointment is confirmed.");
      Navigator.pop(context, true);
    } catch (e) {
      if (!mounted) return;
      showMessage(context, exceptionText(e));
      Navigator.pop(context, true);
    }
  }

  Widget buildOffer(Offer offer) {
    var isSelected = offer.id == selectedOfferId;
    var cheapest = offers.map((offer) => offer.price).reduce((a, b) => a < b ? a : b);
    var earliest = offers.map((offer) => offer.proposedStartUtc).reduce((a, b) => a.isBefore(b) ? a : b);

    return Card(
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(16),
        side: BorderSide(color: isSelected ? AppTheme.gold : AppTheme.border, width: isSelected ? 2 : 1),
      ),
      child: InkWell(
        onTap: isSaving ? null : () => setState(() => selectedOfferId = offer.id),
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Icon(
                isSelected ? Icons.radio_button_checked : Icons.radio_button_unchecked,
                color: isSelected ? AppTheme.gold : AppTheme.textMuted,
              ),
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      offer.tradespersonName,
                      style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w700, color: AppTheme.ink),
                    ),
                    const SizedBox(height: 8),
                    InfoRow(icon: Icons.euro, label: "Price", value: formatMoney(offer.price)),
                    InfoRow(
                      icon: Icons.schedule,
                      label: "Proposed start",
                      value: formatDateTime(offer.proposedStartUtc),
                    ),
                    InfoRow(icon: Icons.timer_outlined, label: "Duration", value: formatDuration(offer.durationMinutes)),
                    Wrap(
                      spacing: 8,
                      runSpacing: 4,
                      children: [
                        if (offers.length > 1 && offer.price == cheapest) const StatusChip("Lowest price"),
                        if (offers.length > 1 && offer.proposedStartUtc == earliest) const StatusChip("Earliest start"),
                      ],
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    var request = widget.detail.request;
    Widget body;
    if (offers.isEmpty) {
      body = const EmptyView(message: "There are no pending offers.", icon: Icons.request_quote_outlined);
    } else {
      body = ListView(
        padding: const EdgeInsets.all(16),
        children: [
          Text(
            "${request.serviceCategoryName} · budget up to ${formatMoney(request.maximumBudget)}",
            style: const TextStyle(color: AppTheme.textMuted),
          ),
          const SizedBox(height: 12),
          for (var offer in offers) Padding(padding: const EdgeInsets.only(bottom: 12), child: buildOffer(offer)),
          const SizedBox(height: 8),
          SizedBox(
            width: double.infinity,
            child: ElevatedButton.icon(
              onPressed: selectedOfferId == null || isSaving ? null : accept,
              icon: const Icon(Icons.check_circle_outline),
              label: Text(isSaving ? "Accepting..." : "Accept offer"),
            ),
          ),
          if (selectedOfferId == null) ...[
            const SizedBox(height: 8),
            const Text(
              "Choose one offer.",
              textAlign: TextAlign.center,
              style: TextStyle(color: AppTheme.textMuted),
            ),
          ],
        ],
      );
    }
    return MasterScreen(title: "Compare offers", child: body);
  }
}
