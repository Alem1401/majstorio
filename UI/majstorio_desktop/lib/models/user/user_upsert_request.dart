class UserUpsertRequest {
  final String userName;
  final String email;
  final String? phoneNumber;
  final String firstName;
  final String lastName;
  final String? profileImageUrl;
  final bool isActive;
  final String? role;

  UserUpsertRequest({
    required this.userName,
    required this.email,
    this.phoneNumber,
    required this.firstName,
    required this.lastName,
    this.profileImageUrl,
    this.isActive = true,
    this.role,
  });

  Map<String, dynamic> toJson() => {
    'userName': userName,
    'email': email,
    'phoneNumber': phoneNumber,
    'firstName': firstName,
    'lastName': lastName,
    'profileImageUrl': profileImageUrl,
    'isActive': isActive,
    'role': role,
  };
}
