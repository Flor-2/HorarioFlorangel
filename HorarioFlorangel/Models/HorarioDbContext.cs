using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HorarioFlorangel.Models;

public partial class HorarioDbContext : DbContext
{
    public HorarioDbContext()
    {
    }

    public HorarioDbContext(DbContextOptions<HorarioDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asignatura> Asignaturas { get; set; }

    public virtual DbSet<Aula> Aulas { get; set; }

    public virtual DbSet<DiasSemanale> DiasSemanales { get; set; }

    public virtual DbSet<Docente> Docentes { get; set; }

    public virtual DbSet<Especialidad> Especialidads { get; set; }

    public virtual DbSet<Grupo> Grupos { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<NivelEducativo> NivelEducativos { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=Edwin; Database=HorarioDB; Trusted_Connection=true; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asignatura>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Asignatu__3213E83FB666FD71");

            entity.ToTable("Asignatura");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.HorasSemanales).HasColumnName("horasSemanales");
            entity.Property(e => e.IdEspecialidad).HasColumnName("idEspecialidad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.Asignaturas)
                .HasForeignKey(d => d.IdEspecialidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Asignatura_Especialidad");
        });

        modelBuilder.Entity<Aula>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Aula__3213E83F542E8812");

            entity.ToTable("Aula");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Capacidad).HasColumnName("capacidad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<DiasSemanale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DiasSema__3213E83F89BBFDFA");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Docente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Docente__3213E83F04907545");

            entity.ToTable("Docente");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HorasMax).HasColumnName("horasMax");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasMany(d => d.IdEspecialidads).WithMany(p => p.IdDocentes)
                .UsingEntity<Dictionary<string, object>>(
                    "DocenteEspecialidad",
                    r => r.HasOne<Especialidad>().WithMany()
                        .HasForeignKey("IdEspecialidad")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DocenteEspecialidad_Especialidad"),
                    l => l.HasOne<Docente>().WithMany()
                        .HasForeignKey("IdDocente")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_DocenteEspecialidad_Docente"),
                    j =>
                    {
                        j.HasKey("IdDocente", "IdEspecialidad").HasName("PK__DocenteE__47D5EAFC9B49E96D");
                        j.ToTable("DocenteEspecialidad");
                        j.IndexerProperty<long>("IdDocente").HasColumnName("idDocente");
                        j.IndexerProperty<long>("IdEspecialidad").HasColumnName("idEspecialidad");
                    });
        });

        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Especial__3213E83F834368FE");

            entity.ToTable("Especialidad");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Grupo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Grupo__3213E83F4E495160");

            entity.ToTable("Grupo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdNivelEducativo).HasColumnName("idNivelEducativo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdNivelEducativoNavigation).WithMany(p => p.Grupos)
                .HasForeignKey(d => d.IdNivelEducativo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grupo_NivelEducativo");
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Periodo, e.Año }).HasName("PK__Horario__A678EB0F726D993C");

            entity.ToTable("Horario");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Periodo).HasColumnName("periodo");
            entity.Property(e => e.Año).HasColumnName("año");
            entity.Property(e => e.HoraFin).HasColumnName("horaFin");
            entity.Property(e => e.HoraInicio).HasColumnName("horaInicio");
            entity.Property(e => e.HorasAsignadas).HasColumnName("horasAsignadas");
            entity.Property(e => e.IdAsignatura).HasColumnName("idAsignatura");
            entity.Property(e => e.IdAula).HasColumnName("idAula");
            entity.Property(e => e.IdDiaSemanales).HasColumnName("idDiaSemanales");
            entity.Property(e => e.IdDocente).HasColumnName("idDocente");
            entity.Property(e => e.IdGrupo).HasColumnName("idGrupo");
            entity.Property(e => e.IdNivelEducativo).HasColumnName("idNivelEducativo");

            entity.HasOne(d => d.IdAsignaturaNavigation).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.IdAsignatura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Horario_Asignatura");

            entity.HasOne(d => d.IdAulaNavigation).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.IdAula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Horario_Aula");

            entity.HasOne(d => d.IdDiaSemanalesNavigation).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.IdDiaSemanales)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Horario_DiasSemanales");

            entity.HasOne(d => d.IdDocenteNavigation).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.IdDocente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Horario_Docente");

            entity.HasOne(d => d.IdNivelEducativoNavigation).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.IdNivelEducativo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Horario_NivelEducativo");
        });

        modelBuilder.Entity<NivelEducativo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NivelEdu__3213E83FB6D576E5");

            entity.ToTable("NivelEducativo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
