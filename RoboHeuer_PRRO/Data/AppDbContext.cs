using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using RoboHeuer_PRRO.Models;

namespace RoboHeuer_PRRO.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Karten> Kartens { get; set; }

    public virtual DbSet<ScoreBlackjack> ScoreBlackjacks { get; set; }

    public virtual DbSet<ScoreDice> ScoreDices { get; set; }

    public virtual DbSet<ScoreHangman> ScoreHangmen { get; set; }

    public virtual DbSet<Usertable> Usertables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql("name=ConnectionStrings:DefaultConnection", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.4.7-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Karten>(entity =>
        {
            entity.HasKey(e => e.KartenId).HasName("PRIMARY");
        });

        modelBuilder.Entity<ScoreBlackjack>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.User).WithMany(p => p.ScoreBlackjacks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("score_blackjack_ibfk_1");
        });

        modelBuilder.Entity<ScoreDice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.User).WithMany(p => p.ScoreDices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("score_dice_ibfk_1");
        });

        modelBuilder.Entity<ScoreHangman>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.User).WithMany(p => p.ScoreHangmen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("score_hangman_ibfk_1");
        });

        modelBuilder.Entity<Usertable>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
