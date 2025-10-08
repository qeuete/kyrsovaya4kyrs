using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Magaz.Models;

public partial class TehnicalShopContext : DbContext
{
    public TehnicalShopContext()
    {
    }

    public TehnicalShopContext(DbContextOptions<TehnicalShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<AudioDevice> AudioDevices { get; set; }

    public virtual DbSet<CartItem> CartItems { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Computer> Computers { get; set; }

    public virtual DbSet<FavoriteItem> FavoriteItems { get; set; }

    public virtual DbSet<Laptop> Laptops { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Phone> Phones { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SalesReport> SalesReports { get; set; }

    public virtual DbSet<Tablet> Tablets { get; set; }

    public virtual DbSet<Tv> Tvs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAddress> UserAddresses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-CMO5NDV\\SQLEXPRESS;Initial Catalog=TehnicalShop;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.IdArticle).HasName("PK__Articles__2CC641E47ED3B428");

            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.User).WithMany(p => p.Articles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Articles__UserId__7A672E12");
        });

        modelBuilder.Entity<AudioDevice>(entity =>
        {
            entity.HasKey(e => e.IdAudioDevice).HasName("PK__AudioDev__F41B1767463BD8CC");

            entity.Property(e => e.AudioType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Connectivity)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Product).WithMany(p => p.AudioDevices)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__AudioDevi__Produ__66603565");
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.IdCartItem).HasName("PK__CartItem__06D8E88325000B90");

            entity.ToTable("CartItem");

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__CartItem__Produc__6FE99F9F");

            entity.HasOne(d => d.User).WithMany(p => p.CartItems)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__CartItem__UserId__6EF57B66");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.IdCategory).HasName("PK__Category__CBD74706FF3868F2");

            entity.ToTable("Category");

            entity.Property(e => e.NameCategory)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Computer>(entity =>
        {
            entity.HasKey(e => e.IdComputer).HasName("PK__Computer__8BEDE9C537FE6128");

            entity.Property(e => e.Cpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CPU");
            entity.Property(e => e.Gpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("GPU");
            entity.Property(e => e.Height).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Length).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Motherboard)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Ram).HasColumnName("RAM");
            entity.Property(e => e.Storage)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Width).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.Computers)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Computers__Produ__5DCAEF64");
        });

        modelBuilder.Entity<FavoriteItem>(entity =>
        {
            entity.HasKey(e => e.IdFavoriteItem).HasName("PK__Favorite__F05E338B9543F657");

            entity.ToTable("FavoriteItem");

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.FavoriteItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__FavoriteI__Produ__73BA3083");

            entity.HasOne(d => d.User).WithMany(p => p.FavoriteItems)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__FavoriteI__UserI__72C60C4A");
        });

        modelBuilder.Entity<Laptop>(entity =>
        {
            entity.HasKey(e => e.IdLaptop).HasName("PK__Laptops__F5789899EC413FB9");

            entity.Property(e => e.Cpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CPU");
            entity.Property(e => e.Gpu)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("GPU");
            entity.Property(e => e.Height).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Length).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Ram).HasColumnName("RAM");
            entity.Property(e => e.ScreenSize)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Storage)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Width).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.Laptops)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Laptops__Product__5AEE82B9");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder).HasName("PK__Orders__C38F30091AF1DA27");

            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.TotalSum).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Orders__UserId__6C190EBB");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.IdOrderItem).HasName("PK__OrderIte__65E8C2F371ECA740");

            entity.ToTable("OrderItem");

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProductId).HasColumnName("Product_ID");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__OrderItem__Order__76969D2E");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__OrderItem__Produ__778AC167");
        });

        modelBuilder.Entity<Phone>(entity =>
        {
            entity.HasKey(e => e.IdPhone).HasName("PK__Phones__7F4A3AF0C6F12195");

            entity.Property(e => e.ChargingInterface)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Height).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Length).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OsVersion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ScreenSize)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ScreenType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Storage)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Width).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.Phones)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Phones__ProductI__60A75C0F");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct).HasName("PK__Products__2E8946D4231954BE");

            entity.Property(e => e.Brand)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ProductUrl)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Products__Catego__5535A963");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.IdReview).HasName("PK__Reviews__BB56047D0A27C00B");

            entity.Property(e => e.Comment)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Product).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reviews__Product__02084FDA");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reviews__UserId__01142BA1");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("PK__Roles__B43690542C7DCB51");

            entity.Property(e => e.NameRole)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SalesReport>(entity =>
        {
            entity.HasKey(e => e.IdReport).HasName("PK__SalesRep__46F9D6CE1C6C45B6");

            entity.Property(e => e.ReportDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TotalRevenue).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.User).WithMany(p => p.SalesReports)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SalesRepo__UserI__7D439ABD");
        });

        modelBuilder.Entity<Tablet>(entity =>
        {
            entity.HasKey(e => e.IdTable).HasName("PK__Tablets__175D4A54A388A103");

            entity.Property(e => e.ChargingInterface)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Height).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Length).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Os)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OsVersion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ScreenSize).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ScreenType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Storage)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Weight).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Width).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.Tablets)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Tablets__Product__693CA210");
        });

        modelBuilder.Entity<Tv>(entity =>
        {
            entity.HasKey(e => e.IdTv).HasName("PK__TVs__B7701AA83440BD6F");

            entity.ToTable("TVs");

            entity.Property(e => e.IdTv).HasColumnName("IdTV");
            entity.Property(e => e.ScreenResolution)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ScreenSize).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.ScreenType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SmartTv)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Product).WithMany(p => p.Tvs)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__TVs__ProductId__6383C8BA");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PK__Users__B7C926389A25C9E8");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534D6D5B92C").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.MiddleName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.ResetToken)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResetTokenExpiry).HasColumnType("datetime");
            entity.Property(e => e.Surname)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__Users__RoleId__4CA06362");
        });

        modelBuilder.Entity<UserAddress>(entity =>
        {
            entity.HasKey(e => e.IdAddress).HasName("PK__UserAddr__F1CFF37F98285CB9");

            entity.Property(e => e.Apartament)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CourierComment)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.House)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Street)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.UserAddresses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__UserAddre__UserI__4F7CD00D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
