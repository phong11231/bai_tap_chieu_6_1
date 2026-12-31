using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Bai_Tap.Models;

public partial class CandidatesContext : DbContext
{
    public CandidatesContext()
    {
    }

    public CandidatesContext(DbContextOptions<CandidatesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Candidate> Candidates { get; set; }

    public virtual DbSet<Job> Jobs { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=sql5112.site4now.net;Database=db_ad2736_phat;User Id=db_ad2736_phat_admin;Password=Neednottoknow0510@;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasKey(e => e.Cvno).HasName("PK__Candidat__A0A83869154B2CD1");

            entity.ToTable("Candidate");

            entity.HasIndex(e => e.EmailAddress, "UQ__Candidat__49A147400071FA06").IsUnique();

            entity.Property(e => e.Cvno).HasColumnName("CVNo");
            entity.Property(e => e.EmailAddress).HasMaxLength(100);
            entity.Property(e => e.ExpectedSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FullName).HasMaxLength(100);

            entity.HasMany(d => d.SkillNos).WithMany(p => p.Cvnos)
                .UsingEntity<Dictionary<string, object>>(
                    "CandidateSkill",
                    r => r.HasOne<Skill>().WithMany()
                        .HasForeignKey("SkillNo")
                        .HasConstraintName("FK__Candidate__Skill__4BAC3F29"),
                    l => l.HasOne<Candidate>().WithMany()
                        .HasForeignKey("Cvno")
                        .HasConstraintName("FK__CandidateS__CVNo__4AB81AF0"),
                    j =>
                    {
                        j.HasKey("Cvno", "SkillNo").HasName("PK__Candidat__7D5237F8EAD679E3");
                        j.ToTable("CandidateSkill");
                        j.IndexerProperty<int>("Cvno").HasColumnName("CVNo");
                    });
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.JobId).HasName("PK__Job__056690C28AAB1A8C");

            entity.ToTable("Job");

            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.RequiredMaxSalary).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.RequiredSkill).WithMany(p => p.Jobs)
                .HasForeignKey(d => d.RequiredSkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Job__RequiredSki__4E88ABD4");
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.SkillNo).HasName("PK__Skill__DFA0F91C5FEBE968");

            entity.ToTable("Skill");

            entity.HasIndex(e => e.SkillName, "UQ__Skill__B63C65711DCB4E47").IsUnique();

            entity.Property(e => e.SkillName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
