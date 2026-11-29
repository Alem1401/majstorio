import 'package:majstorio_mobile/models/category/category.dart';
import 'package:majstorio_mobile/models/category/category_search_request.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class CategoryProvider extends BaseProvider<Category> {
  CategoryProvider() : super("ServiceCategories", Category.fromJson);

  Future<List<Category>> getActive() async {
    var categories = <Category>[];
    var page = 1;
    while (true) {
      var result = await get(CategorySearchRequest(page: page, pageSize: 100));
      categories.addAll(result.items);
      if (result.items.isEmpty || categories.length >= result.totalCount) break;
      page++;
    }
    categories.sort((a, b) => a.name.compareTo(b.name));
    return categories;
  }
}
