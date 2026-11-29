import 'package:flutter/foundation.dart';
import 'package:majstorio_mobile/models/base_search_request.dart';
import 'package:majstorio_mobile/models/paged_result.dart';
import 'package:majstorio_mobile/models/tradesperson_profile/tradesperson_profile.dart';
import 'package:majstorio_mobile/models/tradesperson_profile/tradesperson_profile_search_request.dart';
import 'package:majstorio_mobile/models/tradesperson_profile/tradesperson_profile_upsert_request.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class TradespersonProfileProvider extends BaseProvider<TradespersonProfile> {
  TradespersonProfileProvider() : super("TradespersonProfiles", TradespersonProfile.fromJson);

  final searches = ValueNotifier<int>(0);

  @override
  Future<PagedResult<TradespersonProfile>> get(BaseSearchRequest request) async {
    var result = await super.get(request);
    if (request is TradespersonProfileSearchRequest &&
        (request.cityId != null || request.serviceCategoryId != null)) {
      searches.value++;
    }
    return result;
  }

  Future<void> insert(TradespersonProfileUpsertRequest request) async {
    await command("POST", "TradespersonProfiles", request.toJson());
  }

  Future<TradespersonProfileDetail> getById(int id) async {
    return TradespersonProfileDetail.fromJson(await getJson("TradespersonProfiles/$id"));
  }
}
