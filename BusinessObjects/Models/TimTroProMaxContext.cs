using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace BusinessObjects.Models;

public partial class TimTroProMaxContext : DbContext
{
    public TimTroProMaxContext()
    {
    }

    public TimTroProMaxContext(DbContextOptions<TimTroProMaxContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Amenity> Amenities { get; set; }

    public virtual DbSet<Coupon> Coupons { get; set; }

    public virtual DbSet<Listing> Listings { get; set; }

    public virtual DbSet<ListingImage> ListingImages { get; set; }

    public virtual DbSet<ListingReport> ListingReports { get; set; }

    public virtual DbSet<ListingType> ListingTypes { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<Province> Provinces { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserCoupon> UserCoupons { get; set; }

    public virtual DbSet<UserVip> UserVips { get; set; }

    public virtual DbSet<UserFavorite> UserFavorites { get; set; }

    public virtual DbSet<Ward> Wards { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    private string GetConnectionString()
    {
        var environmentConnectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__TimTroProMaxDB") ??
            Environment.GetEnvironmentVariable("TIMTROPROMAX_DB_CONNECTION_STRING");

        if (!string.IsNullOrWhiteSpace(environmentConnectionString))
        {
            return environmentConnectionString;
        }

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true, true)
            .Build();

        var configuredConnectionString = configuration["ConnectionStrings:TimTroProMaxDB"];
        if (string.IsNullOrWhiteSpace(configuredConnectionString))
        {
            throw new InvalidOperationException("Database connection string is not configured (ConnectionStrings:TimTroProMaxDB).");
        }

        return configuredConnectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(GetConnectionString());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Amenity>(entity =>
        {
            entity.HasKey(e => e.AmenityId).HasName("PK__Amenity__842AF50B770D582B");

            entity.ToTable("Amenity");

            entity.HasIndex(e => e.Code, "UQ__Amenity__A25C5AA799D22CB3").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(120);
        });

        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(e => e.CouponId).HasName("PK__Coupon__384AF1BA12AB57BA");

            entity.ToTable("Coupon");

            entity.HasIndex(e => e.Code, "UQ__Coupon__A25C5AA74F59C41D").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DiscountType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxDiscount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.MinAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.ValidFrom).HasPrecision(0);
            entity.Property(e => e.ValidTo).HasPrecision(0);
        });


        modelBuilder.Entity<Listing>(entity =>
        {
            entity.HasKey(e => e.ListingId).HasName("PK__Listing__BF3EBED042FD7796");

            entity.ToTable("Listing");

            entity.Property(e => e.AdminNote).HasMaxLength(500);
            entity.Property(e => e.AreaM2).HasColumnType("decimal(7, 2)");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ElectricityPrice).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.ExpireAt).HasPrecision(0);
            entity.Property(e => e.GenderPref)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.HotExpiresAt).HasPrecision(0);
            entity.Property(e => e.Price).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.StreetAddress).HasMaxLength(255);
            entity.Property(e => e.Tags).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.VideoUrl).HasMaxLength(500);
            entity.Property(e => e.VipExpiresAt).HasPrecision(0);
            entity.Property(e => e.WaterPrice).HasColumnType("decimal(8, 2)");


            entity.HasOne(d => d.ListingType).WithMany(p => p.Listings)
                .HasForeignKey(d => d.ListingTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Listing_Type");

            entity.HasOne(d => d.Owner).WithMany(p => p.Listings)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Listing_Owner");

            entity.HasOne(d => d.Province).WithMany(p => p.Listings)
                .HasForeignKey(d => d.ProvinceId)
                .HasConstraintName("FK_Listing_Province");

            entity.HasOne(d => d.Ward).WithMany(p => p.Listings)
                .HasForeignKey(d => d.WardId)
                .HasConstraintName("FK_Listing_Ward");

            entity.HasMany(d => d.Amenities).WithMany(p => p.Listings)
                .UsingEntity<Dictionary<string, object>>(
                    "ListingAmenity",
                    r => r.HasOne<Amenity>().WithMany()
                        .HasForeignKey("AmenityId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_LA_Amenity"),
                    l => l.HasOne<Listing>().WithMany()
                        .HasForeignKey("ListingId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_LA_Listing"),
                    j =>
                    {
                        j.HasKey("ListingId", "AmenityId");
                        j.ToTable("ListingAmenity");
                    });
        });

        modelBuilder.Entity<ListingImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("PK__ListingI__7516F70CA5AAC8CE");

            entity.ToTable("ListingImage");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Url).HasMaxLength(500);

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingImages)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Image_Listing");
        });

        modelBuilder.Entity<ListingReport>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__ListingR__D5BD48054A09275A");

            entity.ToTable("ListingReport");

            entity.Property(e => e.AdminNote).HasMaxLength(500);
            entity.Property(e => e.ClosedAt).HasPrecision(0);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Reason).HasMaxLength(400);
            entity.Property(e => e.Status)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasDefaultValue("open");

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingReports)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Report_Listing");

            entity.HasOne(d => d.Reporter).WithMany(p => p.ListingReports)
                .HasForeignKey(d => d.ReporterId)
                .HasConstraintName("FK_Report_User");
        });

        modelBuilder.Entity<ListingType>(entity =>
        {
            entity.HasKey(e => e.ListingTypeId).HasName("PK__ListingT__DE6DAC0617080C55");

            entity.ToTable("ListingType");

            entity.HasIndex(e => e.Code, "UQ__ListingT__A25C5AA74802E084").IsUnique();

            entity.Property(e => e.ListingTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E126BEF7A11");

            entity.ToTable("Notification");

            entity.Property(e => e.Content).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notification_User");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Order__C3905BCF9A5B5CB8");

            entity.ToTable("Order");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ExpiresAt).HasPrecision(0);
            entity.Property(e => e.Quantity).HasDefaultValue(1);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Gateway)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TxnRef)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("VND");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.PackageNameSnapshot).HasMaxLength(100);
            entity.Property(e => e.PackagePriceSnapshot).HasColumnType("decimal(12, 2)");

            entity.HasIndex(e => e.TxnRef).IsUnique();

            entity.HasOne(d => d.Package).WithMany(p => p.Orders)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Package");

            entity.HasOne(d => d.Transaction).WithMany(p => p.Orders)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_Order_Transaction");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_User");
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasKey(e => e.PackageId).HasName("PK__Package__322035CC5E1C6190");

            entity.ToTable("Package");

            entity.HasIndex(e => e.Code, "UQ__Package__A25C5AA76455F93D").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Features).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<Province>(entity =>
        {
            entity.HasKey(e => e.ProvinceId).HasName("PK__Province__FD0A6F83255DBF48");

            entity.ToTable("Province");

            entity.HasIndex(e => e.Name, "UQ__Province__737584F67AE3F4C1").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Review__74BC79CE42371729");

            entity.ToTable("Review");

            entity.Property(e => e.Comment).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Listing).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_Listing");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_User");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Transact__55433A6B15A57004");

            entity.ToTable("Transaction");

            entity.HasIndex(e => e.OrderId, "UQ__Transact__C3905BCEC8D06502").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CompletedAt).HasPrecision(0);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OrderId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.VnpTransactionNo).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.VnpBankCode).HasMaxLength(20).IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transaction_User");
        });

        modelBuilder.Entity<UserVip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_UserVip");

            entity.ToTable("UserVip");

            entity.Property(e => e.UserId).HasColumnName("UserId");
            entity.Property(e => e.PackageId).HasColumnName("PackageId");
            entity.Property(e => e.ActivatedAt).HasPrecision(0);
            entity.Property(e => e.ExpiresAt).HasPrecision(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.OrderId).HasColumnName("OrderId");
            entity.Property(e => e.TransactionId).HasColumnName("TransactionId");
            entity.Property(e => e.PackageName).HasMaxLength(200);
            entity.Property(e => e.DurationDays).HasColumnName("DurationDays");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            // Foreign key constraints without navigation properties
            entity.HasIndex(e => e.UserId, "IX_UserVip_UserId");
            entity.HasIndex(e => e.PackageId, "IX_UserVip_PackageId");
            entity.HasIndex(e => e.OrderId, "IX_UserVip_OrderId");

            entity.HasIndex(e => new { e.UserId, e.ExpiresAt }, "IX_UserVip_User_ExpiresAt");
            entity.HasIndex(e => e.IsActive, "IX_UserVip_IsActive");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C7702867D");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ__User__A9D10534F7D210A6").IsUnique();

            entity.Property(e => e.Avatar).HasMaxLength(400);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Password).HasMaxLength(256);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.EmailVerificationToken).HasMaxLength(256);
            entity.Property(e => e.EmailVerifiedAt).HasPrecision(0);
            entity.Property(e => e.PasswordResetToken).HasMaxLength(256);
            entity.Property(e => e.PasswordResetExpires).HasPrecision(0);
            entity.Property(e => e.RefreshToken).HasMaxLength(256);
            entity.Property(e => e.RefreshTokenExpires).HasPrecision(0);

        });

        modelBuilder.Entity<UserCoupon>(entity =>
        {
            entity.HasKey(e => e.UserCouponId).HasName("PK__UserCoup__22994B538C20FA05");

            entity.ToTable("UserCoupon");

            entity.Property(e => e.UsedAt).HasPrecision(0);

            entity.HasOne(d => d.Coupon).WithMany(p => p.UserCoupons)
                .HasForeignKey(d => d.CouponId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserCoupon_Coupon");

            entity.HasOne(d => d.User).WithMany(p => p.UserCoupons)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserCoupon_User");
        });

        modelBuilder.Entity<UserFavorite>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ListingId });

            entity.ToTable("UserFavorite");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Listing).WithMany(p => p.UserFavorites)
                .HasForeignKey(d => d.ListingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UF_Listing");

            entity.HasOne(d => d.User).WithMany(p => p.UserFavorites)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UF_User");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK_Feedback");
            entity.ToTable("Feedback");

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Message).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt)
                  .HasPrecision(0)
                  .HasDefaultValueSql("(sysutcdatetime())");

            // rating 1..5
            entity.HasCheckConstraint("CK_Feedback_Rating", "[Rating] BETWEEN 1 AND 5");

            // FK -> User (delete user => set null)
            entity.HasOne(d => d.User).WithMany(p => p.Feedbacks)
                  .HasForeignKey(d => d.UserId)
                  .OnDelete(DeleteBehavior.SetNull)
                  .HasConstraintName("FK_Feedback_User");

            // indexes
            entity.HasIndex(e => e.UserId).HasDatabaseName("IX_Feedback_UserId");
            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("IX_Feedback_CreatedAt");
        });

        modelBuilder.Entity<Ward>(entity =>
        {
            entity.HasKey(e => e.WardId).HasName("PK__Ward__C6BD9BCA8AF335B1");
            entity.ToTable("Ward");
            entity.HasIndex(e => new { e.ProvinceId, e.Name }, "UQ_Ward").IsUnique();
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Province).WithMany(p => p.Wards)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ward_Province");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

