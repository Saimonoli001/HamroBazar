using System;
using System.Collections.Generic;
using HamroBazar.Models;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Data;

public partial class HamroBazarDbContext : DbContext
{
    public HamroBazarDbContext(DbContextOptions<HamroBazarDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AimodelVersion> AimodelVersions { get; set; }

    public virtual DbSet<BuyerDemand> BuyerDemands { get; set; }

    public virtual DbSet<BuyerProfile> BuyerProfiles { get; set; }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<DemandForecast> DemandForecasts { get; set; }

    public virtual DbSet<FarmerProfile> FarmerProfiles { get; set; }

    public virtual DbSet<MarketPriceRecord> MarketPriceRecords { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductImage> ProductImages { get; set; }

    public virtual DbSet<ProductMatch> ProductMatches { get; set; }

    public virtual DbSet<QualityAssessment> QualityAssessments { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SeasonalRecommendation> SeasonalRecommendations { get; set; }

    public virtual DbSet<ShelfLifeEstimate> ShelfLifeEstimates { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAddress> UserAddresses { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AimodelVersion>(entity =>
        {
            entity.HasKey(e => e.ModelId).HasName("PK__AIModelV__E8D7A1CCA61FAC9A");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BuyerDemand>(entity =>
        {
            entity.HasKey(e => e.DemandId).HasName("PK__BuyerDem__36081865373F83EA");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.DemandStatus).HasDefaultValue("Open");

            entity.HasOne(d => d.Buyer).WithMany(p => p.BuyerDemands)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BuyerDemands_Buyers");

            entity.HasOne(d => d.Category).WithMany(p => p.BuyerDemands).HasConstraintName("FK_BuyerDemands_Categories");
        });

        modelBuilder.Entity<BuyerProfile>(entity =>
        {
            entity.HasKey(e => e.BuyerId).HasName("PK__BuyerPro__4B81C1CADE2B9CB5");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.User).WithOne(p => p.BuyerProfile)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BuyerProfiles_Users");
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.CartId).HasName("PK__Carts__51BCD7970EFAE57D");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Buyer).WithOne(p => p.Cart)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Carts_Buyers");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.CartItemId).HasName("PK__CartItem__488B0B2AF1711BC1");

            entity.Property(e => e.AddedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Cart).WithMany(p => p.CartItems).HasConstraintName("FK_CartItems_Carts");

            entity.HasOne(d => d.Product).WithMany(p => p.CartItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartItems_Products");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A2BB9C94353");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.ConversationId).HasName("PK__Conversa__C050D897199E0248");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Conversations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Conversations_Buyers");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Conversations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Conversations_Farmers");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.DeliveryId).HasName("PK__Deliveri__626D8FEE548D17BF");

            entity.Property(e => e.DeliveryStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.Order).WithOne(p => p.Delivery)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Deliveries_Orders");
        });

        modelBuilder.Entity<DemandForecast>(entity =>
        {
            entity.HasKey(e => e.ForecastId).HasName("PK__DemandFo__7F2744585A23F7C1");

            entity.Property(e => e.GeneratedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Category).WithMany(p => p.DemandForecasts).HasConstraintName("FK_Forecasts_Categories");

            entity.HasOne(d => d.Model).WithMany(p => p.DemandForecasts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Forecasts_Model");
        });

        modelBuilder.Entity<FarmerProfile>(entity =>
        {
            entity.HasKey(e => e.FarmerId).HasName("PK__FarmerPr__731B88E8E929AEAE");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.VerificationStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.User).WithOne(p => p.FarmerProfile)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FarmerProfiles_Users");
        });

        modelBuilder.Entity<MarketPriceRecord>(entity =>
        {
            entity.HasKey(e => e.MarketPriceId).HasName("PK__MarketPr__29A433A24DA51AD6");

            entity.HasOne(d => d.Category).WithMany(p => p.MarketPriceRecords).HasConstraintName("FK_MarketPrices_Categories");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C037C518FEF62");

            entity.Property(e => e.SentAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Conversations");

            entity.HasOne(d => d.SenderUser).WithMany(p => p.Messages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Users");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BAFB3AE6650");

            entity.Property(e => e.OrderStatus).HasDefaultValue("Pending");
            entity.Property(e => e.OrderedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Orders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Buyers");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Orders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Farmers");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PK__OrderIte__57ED06A121C9F292");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Orders");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_Products");
        });

        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__OrderSta__4D7B4ADDE33B1BB1");

            entity.Property(e => e.ChangedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.OrderStatusHistories).HasConstraintName("FK_OrderHistory_Users");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderStatusHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderHistory_Orders");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A587444C2C2");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.PaymentStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Orders");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Methods");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.PaymentMethodId).HasName("PK__PaymentM__DC31C1F31614F44C");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__Products__B40CC6EDC99867E6");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.ListingStatus).HasDefaultValue("Active");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Categories");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Products)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Farmers");
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("PK__ProductI__7516F4ECC64F5B82");

            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductImages).HasConstraintName("FK_ProductImages_Products");
        });

        modelBuilder.Entity<ProductMatch>(entity =>
        {
            entity.HasKey(e => e.MatchId).HasName("PK__ProductM__4218C837950B2960");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.MatchStatus).HasDefaultValue("Suggested");

            entity.HasOne(d => d.Demand).WithMany(p => p.ProductMatches).HasConstraintName("FK_Matches_Demands");

            entity.HasOne(d => d.Forecast).WithMany(p => p.ProductMatches).HasConstraintName("FK_Matches_Forecasts");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductMatches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Matches_Products");
        });

        modelBuilder.Entity<QualityAssessment>(entity =>
        {
            entity.HasKey(e => e.AssessmentId).HasName("PK__QualityA__3D2BF83E96F44D71");

            entity.Property(e => e.AssessedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.AssessedByUser).WithMany(p => p.QualityAssessments).HasConstraintName("FK_Quality_User");

            entity.HasOne(d => d.Model).WithMany(p => p.QualityAssessments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quality_Model");

            entity.HasOne(d => d.Product).WithMany(p => p.QualityAssessments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quality_Product");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE3A7CEA5FB0");
        });

        modelBuilder.Entity<SeasonalRecommendation>(entity =>
        {
            entity.HasKey(e => e.RecommendationId).HasName("PK__Seasonal__AA15BEC4E2F80724");

            entity.Property(e => e.GeneratedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Model).WithMany(p => p.SeasonalRecommendations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recommendations_Model");
        });

        modelBuilder.Entity<ShelfLifeEstimate>(entity =>
        {
            entity.HasKey(e => e.EstimateId).HasName("PK__ShelfLif__ABEBF4D5D6813AF1");

            entity.Property(e => e.EstimatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Model).WithMany(p => p.ShelfLifeEstimates)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShelfLife_Model");

            entity.HasOne(d => d.Product).WithMany(p => p.ShelfLifeEstimates)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ShelfLife_Product");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId).HasName("PK__SystemSe__54372AFD726A55BC");

            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetime())");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC84BABE6A");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UserAddress>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("PK__UserAddr__091C2A1B355B8F6C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.User).WithMany(p => p.UserAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserAddresses_Users");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.Property(e => e.AssignedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Roles");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoles_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
