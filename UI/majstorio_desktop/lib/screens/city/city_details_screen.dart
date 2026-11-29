import 'package:flutter/material.dart';
import 'package:majstorio_desktop/utils/validators.dart' as validate;
import 'package:majstorio_desktop/layouts/master_screen.dart';
import 'package:majstorio_desktop/models/city/city.dart';
import 'package:majstorio_desktop/models/city/city_upsert_request.dart';
import 'package:majstorio_desktop/providers/city/city_provider.dart';
import 'package:majstorio_desktop/theme/app_theme.dart';

import 'package:majstorio_desktop/widgets/dialogs.dart';
import 'package:majstorio_desktop/utils/error_message.dart';
import 'package:provider/provider.dart';

class CityDetailsScreen extends StatefulWidget {
  const CityDetailsScreen( {super.key,this.toUpdate,});

  final City? toUpdate;

  @override
  State<CityDetailsScreen> createState() => _CityDetailsScreenState();
}

class _CityDetailsScreenState extends State<CityDetailsScreen> {
  final _cityName = TextEditingController();
  late CityProvider _cityProvider;
  @override
  void initState() {
    _cityProvider = context.read<CityProvider>();
    if(widget.toUpdate != null){
      isActive = widget.toUpdate!.isActive;
      _cityName.text= widget.toUpdate!.name;
    }
    super.initState();
  }

  var isActive = true;
  final key = GlobalKey<FormState>();



  @override
  void dispose() {
    _cityName.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: "Add or Edit city",
      child: Center(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(24),
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 480),
            child: Card(
              child: Padding(
                padding: const EdgeInsets.all(32),
                child: Form(
                  key: key,
                  child: Column(
                    mainAxisSize: MainAxisSize.min,
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        children: [
                          Container(
                            padding: const EdgeInsets.all(12),
                            decoration: BoxDecoration(
                              color: AppTheme.goldSoft,
                              borderRadius: BorderRadius.circular(12),
                            ),
                            child: const Icon(
                              Icons.location_city_outlined,
                              color: AppTheme.ink,
                            ),
                          ),
                          const SizedBox(width: 16),
                          const Expanded(
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(
                                  "City details",
                                  style: TextStyle(
                                    fontSize: 20,
                                    fontWeight: FontWeight.w700,
                                    color: AppTheme.ink,
                                  ),
                                ),
                                SizedBox(height: 2),
                                Text(
                                  "Enter the name and status of the city.",
                                  style: TextStyle(color: AppTheme.textMuted),
                                ),
                              ],
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 24),
                      const Divider(),
                      const SizedBox(height: 24),
                      TextFormField(
                        controller: _cityName,
                        decoration: const InputDecoration(
                          labelText: "City name",
                          prefixIcon: Icon(Icons.place_outlined),
                        ),
                        validator: (value) => validate.requiredText(value, "City name", maxLength: 100),
                      ),
                      const SizedBox(height: 16),
                      Row(
                        children: [
                          Checkbox(
                            value: isActive,
                            semanticLabel: "Is active",
                            onChanged: (value) {
                              setState(() {
                                isActive = value ?? false;
                              });
                            },
                          ),
                          const Text("Active"),
                        ],
                      ),
                      const SizedBox(height: 24),
                      Align(
                        alignment: Alignment.centerRight,
                        child: ElevatedButton.icon(
                          onPressed: () async {
                            var isValid = key.currentState?.validate();
                            if (isValid != null && isValid == true) {
                              if(widget.toUpdate != null ){
                                var request = CityUpsertRequest(name: _cityName.text, isActive: isActive);
                                var statusCode = await _cityProvider.update(widget.toUpdate!.id, request);
                               if (!context.mounted) return;
                               if (statusCode == 200) {
                                 showMessage(context, "The city was updated.");
                                 Navigator.pop(context, true);
                               } else {
                                 // For example: the name is already used.
                                 showMessage(context, errorMessage("city", statusCode, conflict: "A city with this name already exists."));
                               }
                               
                              }
                              else{
                                var request = CityUpsertRequest(name: _cityName.text, isActive: isActive);
                                 var statusCode = await _cityProvider.post(request);
                                 if (!context.mounted) return;
                                 if (statusCode == 200) {
                                   showMessage(context, "The city was added.");
                                   Navigator.pop(context, true);
                                 } else {
                                   // For example: the name is already used.
                                   showMessage(context, errorMessage("city", statusCode, conflict: "A city with this name already exists."));
                                 }
                              }
                            }
                          },
                          icon: const Icon(Icons.add),
                          label: widget.toUpdate == null
                              ? const Text("Add")
                              : const Text("Update"),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
