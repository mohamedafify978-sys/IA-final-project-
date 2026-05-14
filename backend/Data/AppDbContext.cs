using Eventra.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;



namespace Eventra.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Attachment> Attachments { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // ── Users ─────────────────────────────────────────
            mb.Entity<User>(e =>
            {
                e.HasKey(u => u.UserId);
                e.HasIndex(u => u.Email).IsUnique();
                e.Property(u => u.Email).HasMaxLength(256).IsRequired();
                e.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
                e.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
                e.Property(u => u.LastName).HasMaxLength(100).IsRequired();
                e.Property(u => u.PhoneNumber).HasMaxLength(20);
                e.Property(u => u.ProfileImageUrl).HasMaxLength(500);
                e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
                e.Property(u => u.BlockedReason).HasMaxLength(500);
                e.Property(u => u.IsBlocked).HasDefaultValue(false);
            });

            // ── Admins ────────────────────────────────────────
            mb.Entity<Admin>(e =>
            {
                e.HasKey(a => a.UserId);
                e.HasOne(a => a.User).WithOne(u => u.Admin)
                 .HasForeignKey<Admin>(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            // ── Organizers ────────────────────────────────────
            mb.Entity<Organizer>(e =>
            {
                e.HasKey(o => o.UserId);
                e.HasOne(o => o.User).WithOne(u => u.Organizer)
                 .HasForeignKey<Organizer>(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(o => o.ApprovedBy).WithMany(a => a.ApprovedOrganizers)
                 .HasForeignKey(o => o.ApprovedByAdminId).OnDelete(DeleteBehavior.NoAction);
                e.Property(o => o.OrganizationName).HasMaxLength(200).IsRequired();
                e.Property(o => o.Bio).HasMaxLength(1000);
                e.Property(o => o.WebsiteUrl).HasMaxLength(500);
                e.Property(o => o.BankAccountInfo).HasMaxLength(500);
            });

            // ── Participants ──────────────────────────────────
            mb.Entity<Participant>(e =>
            {
                e.HasKey(p => p.UserId);
                e.HasOne(p => p.User).WithOne(u => u.Participant)
                 .HasForeignKey<Participant>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
                e.Property(p => p.PreferredCategories).HasMaxLength(500);
            });

            // ── Categories ────────────────────────────────────
            mb.Entity<Category>(e =>
            {
                e.HasKey(c => c.CategoryId);
                e.HasIndex(c => c.Name).IsUnique();
                e.Property(c => c.Name).HasMaxLength(100).IsRequired();
                e.Property(c => c.Description).HasMaxLength(500);
                e.Property(c => c.IconUrl).HasMaxLength(500);
            });

            // ── Events ────────────────────────────────────────
            mb.Entity<Event>(e =>
            {
                e.HasKey(ev => ev.EventId);
                e.Property(ev => ev.Title).HasMaxLength(300).IsRequired();
                e.Property(ev => ev.Location).HasMaxLength(500).IsRequired();
                e.Property(ev => ev.VenueName).HasMaxLength(200);
                e.Property(ev => ev.ThumbnailUrl).HasMaxLength(500);
                e.Property(ev => ev.RejectionReason).HasMaxLength(500);
                e.Property(ev => ev.TicketPrice).HasColumnType("decimal(10,2)");
                e.Property(ev => ev.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
                e.HasCheckConstraint("CK_Events_Dates", "[EndDate] > [StartDate]");
                e.HasCheckConstraint("CK_Events_Capacity", "[AvailableTickets] >= 0 AND [MaxCapacity] > 0");
                e.HasOne(ev => ev.Organizer).WithMany(o => o.Events)
                 .HasForeignKey(ev => ev.OrganizerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(ev => ev.Category).WithMany(c => c.Events)
                 .HasForeignKey(ev => ev.CategoryId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(ev => ev.OrganizerId);
                e.HasIndex(ev => ev.CategoryId);
                e.HasIndex(ev => ev.Status);
                e.HasIndex(ev => ev.StartDate);
            });

            // ── Tickets ───────────────────────────────────────
            mb.Entity<Ticket>(e =>
            {
                e.HasKey(t => t.TicketId);
                e.HasIndex(t => t.QrCodeData).IsUnique();
                e.Property(t => t.QrCodeData).HasMaxLength(500).IsRequired();
                e.Property(t => t.QrCodeImageUrl).HasMaxLength(500);
                e.Property(t => t.PaymentTransactionId).HasMaxLength(200);
                e.Property(t => t.Price).HasColumnType("decimal(10,2)");
                e.Property(t => t.TicketType).HasConversion<string>().HasMaxLength(20).IsRequired();
                e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
                e.HasOne(t => t.Event).WithMany(ev => ev.Tickets)
                 .HasForeignKey(t => t.EventId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(t => t.Participant).WithMany(p => p.Tickets)
                 .HasForeignKey(t => t.ParticipantId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(t => t.EventId);
                e.HasIndex(t => t.ParticipantId);
                e.HasIndex(t => t.Status);
            });

            // ── Reviews ───────────────────────────────────────
            mb.Entity<Review>(e =>
            {
                e.HasKey(r => r.ReviewId);
                e.HasIndex(r => new { r.ParticipantId, r.EventId }).IsUnique();
                e.Property(r => r.Comment).HasMaxLength(2000);
                e.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5");
                e.HasOne(r => r.Event).WithMany(ev => ev.Reviews)
                 .HasForeignKey(r => r.EventId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(r => r.Participant).WithMany(p => p.Reviews)
                 .HasForeignKey(r => r.ParticipantId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(r => r.Ticket).WithOne(t => t.Review)
                 .HasForeignKey<Review>(r => r.TicketId).OnDelete(DeleteBehavior.NoAction);
                e.HasIndex(r => r.EventId);
            });

            // ── Favorites ─────────────────────────────────────
            mb.Entity<Favorite>(e =>
            {
                e.HasKey(f => f.FavoriteId);
                e.HasIndex(f => new { f.ParticipantId, f.EventId }).IsUnique();
                e.HasOne(f => f.Participant).WithMany(p => p.Favorites)
                 .HasForeignKey(f => f.ParticipantId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(f => f.Event).WithMany(ev => ev.Favorites)
                 .HasForeignKey(f => f.EventId).OnDelete(DeleteBehavior.NoAction);
                e.HasIndex(f => f.ParticipantId);
            });

            // ── Notifications ─────────────────────────────────
            mb.Entity<Notification>(e =>
            {
                e.HasKey(n => n.NotificationId);
                e.Property(n => n.Title).HasMaxLength(200).IsRequired();
                e.Property(n => n.Message).HasMaxLength(1000).IsRequired();
                e.Property(n => n.RelatedEntityType).HasMaxLength(50);
                e.Property(n => n.Type).HasConversion<string>().HasMaxLength(30).IsRequired();
                e.HasOne(n => n.User).WithMany(u => u.Notifications)
                 .HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(n => new { n.UserId, n.IsRead });
            });

            // ── Attachments ───────────────────────────────────
            mb.Entity<Attachment>(e =>
            {
                e.HasKey(a => a.AttachmentId);
                e.Property(a => a.FileName).HasMaxLength(255).IsRequired();
                e.Property(a => a.FileUrl).HasMaxLength(500).IsRequired();
                e.Property(a => a.FileType).HasMaxLength(100).IsRequired();
                e.HasOne(a => a.Event).WithMany(ev => ev.Attachments)
                 .HasForeignKey(a => a.EventId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(a => a.Organizer).WithMany(o => o.Attachments)
                 .HasForeignKey(a => a.UploadedByOrganizerId).OnDelete(DeleteBehavior.NoAction);
            });

            SeedData(mb);
        }

        private static void SeedData(ModelBuilder mb)
        {
            var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            mb.Entity<User>().HasData(new User
            {
                UserId = adminId,
                Email = "admin@eventhub.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                FirstName = "System",
                LastName = "Admin",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            });

            mb.Entity<Admin>().HasData(new Admin
            {
                UserId = adminId,
                AdminLevel = 1
            });

            mb.Entity<Category>().HasData(
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000001"), Name = "Technology", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000002"), Name = "Music", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000003"), Name = "Sports", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000004"), Name = "Business", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000005"), Name = "Arts", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000006"), Name = "Education", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000007"), Name = "Food", IsActive = true },
                new Category { CategoryId = Guid.Parse("20000000-0000-0000-0000-000000000008"), Name = "Health", IsActive = true }
            );

            // Adding an Organizer to own the 30 events
            var organizerId = Guid.Parse("10000000-0000-0000-0000-000000000001");
            mb.Entity<User>().HasData(new User
            {
                UserId = organizerId,
                Email = "events@global.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                FirstName = "Global",
                LastName = "Events",
                Role = UserRole.Organizer,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            });

            mb.Entity<Organizer>().HasData(new Organizer
            {
                UserId = organizerId,
                OrganizationName = "Global Events Co.",
                Bio = "We host the best events worldwide.",
                IsApproved = true,
                ApprovedByAdminId = adminId
            });

            // Adding 30 Events
            var events = new List<Event>();
            var r = new Random(123); // seeded random just to vary data predictably if needed, but we will hardcode to avoid EF issues
            
            var baseDate = new DateTime(2024, 6, 1, 10, 0, 0, DateTimeKind.Utc);
            var categories = new[]
            {
                Guid.Parse("20000000-0000-0000-0000-000000000001"), // Tech
                Guid.Parse("20000000-0000-0000-0000-000000000002"), // Music
                Guid.Parse("20000000-0000-0000-0000-000000000003"), // Sports
                Guid.Parse("20000000-0000-0000-0000-000000000004"), // Business
                Guid.Parse("20000000-0000-0000-0000-000000000005"), // Arts
                Guid.Parse("20000000-0000-0000-0000-000000000006"), // Edu
                Guid.Parse("20000000-0000-0000-0000-000000000007"), // Food
                Guid.Parse("20000000-0000-0000-0000-000000000008")  // Health
            };

            var images = new[]
            {
                "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800&q=80",
                "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800&q=80",
                "https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&q=80",
                "https://images.unsplash.com/photo-1556761175-4b46a572b786?w=800&q=80",
                "https://images.unsplash.com/photo-1460661419201-fd4cecdf8a8b?w=800&q=80",
                "https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=800&q=80",
                "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800&q=80",
                "https://images.unsplash.com/photo-1505751172876-fa1923c5c528?w=800&q=80",
                "https://images.unsplash.com/photo-1515169067868-5387ec356754?w=800&q=80",
                "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800&q=80"
            };

            string[] titles = {
                "AI Revolution", "Jazz Night", "Marathon 2024", "Startup Pitch", "Modern Art Expo",
                "Code Bootcamp", "Street Food Fest", "Yoga Retreat", "Web3 Summit", "Rock Festival",
                "Champions League Final Screening", "Marketing Strategy", "Sculpture Class", "Data Science 101", "Wine Tasting",
                "Mental Health Seminar", "Cyber Security Conf", "Indie Music Showcase", "Tennis Open", "E-commerce Workshop",
                "Photography Exhibition", "Language Exchange", "Vegan Cooking Class", "Fitness Bootcamp", "Cloud Computing",
                "Hip Hop Night", "Basketball Tournament", "Investment Banking", "Pottery Workshop", "Machine Learning Intro"
            };

            string[] cities = { "New York", "London", "Paris", "Tokyo", "Dubai", "Berlin", "Cairo", "Sydney", "Toronto", "Rome" };

            for (int i = 0; i < 30; i++)
            {
                events.Add(new Event
                {
                    EventId = Guid.Parse($"30000000-0000-0000-0000-0000000000{i:D2}"),
                    OrganizerId = organizerId,
                    CategoryId = categories[i % categories.Length],
                    Title = titles[i],
                    Description = $"This is the description for {titles[i]}. Join us for an amazing experience with experts.",
                    Location = cities[i % cities.Length],
                    VenueName = $"{cities[i % cities.Length]} Main Hall",
                    StartDate = baseDate.AddDays(i * 3),
                    EndDate = baseDate.AddDays(i * 3).AddHours(5),
                    MaxCapacity = 100 + (i * 50),
                    AvailableTickets = 100 + (i * 50),
                    TicketPrice = (i % 3 == 0) ? 0 : 49.99m + (i * 2),
                    Status = EventStatus.Approved,
                    IsPublished = true,
                    ThumbnailUrl = images[i % images.Length],
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                });
            }

            mb.Entity<Event>().HasData(events);
        }
    }
}
