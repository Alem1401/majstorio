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

// A customer applies to become a tradesperson. An administrator approves the application on the desktop.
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

    var confirmed = await showConfirmDialog(context, "Poslati prijavu za majstora?");
    if (!confirmed || !mounted) return;

    setState(() {
      isSaving = true;
    });
    try {
      await _profileProvider.insert(
        TradespersonProfileUpsertRequest(cityId: cityId!, description: _description.text.trim()),
      );
      if (!mounted) return;
      showMessage(context, "Prijava je poslana. Nakon odobrenja se ponovo prijavite.");
      Navigator.pop(context);
    } on ApiException catch (e) {
      if (!mounted) return;
      setState(() {
        isSaving = false;
      });
      showMessage(context, e.statusCode == 409 ? "Već ste poslali prijavu za majstora." : e.message);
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
            title: "Postani majstor",
            subtitle: "Administrator pregleda prijavu i odobrava profil.",
          ),
          const SizedBox(height: 24),
          const Divider(),
          const SizedBox(height: 24),
          DropdownButtonFormField<int>(
            initialValue: cityId,
            isExpanded: true,
            decoration: const InputDecoration(labelText: "Grad", prefixIcon: Icon(Icons.place_outlined)),
            items: [for (var city in cities!) DropdownMenuItem(value: city.id, child: Text(city.name))],
            onChanged: (value) => setState(() => cityId = value),
            validator: (value) => value == null ? "Odaberite grad" : null,
          ),
          const SizedBox(height: 16),
          TextFormField(
            controller: _description,
            minLines: 3,
            maxLines: 6,
            maxLength: 2000,
            decoration: const InputDecoration(
              labelText: "Opis poslova koje radite",
              prefixIcon: Icon(Icons.description_outlined),
              alignLabelWithHint: true,
            ),
            validator: (value) => validate.requiredText(value, "Opis je obavezan"),
          ),
          const SizedBox(height: 24),
          SizedBox(
            width: double.infinity,
            child: ElevatedButton.icon(
              onPressed: isSaving ? null : save,
              icon: const Icon(Icons.send_outlined),
              label: Text(isSaving ? "Slanje..." : "Pošalji prijavu"),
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
      body = const EmptyView(message: "Nema aktivnih gradova. Prijava se trenutno ne može poslati.", icon: Icons.block);
    } else {
      body = SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Card(child: Padding(padding: const EdgeInsets.all(20), child: buildForm())),
      );
    }
    return MasterScreen(title: "Prijava za majstora", child: body);
  }
}
