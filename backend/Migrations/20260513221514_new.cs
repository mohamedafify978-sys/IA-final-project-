using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Eventra.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdminLevel = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Admins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RelatedEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RelatedEntityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PreferredCategories = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Participants_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Organizers",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BankAccountInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedByAdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    BlockedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BlockedReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizers", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Organizers_Admins_ApprovedByAdminId",
                        column: x => x.ApprovedByAdminId,
                        principalTable: "Admins",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_Organizers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    VenueName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    AvailableTickets = table.Column<int>(type: "int", nullable: false),
                    TicketPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.EventId);
                    table.CheckConstraint("CK_Events_Capacity", "[AvailableTickets] >= 0 AND [MaxCapacity] > 0");
                    table.CheckConstraint("CK_Events_Dates", "[EndDate] > [StartDate]");
                    table.ForeignKey(
                        name: "FK_Events_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Events_Organizers_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attachments",
                columns: table => new
                {
                    AttachmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadedByOrganizerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSizeKb = table.Column<int>(type: "int", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.AttachmentId);
                    table.ForeignKey(
                        name: "FK_Attachments_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attachments_Organizers_UploadedByOrganizerId",
                        column: x => x.UploadedByOrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    FavoriteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParticipantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.FavoriteId);
                    table.ForeignKey(
                        name: "FK_Favorites_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId");
                    table.ForeignKey(
                        name: "FK_Favorites_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    TicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParticipantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TicketType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    QrCodeData = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    QrCodeImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PurchasedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckedInAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentTransactionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.TicketId);
                    table.ForeignKey(
                        name: "FK_Tickets_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParticipantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<byte>(type: "tinyint", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.CheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Participants_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "Participants",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_Reviews_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "TicketId");
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "IconUrl", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), null, null, true, "Technology" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), null, null, true, "Music" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), null, null, true, "Sports" },
                    { new Guid("20000000-0000-0000-0000-000000000004"), null, null, true, "Business" },
                    { new Guid("20000000-0000-0000-0000-000000000005"), null, null, true, "Arts" },
                    { new Guid("20000000-0000-0000-0000-000000000006"), null, null, true, "Education" },
                    { new Guid("20000000-0000-0000-0000-000000000007"), null, null, true, "Food" },
                    { new Guid("20000000-0000-0000-0000-000000000008"), null, null, true, "Health" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FirstName", "IsActive", "LastName", "PasswordHash", "PhoneNumber", "ProfileImageUrl", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@eventhub.com", "System", true, "Admin", "$2a$11$Qc/Modsiole73K9Lc7K7Uugd/sSW0BBsGIho9gZBtCJmEhOAuwEjm", null, null, "Admin", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "events@global.com", "Global", true, "Events", "$2a$11$U7A1qZhEOdHEqxOTbiSrH.fZUGF5fGDwHcUxJ0.KTrWCOQHY3fUGC", null, null, "Organizer", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "UserId", "AdminLevel" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), 1 });

            migrationBuilder.InsertData(
                table: "Organizers",
                columns: new[] { "UserId", "ApprovedAt", "ApprovedByAdminId", "BankAccountInfo", "Bio", "BlockedAt", "BlockedReason", "IsApproved", "OrganizationName", "WebsiteUrl" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), null, new Guid("00000000-0000-0000-0000-000000000001"), null, "We host the best events worldwide.", null, null, true, "Global Events Co.", null });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "AvailableTickets", "CategoryId", "CreatedAt", "Description", "EndDate", "IsPublished", "Location", "MaxCapacity", "OrganizerId", "RejectionReason", "StartDate", "Status", "ThumbnailUrl", "TicketPrice", "Title", "UpdatedAt", "VenueName" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000000"), 100, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for AI Revolution. Join us for an amazing experience with experts.", new DateTime(2024, 6, 1, 15, 0, 0, 0, DateTimeKind.Utc), true, "New York", 100, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 0m, "AI Revolution", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "New York Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000001"), 150, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Jazz Night. Join us for an amazing experience with experts.", new DateTime(2024, 6, 4, 15, 0, 0, 0, DateTimeKind.Utc), true, "London", 150, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 4, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 51.99m, "Jazz Night", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "London Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000002"), 200, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Marathon 2024. Join us for an amazing experience with experts.", new DateTime(2024, 6, 7, 15, 0, 0, 0, DateTimeKind.Utc), true, "Paris", 200, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80", 53.99m, "Marathon 2024", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Paris Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000003"), 250, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Startup Pitch. Join us for an amazing experience with experts.", new DateTime(2024, 6, 10, 15, 0, 0, 0, DateTimeKind.Utc), true, "Tokyo", 250, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80", 0m, "Startup Pitch", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tokyo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000004"), 300, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Modern Art Expo. Join us for an amazing experience with experts.", new DateTime(2024, 6, 13, 15, 0, 0, 0, DateTimeKind.Utc), true, "Dubai", 300, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80", 57.99m, "Modern Art Expo", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dubai Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000005"), 350, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Code Bootcamp. Join us for an amazing experience with experts.", new DateTime(2024, 6, 16, 15, 0, 0, 0, DateTimeKind.Utc), true, "Berlin", 350, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80", 59.99m, "Code Bootcamp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Berlin Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000006"), 400, new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Street Food Fest. Join us for an amazing experience with experts.", new DateTime(2024, 6, 19, 15, 0, 0, 0, DateTimeKind.Utc), true, "Cairo", 400, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80", 0m, "Street Food Fest", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cairo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000007"), 450, new Guid("20000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Yoga Retreat. Join us for an amazing experience with experts.", new DateTime(2024, 6, 22, 15, 0, 0, 0, DateTimeKind.Utc), true, "Sydney", 450, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", 63.99m, "Yoga Retreat", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sydney Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000008"), 500, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Web3 Summit. Join us for an amazing experience with experts.", new DateTime(2024, 6, 25, 15, 0, 0, 0, DateTimeKind.Utc), true, "Toronto", 500, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 25, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80", 65.99m, "Web3 Summit", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toronto Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000009"), 550, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Rock Festival. Join us for an amazing experience with experts.", new DateTime(2024, 6, 28, 15, 0, 0, 0, DateTimeKind.Utc), true, "Rome", 550, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 6, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", 0m, "Rock Festival", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rome Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000010"), 600, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Champions League Final Screening. Join us for an amazing experience with experts.", new DateTime(2024, 7, 1, 15, 0, 0, 0, DateTimeKind.Utc), true, "New York", 600, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 69.99m, "Champions League Final Screening", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "New York Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000011"), 650, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Marketing Strategy. Join us for an amazing experience with experts.", new DateTime(2024, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), true, "London", 650, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 4, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 71.99m, "Marketing Strategy", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "London Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000012"), 700, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Sculpture Class. Join us for an amazing experience with experts.", new DateTime(2024, 7, 7, 15, 0, 0, 0, DateTimeKind.Utc), true, "Paris", 700, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80", 0m, "Sculpture Class", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Paris Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000013"), 750, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Data Science 101. Join us for an amazing experience with experts.", new DateTime(2024, 7, 10, 15, 0, 0, 0, DateTimeKind.Utc), true, "Tokyo", 750, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80", 75.99m, "Data Science 101", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tokyo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000014"), 800, new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Wine Tasting. Join us for an amazing experience with experts.", new DateTime(2024, 7, 13, 15, 0, 0, 0, DateTimeKind.Utc), true, "Dubai", 800, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80", 77.99m, "Wine Tasting", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dubai Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000015"), 850, new Guid("20000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Mental Health Seminar. Join us for an amazing experience with experts.", new DateTime(2024, 7, 16, 15, 0, 0, 0, DateTimeKind.Utc), true, "Berlin", 850, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 16, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80", 0m, "Mental Health Seminar", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Berlin Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000016"), 900, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Cyber Security Conf. Join us for an amazing experience with experts.", new DateTime(2024, 7, 19, 15, 0, 0, 0, DateTimeKind.Utc), true, "Cairo", 900, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 19, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80", 81.99m, "Cyber Security Conf", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cairo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000017"), 950, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Indie Music Showcase. Join us for an amazing experience with experts.", new DateTime(2024, 7, 22, 15, 0, 0, 0, DateTimeKind.Utc), true, "Sydney", 950, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", 83.99m, "Indie Music Showcase", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sydney Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000018"), 1000, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Tennis Open. Join us for an amazing experience with experts.", new DateTime(2024, 7, 25, 15, 0, 0, 0, DateTimeKind.Utc), true, "Toronto", 1000, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 25, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80", 0m, "Tennis Open", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toronto Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000019"), 1050, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for E-commerce Workshop. Join us for an amazing experience with experts.", new DateTime(2024, 7, 28, 15, 0, 0, 0, DateTimeKind.Utc), true, "Rome", 1050, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 28, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", 87.99m, "E-commerce Workshop", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rome Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000020"), 1100, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Photography Exhibition. Join us for an amazing experience with experts.", new DateTime(2024, 7, 31, 15, 0, 0, 0, DateTimeKind.Utc), true, "New York", 1100, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 7, 31, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80", 89.99m, "Photography Exhibition", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "New York Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000021"), 1150, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Language Exchange. Join us for an amazing experience with experts.", new DateTime(2024, 8, 3, 15, 0, 0, 0, DateTimeKind.Utc), true, "London", 1150, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80", 0m, "Language Exchange", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "London Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000022"), 1200, new Guid("20000000-0000-0000-0000-000000000007"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Vegan Cooking Class. Join us for an amazing experience with experts.", new DateTime(2024, 8, 6, 15, 0, 0, 0, DateTimeKind.Utc), true, "Paris", 1200, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80", 93.99m, "Vegan Cooking Class", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Paris Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000023"), 1250, new Guid("20000000-0000-0000-0000-000000000008"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Fitness Bootcamp. Join us for an amazing experience with experts.", new DateTime(2024, 8, 9, 15, 0, 0, 0, DateTimeKind.Utc), true, "Tokyo", 1250, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80", 95.99m, "Fitness Bootcamp", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Tokyo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000024"), 1300, new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Cloud Computing. Join us for an amazing experience with experts.", new DateTime(2024, 8, 12, 15, 0, 0, 0, DateTimeKind.Utc), true, "Dubai", 1300, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 12, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80", 0m, "Cloud Computing", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dubai Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000025"), 1350, new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Hip Hop Night. Join us for an amazing experience with experts.", new DateTime(2024, 8, 15, 15, 0, 0, 0, DateTimeKind.Utc), true, "Berlin", 1350, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80", 99.99m, "Hip Hop Night", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Berlin Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000026"), 1400, new Guid("20000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Basketball Tournament. Join us for an amazing experience with experts.", new DateTime(2024, 8, 18, 15, 0, 0, 0, DateTimeKind.Utc), true, "Cairo", 1400, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80", 101.99m, "Basketball Tournament", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cairo Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000027"), 1450, new Guid("20000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Investment Banking. Join us for an amazing experience with experts.", new DateTime(2024, 8, 21, 15, 0, 0, 0, DateTimeKind.Utc), true, "Sydney", 1450, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 21, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80", 0m, "Investment Banking", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sydney Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000028"), 1500, new Guid("20000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Pottery Workshop. Join us for an amazing experience with experts.", new DateTime(2024, 8, 24, 15, 0, 0, 0, DateTimeKind.Utc), true, "Toronto", 1500, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80", 105.99m, "Pottery Workshop", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toronto Main Hall" },
                    { new Guid("30000000-0000-0000-0000-000000000029"), 1550, new Guid("20000000-0000-0000-0000-000000000006"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "This is the description for Machine Learning Intro. Join us for an amazing experience with experts.", new DateTime(2024, 8, 27, 15, 0, 0, 0, DateTimeKind.Utc), true, "Rome", 1550, new Guid("10000000-0000-0000-0000-000000000001"), null, new DateTime(2024, 8, 27, 10, 0, 0, 0, DateTimeKind.Utc), "Approved", "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80", 107.99m, "Machine Learning Intro", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rome Main Hall" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_EventId",
                table: "Attachments",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_UploadedByOrganizerId",
                table: "Attachments",
                column: "UploadedByOrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_CategoryId",
                table: "Events",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_OrganizerId",
                table: "Events",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_StartDate",
                table: "Events",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_Events_Status",
                table: "Events",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_EventId",
                table: "Favorites",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ParticipantId",
                table: "Favorites",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ParticipantId_EventId",
                table: "Favorites",
                columns: new[] { "ParticipantId", "EventId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId_IsRead",
                table: "Notifications",
                columns: new[] { "UserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Organizers_ApprovedByAdminId",
                table: "Organizers",
                column: "ApprovedByAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_EventId",
                table: "Reviews",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ParticipantId_EventId",
                table: "Reviews",
                columns: new[] { "ParticipantId", "EventId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_TicketId",
                table: "Reviews",
                column: "TicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_EventId",
                table: "Tickets",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ParticipantId",
                table: "Tickets",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_QrCodeData",
                table: "Tickets",
                column: "QrCodeData",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Status",
                table: "Tickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Participants");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Organizers");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
