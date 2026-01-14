using CasaDelSoul.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CasaDelSoul.Api.Data;

public class CasaDelSoulDbContext : DbContext
{
    public CasaDelSoulDbContext(DbContextOptions<CasaDelSoulDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Artist> Artists { get; set; }
    public DbSet<PortfolioImage> PortfolioImages { get; set; }
    public DbSet<TattooMotifUpload> TattooMotifUploads { get; set; }
    public DbSet<ArtistBusinessHours> ArtistBusinessHours { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BlockedTimeSlot> BlockedTimeSlots { get; set; }
    public DbSet<EmailLog> EmailLogs { get; set; }
    public DbSet<Setting> Settings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ====== ARTIST CONFIGURATION ======
        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.InstagramHandle).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Bio).HasMaxLength(1000);
            entity.Property(e => e.Specialties).HasMaxLength(500);
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(500);

            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.DisplayOrder);
        });

        // ====== PORTFOLIO IMAGE CONFIGURATION ======
        modelBuilder.Entity<PortfolioImage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Caption).HasMaxLength(500);
            entity.Property(e => e.Tags).HasMaxLength(500);

            entity.HasOne(e => e.Artist)
                .WithMany(a => a.PortfolioImages)
                .HasForeignKey(e => e.ArtistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.ArtistId, e.DisplayOrder });
        });

        // ====== TATTOO MOTIF UPLOAD CONFIGURATION ======
        modelBuilder.Entity<TattooMotifUpload>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.CustomerNotes).HasMaxLength(2000);
            entity.Property(e => e.Size).HasMaxLength(100);
            entity.Property(e => e.Placement).HasMaxLength(200);

            entity.HasOne(e => e.Booking)
                .WithOne(b => b.MotifUpload)
                .HasForeignKey<TattooMotifUpload>(e => e.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.BookingId);
        });

        // ====== ARTIST BUSINESS HOURS CONFIGURATION ======
        modelBuilder.Entity<ArtistBusinessHours>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Artist)
                .WithMany(a => a.BusinessHours)
                .HasForeignKey(e => e.ArtistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.ArtistId, e.DayOfWeek });

            entity.Ignore(e => e.DayName); // Computed property
        });

        // ====== SERVICE CONFIGURATION ======
        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.MinPrice).HasPrecision(10, 2);
            entity.Property(e => e.MaxPrice).HasPrecision(10, 2);
            entity.HasIndex(e => e.IsActive);
        });

        // ====== CUSTOMER CONFIGURATION ======
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(20);

            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Phone);

            entity.Ignore(e => e.FullName); // Computed property
        });

        // ====== BOOKING CONFIGURATION ======
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Service)
                .WithMany(s => s.Bookings)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // NEW: Artist relationship
            entity.HasOne(e => e.Artist)
                .WithMany(a => a.Bookings)
                .HasForeignKey(e => e.ArtistId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.EstimatedPrice).HasPrecision(10, 2);
            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            entity.HasIndex(e => e.BookingDate);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.ArtistId, e.BookingDate, e.Status }); // NEW: Multi-artist index

            entity.Ignore(e => e.BookingNumber); // Computed property
        });

        // ====== BLOCKED TIME SLOT CONFIGURATION ======
        modelBuilder.Entity<BlockedTimeSlot>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Reason).HasMaxLength(255);

            // NEW: Optional artist relationship
            entity.HasOne(e => e.Artist)
                .WithMany(a => a.BlockedTimeSlots)
                .HasForeignKey(e => e.ArtistId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired(false);

            entity.HasIndex(e => e.BlockDate);
            entity.HasIndex(e => new { e.ArtistId, e.BlockDate }); // NEW
        });

        // ====== EMAIL LOG CONFIGURATION ======
        modelBuilder.Entity<EmailLog>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Booking)
                .WithMany(b => b.EmailLogs)
                .HasForeignKey(e => e.BookingId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.Property(e => e.EmailType)
                .HasConversion<string>()
                .HasMaxLength(50);

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            entity.Property(e => e.RecipientEmail).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(500);

            entity.HasIndex(e => e.BookingId);
            entity.HasIndex(e => e.EmailType);
        });

        // ====== SETTING CONFIGURATION ======
        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.Key);
            entity.Property(e => e.Key).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // ====== SEED DATA ======
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed 6 Artists
        var artists = new[]
        {
            new Artist
            {
                Id = Guid.Parse("a1111111-1111-1111-1111-111111111111"),
                Name = "Baby Girl Design",
                InstagramHandle = "@babygirldesign",
                Bio = "Spezialisiert auf feminine Designs und feine Linien. Jedes Tattoo wird mit Liebe zum Detail gestaltet.",
                Specialties = "Fineline, Floral, Feminine, Delicate",
                DisplayOrder = 1,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Artist
            {
                Id = Guid.Parse("a2222222-2222-2222-2222-222222222222"),
                Name = "Jana Miink",
                InstagramHandle = "@janamiink",
                Bio = "Expertin für Watercolor und abstrakte Kunst. Farbe ist meine Leidenschaft.",
                Specialties = "Watercolor, Abstract, Color Work, Artistic",
                DisplayOrder = 2,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Artist
            {
                Id = Guid.Parse("a3333333-3333-3333-3333-333333333333"),
                Name = "NRGY Ink",
                InstagramHandle = "@nrgy.ink",
                Bio = "Kraftvolle Designs mit hoher Energie. Bold Lines und Geometric sind meine Stärke.",
                Specialties = "Bold Lines, Geometric, Blackwork, Tribal",
                DisplayOrder = 3,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Artist
            {
                Id = Guid.Parse("a4444444-4444-4444-4444-444444444444"),
                Name = "Lunova Art",
                InstagramHandle = "@lunova.art",
                Bio = "Mystische und celestiale Tattoo-Kunst. Mond, Sterne und das Universum sind meine Inspiration.",
                Specialties = "Celestial, Mystical, Moon Phases, Stars",
                DisplayOrder = 4,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Artist
            {
                Id = Guid.Parse("a5555555-5555-5555-5555-555555555555"),
                Name = "Coco Soul Ink",
                InstagramHandle = "@coco.soul.ink",
                Bio = "Seelenvoll und spirituell inspiriert. Mandalas und Symbole mit tiefer Bedeutung.",
                Specialties = "Spiritual, Symbolism, Mandalas, Ornamental",
                DisplayOrder = 5,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Artist
            {
                Id = Guid.Parse("a6666666-6666-6666-6666-666666666666"),
                Name = "Meraki Tattoo",
                InstagramHandle = "@meraki.tattooo",
                Bio = "Chef und Allrounder - Passion in jedem Stich. Von Traditional bis Realism - alles ist möglich.",
                Specialties = "Traditional, Japanese, Realism, Cover-Up",
                DisplayOrder = 6,
                IsActive = true,
                IsChef = true,  // Chef Artist
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        modelBuilder.Entity<Artist>().HasData(artists);

        // Seed Services (Tattoo Consultation Service)
        var services = new[]
        {
            new Service
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Individuelles Beratungsgespräch",
                Description = "Persönliche Beratung für dein Tattoo-Projekt. Wir besprechen dein Motiv, Größe, Platzierung und erstellen ein individuelles Angebot. Preis wird nach Beratung festgelegt.",
                DurationMinutes = 60,  // 1 hour consultation
                MinPrice = null,  // Consultation typically free or price discussed after
                MaxPrice = null,
                RequiresConsultation = true,
                DisplayOrder = 1,
                IsActive = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        modelBuilder.Entity<Service>().HasData(services);

        // Seed Settings
        var settings = new[]
        {
            new Setting { Key = "BOOKING_INTERVAL_MINUTES", Value = "30", Description = "Zeitintervall für Buchungen in Minuten", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "MAX_ADVANCE_BOOKING_DAYS", Value = "90", Description = "Wie viele Tage im Voraus kann gebucht werden (90 Tage für Tattoos)", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "MIN_ADVANCE_BOOKING_HOURS", Value = "48", Description = "Mindestvorlauf für Buchungen in Stunden (48h für Tattoos)", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "REMINDER_HOURS_BEFORE", Value = "48", Description = "Wann vor dem Termin wird die Erinnerung gesendet (Stunden)", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "ADMIN_EMAIL", Value = "info@casadelsoul.de", Description = "Admin Email-Adresse", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "BUSINESS_NAME", Value = "Casa del Soul Tattoo Studio", Description = "Name des Studios", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "BUSINESS_ADDRESS", Value = "Holsterhauser Str. 79, 45147 Essen", Description = "Studio-Adresse", UpdatedAt = DateTime.UtcNow },
            new Setting { Key = "TIMEZONE", Value = "Europe/Berlin", Description = "Zeitzone des Studios", UpdatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<Setting>().HasData(settings);
    }
}
