using System;
using System.Collections.Generic;
using ABC.Employees.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ABC.Employees.Infrastructure.Persistence;

public partial class ApplicationDbContext : DbContext
{   
    // Constructor que recibe las opciones de configuración para la base de datos, como la cadena de conexión, el proveedor de base de datos, etc.
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    //Representacion de las tablas

    public virtual DbSet<Afp> Afp { get; set; }

    public virtual DbSet<Cargo> Cargo { get; set; }

    public virtual DbSet<Departamento> Departamento { get; set; }

    public virtual DbSet<Empleado> Empleado { get; set; }

    public virtual DbSet<Evaluacion> Evaluacion { get; set; }

    public virtual DbSet<HistorialLaboral> HistorialLaboral { get; set; }

    public virtual DbSet<Rol> Rol { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    //Configuracion de las entidades y sus relaciones, como claves primarias, foraneas, indices, restricciones, etc.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Afp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AFP__3214EC07FC6A018E");

            entity.ToTable("AFP");

            entity.HasIndex(e => e.Nombre, "UQ__AFP__75E3EFCF090DC322").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PorcentajeAporte).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cargo__3214EC076DC2F810");

            entity.HasIndex(e => e.Nombre, "UQ__Cargo__75E3EFCF186A7D37").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departam__3214EC07E3739200");

            entity.HasIndex(e => e.Nombre, "UQ__Departam__75E3EFCF9F419AC1").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Empleado__3214EC075D77E1FD");

            entity.HasIndex(e => e.Dni, "UQ__Empleado__C030857527DB1FF2").IsUnique();

            entity.Property(e => e.Afpid).HasColumnName("AFPId");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Dni)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombres)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Sueldo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Afp).WithMany(p => p.Empleado)
                .HasForeignKey(d => d.Afpid)
                .HasConstraintName("FK_Empleado_AFP");

            entity.HasOne(d => d.Cargo).WithMany(p => p.Empleado)
                .HasForeignKey(d => d.CargoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Empleado_Cargo");

            entity.HasOne(d => d.Departamento).WithMany(p => p.Empleado)
                .HasForeignKey(d => d.DepartamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Empleado_Departamento");
        });

        modelBuilder.Entity<Evaluacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Evaluaci__3214EC07393105E3");

            entity.Property(e => e.Comentarios)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Puntaje).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Empleado).WithMany(p => p.EvaluacionEmpleado)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evaluacion_Empleado");

            entity.HasOne(d => d.Evaluador).WithMany(p => p.EvaluacionEvaluador)
                .HasForeignKey(d => d.EvaluadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evaluacion_Evaluador");
        });

        modelBuilder.Entity<HistorialLaboral>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Historia__3214EC0778FDA2CA");

            entity.HasOne(d => d.Cargo).WithMany(p => p.HistorialLaboral)
                .HasForeignKey(d => d.CargoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historial_Cargo");

            entity.HasOne(d => d.Departamento).WithMany(p => p.HistorialLaboral)
                .HasForeignKey(d => d.DepartamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historial_Departamento");

            entity.HasOne(d => d.Empleado).WithMany(p => p.HistorialLaboral)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historial_Empleado");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Rol__3214EC07C1E54619");

            entity.HasIndex(e => e.Nombre, "UQ__Rol__75E3EFCF0B77476D").IsUnique();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3214EC07B5EC9960");

            entity.HasIndex(e => e.Username, "UQ__Usuario__536C85E4DEC797E6").IsUnique();

            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Empleado).WithOne(p => p.Usuario)
                .HasForeignKey<Usuario>(d => d.EmpleadoId)
                .HasConstraintName("FK_Usuario_Empleado");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
