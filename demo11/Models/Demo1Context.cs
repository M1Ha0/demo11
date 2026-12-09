using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demo11.Models;

public partial class Demo1Context : DbContext
{
    public Demo1Context()
    {
    }

    public Demo1Context(DbContextOptions<Demo1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Addre> Addres { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Usertable> Usertables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=demo1;Persist Security Info=True;User ID=user13;Password=user13;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Addre>(entity =>
        {
            entity.HasKey(e => e.Idardes).HasName("PK_adres");

            entity.ToTable("addres");

            entity.Property(e => e.Idardes).HasColumnName("idardes");
            entity.Property(e => e.Ardes)
                .HasMaxLength(50)
                .HasColumnName("ardes");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articl)
                .HasMaxLength(50)
                .HasColumnName("articl");
            entity.Property(e => e.Cod).HasColumnName("cod");
            entity.Property(e => e.Datedelever).HasColumnName("datedelever");
            entity.Property(e => e.Dateorder).HasColumnName("dateorder");
            entity.Property(e => e.Idadres).HasColumnName("idadres");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.HasOne(d => d.ArticlNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Articl)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_order_product");

            entity.HasOne(d => d.IdadresNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Idadres)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_order_adres");

            entity.HasOne(d => d.LoginNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Login)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_order_usertable");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Articl);

            entity.ToTable("product");

            entity.Property(e => e.Articl)
                .HasMaxLength(50)
                .HasColumnName("articl");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.Decription)
                .HasMaxLength(150)
                .HasColumnName("decription");
            entity.Property(e => e.Img)
                .HasMaxLength(50)
                .HasColumnName("img");
            entity.Property(e => e.Manufacture)
                .HasMaxLength(50)
                .HasColumnName("manufacture");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Productname)
                .HasMaxLength(50)
                .HasColumnName("productname");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Sale).HasColumnName("sale");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("unit");
        });

        modelBuilder.Entity<Usertable>(entity =>
        {
            entity.HasKey(e => e.Login);

            entity.ToTable("usertable");

            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Fio)
                .HasMaxLength(50)
                .HasColumnName("fio");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
