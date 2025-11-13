using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SrAvalonia.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialUnit> MaterialUnits { get; set; }

    public virtual DbSet<Materialtype> Materialtypes { get; set; }

    public virtual DbSet<Producttype> Producttypes { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Suppliertype> Suppliertypes { get; set; }

    public virtual DbSet<Supply> Supplies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=qwe;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.MaterialId).HasName("materials_pkey");

            entity.ToTable("materials");

            entity.Property(e => e.MaterialId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("material_id");
            entity.Property(e => e.MaterialName)
                .HasMaxLength(200)
                .HasColumnName("material_name");
            entity.Property(e => e.MaterialTypeId).HasColumnName("material_type_id");
            entity.Property(e => e.MinQuantity)
                .HasPrecision(12, 2)
                .HasColumnName("min_quantity");
            entity.Property(e => e.PackageQuantity)
                .HasPrecision(10, 2)
                .HasColumnName("package_quantity");
            entity.Property(e => e.StockQuantity)
                .HasPrecision(12, 2)
                .HasColumnName("stock_quantity");
            entity.Property(e => e.UnitCost)
                .HasPrecision(12, 2)
                .HasColumnName("unit_cost");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.MaterialType).WithMany(p => p.Materials)
                .HasForeignKey(d => d.MaterialTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("materials_material_type_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.Materials)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("materials_unit_id_fkey");
        });

        modelBuilder.Entity<MaterialUnit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("material_units_pkey");

            entity.ToTable("material_units");

            entity.Property(e => e.UnitId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("unit_id");
            entity.Property(e => e.UnitName)
                .HasMaxLength(50)
                .HasColumnName("unit_name");
        });

        modelBuilder.Entity<Materialtype>(entity =>
        {
            entity.HasKey(e => e.MaterialTypeId).HasName("materialtypes_pkey");

            entity.ToTable("materialtypes");

            entity.Property(e => e.MaterialTypeId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("material_type_id");
            entity.Property(e => e.LossPercent)
                .HasPrecision(5, 4)
                .HasColumnName("loss_percent");
            entity.Property(e => e.MaterialTypeName)
                .HasMaxLength(100)
                .HasColumnName("material_type_name");
        });

        modelBuilder.Entity<Producttype>(entity =>
        {
            entity.HasKey(e => e.ProductTypeId).HasName("producttypes_pkey");

            entity.ToTable("producttypes");

            entity.Property(e => e.ProductTypeId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("product_type_id");
            entity.Property(e => e.ProductTypeName)
                .HasMaxLength(100)
                .HasColumnName("product_type_name");
            entity.Property(e => e.TypeCoefficient)
                .HasPrecision(10, 2)
                .HasColumnName("type_coefficient");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("suppliers_pkey");

            entity.ToTable("suppliers");

            entity.Property(e => e.SupplierId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("supplier_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(200)
                .HasColumnName("supplier_name");
            entity.Property(e => e.SupplierTypeId).HasColumnName("supplier_type_id");
            entity.Property(e => e.TaxNumber)
                .HasMaxLength(20)
                .HasColumnName("tax_number");

            entity.HasOne(d => d.SupplierType).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.SupplierTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("suppliers_supplier_type_id_fkey");
        });

        modelBuilder.Entity<Suppliertype>(entity =>
        {
            entity.HasKey(e => e.SupplierTypeId).HasName("suppliertypes_pkey");

            entity.ToTable("suppliertypes");

            entity.Property(e => e.SupplierTypeId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("supplier_type_id");
            entity.Property(e => e.SupplierTypeName)
                .HasMaxLength(50)
                .HasColumnName("supplier_type_name");
        });

        modelBuilder.Entity<Supply>(entity =>
        {
            entity.HasKey(e => e.SupplyId).HasName("supplies_pkey");

            entity.ToTable("supplies");

            entity.Property(e => e.SupplyId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("supply_id");
            entity.Property(e => e.MaterialId).HasColumnName("material_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");

            entity.HasOne(d => d.Material).WithMany(p => p.Supplies)
                .HasForeignKey(d => d.MaterialId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplies_material_id_fkey");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Supplies)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("supplies_supplier_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
