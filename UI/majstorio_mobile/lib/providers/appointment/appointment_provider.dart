import 'package:majstorio_mobile/models/appointment/appointment.dart';
import 'package:majstorio_mobile/providers/base_provider.dart';

class AppointmentProvider extends BaseProvider<Appointment> {
  AppointmentProvider() : super("Appointments/mine", Appointment.fromJson);

  Future<void> complete(int id) async {
    await command("POST", "Appointments/$id/complete");
  }
}
