import 'package:flutter/material.dart';
import 'package:majstorio_mobile/layouts/master_screen.dart';
import 'package:majstorio_mobile/models/appointment/appointment.dart';
import 'package:majstorio_mobile/models/reviews/review_upsert_request.dart';
import 'package:majstorio_mobile/providers/review/review_provider.dart';
import 'package:majstorio_mobile/utils/error_message.dart';
import 'package:majstorio_mobile/widgets/dialogs.dart';
import 'package:provider/provider.dart';

class ReviewForm extends StatefulWidget {
  const ReviewForm({super.key, required this.appointment});

  final Appointment appointment;

  @override
  State<ReviewForm> createState() => _ReviewFormState();
}

class _ReviewFormState extends State<ReviewForm> {
  late ReviewProvider provider;

  @override
  void initState() {
    provider = context.read<ReviewProvider>();
    super.initState();
  }

  @override
  void dispose() {
    commentController.dispose();
    super.dispose();
  }

  final commentController = TextEditingController();
  final key = GlobalKey<FormState>();
  int? rating;
  var isSaving = false;

  Future<void> save() async {
    if (!key.currentState!.validate()) return;

    var confirmed = await showConfirmDialog(
      context,
      "Send the rating $rating/5? It cannot be changed later.",
    );
    if (!confirmed || !mounted) return;

    setState(() {
      isSaving = true;
    });
    var comment = commentController.text.trim();
    try {
      var status = await provider.post(
        ReviewUpsertRequest(
          appointmentId: widget.appointment.id,
          rating: rating!,
          comment: comment.isEmpty ? null : comment,
        ),
      );
      if (!mounted) return;
      if (status == 200) {
        showMessage(context, "Thank you! The rating was saved.");
        Navigator.pop(context, true);
        return;
      }
      showMessage(
        context,
        status == 409 ? "This job was already rated." : "The rating was not saved. Try again.",
      );
    } catch (e) {
      if (!mounted) return;
      showMessage(context, exceptionText(e));
    }
    setState(() {
      isSaving = false;
    });
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: "Rate",
      child: SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Form(
          key: key,
          child: Column(
            children: [
              Text(widget.appointment.tradespersonName),
              const SizedBox(height: 16),
              DropdownButtonFormField<int>(
                initialValue: rating,
                decoration: const InputDecoration(labelText: "Your rating"),
                items: const [
                  DropdownMenuItem(value: 1, child: Text("1 - Poor")),
                  DropdownMenuItem(value: 2, child: Text("2 - Fair")),
                  DropdownMenuItem(value: 3, child: Text("3 - Good")),
                  DropdownMenuItem(value: 4, child: Text("4 - Very good")),
                  DropdownMenuItem(value: 5, child: Text("5 - Excellent")),
                ],
                onChanged: (value) {
                  setState(() {
                    rating = value;
                  });
                },
                validator: (value) => value == null ? "Choose a rating" : null,
              ),
              const SizedBox(height: 16),
              TextFormField(
                controller: commentController,
                maxLines: 4,
                maxLength: 2000,
                decoration: const InputDecoration(labelText: "Comment (optional)"),
              ),
              const SizedBox(height: 16),
              ElevatedButton(
                onPressed: isSaving ? null : save,
                child: Text(isSaving ? "Sending..." : "Send rating"),
              ),
              TextButton(
                onPressed: () {
                  Navigator.pop(context);
                },
                child: const Text("Cancel"),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
