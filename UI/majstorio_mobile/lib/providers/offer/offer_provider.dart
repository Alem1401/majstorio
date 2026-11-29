import 'package:majstorio_mobile/models/offer/offer.dart';
import 'package:majstorio_mobile/models/offer/offer_search_request.dart';
import 'package:majstorio_mobile/models/offer/offer_upsert_request.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class OfferProvider extends BaseProvider<Offer> {
  OfferProvider() : super("Offers/mine", Offer.fromJson);

  Future<Offer?> getMineForRequest(int serviceRequestId) async {
    var page = await get(OfferSearchRequest(serviceRequestId: serviceRequestId, pageSize: 100));
    return page.items.isEmpty ? null : page.items.first;
  }

  Future<List<Offer>> getAllMine() async {
    var offers = <Offer>[];
    var page = 1;
    while (true) {
      var result = await get(OfferSearchRequest(page: page, pageSize: 100));
      offers.addAll(result.items);
      if (result.items.isEmpty || offers.length >= result.totalCount) break;
      page++;
    }
    return offers;
  }

  Future<void> insert(OfferUpsertRequest request) async {
    await command("POST", "Offers", request.toJson());
  }

  Future<void> update(int id, OfferUpsertRequest request) async {
    await command("PUT", "Offers/$id", request.toJson());
  }

  Future<void> withdraw(int id) async {
    await command("POST", "Offers/$id/withdraw");
  }

  Future<void> accept(int id) async {
    await command("POST", "Offers/$id/accept");
  }
}
