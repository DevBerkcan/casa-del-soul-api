IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Artists] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [InstagramHandle] nvarchar(100) NOT NULL,
    [Bio] nvarchar(1000) NULL,
    [Specialties] nvarchar(500) NULL,
    [ProfileImageUrl] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [IsChef] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Artists] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Customers] (
    [Id] uniqueidentifier NOT NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [LastName] nvarchar(100) NOT NULL,
    [Email] nvarchar(255) NOT NULL,
    [Phone] nvarchar(20) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    [LastVisit] datetime2 NULL,
    [TotalBookings] int NOT NULL,
    [NoShowCount] int NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Services] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Description] nvarchar(max) NULL,
    [DurationMinutes] int NOT NULL,
    [MinPrice] decimal(10,2) NULL,
    [MaxPrice] decimal(10,2) NULL,
    [RequiresConsultation] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Services] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Settings] (
    [Key] nvarchar(100) NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    [Description] nvarchar(500) NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Settings] PRIMARY KEY ([Key])
);
GO

CREATE TABLE [ArtistBusinessHours] (
    [Id] uniqueidentifier NOT NULL,
    [ArtistId] uniqueidentifier NOT NULL,
    [DayOfWeek] int NOT NULL,
    [OpenTime] time NOT NULL,
    [CloseTime] time NOT NULL,
    [IsAvailable] bit NOT NULL,
    [BreakStartTime] time NULL,
    [BreakEndTime] time NULL,
    CONSTRAINT [PK_ArtistBusinessHours] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArtistBusinessHours_Artists_ArtistId] FOREIGN KEY ([ArtistId]) REFERENCES [Artists] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [BlockedTimeSlots] (
    [Id] uniqueidentifier NOT NULL,
    [ArtistId] uniqueidentifier NULL,
    [BlockDate] date NOT NULL,
    [StartTime] time NOT NULL,
    [EndTime] time NOT NULL,
    [Reason] nvarchar(255) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_BlockedTimeSlots] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BlockedTimeSlots_Artists_ArtistId] FOREIGN KEY ([ArtistId]) REFERENCES [Artists] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [PortfolioImages] (
    [Id] uniqueidentifier NOT NULL,
    [ArtistId] uniqueidentifier NOT NULL,
    [ImageUrl] nvarchar(500) NOT NULL,
    [Caption] nvarchar(500) NULL,
    [Tags] nvarchar(500) NULL,
    [DisplayOrder] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_PortfolioImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PortfolioImages_Artists_ArtistId] FOREIGN KEY ([ArtistId]) REFERENCES [Artists] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Bookings] (
    [Id] uniqueidentifier NOT NULL,
    [CustomerId] uniqueidentifier NOT NULL,
    [ServiceId] uniqueidentifier NOT NULL,
    [ArtistId] uniqueidentifier NOT NULL,
    [BookingDate] date NOT NULL,
    [StartTime] time NOT NULL,
    [EndTime] time NOT NULL,
    [EstimatedPrice] decimal(10,2) NULL,
    [Status] nvarchar(50) NOT NULL,
    [ConfirmationSentAt] datetime2 NULL,
    [ReminderSentAt] datetime2 NULL,
    [CustomerNotes] nvarchar(max) NULL,
    [AdminNotes] nvarchar(max) NULL,
    [ReferrerUrl] nvarchar(max) NULL,
    [UtmSource] nvarchar(max) NULL,
    [UtmMedium] nvarchar(max) NULL,
    [UtmCampaign] nvarchar(max) NULL,
    [UtmContent] nvarchar(max) NULL,
    [UtmTerm] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    [CancelledAt] datetime2 NULL,
    [CancellationReason] nvarchar(max) NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Bookings_Artists_ArtistId] FOREIGN KEY ([ArtistId]) REFERENCES [Artists] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Bookings_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Bookings_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [EmailLogs] (
    [Id] uniqueidentifier NOT NULL,
    [BookingId] uniqueidentifier NULL,
    [EmailType] nvarchar(50) NOT NULL,
    [RecipientEmail] nvarchar(255) NOT NULL,
    [Subject] nvarchar(500) NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    [SentAt] datetime2 NULL,
    [ErrorMessage] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_EmailLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_EmailLogs_Bookings_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [Bookings] ([Id]) ON DELETE SET NULL
);
GO

