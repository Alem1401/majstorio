import 'package:majstorio_desktop/models/offer/offer.dart';
import 'package:majstorio_desktop/providers/base_provider.dart';

class OfferProvider extends BaseProvider<Offer> {
  OfferProvider() : super("Offers", Offer.fromJson);
}
