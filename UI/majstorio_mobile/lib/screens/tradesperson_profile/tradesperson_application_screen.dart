import 'package:flutter/material.dart';
import 'package:majstorio_mobile/layouts/master_screen.dart';
import 'package:majstorio_mobile/models/city/city.dart';
import 'package:majstorio_mobile/models/tradesperson_profile/tradesperson_profile_upsert_request.dart';
import 'package:majstorio_mobile/providers/city/city_provider.dart';
import 'package:majstorio_mobile/providers/tradesperson_profile/tradesperson_profile_provider.dart';
import 'package:majstorio_mobile/utils/error_message.dart';
import 'package:majstorio_mobile/utils/validators.dart' as validate;
import 'package:majstorio_mobile/widgets/common.dart';
import 'package:majstorio_mobile/widgets/dialogs.dart';
import 'package:majstorio_mobile/widgets/load_state.dart';
import 'package:provider/provider.dart';

class TradespersonApplicationScreen extends StatefulWidget {
  const TradespersonApplicationScreen({super.key});

  @override
  State<TradespersonApplicationScreen> createState() => _TradespersonApplicationScreenState();
}

class _TradespersonApplicationScreenState extends State<TradespersonApplicationScreen> {
  final key = GlobalKey<FormState>();
  final _description = TextEditingController();
  late CityProvider _cityProvider;
  late TradespersonProfileProvider _profileProvider;

  List<City>? cities;
  String? loadError;
  int? cityId;
  var isSaving = false;

  @override
  void initState() {
    _cityProvider = context.read<CityProvider>();
    _profileProvider = context.read<TradespersonProfileProvider>();
    loadCities();
    super.initState();
  }

  @override
  void dispose() {
    _description.dispose();
    super.dispose();
  }

  Future<void> loadCities() async {
    setState(() {
      loadError = null;
    });
    try {
      var result = await _cityProvider.getActive();
      if (!mounted) return;
      setState(() {
        cities = result;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        loadError = exceptionText(e);
      });
    }
  }

  void save() async {
    if (key.currentState?.validate() != true) return;

    var confirmed = await showConfirmDialog(context, "Send the tradesperson application?");
    if (!confirmed || !mounted) return;

    setState(() {
      isSaving = true;
    });
    try {
      await _profileProvider.insert(
        TradespersonProfileUpsertRequest(cityId: cityId!, description: _description.text.trim()),
      );
      if (!mounted) return;
      showMessage(context, "The application was sent. Sign in again after it is approved.");
      Navigator.pop(context);
    } on ApiException catch (e) {
      if (!mounted) return;
      setState(() {
        isSaving = false;
      });
      showMessage(context, e.statusCode == 409 ? "You have already applied to become a tradesperson." : e.message);
    }
  }

  Widget buildForm() {
    return Form(
      key: key,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          const FormHeader(
            icon: Icons.handyman_outlined,
            title: "Become a tradesperson",
            subtitle: "An administrator reviews the application and approves the profile.",
          ),
          const SizedBox(height: 24),
          const Divider(),
          const SizedBox(height: 24),
          DropdownButtonFormField<int>(
            initialValue: cityId,
            isExpanded: true,
            decoration: const InputDecoration(labelText: "City", prefixIcon: Icon(Icons.place_outlined)),
            items: [for (var city in cities!) DropdownMenuItem(value: city.id, child: Text(city.name))],
            onChanged: (value) => setState(() => cityId = value),
            validator: (value) => value == null ? "Choose a city" : null,
          ),
          const SizedBox(height: 16),
          TextFormField(
            controller: _description,
            minLines: 3,
            maxLines: 6,
            maxLength: 2000,
            decoration: const InputDecoration(
              labelText: "Description of the work you do",
              prefixIcon: Icon(Icons.description_outlined),
              alignLabelWithHint: true,
            ),
            validator: (value) => validate.requiredText(value, "Description is required"),
          ),
          const SizedBox(height: 24),
          SizedBox(
            width: double.infinity,
            child: ElevatedButton.icon(
              onPressed: isSaving ? null : save,
              icon: const Icon(Icons.send_outlined),
              label: Text(isSaving ? "Sending..." : "Send application"),
            ),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    Widget body;
    if (loadError != null) {
      body = ErrorView(message: loadError!, onRetry: loadCities);
    } else if (cities == null) {
      body = const LoadingView();
    } else if (cities!.isEmpty) {
      body = const EmptyView(message: "There are no active cities. The application cannot be sent right now.", icon: Icons.block);
    } else {
      body = SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Card(child: Padding(padding: const EdgeInsets.all(20), child: buildForm())),
      );
    }
    return MasterScreen(title: "Tradesperson application", child: body);
  }
}
