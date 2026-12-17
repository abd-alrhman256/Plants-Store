using System;
using System.Collections.Generic;
using FinalProject.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Core.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<LightRequirement> LightRequirements { get; set; }
    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<PlantCareInfo> PlantCareInfos { get; set; }

    public virtual DbSet<PlantDetail> PlantDetails { get; set; }

    public virtual DbSet<PlantType> PlantTypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductSpec> ProductSpecs { get; set; }

    public virtual DbSet<WateringFrequency> WateringFrequencies { get; set; }
    

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("Data Source=localhost:1521/XEPDB1;User Id=FinalProject;Password=12345678;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("FINALPROJECT")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("SYS_C008295");

            entity.ToTable("ADMINS");

            entity.Property(e => e.AdminId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ADMIN_ID");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP\n")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FULL_NAME");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PASSWORD_HASH");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERNAME");
        });
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId);

            entity.ToTable("ROLE");

            entity.Property(e => e.RoleId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ROLE_ID");

            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ROLE_NAME");
        });
        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.LoginId);

            entity.ToTable("LOGIN");

            entity.Property(e => e.LoginId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("LOGIN_ID");

            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("USERNAME");

            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");

            entity.Property(e => e.RoleId)
                .HasColumnType("NUMBER")
                .HasColumnName("ROLE_ID");

            entity.HasOne(d => d.Role)
                .WithMany(p => p.Logins)
                .HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.CartId).HasName("SYS_C008390");

            entity.ToTable("CARTS");

            entity.HasIndex(e => e.CustomerId, "SYS_C008391").IsUnique();

            entity.Property(e => e.CartId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("CART_ID");
            entity.Property(e => e.CustomerId)
                .HasColumnType("NUMBER")
                .HasColumnName("CUSTOMER_ID");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("UPDATED_AT");

            entity.HasOne(d => d.Customer).WithOne(p => p.Cart)
                .HasForeignKey<Cart>(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CART_CUSTOMER");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.CartItemId).HasName("SYS_C008398");

            entity.ToTable("CART_ITEMS");

            entity.HasIndex(e => new { e.CartId, e.ProductId }, "UQ_CART_PRODUCT").IsUnique();

            entity.Property(e => e.CartItemId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("CART_ITEM_ID");
            entity.Property(e => e.AddedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("ADDED_AT");
            entity.Property(e => e.CartId)
                .HasColumnType("NUMBER")
                .HasColumnName("CART_ID");
            entity.Property(e => e.ProductId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Quantity)
                .HasColumnType("NUMBER")
                .HasColumnName("QUANTITY");

            entity.HasOne(d => d.Cart).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.CartId)
                .HasConstraintName("FK_CI_CART");

            entity.HasOne(d => d.Product).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CI_PRODUCT");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("SYS_C008303");

            entity.ToTable("CATEGORIES");

            entity.HasIndex(e => e.Name, "SYS_C008304").IsUnique();

            entity.Property(e => e.CategoryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("IMAGE_URL");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("1\n        ")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("IS_ACTIVE");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("SYS_C008386");

            entity.ToTable("CUSTOMERS");

            entity.HasIndex(e => e.Email, "SYS_C008387").IsUnique();

            entity.Property(e => e.CustomerId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("CUSTOMER_ID");
            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP\n")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("FULL_NAME");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("1")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("IS_ACTIVE");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("PASSWORD_HASH");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHONE");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("SYS_C008354");

            entity.ToTable("INVENTORY");

            entity.HasIndex(e => e.ProductId, "SYS_C008355").IsUnique();

            entity.Property(e => e.InventoryId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("INVENTORY_ID");
            entity.Property(e => e.ProductId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Quantity)
                .HasDefaultValueSql("0 ")
                .HasColumnType("NUMBER")
                .HasColumnName("QUANTITY");
            entity.Property(e => e.ReorderLevel)
                .HasDefaultValueSql("5 ")
                .HasColumnType("NUMBER")
                .HasColumnName("REORDER_LEVEL");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("UPDATED_AT");

            entity.HasOne(d => d.Product).WithOne(p => p.Inventory)
                .HasForeignKey<Inventory>(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_INVENTORY_PRODUCT");
        });

        modelBuilder.Entity<LightRequirement>(entity =>
        {
            entity.HasKey(e => e.LightId).HasName("SYS_C008311");

            entity.ToTable("LIGHT_REQUIREMENTS");

            entity.HasIndex(e => e.Name, "SYS_C008312").IsUnique();

            entity.Property(e => e.LightId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("LIGHT_ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("SYS_C008366");

            entity.ToTable("ORDERS");

            entity.HasIndex(e => e.OrderNumber, "SYS_C008367").IsUnique();

            entity.Property(e => e.OrderId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CUSTOMER_NAME");
            entity.Property(e => e.DeliveryAddress)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("DELIVERY_ADDRESS");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ORDER_NUMBER");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValueSql("'Cash on Delivery'")
                .HasColumnName("PAYMENT_METHOD");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PHONE");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("'Pending' ")
                .HasColumnName("STATUS");
            entity.Property(e => e.TotalAmount)
                .HasDefaultValueSql("0 ")
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("TOTAL_AMOUNT");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("SYS_C008378");

            entity.ToTable("ORDER_ITEMS");

            entity.Property(e => e.OrderItemId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ORDER_ITEM_ID");
            entity.Property(e => e.LineTotal)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("LINE_TOTAL");
            entity.Property(e => e.OrderId)
                .HasColumnType("NUMBER")
                .HasColumnName("ORDER_ID");
            entity.Property(e => e.ProductId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.Quantity)
                .HasColumnType("NUMBER")
                .HasColumnName("QUANTITY");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("UNIT_PRICE");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ORDER_ITEMS_ORDER");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ORDER_ITEMS_PRODUCT");
        });

        modelBuilder.Entity<PlantCareInfo>(entity =>
        {
            entity.HasKey(e => e.CareId).HasName("SYS_C008337");

            entity.ToTable("PLANT_CARE_INFO");

            entity.HasIndex(e => e.PlantTypeId, "SYS_C008338").IsUnique();

            entity.Property(e => e.CareId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("CARE_ID");
            entity.Property(e => e.Instructions)
                .HasMaxLength(3000)
                .IsUnicode(false)
                .HasColumnName("INSTRUCTIONS");
            entity.Property(e => e.LightId)
                .HasColumnType("NUMBER")
                .HasColumnName("LIGHT_ID");
            entity.Property(e => e.PlantTypeId)
                .HasColumnType("NUMBER")
                .HasColumnName("PLANT_TYPE_ID");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TITLE");
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("UPDATED_AT");
            entity.Property(e => e.WateringId)
                .HasColumnType("NUMBER")
                .HasColumnName("WATERING_ID");

            entity.HasOne(d => d.Light).WithMany(p => p.PlantCareInfos)
                .HasForeignKey(d => d.LightId)
                .HasConstraintName("FK_CARE_INFO_LIGHT");

            entity.HasOne(d => d.PlantType).WithOne(p => p.PlantCareInfo)
                .HasForeignKey<PlantCareInfo>(d => d.PlantTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARE_INFO_PLANT_TYPE");

            entity.HasOne(d => d.Watering).WithMany(p => p.PlantCareInfos)
                .HasForeignKey(d => d.WateringId)
                .HasConstraintName("FK_CARE_INFO_WATERING");
        });

        modelBuilder.Entity<PlantDetail>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("SYS_C008328");

            entity.ToTable("PLANT_DETAILS");

            entity.Property(e => e.ProductId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.CareInstructions)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("CARE_INSTRUCTIONS");
            entity.Property(e => e.LightId)
                .HasColumnType("NUMBER")
                .HasColumnName("LIGHT_ID");
            entity.Property(e => e.MatureHeightCm)
                .HasColumnType("NUMBER")
                .HasColumnName("MATURE_HEIGHT_CM");
            entity.Property(e => e.PetSafe)
                .HasColumnType("NUMBER(1)")
                .HasColumnName("PET_SAFE");
            entity.Property(e => e.PlantTypeId)
                .HasColumnType("NUMBER")
                .HasColumnName("PLANT_TYPE_ID");
            entity.Property(e => e.WateringId)
                .HasColumnType("NUMBER")
                .HasColumnName("WATERING_ID");

            entity.HasOne(d => d.Light).WithMany(p => p.PlantDetails)
                .HasForeignKey(d => d.LightId)
                .HasConstraintName("FK_PLANT_DETAILS_LIGHT");

            entity.HasOne(d => d.PlantType).WithMany(p => p.PlantDetails)
                .HasForeignKey(d => d.PlantTypeId)
                .HasConstraintName("FK_PLANT_DETAILS_TYPES");

            entity.HasOne(d => d.Product).WithOne(p => p.PlantDetail)
                .HasForeignKey<PlantDetail>(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PLANT_DETAILS_PRODUCTS");

            entity.HasOne(d => d.Watering).WithMany(p => p.PlantDetails)
                .HasForeignKey(d => d.WateringId)
                .HasConstraintName("FK_PLANT_DETAILS_WATERING");
        });

        modelBuilder.Entity<PlantType>(entity =>
        {
            entity.HasKey(e => e.PlantTypeId).HasName("SYS_C008307");

            entity.ToTable("PLANT_TYPES");

            entity.HasIndex(e => e.Name, "SYS_C008308").IsUnique();

            entity.Property(e => e.PlantTypeId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("PLANT_TYPE_ID");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("SYS_C008324");

            entity.ToTable("PRODUCTS");

            entity.Property(e => e.ProductId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.CategoryId)
                .HasColumnType("NUMBER")
                .HasColumnName("CATEGORY_ID");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.Description)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("DESCRIPTION");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("IMAGE_URL");
            entity.Property(e => e.IsActive)
                .HasDefaultValueSql("1\n        ")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("IS_ACTIVE");
            entity.Property(e => e.IsFeatured)
                .HasDefaultValueSql("0\n        ")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("IS_FEATURED");
            entity.Property(e => e.IsPlant)
                .HasDefaultValueSql("0\n        ")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("IS_PLANT");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("NAME");
            entity.Property(e => e.Price)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("PRICE");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRODUCTS_CATEGORIES");
        });

        modelBuilder.Entity<ProductSpec>(entity =>
        {
            entity.HasKey(e => e.SpecId).HasName("SYS_C008346");

            entity.ToTable("PRODUCT_SPECS");

            entity.Property(e => e.SpecId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("SPEC_ID");
            entity.Property(e => e.ProductId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRODUCT_ID");
            entity.Property(e => e.SpecName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SPEC_NAME");
            entity.Property(e => e.SpecValue)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("SPEC_VALUE");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductSpecs)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRODUCT_SPECS_PRODUCT");
        });

        modelBuilder.Entity<WateringFrequency>(entity =>
        {
            entity.HasKey(e => e.WateringId).HasName("SYS_C008315");

            entity.ToTable("WATERING_FREQUENCIES");

            entity.HasIndex(e => e.Name, "SYS_C008316").IsUnique();

            entity.Property(e => e.WateringId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("WATERING_ID");
            entity.Property(e => e.DaysInterval)
                .HasColumnType("NUMBER")
                .HasColumnName("DAYS_INTERVAL");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NAME");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
