using Majstorio.Services.Enums;
using Microsoft.EntityFrameworkCore;

namespace Majstorio.Services.Database;

internal static class MajstorioSeed
{
    private static readonly DateTime CreatedAt = Utc(2026, 9, 1);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedReferenceData(modelBuilder);
        SeedUsersAndTradespeople(modelBuilder);
        SeedServiceRequests(modelBuilder);
        SeedPaymentsAndReviews(modelBuilder);
        SeedCommunication(modelBuilder);
    }

    private static void SeedReferenceData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>().HasData(
            new City { Id = 1, Name = "Mostar", IsActive = true, CreatedAtUtc = CreatedAt },
            new City { Id = 2, Name = "Sarajevo", IsActive = true, CreatedAtUtc = CreatedAt },
            new City { Id = 3, Name = "Tuzla", IsActive = true, CreatedAtUtc = CreatedAt },
            new City { Id = 4, Name = "Zenica", IsActive = true, CreatedAtUtc = CreatedAt },
            new City { Id = 5, Name = "Banja Luka", IsActive = true, CreatedAtUtc = CreatedAt },
            new City { Id = 6, Name = "Bihać", IsActive = false, CreatedAtUtc = CreatedAt });

        modelBuilder.Entity<ServiceCategory>().HasData(
            new ServiceCategory { Id = 1, Name = "Plumbing", IsActive = true, CreatedAtUtc = CreatedAt },
            new ServiceCategory { Id = 2, Name = "Electrical work", IsActive = true, CreatedAtUtc = CreatedAt },
            new ServiceCategory { Id = 3, Name = "Painting and decorating", IsActive = true, CreatedAtUtc = CreatedAt },
            new ServiceCategory { Id = 4, Name = "Carpentry", IsActive = true, CreatedAtUtc = CreatedAt },
            new ServiceCategory { Id = 5, Name = "Air conditioning", IsActive = true, CreatedAtUtc = CreatedAt });
    }

    private static void SeedUsersAndTradespeople(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationUser>().HasData(
            User(1, "desktop", "Admin", "Majstorio", UserRole.Administrator, null,
                "AQAAAAIAAYagAAAAEBBGGqubAIXYqW3JTh1/Utj+mMtkRvK/GuqPA8PPim+OSvWb90kV5OaaPcMppB/5lA=="),
            User(2, "mobile", "Amra", "Hadžić", UserRole.Customer, Portrait("women", 44),
                "AQAAAAIAAYagAAAAEEUaas66b6RVrb/BkPRWC9k2DDyWShuBvRbRHGbO9nl8bjEe2lhxB6tIX84UV2Zk3A=="),
            User(3, "tradesperson", "Emir", "Kovačević", UserRole.Tradesperson, Portrait("men", 32),
                "AQAAAAIAAYagAAAAEKVHL0y2uU7mJAG1c/ej5dj3tirb+WmRl1J33R+2JOwmaj680+5n08/oos99X9ZPKw=="),
            User(4, "electrician", "Dino", "Begić", UserRole.Tradesperson, Portrait("men", 45),
                "AQAAAAIAAYagAAAAEEOGFmwT/YdSOH6z9Vk3ONFVoc7DUARpncD2vEOATVaJtpyC4OhlemrSnetbuwSIrQ=="),
            User(5, "customer", "Lejla", "Mehić", UserRole.Customer, Portrait("women", 68),
                "AQAAAAIAAYagAAAAELNVqSykpf11uqqjphmj/0poyeILWPc0JLzdjv1Lhri2dM4m26r/PvlnLewlRKys2w=="),
            User(6, "applicant", "Haris", "Delić", UserRole.Customer, Portrait("men", 52),
                "AQAAAAIAAYagAAAAEOSljwE4MkHByKpBAxJm3ohfuTBQ6PH7ijQpr8e0A7zxLRO0rJgQcGdmFilmlCwzJQ=="),
            User(7, "painter", "Senad", "Hodžić", UserRole.Tradesperson, Portrait("men", 60),
                "AQAAAAIAAYagAAAAEIDx7tDXS7zdhAGfpbQf9EA6peIBEJvyK864fmOizbkcj93F/oTDBObr4dUto/u1IQ=="),
            User(8, "carpenter", "Mirza", "Alić", UserRole.Tradesperson, Portrait("men", 22),
                "AQAAAAIAAYagAAAAEB7gLzB8HLBvYD08pSuelrrNHpGPlGHzK/OD4iCarx5M23r5EzceVCmwK3G7Qmm9ZA=="),
            User(9, "acservice", "Adnan", "Mujić", UserRole.Tradesperson, Portrait("men", 75),
                "AQAAAAIAAYagAAAAEMPnnh8sY/31zUl6SJb6H/1a2Ic/1l7SoCaohz5vdkkgSpnXrZDrLch8C3l6x6rOjA=="),
            User(10, "plumber", "Kenan", "Softić", UserRole.Tradesperson, Portrait("men", 11),
                "AQAAAAIAAYagAAAAEEJiaDNVqBAapKxxYNMoU/un8p45RK9lcksKjOtZ33qHYpoCKyyJdJSBACfdX4lNwQ=="),
            User(11, "sara", "Sara", "Begović", UserRole.Customer, Portrait("women", 21),
                "AQAAAAIAAYagAAAAEAfoO4XYxx+EyOiHptWWjBiOkgeu9+HUB0SiWjUJpkM7i5WBQCcJZ3b1TxcDsnH63g=="),
            User(12, "tarik", "Tarik", "Omerović", UserRole.Customer, Portrait("men", 86),
                "AQAAAAIAAYagAAAAENpaMjRHIbW/d8VaKol+qqI4j5+6JDv+jpWGCoWZA/qdzEMpHrP072H1nrUwUQE+ng=="),
            User(13, "ena", "Ena", "Kurtović", UserRole.Customer, Portrait("women", 31),
                "AQAAAAIAAYagAAAAEFhF1Fqm/Hp82i3I3m0TIsFNr0pVcFwmxJ2M88PnAzr56mQSAMozG6BHSRZ1HSLJiA=="),
            User(14, "applicant2", "Adis", "Mehmedović", UserRole.Customer, Portrait("men", 36),
                "AQAAAAIAAYagAAAAECYg2jQp2GYxzg0zhpixZFN9q5nTBxtcMjPhg1VsEHqJgy/Wvwa6sfymaLCv84XL+g=="),
            User(15, "inactive", "Jasmin", "Halilović", UserRole.Customer, Portrait("men", 90),
                "AQAAAAIAAYagAAAAEFY6dawST4pq0zaHUqVAQKukyhxBUnhzatzaCz6r8JFeL1htOpN2G8ZlS2g9yZEFqg==", isActive: false));

        modelBuilder.Entity<TradespersonProfile>().HasData(
            Profile(1, 3, 1, "Plumber with 12 years of experience. Repairs, water heater replacement and air conditioner service.", true),
            Profile(2, 4, 2, "Licensed electrician. Installations, lighting and socket replacement.", true),
            Profile(3, 6, 1, "Painter and decorator, indoor and outdoor work.", false, Utc(2026, 10, 28)),
            Profile(4, 7, 1, "Painter with 15 years of experience. Walls, ceilings and facades.", true),
            Profile(5, 8, 2, "Carpenter. Custom furniture, doors and windows.", true),
            Profile(6, 9, 3, "Air conditioner installation and service, small electrical repairs.", true),
            Profile(7, 10, 3, "Plumber for bathrooms and kitchens, air conditioner cleaning.", true),
            Profile(8, 14, 4, "Carpenter for kitchen cabinets and wardrobes.", false, Utc(2026, 11, 22)));

        modelBuilder.Entity<TradespersonService>().HasData(
            Service(1, 1, 1, "Tap and water heater repair", "Fixing leaks, replacing taps and water heaters.", 30, 300, 90),
            Service(2, 1, 5, "Air conditioner service", "Cleaning, gas refill and regular service.", 50, 150, 60),
            Service(3, 2, 2, "Socket and switch replacement", "Replacing and installing sockets, switches and fuses.", 20, 80, 45),
            Service(4, 2, 2, "Lighting installation", "Mounting light fittings, LED strips and outdoor lights.", 40, 200, 120),
            Service(5, 3, 3, "Flat painting", "Plastering and painting rooms.", 100, 600, 480),
            Service(6, 4, 3, "Interior painting", "Walls and ceilings, two coats.", 120, 700, 480),
            Service(7, 4, 3, "Facade painting", "Cleaning and painting of house facades.", 400, 2500, 960),
            Service(8, 5, 4, "Custom furniture", "Wardrobes, shelves and tables made to measure.", 150, 1500, 480),
            Service(9, 5, 4, "Door and window repair", "Adjusting hinges, locks and seals.", 30, 200, 90),
            Service(10, 6, 5, "Air conditioner installation", "Installing indoor and outdoor units.", 150, 450, 180),
            Service(11, 6, 2, "Electrical repairs", "Small repairs of sockets and lights.", 25, 120, 60),
            Service(12, 7, 1, "Bathroom plumbing", "Sinks, showers and toilets.", 40, 400, 120),
            Service(13, 7, 5, "Air conditioner cleaning", "Cleaning and disinfection of indoor units.", 40, 90, 60),
            Service(14, 8, 4, "Kitchen cabinets", "Making and installing kitchen cabinets.", 300, 2000, 960));
    }

    private static void SeedServiceRequests(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ServiceRequest>().HasData(
            Request(1, 2, 1, 1, RequestStatus.Created, "The kitchen tap is leaking and needs replacing.", "Kralja Tvrtka 12",
                Utc(2027, 3, 10), 100, Utc(2026, 11, 1)),
            Request(2, 2, 1, 1, RequestStatus.AppointmentConfirmed, "Replace an 80 litre water heater.", "Kralja Tvrtka 12",
                Utc(2027, 2, 5), 300, Utc(2026, 10, 25)),
            Request(3, 5, 2, 2, RequestStatus.Completed, "Install a light fitting in the living room.", "Titova 45",
                Utc(2026, 10, 10), 150, Utc(2026, 10, 1)),
            Request(4, 2, 1, 5, RequestStatus.Cancelled, "Yearly air conditioner service.", "Kralja Tvrtka 12",
                Utc(2026, 10, 20), 120, Utc(2026, 10, 12)),
            Request(5, 11, 2, 4, RequestStatus.Completed, "Build a wardrobe for the bedroom.", "Ferhadija 8",
                Utc(2026, 10, 22), 500, Utc(2026, 10, 12)),
            Request(6, 12, 3, 5, RequestStatus.Completed, "Install a new air conditioner in the bedroom.", "Turalibegova 20",
                Utc(2026, 11, 5), 400, Utc(2026, 10, 25)),
            Request(7, 13, 1, 3, RequestStatus.Completed, "Paint two rooms and the hallway.", "Maršala Tita 100",
                Utc(2026, 11, 12), 350, Utc(2026, 11, 1)),
            Request(8, 12, 3, 5, RequestStatus.Created, "The air conditioner smells and needs cleaning.", "Turalibegova 20",
                Utc(2027, 3, 15), 150, Utc(2026, 11, 20)),
            Request(9, 13, 1, 1, RequestStatus.Created, "The bathroom sink is blocked.", "Maršala Tita 100",
                Utc(2027, 4, 2), 120, Utc(2026, 11, 25), targetProfileId: 1),
            Request(10, 11, 2, 2, RequestStatus.AppointmentConfirmed, "Replace three sockets in the kitchen.", "Ferhadija 8",
                Utc(2027, 1, 20), 100, Utc(2026, 11, 15)),
            Request(11, 5, 2, 4, RequestStatus.Cancelled, "Repair a balcony door that does not close.", "Titova 45",
                Utc(2026, 10, 30), 200, Utc(2026, 10, 5)),
            Request(12, 2, 1, 3, RequestStatus.Completed, "Paint the children's room.", "Kralja Tvrtka 12",
                Utc(2026, 11, 20), 250, Utc(2026, 11, 10)),
            Request(13, 5, 1, 1, RequestStatus.Completed, "A pipe under the sink is leaking.", "Braće Fejića 3",
                Utc(2026, 11, 8), 100, Utc(2026, 10, 28)));

        modelBuilder.Entity<Offer>().HasData(
            Offer(1, 1, 1, 80, Utc(2027, 3, 10), 60, OfferStatus.Pending, Utc(2026, 11, 2)),
            Offer(2, 2, 1, 250, Utc(2027, 2, 5), 120, OfferStatus.Accepted, Utc(2026, 10, 26), 2, Utc(2026, 10, 27)),
            Offer(3, 3, 2, 120, Utc(2026, 10, 10), 120, OfferStatus.Accepted, Utc(2026, 10, 2), 5, Utc(2026, 10, 3)),
            Offer(4, 4, 1, 90, Utc(2026, 10, 20), 60, OfferStatus.Accepted, Utc(2026, 10, 13), 2, Utc(2026, 10, 14)),
            Offer(5, 5, 5, 400, Utc(2026, 10, 22), 240, OfferStatus.Accepted, Utc(2026, 10, 13), 11, Utc(2026, 10, 14)),
            Offer(6, 6, 6, 350, Utc(2026, 11, 5), 180, OfferStatus.Accepted, Utc(2026, 10, 26), 12, Utc(2026, 10, 27)),
            Offer(7, 7, 4, 300, Utc(2026, 11, 12), 480, OfferStatus.Accepted, Utc(2026, 11, 2), 13, Utc(2026, 11, 3)),
            Offer(8, 8, 6, 120, Utc(2027, 3, 15), 120, OfferStatus.Pending, Utc(2026, 11, 21)),
            Offer(9, 8, 7, 95, Utc(2027, 3, 16), 90, OfferStatus.Pending, Utc(2026, 11, 22)),
            Offer(10, 10, 2, 70, Utc(2027, 1, 20), 60, OfferStatus.Accepted, Utc(2026, 11, 16), 11, Utc(2026, 11, 17)),
            Offer(11, 11, 5, 150, Utc(2026, 10, 30), 90, OfferStatus.Withdrawn, Utc(2026, 10, 6), 8, Utc(2026, 10, 8)),
            Offer(12, 12, 4, 220, Utc(2026, 11, 20), 300, OfferStatus.Accepted, Utc(2026, 11, 11), 2, Utc(2026, 11, 12)),
            Offer(13, 13, 1, 70, Utc(2026, 11, 8), 60, OfferStatus.Accepted, Utc(2026, 10, 29), 5, Utc(2026, 10, 30)));

        modelBuilder.Entity<Appointment>().HasData(
            Appointment(1, 2, AppointmentStatus.Confirmed, Utc(2027, 2, 5), 120, Utc(2026, 10, 27)),
            Appointment(2, 3, AppointmentStatus.Completed, Utc(2026, 10, 10), 120, Utc(2026, 10, 3)),
            Appointment(3, 4, AppointmentStatus.Cancelled, Utc(2026, 10, 20), 60, Utc(2026, 10, 14)),
            Appointment(4, 5, AppointmentStatus.Completed, Utc(2026, 10, 22), 240, Utc(2026, 10, 14)),
            Appointment(5, 6, AppointmentStatus.Completed, Utc(2026, 11, 5), 180, Utc(2026, 10, 27)),
            Appointment(6, 7, AppointmentStatus.Completed, Utc(2026, 11, 12), 480, Utc(2026, 11, 3)),
            Appointment(7, 10, AppointmentStatus.Confirmed, Utc(2027, 1, 20), 60, Utc(2026, 11, 17)),
            Appointment(8, 12, AppointmentStatus.Completed, Utc(2026, 11, 20), 300, Utc(2026, 11, 12)),
            Appointment(9, 13, AppointmentStatus.Completed, Utc(2026, 11, 8), 60, Utc(2026, 10, 30)));

        modelBuilder.Entity<StatusHistory>().HasData(
            Created(1, 1, 2, Utc(2026, 11, 1)),
            Created(2, 2, 2, Utc(2026, 10, 25)),
            Accepted(3, 2, 1, 2, Utc(2026, 10, 27)),
            Confirmed(4, 2, 1, 2, Utc(2026, 10, 27)),
            Created(5, 3, 5, Utc(2026, 10, 1)),
            Accepted(6, 3, 2, 5, Utc(2026, 10, 3)),
            Confirmed(7, 3, 2, 5, Utc(2026, 10, 3)),
            Completed(8, 3, 2, 4, Utc(2026, 10, 10, 11)),
            Created(9, 4, 2, Utc(2026, 10, 12)),
            Accepted(10, 4, 3, 2, Utc(2026, 10, 14)),
            Confirmed(11, 4, 3, 2, Utc(2026, 10, 14)),
            History(12, 4, 3, 2, RequestStatus.AppointmentConfirmed, RequestStatus.Cancelled, Utc(2026, 10, 18),
                AppointmentStatus.Confirmed, AppointmentStatus.Cancelled, "I sold the flat."),
            Created(13, 5, 11, Utc(2026, 10, 12)),
            Accepted(14, 5, 4, 11, Utc(2026, 10, 14)),
            Confirmed(15, 5, 4, 11, Utc(2026, 10, 14)),
            Completed(16, 5, 4, 8, Utc(2026, 10, 22, 13)),
            Created(17, 6, 12, Utc(2026, 10, 25)),
            Accepted(18, 6, 5, 12, Utc(2026, 10, 27)),
            Confirmed(19, 6, 5, 12, Utc(2026, 10, 27)),
            Completed(20, 6, 5, 9, Utc(2026, 11, 5, 12)),
            Created(21, 7, 13, Utc(2026, 11, 1)),
            Accepted(22, 7, 6, 13, Utc(2026, 11, 3)),
            Confirmed(23, 7, 6, 13, Utc(2026, 11, 3)),
            Completed(24, 7, 6, 7, Utc(2026, 11, 12, 17)),
            Created(25, 8, 12, Utc(2026, 11, 20)),
            Created(26, 9, 13, Utc(2026, 11, 25)),
            Created(27, 10, 11, Utc(2026, 11, 15)),
            Accepted(28, 10, 7, 11, Utc(2026, 11, 17)),
            Confirmed(29, 10, 7, 11, Utc(2026, 11, 17)),
            Created(30, 11, 5, Utc(2026, 10, 5)),
            History(31, 11, null, 5, RequestStatus.Created, RequestStatus.Cancelled, Utc(2026, 10, 9),
                note: "No longer needed."),
            Created(32, 12, 2, Utc(2026, 11, 10)),
            Accepted(33, 12, 8, 2, Utc(2026, 11, 12)),
            Confirmed(34, 12, 8, 2, Utc(2026, 11, 12)),
            Completed(35, 12, 8, 7, Utc(2026, 11, 20, 14)),
            Created(36, 13, 5, Utc(2026, 10, 28)),
            Accepted(37, 13, 9, 5, Utc(2026, 10, 30)),
            Confirmed(38, 13, 9, 5, Utc(2026, 10, 30)),
            Completed(39, 13, 9, 3, Utc(2026, 11, 8, 10)));
    }

    private static void SeedPaymentsAndReviews(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Payment>().HasData(
            Payment(1, 2, 120, Utc(2026, 10, 10, 12)),
            Payment(2, 3, 90, Utc(2026, 10, 15)),
            Payment(3, 4, 400, Utc(2026, 10, 22, 15)),
            Payment(4, 5, 350, Utc(2026, 11, 5, 14)),
            Payment(5, 6, 300, Utc(2026, 11, 12, 18)),
            Payment(6, 9, 70, Utc(2026, 11, 8, 12)));

        modelBuilder.Entity<Refund>().HasData(
            new Refund
            {
                Id = 1, PaymentId = 2, RequestedByUserId = 1, Amount = 90, Status = RefundStatus.Completed,
                Reason = "The appointment was cancelled before the work started.", PayPalRefundId = "SEED-REFUND-0001",
                IdempotencyKey = new Guid("6f1c2a4e-0a51-4c8e-9d7b-1a2b3c4d5e05"),
                ProcessedAtUtc = Utc(2026, 10, 18, 12), CreatedAtUtc = Utc(2026, 10, 18)
            });

        modelBuilder.Entity<Review>().HasData(
            Review(1, 2, 2, 5, 5, "Quick, neat and on time.", Utc(2026, 10, 11)),
            Review(2, 4, 5, 11, 4, "A beautiful wardrobe, finished a day later than agreed.", Utc(2026, 10, 23)),
            Review(3, 5, 6, 12, 5, "Professional installation, everything was cleaned up afterwards.", Utc(2026, 11, 6)),
            Review(4, 6, 4, 13, 4, "Good work for a fair price.", Utc(2026, 11, 13)),
            Review(5, 9, 1, 5, 5, "Fixed the leak in under an hour.", Utc(2026, 11, 9)));
    }

    private static void SeedCommunication(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>().HasData(
            Notification(1, 2, 2, true, Utc(2026, 10, 27, 12), "Appointment confirmed",
                "The water heater replacement is confirmed for 5 February 2027."),
            Notification(2, 3, 1, false, Utc(2026, 11, 1), "New request in your category",
                "A customer in Mostar needs a kitchen tap replaced."),
            Notification(3, 5, 3, false, Utc(2026, 10, 10, 11), "Job completed",
                "The light fitting is installed. Rate the tradesperson."),
            Notification(4, 2, 4, false, Utc(2026, 10, 18, 12), "Refund completed",
                "90.00 EUR was returned to your PayPal account."),
            Notification(5, 2, 1, false, Utc(2026, 11, 2), "New offer", "You received a new offer of 80.00 EUR."),
            Notification(6, 12, 8, false, Utc(2026, 11, 21), "New offer", "You received a new offer of 120.00 EUR."),
            Notification(7, 12, 8, false, Utc(2026, 11, 22), "New offer", "You received a new offer of 95.00 EUR."),
            Notification(8, 3, 9, false, Utc(2026, 11, 25), "New request for you",
                "A customer in Mostar sent you a request for a blocked sink."),
            Notification(9, 2, 12, false, Utc(2026, 11, 20, 14), "Job completed",
                "The tradesperson marked your job as completed."),
            Notification(10, 8, 11, true, Utc(2026, 10, 9), "Request cancelled",
                "A service request you are part of was cancelled."),
            Notification(11, 11, 10, false, Utc(2026, 11, 17), "Appointment confirmed", "Your appointment is confirmed."));

        modelBuilder.Entity<NewsPost>().HasData(
            News(1, "Welcome to Majstorio",
                "Find a trusted tradesperson in your city, compare offers and agree on an appointment in one place.",
                "handyman", Utc(2026, 10, 1)),
            News(2, "Get your air conditioner ready for winter",
                "A regular service before winter lowers power use and makes the unit last longer.",
                "airconditioner", Utc(2026, 10, 20)),
            News(3, "How to choose a good tradesperson",
                "Look at the rating, the number of completed jobs and the latest reviews before you accept an offer.",
                "tools", Utc(2026, 11, 5)),
            News(4, "Pay safely with PayPal",
                "After the job is completed you can pay in the app. The price is the one from the accepted offer.",
                "payment", Utc(2026, 11, 18)));

        modelBuilder.Entity<SearchLog>().HasData(
            Search(1, 2, 1, 1, null, 4, Utc(2026, 10, 24)),
            Search(2, 2, 1, 5, "air conditioner", null, Utc(2026, 10, 11)),
            Search(3, 5, 2, 2, "light fitting", null, Utc(2026, 9, 30)),
            Search(4, 11, 2, 4, "wardrobe", null, Utc(2026, 10, 11)),
            Search(5, 12, 3, 5, null, null, Utc(2026, 10, 24)),
            Search(6, 13, 1, 3, null, 4, Utc(2026, 10, 31)),
            Search(7, 12, 3, 1, null, null, Utc(2026, 11, 19)),
            Search(8, 13, 1, 1, "sink", null, Utc(2026, 11, 24)));
    }

    private static string Portrait(string gender, int number) =>
        $"https://randomuser.me/api/portraits/{gender}/{number}.jpg";

    private static ApplicationUser User(
        int id, string userName, string firstName, string lastName, UserRole role, string? photo, string passwordHash,
        bool isActive = true) => new()
    {
        Id = id,
        UserName = userName,
        Email = $"{userName}@majstorio.test",
        FirstName = firstName,
        LastName = lastName,
        Role = role,
        IsActive = isActive,
        ProfileImageUrl = photo,
        PasswordHash = passwordHash,
        NormalizedUserName = userName.ToUpperInvariant(),
        NormalizedEmail = $"{userName}@majstorio.test".ToUpperInvariant(),
        SecurityStamp = $"seed-security-{id}",
        ConcurrencyStamp = $"seed-concurrency-{id}",
        CreatedAtUtc = CreatedAt
    };

    private static TradespersonProfile Profile(
        int id, int userId, int cityId, string description, bool isApproved, DateTime? createdAtUtc = null) => new()
    {
        Id = id,
        UserId = userId,
        CityId = cityId,
        Description = description,
        IsActive = true,
        IsApproved = isApproved,
        ApprovedByUserId = isApproved ? 1 : null,
        ApprovedAtUtc = isApproved ? Utc(2026, 9, 2) : null,
        CreatedAtUtc = createdAtUtc ?? CreatedAt
    };

    private static TradespersonService Service(
        int id, int profileId, int categoryId, string name, string description,
        decimal minimumPrice, decimal maximumPrice, int durationMinutes) => new()
    {
        Id = id,
        TradespersonProfileId = profileId,
        ServiceCategoryId = categoryId,
        Name = name,
        Description = description,
        MinimumPrice = minimumPrice,
        MaximumPrice = maximumPrice,
        EstimatedDurationMinutes = durationMinutes,
        IsActive = true,
        CreatedAtUtc = CreatedAt
    };

    private static ServiceRequest Request(
        int id, int customerId, int cityId, int categoryId, RequestStatus status, string description, string address,
        DateTime desiredStartUtc, decimal maximumBudget, DateTime createdAtUtc, int? targetProfileId = null) => new()
    {
        Id = id,
        CustomerId = customerId,
        CityId = cityId,
        ServiceCategoryId = categoryId,
        Status = status,
        Description = description,
        Address = address,
        DesiredStartUtc = desiredStartUtc,
        MaximumBudget = maximumBudget,
        TargetTradespersonProfileId = targetProfileId,
        CreatedAtUtc = createdAtUtc
    };

    private static Offer Offer(
        int id, int requestId, int profileId, decimal price, DateTime proposedStartUtc, int durationMinutes,
        OfferStatus status, DateTime createdAtUtc, int? decidedByUserId = null, DateTime? decidedAtUtc = null) => new()
    {
        Id = id,
        ServiceRequestId = requestId,
        TradespersonProfileId = profileId,
        Price = price,
        ProposedStartUtc = proposedStartUtc,
        DurationMinutes = durationMinutes,
        Status = status,
        DecidedByUserId = decidedByUserId,
        DecidedAtUtc = decidedAtUtc,
        CreatedAtUtc = createdAtUtc
    };

    private static Appointment Appointment(
        int id, int offerId, AppointmentStatus status, DateTime startUtc, int durationMinutes, DateTime createdAtUtc) => new()
    {
        Id = id,
        OfferId = offerId,
        Status = status,
        StartUtc = startUtc,
        EndUtc = startUtc.AddMinutes(durationMinutes),
        CreatedAtUtc = createdAtUtc
    };

    private static StatusHistory Created(int id, int requestId, int customerId, DateTime atUtc) =>
        History(id, requestId, null, customerId, null, RequestStatus.Created, atUtc);

    private static StatusHistory Accepted(int id, int requestId, int appointmentId, int customerId, DateTime atUtc) =>
        History(id, requestId, appointmentId, customerId, RequestStatus.Created, RequestStatus.OfferAccepted, atUtc,
            null, AppointmentStatus.Pending);

    private static StatusHistory Confirmed(int id, int requestId, int appointmentId, int customerId, DateTime atUtc) =>
        History(id, requestId, appointmentId, customerId, RequestStatus.OfferAccepted, RequestStatus.AppointmentConfirmed,
            atUtc, AppointmentStatus.Pending, AppointmentStatus.Confirmed);

    private static StatusHistory Completed(int id, int requestId, int appointmentId, int tradespersonUserId, DateTime atUtc) =>
        History(id, requestId, appointmentId, tradespersonUserId, RequestStatus.AppointmentConfirmed, RequestStatus.Completed,
            atUtc, AppointmentStatus.Confirmed, AppointmentStatus.Completed);

    private static StatusHistory History(
        int id, int requestId, int? appointmentId, int changedByUserId,
        RequestStatus? previousStatus, RequestStatus newStatus, DateTime changedAtUtc,
        AppointmentStatus? previousAppointmentStatus = null, AppointmentStatus? newAppointmentStatus = null,
        string? note = null) => new()
    {
        Id = id,
        ServiceRequestId = requestId,
        AppointmentId = appointmentId,
        ChangedByUserId = changedByUserId,
        PreviousStatus = previousStatus,
        NewStatus = newStatus,
        PreviousAppointmentStatus = previousAppointmentStatus,
        NewAppointmentStatus = newAppointmentStatus,
        Note = note,
        ChangedAtUtc = changedAtUtc,
        CreatedAtUtc = changedAtUtc
    };

    private static Payment Payment(int id, int appointmentId, decimal amount, DateTime paidAtUtc) => new()
    {
        Id = id,
        AppointmentId = appointmentId,
        Amount = amount,
        CapturedAmount = amount,
        Currency = "EUR",
        Status = PaymentStatus.Paid,
        PayPalOrderId = $"SEED-ORDER-{id:0000}",
        PayPalCaptureId = $"SEED-CAPTURE-{id:0000}",
        CreateOrderRequestId = new Guid($"6f1c2a4e-0a51-4c8e-9d7b-0000000{id:00}001"),
        CaptureRequestId = new Guid($"6f1c2a4e-0a51-4c8e-9d7b-0000000{id:00}002"),
        PaidAtUtc = paidAtUtc,
        CreatedAtUtc = paidAtUtc.AddHours(-1)
    };

    private static Review Review(
        int id, int appointmentId, int profileId, int customerId, int rating, string comment, DateTime createdAtUtc) => new()
    {
        Id = id,
        AppointmentId = appointmentId,
        TradespersonProfileId = profileId,
        CustomerId = customerId,
        Rating = rating,
        Comment = comment,
        CreatedAtUtc = createdAtUtc
    };

    private static Notification Notification(
        int id, int userId, int requestId, bool isRead, DateTime createdAtUtc, string title, string message) => new()
    {
        Id = id,
        UserId = userId,
        ServiceRequestId = requestId,
        IsRead = isRead,
        EventId = new Guid($"8a7b6c5d-1e2f-4a3b-8c9d-0000000000{id:00}"),
        Title = title,
        Message = message,
        CreatedAtUtc = createdAtUtc
    };

    private static NewsPost News(int id, string title, string content, string imageTopic, DateTime publishedAtUtc) => new()
    {
        Id = id,
        AuthorId = 1,
        Title = title,
        Content = content,
        ImageUrl = $"https://loremflickr.com/800/450/{imageTopic}?lock={1000 + id}",
        PublishedAtUtc = publishedAtUtc,
        CreatedAtUtc = publishedAtUtc
    };

    private static SearchLog Search(
        int id, int userId, int cityId, int categoryId, string? query, decimal? minimumRating, DateTime searchedAtUtc) => new()
    {
        Id = id,
        UserId = userId,
        CityId = cityId,
        ServiceCategoryId = categoryId,
        Query = query,
        MinimumRating = minimumRating,
        SearchedAtUtc = searchedAtUtc,
        CreatedAtUtc = searchedAtUtc
    };

    private static DateTime Utc(int year, int month, int day, int hour = 9) =>
        new(year, month, day, hour, 0, 0, DateTimeKind.Utc);
}
