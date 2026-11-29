class TradespersonProfile {
  final int id;
  final int userId;
  final String fullName;
  final String? profileImageUrl;
  final int cityId;
  final String cityName;
  final String description;
  final bool isApproved;
  final bool isActive;
  final double? averageRating;
  final int reviewCount;
  final int completedJobs;
  final double? minimumPrice;
  final double? maximumPrice;
  final List<String> categories;
  final List<String> recommendationReasons;

  TradespersonProfile({
    required this.id,
    required this.userId,
    required this.fullName,
    this.profileImageUrl,
    required this.cityId,
    required this.cityName,
    required this.description,
    required this.isApproved,
    required this.isActive,
    this.averageRating,
    required this.reviewCount,
    required this.completedJobs,
    this.minimumPrice,
    this.maximumPrice,
    required this.categories,
    this.recommendationReasons = const [],
  });

  String get recommendationText {
    var parts = <String>[];
    for (var reason in recommendationReasons) {
      if (reason == 'Category') parts.add("the category you are looking for");
      if (reason == 'City') parts.add("the city you are looking for");
      if (reason == 'Rating' && averageRating != null) {
        var label = averageRating! >= 4.5 ? "high rating" : "rating";
        parts.add("$label ${averageRating!.toStringAsFixed(1)}");
      }
      if (reason == 'Popularity') parts.add("popular for completed jobs");
    }
    return parts.isEmpty ? "Recommended: available tradesperson" : "Recommended: ${parts.join(', ')}";
  }

  factory TradespersonProfile.fromJson(Map<String, dynamic> json) {
    return TradespersonProfile(
      id: json['id'],
      userId: json['userId'] ?? 0,
      fullName: json['fullName'] ?? '',
      profileImageUrl: json['profileImageUrl'],
      cityId: json['cityId'] ?? 0,
      cityName: json['cityName'] ?? '',
      description: json['description'] ?? '',
      isApproved: json['isApproved'] ?? false,
      isActive: json['isActive'] ?? false,
      averageRating: (json['averageRating'] as num?)?.toDouble(),
      reviewCount: json['reviewCount'] ?? 0,
      completedJobs: json['completedJobs'] ?? 0,
      minimumPrice: (json['minimumPrice'] as num?)?.toDouble(),
      maximumPrice: (json['maximumPrice'] as num?)?.toDouble(),
      categories: ((json['categories'] ?? []) as List).cast<String>(),
      recommendationReasons: ((json['recommendationReasons'] ?? []) as List).cast<String>(),
    );
  }
}

class TradespersonService {
  final int id;
  final int serviceCategoryId;
  final String serviceCategoryName;
  final String name;
  final String description;
  final double minimumPrice;
  final double maximumPrice;
  final int estimatedDurationMinutes;

  TradespersonService({
    required this.id,
    required this.serviceCategoryId,
    required this.serviceCategoryName,
    required this.name,
    required this.description,
    required this.minimumPrice,
    required this.maximumPrice,
    required this.estimatedDurationMinutes,
  });

  factory TradespersonService.fromJson(Map<String, dynamic> json) {
    return TradespersonService(
      id: json['id'],
      serviceCategoryId: json['serviceCategoryId'],
      serviceCategoryName: json['serviceCategoryName'] ?? '',
      name: json['name'] ?? '',
      description: json['description'] ?? '',
      minimumPrice: (json['minimumPrice'] as num).toDouble(),
      maximumPrice: (json['maximumPrice'] as num).toDouble(),
      estimatedDurationMinutes: json['estimatedDurationMinutes'] ?? 0,
    );
  }
}

class ProfileReview {
  final int id;
  final String customerName;
  final int rating;
  final String? comment;

  ProfileReview({required this.id, required this.customerName, required this.rating, this.comment});

  factory ProfileReview.fromJson(Map<String, dynamic> json) {
    return ProfileReview(
      id: json['id'],
      customerName: json['customerName'] ?? '',
      rating: json['rating'] ?? 0,
      comment: json['comment'],
    );
  }
}

class TradespersonProfileDetail {
  final TradespersonProfile profile;
  final List<TradespersonService> services;
  final List<ProfileReview> latestReviews;
  final double? averageResponseHours;

  TradespersonProfileDetail({
    required this.profile,
    required this.services,
    required this.latestReviews,
    this.averageResponseHours,
  });

  Map<int, String> get serviceCategories => {
    for (var service in services) service.serviceCategoryId: service.serviceCategoryName,
  };

  factory TradespersonProfileDetail.fromJson(Map<String, dynamic> json) {
    return TradespersonProfileDetail(
      profile: TradespersonProfile.fromJson(json),
      averageResponseHours: (json['averageResponseHours'] as num?)?.toDouble(),
      services: ((json['services'] ?? []) as List)
          .map((service) => TradespersonService.fromJson(service))
          .toList(),
      latestReviews: ((json['latestReviews'] ?? []) as List)
          .map((review) => ProfileReview.fromJson(review))
          .toList(),
    );
  }
}
