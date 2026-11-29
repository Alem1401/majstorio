using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Majstorio.Services.Migrations
{
    /// <inheritdoc />
    public partial class ExpandSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfileImageUrl",
                value: "https://randomuser.me/api/portraits/women/44.jpg");

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfileImageUrl",
                value: "https://randomuser.me/api/portraits/men/32.jpg");

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProfileImageUrl",
                value: "https://randomuser.me/api/portraits/men/45.jpg");

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 5,
                column: "ProfileImageUrl",
                value: "https://randomuser.me/api/portraits/women/68.jpg");

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 6,
                column: "ProfileImageUrl",
                value: "https://randomuser.me/api/portraits/men/52.jpg");

            migrationBuilder.InsertData(
                table: "ApplicationUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAtUtc", "Email", "EmailConfirmed", "FirstName", "IsActive", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PasswordResetTokenExpiresAtUtc", "PasswordResetTokenHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfileImageUrl", "Role", "SecurityStamp", "TokenVersion", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 7, 0, "seed-concurrency-7", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "painter@majstorio.test", false, "Senad", true, "Hodžić", false, null, "PAINTER@MAJSTORIO.TEST", "PAINTER", "AQAAAAIAAYagAAAAEIDx7tDXS7zdhAGfpbQf9EA6peIBEJvyK864fmOizbkcj93F/oTDBObr4dUto/u1IQ==", null, null, null, false, "https://randomuser.me/api/portraits/men/60.jpg", 1, "seed-security-7", 0, false, "painter" },
                    { 8, 0, "seed-concurrency-8", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "carpenter@majstorio.test", false, "Mirza", true, "Alić", false, null, "CARPENTER@MAJSTORIO.TEST", "CARPENTER", "AQAAAAIAAYagAAAAEB7gLzB8HLBvYD08pSuelrrNHpGPlGHzK/OD4iCarx5M23r5EzceVCmwK3G7Qmm9ZA==", null, null, null, false, "https://randomuser.me/api/portraits/men/22.jpg", 1, "seed-security-8", 0, false, "carpenter" },
                    { 9, 0, "seed-concurrency-9", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "acservice@majstorio.test", false, "Adnan", true, "Mujić", false, null, "ACSERVICE@MAJSTORIO.TEST", "ACSERVICE", "AQAAAAIAAYagAAAAEMPnnh8sY/31zUl6SJb6H/1a2Ic/1l7SoCaohz5vdkkgSpnXrZDrLch8C3l6x6rOjA==", null, null, null, false, "https://randomuser.me/api/portraits/men/75.jpg", 1, "seed-security-9", 0, false, "acservice" },
                    { 10, 0, "seed-concurrency-10", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "plumber@majstorio.test", false, "Kenan", true, "Softić", false, null, "PLUMBER@MAJSTORIO.TEST", "PLUMBER", "AQAAAAIAAYagAAAAEEJiaDNVqBAapKxxYNMoU/un8p45RK9lcksKjOtZ33qHYpoCKyyJdJSBACfdX4lNwQ==", null, null, null, false, "https://randomuser.me/api/portraits/men/11.jpg", 1, "seed-security-10", 0, false, "plumber" },
                    { 11, 0, "seed-concurrency-11", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "sara@majstorio.test", false, "Sara", true, "Begović", false, null, "SARA@MAJSTORIO.TEST", "SARA", "AQAAAAIAAYagAAAAEAfoO4XYxx+EyOiHptWWjBiOkgeu9+HUB0SiWjUJpkM7i5WBQCcJZ3b1TxcDsnH63g==", null, null, null, false, "https://randomuser.me/api/portraits/women/21.jpg", 0, "seed-security-11", 0, false, "sara" },
                    { 12, 0, "seed-concurrency-12", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "tarik@majstorio.test", false, "Tarik", true, "Omerović", false, null, "TARIK@MAJSTORIO.TEST", "TARIK", "AQAAAAIAAYagAAAAENpaMjRHIbW/d8VaKol+qqI4j5+6JDv+jpWGCoWZA/qdzEMpHrP072H1nrUwUQE+ng==", null, null, null, false, "https://randomuser.me/api/portraits/men/86.jpg", 0, "seed-security-12", 0, false, "tarik" },
                    { 13, 0, "seed-concurrency-13", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "ena@majstorio.test", false, "Ena", true, "Kurtović", false, null, "ENA@MAJSTORIO.TEST", "ENA", "AQAAAAIAAYagAAAAEFhF1Fqm/Hp82i3I3m0TIsFNr0pVcFwmxJ2M88PnAzr56mQSAMozG6BHSRZ1HSLJiA==", null, null, null, false, "https://randomuser.me/api/portraits/women/31.jpg", 0, "seed-security-13", 0, false, "ena" },
                    { 14, 0, "seed-concurrency-14", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "applicant2@majstorio.test", false, "Adis", true, "Mehmedović", false, null, "APPLICANT2@MAJSTORIO.TEST", "APPLICANT2", "AQAAAAIAAYagAAAAECYg2jQp2GYxzg0zhpixZFN9q5nTBxtcMjPhg1VsEHqJgy/Wvwa6sfymaLCv84XL+g==", null, null, null, false, "https://randomuser.me/api/portraits/men/36.jpg", 0, "seed-security-14", 0, false, "applicant2" },
                    { 15, 0, "seed-concurrency-15", new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "inactive@majstorio.test", false, "Jasmin", false, "Halilović", false, null, "INACTIVE@MAJSTORIO.TEST", "INACTIVE", "AQAAAAIAAYagAAAAEFY6dawST4pq0zaHUqVAQKukyhxBUnhzatzaCz6r8JFeL1htOpN2G8ZlS2g9yZEFqg==", null, null, null, false, "https://randomuser.me/api/portraits/men/90.jpg", 0, "seed-security-15", 0, false, "inactive" }
                });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndUtc", "StartUtc" },
                values: new object[] { new DateTime(2027, 2, 5, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 5, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "NewsPosts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "ImageUrl", "Title" },
                values: new object[] { "Find a trusted tradesperson in your city, compare offers and agree on an appointment in one place.", "https://loremflickr.com/800/450/handyman?lock=1001", "Welcome to Majstorio" });

            migrationBuilder.UpdateData(
                table: "NewsPosts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "ImageUrl", "Title" },
                values: new object[] { "A regular service before winter lowers power use and makes the unit last longer.", "https://loremflickr.com/800/450/airconditioner?lock=1002", "Get your air conditioner ready for winter" });

            migrationBuilder.InsertData(
                table: "NewsPosts",
                columns: new[] { "Id", "AuthorId", "Content", "CreatedAtUtc", "ImageUrl", "PublishedAtUtc", "Title" },
                values: new object[,]
                {
                    { 3, 1, "Look at the rating, the number of completed jobs and the latest reviews before you accept an offer.", new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), "https://loremflickr.com/800/450/tools?lock=1003", new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), "How to choose a good tradesperson" },
                    { 4, 1, "After the job is completed you can pay in the app. The price is the one from the accepted offer.", new DateTime(2026, 11, 18, 9, 0, 0, 0, DateTimeKind.Utc), "https://loremflickr.com/800/450/payment?lock=1004", new DateTime(2026, 11, 18, 9, 0, 0, 0, DateTimeKind.Utc), "Pay safely with PayPal" }
                });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000001"), "The water heater replacement is confirmed for 5 February 2027.", "Appointment confirmed" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000002"), "A customer in Mostar needs a kitchen tap replaced.", "New request in your category" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000003"), "The light fitting is installed. Rate the tradesperson.", "Job completed" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000004"), "90.00 EUR was returned to your PayPal account.", "Refund completed" });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAtUtc", "EventId", "IsRead", "Message", "ServiceRequestId", "Title", "UserId" },
                values: new object[] { 5, new DateTime(2026, 11, 2, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000005"), false, "You received a new offer of 80.00 EUR.", 1, "New offer", 2 });

            migrationBuilder.UpdateData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProposedStartUtc",
                value: new DateTime(2027, 3, 10, 9, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DecisionReason", "ProposedStartUtc" },
                values: new object[] { null, new DateTime(2027, 2, 5, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CaptureRequestId", "CreateOrderRequestId" },
                values: new object[] { new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000001002"), new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000001001") });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CaptureRequestId", "CreateOrderRequestId", "CreatedAtUtc" },
                values: new object[] { new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000002002"), new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000002001"), new DateTime(2026, 10, 15, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Refunds",
                keyColumn: "Id",
                keyValue: 1,
                column: "Reason",
                value: "The appointment was cancelled before the work started.");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1,
                column: "Comment",
                value: "Quick, neat and on time.");

            migrationBuilder.UpdateData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 2,
                column: "Query",
                value: "air conditioner");

            migrationBuilder.UpdateData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 3,
                column: "Query",
                value: "light fitting");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Plumbing");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Electrical work");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Painting and decorating");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Carpentry");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Air conditioning");

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "DesiredStartUtc" },
                values: new object[] { "The kitchen tap is leaking and needs replacing.", new DateTime(2027, 3, 10, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "DesiredStartUtc" },
                values: new object[] { "Replace an 80 litre water heater.", new DateTime(2027, 2, 5, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Install a light fitting in the living room.");

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Yearly air conditioner service.");

            migrationBuilder.InsertData(
                table: "ServiceRequests",
                columns: new[] { "Id", "Address", "CityId", "CreatedAtUtc", "CustomerId", "Description", "DesiredStartUtc", "MaximumBudget", "ServiceCategoryId", "Status", "TargetTradespersonProfileId" },
                values: new object[,]
                {
                    { 11, "Titova 45", 2, new DateTime(2026, 10, 5, 9, 0, 0, 0, DateTimeKind.Utc), 5, "Repair a balcony door that does not close.", new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 200m, 4, 4, null },
                    { 12, "Kralja Tvrtka 12", 1, new DateTime(2026, 11, 10, 9, 0, 0, 0, DateTimeKind.Utc), 2, "Paint the children's room.", new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), 250m, 3, 3, null },
                    { 13, "Braće Fejića 3", 1, new DateTime(2026, 10, 28, 9, 0, 0, 0, DateTimeKind.Utc), 5, "A pipe under the sink is leaking.", new DateTime(2026, 11, 8, 9, 0, 0, 0, DateTimeKind.Utc), 100m, 1, 3, null }
                });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AppointmentId", "NewAppointmentStatus" },
                values: new object[] { 1, 0 });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc" },
                values: new object[] { new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AppointmentId", "NewAppointmentStatus" },
                values: new object[] { 2, 0 });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc" },
                values: new object[] { new DateTime(2026, 10, 3, 9, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 3, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AppointmentId", "NewAppointmentStatus" },
                values: new object[] { 3, 0 });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc" },
                values: new object[] { new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 12,
                column: "Note",
                value: "I sold the flat.");

            migrationBuilder.UpdateData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Plumber with 12 years of experience. Repairs, water heater replacement and air conditioner service.");

            migrationBuilder.UpdateData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Licensed electrician. Installations, lighting and socket replacement.");

            migrationBuilder.UpdateData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Painter and decorator, indoor and outdoor work.");

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Fixing leaks, replacing taps and water heaters.", "Tap and water heater repair" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Cleaning, gas refill and regular service.", "Air conditioner service" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Replacing and installing sockets, switches and fuses.", "Socket and switch replacement" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Mounting light fittings, LED strips and outdoor lights.", "Lighting installation" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Plastering and painting rooms.", "Flat painting" });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAtUtc", "EventId", "IsRead", "Message", "ServiceRequestId", "Title", "UserId" },
                values: new object[,]
                {
                    { 9, new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000009"), false, "The tradesperson marked your job as completed.", 12, "Job completed", 2 },
                    { 10, new DateTime(2026, 10, 9, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000010"), true, "A service request you are part of was cancelled.", 11, "Request cancelled", 8 }
                });

            migrationBuilder.InsertData(
                table: "Offers",
                columns: new[] { "Id", "CreatedAtUtc", "DecidedAtUtc", "DecidedByUserId", "DecisionReason", "DurationMinutes", "Price", "ProposedStartUtc", "ServiceRequestId", "Status", "TradespersonProfileId" },
                values: new object[] { 13, new DateTime(2026, 10, 29, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 5, null, 60, 70m, new DateTime(2026, 11, 8, 9, 0, 0, 0, DateTimeKind.Utc), 13, 1, 1 });

            migrationBuilder.InsertData(
                table: "SearchLogs",
                columns: new[] { "Id", "AvailableFromUtc", "AvailableToUtc", "CityId", "CreatedAtUtc", "MinimumRating", "Query", "SearchedAtUtc", "ServiceCategoryId", "UserId" },
                values: new object[,]
                {
                    { 4, null, null, 2, new DateTime(2026, 10, 11, 9, 0, 0, 0, DateTimeKind.Utc), null, "wardrobe", new DateTime(2026, 10, 11, 9, 0, 0, 0, DateTimeKind.Utc), 4, 11 },
                    { 5, null, null, 3, new DateTime(2026, 10, 24, 9, 0, 0, 0, DateTimeKind.Utc), null, null, new DateTime(2026, 10, 24, 9, 0, 0, 0, DateTimeKind.Utc), 5, 12 },
                    { 6, null, null, 1, new DateTime(2026, 10, 31, 9, 0, 0, 0, DateTimeKind.Utc), 4m, null, new DateTime(2026, 10, 31, 9, 0, 0, 0, DateTimeKind.Utc), 3, 13 },
                    { 7, null, null, 3, new DateTime(2026, 11, 19, 9, 0, 0, 0, DateTimeKind.Utc), null, null, new DateTime(2026, 11, 19, 9, 0, 0, 0, DateTimeKind.Utc), 1, 12 },
                    { 8, null, null, 1, new DateTime(2026, 11, 24, 9, 0, 0, 0, DateTimeKind.Utc), null, "sink", new DateTime(2026, 11, 24, 9, 0, 0, 0, DateTimeKind.Utc), 1, 13 }
                });

            migrationBuilder.InsertData(
                table: "ServiceRequests",
                columns: new[] { "Id", "Address", "CityId", "CreatedAtUtc", "CustomerId", "Description", "DesiredStartUtc", "MaximumBudget", "ServiceCategoryId", "Status", "TargetTradespersonProfileId" },
                values: new object[,]
                {
                    { 5, "Ferhadija 8", 2, new DateTime(2026, 10, 12, 9, 0, 0, 0, DateTimeKind.Utc), 11, "Build a wardrobe for the bedroom.", new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), 500m, 4, 3, null },
                    { 6, "Turalibegova 20", 3, new DateTime(2026, 10, 25, 9, 0, 0, 0, DateTimeKind.Utc), 12, "Install a new air conditioner in the bedroom.", new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), 400m, 5, 3, null },
                    { 7, "Maršala Tita 100", 1, new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Utc), 13, "Paint two rooms and the hallway.", new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 350m, 3, 3, null },
                    { 8, "Turalibegova 20", 3, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), 12, "The air conditioner smells and needs cleaning.", new DateTime(2027, 3, 15, 9, 0, 0, 0, DateTimeKind.Utc), 150m, 5, 0, null },
                    { 9, "Maršala Tita 100", 1, new DateTime(2026, 11, 25, 9, 0, 0, 0, DateTimeKind.Utc), 13, "The bathroom sink is blocked.", new DateTime(2027, 4, 2, 9, 0, 0, 0, DateTimeKind.Utc), 120m, 1, 0, 1 },
                    { 10, "Ferhadija 8", 2, new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), 11, "Replace three sockets in the kitchen.", new DateTime(2027, 1, 20, 9, 0, 0, 0, DateTimeKind.Utc), 100m, 2, 2, null }
                });

            migrationBuilder.InsertData(
                table: "StatusHistories",
                columns: new[] { "Id", "AppointmentId", "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc", "NewAppointmentStatus", "NewStatus", "Note", "PreviousAppointmentStatus", "PreviousStatus", "ServiceRequestId" },
                values: new object[,]
                {
                    { 30, null, new DateTime(2026, 10, 5, 9, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 5, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 11 },
                    { 31, null, new DateTime(2026, 10, 9, 9, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 9, 9, 0, 0, 0, DateTimeKind.Utc), null, 4, "No longer needed.", null, 0, 11 },
                    { 32, null, new DateTime(2026, 11, 10, 9, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 11, 10, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 12 },
                    { 36, null, new DateTime(2026, 10, 28, 9, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 28, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 13 }
                });

            migrationBuilder.InsertData(
                table: "TradespersonProfiles",
                columns: new[] { "Id", "ApprovedAtUtc", "ApprovedByUserId", "CityId", "CreatedAtUtc", "Description", "IsActive", "IsApproved", "UserId" },
                values: new object[,]
                {
                    { 4, new DateTime(2026, 9, 2, 9, 0, 0, 0, DateTimeKind.Utc), 1, 1, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Painter with 15 years of experience. Walls, ceilings and facades.", true, true, 7 },
                    { 5, new DateTime(2026, 9, 2, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Carpenter. Custom furniture, doors and windows.", true, true, 8 },
                    { 6, new DateTime(2026, 9, 2, 9, 0, 0, 0, DateTimeKind.Utc), 1, 3, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Air conditioner installation and service, small electrical repairs.", true, true, 9 },
                    { 7, new DateTime(2026, 9, 2, 9, 0, 0, 0, DateTimeKind.Utc), 1, 3, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Plumber for bathrooms and kitchens, air conditioner cleaning.", true, true, 10 },
                    { 8, null, null, 4, new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), "Carpenter for kitchen cabinets and wardrobes.", true, false, 14 }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "CreatedAtUtc", "EndUtc", "OfferId", "StartUtc", "Status" },
                values: new object[] { 9, new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 8, 10, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 11, 8, 9, 0, 0, 0, DateTimeKind.Utc), 3 });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAtUtc", "EventId", "IsRead", "Message", "ServiceRequestId", "Title", "UserId" },
                values: new object[,]
                {
                    { 6, new DateTime(2026, 11, 21, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000006"), false, "You received a new offer of 120.00 EUR.", 8, "New offer", 12 },
                    { 7, new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000007"), false, "You received a new offer of 95.00 EUR.", 8, "New offer", 12 },
                    { 8, new DateTime(2026, 11, 25, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000008"), false, "A customer in Mostar sent you a request for a blocked sink.", 9, "New request for you", 3 },
                    { 11, new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), new Guid("8a7b6c5d-1e2f-4a3b-8c9d-000000000011"), false, "Your appointment is confirmed.", 10, "Appointment confirmed", 11 }
                });

            migrationBuilder.InsertData(
                table: "Offers",
                columns: new[] { "Id", "CreatedAtUtc", "DecidedAtUtc", "DecidedByUserId", "DecisionReason", "DurationMinutes", "Price", "ProposedStartUtc", "ServiceRequestId", "Status", "TradespersonProfileId" },
                values: new object[,]
                {
                    { 5, new DateTime(2026, 10, 13, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), 11, null, 240, 400m, new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), 5, 1, 5 },
                    { 6, new DateTime(2026, 10, 26, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), 12, null, 180, 350m, new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), 6, 1, 6 },
                    { 7, new DateTime(2026, 11, 2, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), 13, null, 480, 300m, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 7, 1, 4 },
                    { 8, new DateTime(2026, 11, 21, 9, 0, 0, 0, DateTimeKind.Utc), null, null, null, 120, 120m, new DateTime(2027, 3, 15, 9, 0, 0, 0, DateTimeKind.Utc), 8, 0, 6 },
                    { 9, new DateTime(2026, 11, 22, 9, 0, 0, 0, DateTimeKind.Utc), null, null, null, 90, 95m, new DateTime(2027, 3, 16, 9, 0, 0, 0, DateTimeKind.Utc), 8, 0, 7 },
                    { 10, new DateTime(2026, 11, 16, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), 11, null, 60, 70m, new DateTime(2027, 1, 20, 9, 0, 0, 0, DateTimeKind.Utc), 10, 1, 2 },
                    { 11, new DateTime(2026, 10, 6, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 8, 9, 0, 0, 0, DateTimeKind.Utc), 8, null, 90, 150m, new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 11, 3, 5 },
                    { 12, new DateTime(2026, 11, 11, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 2, null, 300, 220m, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), 12, 1, 4 }
                });

            migrationBuilder.InsertData(
                table: "StatusHistories",
                columns: new[] { "Id", "AppointmentId", "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc", "NewAppointmentStatus", "NewStatus", "Note", "PreviousAppointmentStatus", "PreviousStatus", "ServiceRequestId" },
                values: new object[,]
                {
                    { 13, null, new DateTime(2026, 10, 12, 9, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 10, 12, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 5 },
                    { 17, null, new DateTime(2026, 10, 25, 9, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 10, 25, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 6 },
                    { 21, null, new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 7 },
                    { 25, null, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 8 },
                    { 26, null, new DateTime(2026, 11, 25, 9, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 11, 25, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 9 },
                    { 27, null, new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), null, 0, null, null, null, 10 }
                });

            migrationBuilder.InsertData(
                table: "TradespersonServices",
                columns: new[] { "Id", "CreatedAtUtc", "Description", "EstimatedDurationMinutes", "IsActive", "MaximumPrice", "MinimumPrice", "Name", "ServiceCategoryId", "TradespersonProfileId" },
                values: new object[,]
                {
                    { 6, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Walls and ceilings, two coats.", 480, true, 700m, 120m, "Interior painting", 3, 4 },
                    { 7, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Cleaning and painting of house facades.", 960, true, 2500m, 400m, "Facade painting", 3, 4 },
                    { 8, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Wardrobes, shelves and tables made to measure.", 480, true, 1500m, 150m, "Custom furniture", 4, 5 },
                    { 9, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Adjusting hinges, locks and seals.", 90, true, 200m, 30m, "Door and window repair", 4, 5 },
                    { 10, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Installing indoor and outdoor units.", 180, true, 450m, 150m, "Air conditioner installation", 5, 6 },
                    { 11, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Small repairs of sockets and lights.", 60, true, 120m, 25m, "Electrical repairs", 2, 6 },
                    { 12, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Sinks, showers and toilets.", 120, true, 400m, 40m, "Bathroom plumbing", 1, 7 },
                    { 13, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Cleaning and disinfection of indoor units.", 60, true, 90m, 40m, "Air conditioner cleaning", 5, 7 },
                    { 14, new DateTime(2026, 9, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Making and installing kitchen cabinets.", 960, true, 2000m, 300m, "Kitchen cabinets", 4, 8 }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "CreatedAtUtc", "EndUtc", "OfferId", "StartUtc", "Status" },
                values: new object[,]
                {
                    { 4, new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 22, 13, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 22, 9, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 5, new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 6, new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 6, new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 17, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 7, new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 20, 10, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2027, 1, 20, 9, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 8, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Utc), 3 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "AppointmentId", "CaptureRequestId", "CapturedAmount", "CreateOrderRequestId", "CreatedAtUtc", "Currency", "PaidAtUtc", "PayPalCaptureId", "PayPalOrderId", "Status" },
                values: new object[] { 6, 70m, 9, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000006002"), 70m, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000006001"), new DateTime(2026, 11, 8, 11, 0, 0, 0, DateTimeKind.Utc), "EUR", new DateTime(2026, 11, 8, 12, 0, 0, 0, DateTimeKind.Utc), "SEED-CAPTURE-0006", "SEED-ORDER-0006", 1 });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "AppointmentId", "Comment", "CreatedAtUtc", "CustomerId", "Rating", "TradespersonProfileId" },
                values: new object[] { 5, 9, "Fixed the leak in under an hour.", new DateTime(2026, 11, 9, 9, 0, 0, 0, DateTimeKind.Utc), 5, 5, 1 });

            migrationBuilder.InsertData(
                table: "StatusHistories",
                columns: new[] { "Id", "AppointmentId", "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc", "NewAppointmentStatus", "NewStatus", "Note", "PreviousAppointmentStatus", "PreviousStatus", "ServiceRequestId" },
                values: new object[,]
                {
                    { 37, 9, new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 0, 1, null, null, 0, 13 },
                    { 38, 9, new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 10, 30, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, 0, 1, 13 },
                    { 39, 9, new DateTime(2026, 11, 8, 10, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 11, 8, 10, 0, 0, 0, DateTimeKind.Utc), 3, 3, null, 1, 2, 13 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "AppointmentId", "CaptureRequestId", "CapturedAmount", "CreateOrderRequestId", "CreatedAtUtc", "Currency", "PaidAtUtc", "PayPalCaptureId", "PayPalOrderId", "Status" },
                values: new object[,]
                {
                    { 3, 400m, 4, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000003002"), 400m, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000003001"), new DateTime(2026, 10, 22, 14, 0, 0, 0, DateTimeKind.Utc), "EUR", new DateTime(2026, 10, 22, 15, 0, 0, 0, DateTimeKind.Utc), "SEED-CAPTURE-0003", "SEED-ORDER-0003", 1 },
                    { 4, 350m, 5, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000004002"), 350m, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000004001"), new DateTime(2026, 11, 5, 13, 0, 0, 0, DateTimeKind.Utc), "EUR", new DateTime(2026, 11, 5, 14, 0, 0, 0, DateTimeKind.Utc), "SEED-CAPTURE-0004", "SEED-ORDER-0004", 1 },
                    { 5, 300m, 6, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000005002"), 300m, new Guid("6f1c2a4e-0a51-4c8e-9d7b-000000005001"), new DateTime(2026, 11, 12, 17, 0, 0, 0, DateTimeKind.Utc), "EUR", new DateTime(2026, 11, 12, 18, 0, 0, 0, DateTimeKind.Utc), "SEED-CAPTURE-0005", "SEED-ORDER-0005", 1 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "AppointmentId", "Comment", "CreatedAtUtc", "CustomerId", "Rating", "TradespersonProfileId" },
                values: new object[,]
                {
                    { 2, 4, "A beautiful wardrobe, finished a day later than agreed.", new DateTime(2026, 10, 23, 9, 0, 0, 0, DateTimeKind.Utc), 11, 4, 5 },
                    { 3, 5, "Professional installation, everything was cleaned up afterwards.", new DateTime(2026, 11, 6, 9, 0, 0, 0, DateTimeKind.Utc), 12, 5, 6 },
                    { 4, 6, "Good work for a fair price.", new DateTime(2026, 11, 13, 9, 0, 0, 0, DateTimeKind.Utc), 13, 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "StatusHistories",
                columns: new[] { "Id", "AppointmentId", "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc", "NewAppointmentStatus", "NewStatus", "Note", "PreviousAppointmentStatus", "PreviousStatus", "ServiceRequestId" },
                values: new object[,]
                {
                    { 14, 4, new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), 0, 1, null, null, 0, 5 },
                    { 15, 4, new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 10, 14, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, 0, 1, 5 },
                    { 16, 4, new DateTime(2026, 10, 22, 13, 0, 0, 0, DateTimeKind.Utc), 8, new DateTime(2026, 10, 22, 13, 0, 0, 0, DateTimeKind.Utc), 3, 3, null, 1, 2, 5 },
                    { 18, 5, new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), 0, 1, null, null, 0, 6 },
                    { 19, 5, new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 10, 27, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, 0, 1, 6 },
                    { 20, 5, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 9, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 3, 3, null, 1, 2, 6 },
                    { 22, 6, new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), 0, 1, null, null, 0, 7 },
                    { 23, 6, new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 11, 3, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, 0, 1, 7 },
                    { 24, 6, new DateTime(2026, 11, 12, 17, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 11, 12, 17, 0, 0, 0, DateTimeKind.Utc), 3, 3, null, 1, 2, 7 },
                    { 28, 7, new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), 0, 1, null, null, 0, 10 },
                    { 29, 7, new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 11, 17, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, 0, 1, 10 },
                    { 33, 8, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 0, 1, null, null, 0, 12 },
                    { 34, 8, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 11, 12, 9, 0, 0, 0, DateTimeKind.Utc), 1, 2, null, 0, 1, 12 },
                    { 35, 8, new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc), 3, 3, null, 1, 2, 12 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "NewsPosts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "NewsPosts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfileImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfileImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProfileImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 5,
                column: "ProfileImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "ApplicationUsers",
                keyColumn: "Id",
                keyValue: 6,
                column: "ProfileImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EndUtc", "StartUtc" },
                values: new object[] { new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 5, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "NewsPosts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "ImageUrl", "Title" },
                values: new object[] { "Pronađite provjerenog majstora u svom gradu, uporedite ponude i dogovorite termin na jednom mjestu.", "https://picsum.photos/seed/majstorio-welcome/800/450", "Dobrodošli u Majstorio" });

            migrationBuilder.UpdateData(
                table: "NewsPosts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "ImageUrl", "Title" },
                values: new object[] { "Redovan servis klima uređaja prije zime smanjuje potrošnju struje i produžava vijek uređaja.", "https://picsum.photos/seed/majstorio-ac/800/450", "Pripremite klima uređaj za zimu" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-0e1f2a3b4c01"), "Termin za zamjenu bojlera potvrđen je za 5. decembar u 9:00.", "Termin potvrđen" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-0e1f2a3b4c02"), "Kupac u Mostaru traži zamjenu slavine.", "Novi zahtjev u vašoj kategoriji" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-0e1f2a3b4c03"), "Ugradnja lustera je završena. Ocijenite majstora.", "Usluga završena" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "EventId", "Message", "Title" },
                values: new object[] { new Guid("8a7b6c5d-1e2f-4a3b-8c9d-0e1f2a3b4c04"), "Iznos od 90 EUR vraćen je na vaš PayPal račun.", "Povrat novca izvršen" });

            migrationBuilder.UpdateData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProposedStartUtc",
                value: new DateTime(2026, 12, 10, 9, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Offers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DecisionReason", "ProposedStartUtc" },
                values: new object[] { "Najbolja ponuda.", new DateTime(2026, 12, 5, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CaptureRequestId", "CreateOrderRequestId" },
                values: new object[] { new Guid("6f1c2a4e-0a51-4c8e-9d7b-1a2b3c4d5e02"), new Guid("6f1c2a4e-0a51-4c8e-9d7b-1a2b3c4d5e01") });

            migrationBuilder.UpdateData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CaptureRequestId", "CreateOrderRequestId", "CreatedAtUtc" },
                values: new object[] { new Guid("6f1c2a4e-0a51-4c8e-9d7b-1a2b3c4d5e04"), new Guid("6f1c2a4e-0a51-4c8e-9d7b-1a2b3c4d5e03"), new DateTime(2026, 10, 15, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Refunds",
                keyColumn: "Id",
                keyValue: 1,
                column: "Reason",
                value: "Termin je otkazan prije izvođenja radova.");

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1,
                column: "Comment",
                value: "Brzo, uredno i tačno na vrijeme.");

            migrationBuilder.UpdateData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 2,
                column: "Query",
                value: "klima");

            migrationBuilder.UpdateData(
                table: "SearchLogs",
                keyColumn: "Id",
                keyValue: 3,
                column: "Query",
                value: "luster");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Vodoinstalaterski radovi");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Elektroinstalacije");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Molersko-farbarski radovi");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Stolarija");

            migrationBuilder.UpdateData(
                table: "ServiceCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Klima uređaji");

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "DesiredStartUtc" },
                values: new object[] { "Curi slavina u kuhinji, potrebna zamjena.", new DateTime(2026, 12, 10, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "DesiredStartUtc" },
                values: new object[] { "Zamjena bojlera od 80 litara.", new DateTime(2026, 12, 5, 9, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Ugradnja lustera u dnevnom boravku.");

            migrationBuilder.UpdateData(
                table: "ServiceRequests",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Godišnji servis klima uređaja.");

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AppointmentId", "NewAppointmentStatus" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc" },
                values: new object[] { new DateTime(2026, 10, 27, 12, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 10, 27, 12, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AppointmentId", "NewAppointmentStatus" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc" },
                values: new object[] { new DateTime(2026, 10, 3, 12, 0, 0, 0, DateTimeKind.Utc), 4, new DateTime(2026, 10, 3, 12, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AppointmentId", "NewAppointmentStatus" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "ChangedAtUtc", "ChangedByUserId", "CreatedAtUtc" },
                values: new object[] { new DateTime(2026, 10, 14, 12, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 10, 14, 12, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "StatusHistories",
                keyColumn: "Id",
                keyValue: 12,
                column: "Note",
                value: "Kupac je otkazao termin.");

            migrationBuilder.UpdateData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Vodoinstalater s 12 godina iskustva. Popravke, zamjena bojlera i servis klima uređaja.");

            migrationBuilder.UpdateData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Licencirani električar. Instalacije, rasvjeta i zamjena utičnica.");

            migrationBuilder.UpdateData(
                table: "TradespersonProfiles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Moler i farbar, unutrašnji i vanjski radovi.");

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Otklanjanje curenja, zamjena slavina i bojlera.", "Popravka slavina i bojlera" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Čišćenje, dopuna plina i redovni servis.", "Servis klima uređaja" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Zamjena i ugradnja utičnica, prekidača i osigurača.", "Zamjena utičnica i prekidača" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Montaža lustera, LED traka i vanjske rasvjete.", "Ugradnja rasvjete" });

            migrationBuilder.UpdateData(
                table: "TradespersonServices",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Gletovanje i krečenje prostorija.", "Krečenje stanova" });
        }
    }
}