CREATE TABLE [TattooMotifUploads] (
    [Id] uniqueidentifier NOT NULL,
    [BookingId] uniqueidentifier NOT NULL,
    [ImageUrl] nvarchar(500) NOT NULL,
    [CustomerNotes] nvarchar(2000) NULL,
    [Size] nvarchar(100) NULL,
    [Placement] nvarchar(200) NULL,
    [UploadedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_TattooMotifUploads] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TattooMotifUploads_Bookings_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [Bookings] ([Id]) ON DELETE CASCADE
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Bio', N'CreatedAt', N'DisplayOrder', N'InstagramHandle', N'IsActive', N'IsChef', N'Name', N'ProfileImageUrl', N'Specialties', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Artists]'))
    SET IDENTITY_INSERT [Artists] ON;
INSERT INTO [Artists] ([Id], [Bio], [CreatedAt], [DisplayOrder], [InstagramHandle], [IsActive], [IsChef], [Name], [ProfileImageUrl], [Specialties], [UpdatedAt])
VALUES ('a1111111-1111-1111-1111-111111111111', N'Spezialisiert auf feminine Designs und feine Linien. Jedes Tattoo wird mit Liebe zum Detail gestaltet.', '2025-01-01T00:00:00.0000000Z', 1, N'@babygirldesign', CAST(1 AS bit), CAST(0 AS bit), N'Baby Girl Design', NULL, N'Fineline, Floral, Feminine, Delicate', '2025-01-01T00:00:00.0000000Z'),
('a2222222-2222-2222-2222-222222222222', N'Expertin für Watercolor und abstrakte Kunst. Farbe ist meine Leidenschaft.', '2025-01-01T00:00:00.0000000Z', 2, N'@janamiink', CAST(1 AS bit), CAST(0 AS bit), N'Jana Miink', NULL, N'Watercolor, Abstract, Color Work, Artistic', '2025-01-01T00:00:00.0000000Z'),
('a3333333-3333-3333-3333-333333333333', N'Kraftvolle Designs mit hoher Energie. Bold Lines und Geometric sind meine Stärke.', '2025-01-01T00:00:00.0000000Z', 3, N'@nrgy.ink', CAST(1 AS bit), CAST(0 AS bit), N'NRGY Ink', NULL, N'Bold Lines, Geometric, Blackwork, Tribal', '2025-01-01T00:00:00.0000000Z'),
('a4444444-4444-4444-4444-444444444444', N'Mystische und celestiale Tattoo-Kunst. Mond, Sterne und das Universum sind meine Inspiration.', '2025-01-01T00:00:00.0000000Z', 4, N'@lunova.art', CAST(1 AS bit), CAST(0 AS bit), N'Lunova Art', NULL, N'Celestial, Mystical, Moon Phases, Stars', '2025-01-01T00:00:00.0000000Z'),
('a5555555-5555-5555-5555-555555555555', N'Seelenvoll und spirituell inspiriert. Mandalas und Symbole mit tiefer Bedeutung.', '2025-01-01T00:00:00.0000000Z', 5, N'@coco.soul.ink', CAST(1 AS bit), CAST(0 AS bit), N'Coco Soul Ink', NULL, N'Spiritual, Symbolism, Mandalas, Ornamental', '2025-01-01T00:00:00.0000000Z'),
('a6666666-6666-6666-6666-666666666666', N'Chef und Allrounder - Passion in jedem Stich. Von Traditional bis Realism - alles ist möglich.', '2025-01-01T00:00:00.0000000Z', 6, N'@meraki.tattooo', CAST(1 AS bit), CAST(1 AS bit), N'Meraki Tattoo', NULL, N'Traditional, Japanese, Realism, Cover-Up', '2025-01-01T00:00:00.0000000Z');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Bio', N'CreatedAt', N'DisplayOrder', N'InstagramHandle', N'IsActive', N'IsChef', N'Name', N'ProfileImageUrl', N'Specialties', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Artists]'))
    SET IDENTITY_INSERT [Artists] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'DisplayOrder', N'DurationMinutes', N'IsActive', N'MaxPrice', N'MinPrice', N'Name', N'RequiresConsultation', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Services]'))
    SET IDENTITY_INSERT [Services] ON;
INSERT INTO [Services] ([Id], [CreatedAt], [Description], [DisplayOrder], [DurationMinutes], [IsActive], [MaxPrice], [MinPrice], [Name], [RequiresConsultation], [UpdatedAt])
VALUES ('11111111-1111-1111-1111-111111111111', '2025-01-01T00:00:00.0000000Z', N'Persönliche Beratung für dein Tattoo-Projekt. Wir besprechen dein Motiv, Größe, Platzierung und erstellen ein individuelles Angebot. Preis wird nach Beratung festgelegt.', 1, 60, CAST(1 AS bit), NULL, NULL, N'Individuelles Beratungsgespräch', CAST(1 AS bit), '2025-01-01T00:00:00.0000000Z');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'DisplayOrder', N'DurationMinutes', N'IsActive', N'MaxPrice', N'MinPrice', N'Name', N'RequiresConsultation', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Services]'))
    SET IDENTITY_INSERT [Services] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Key', N'Description', N'UpdatedAt', N'Value') AND [object_id] = OBJECT_ID(N'[Settings]'))
    SET IDENTITY_INSERT [Settings] ON;
INSERT INTO [Settings] ([Key], [Description], [UpdatedAt], [Value])
VALUES (N'ADMIN_EMAIL', N'Admin Email-Adresse', '2026-01-13T18:47:16.7866230Z', N'info@casadelsoul.de'),
(N'BOOKING_INTERVAL_MINUTES', N'Zeitintervall für Buchungen in Minuten', '2026-01-13T18:47:16.7866220Z', N'30'),
(N'BUSINESS_ADDRESS', N'Studio-Adresse', '2026-01-13T18:47:16.7866230Z', N'Holsterhauser Str. 79, 45147 Essen'),
(N'BUSINESS_NAME', N'Name des Studios', '2026-01-13T18:47:16.7866230Z', N'Casa del Soul Tattoo Studio'),
(N'MAX_ADVANCE_BOOKING_DAYS', N'Wie viele Tage im Voraus kann gebucht werden (90 Tage für Tattoos)', '2026-01-13T18:47:16.7866220Z', N'90'),
(N'MIN_ADVANCE_BOOKING_HOURS', N'Mindestvorlauf für Buchungen in Stunden (48h für Tattoos)', '2026-01-13T18:47:16.7866220Z', N'48'),
(N'REMINDER_HOURS_BEFORE', N'Wann vor dem Termin wird die Erinnerung gesendet (Stunden)', '2026-01-13T18:47:16.7866220Z', N'48'),
(N'TIMEZONE', N'Zeitzone des Studios', '2026-01-13T18:47:16.7866230Z', N'Europe/Berlin');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Key', N'Description', N'UpdatedAt', N'Value') AND [object_id] = OBJECT_ID(N'[Settings]'))
    SET IDENTITY_INSERT [Settings] OFF;
GO

CREATE INDEX [IX_ArtistBusinessHours_ArtistId_DayOfWeek] ON [ArtistBusinessHours] ([ArtistId], [DayOfWeek]);
GO

CREATE INDEX [IX_Artists_DisplayOrder] ON [Artists] ([DisplayOrder]);
GO

CREATE INDEX [IX_Artists_IsActive] ON [Artists] ([IsActive]);
GO

CREATE INDEX [IX_BlockedTimeSlots_ArtistId_BlockDate] ON [BlockedTimeSlots] ([ArtistId], [BlockDate]);
GO

CREATE INDEX [IX_BlockedTimeSlots_BlockDate] ON [BlockedTimeSlots] ([BlockDate]);
GO

CREATE INDEX [IX_Bookings_ArtistId_BookingDate_Status] ON [Bookings] ([ArtistId], [BookingDate], [Status]);
GO

CREATE INDEX [IX_Bookings_BookingDate] ON [Bookings] ([BookingDate]);
GO

CREATE INDEX [IX_Bookings_CustomerId] ON [Bookings] ([CustomerId]);
GO

CREATE INDEX [IX_Bookings_ServiceId] ON [Bookings] ([ServiceId]);
GO

CREATE INDEX [IX_Bookings_Status] ON [Bookings] ([Status]);
GO

CREATE UNIQUE INDEX [IX_Customers_Email] ON [Customers] ([Email]);
GO

CREATE INDEX [IX_Customers_Phone] ON [Customers] ([Phone]);
GO

CREATE INDEX [IX_EmailLogs_BookingId] ON [EmailLogs] ([BookingId]);
GO

CREATE INDEX [IX_EmailLogs_EmailType] ON [EmailLogs] ([EmailType]);
GO

CREATE INDEX [IX_PortfolioImages_ArtistId_DisplayOrder] ON [PortfolioImages] ([ArtistId], [DisplayOrder]);
GO

CREATE INDEX [IX_Services_IsActive] ON [Services] ([IsActive]);
GO

CREATE UNIQUE INDEX [IX_TattooMotifUploads_BookingId] ON [TattooMotifUploads] ([BookingId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260113184717_InitialCreate', N'8.0.0');
GO

COMMIT;
GO

