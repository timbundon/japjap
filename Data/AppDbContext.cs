using System;
using Microsoft.EntityFrameworkCore;
using App.Models;

namespace App.Data;

public class AppDbContext: DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options) {}
    public DbSet<User> Users => Set<User>();
    public DbSet<Deck> Decks => Set<Deck>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<CardStatistics> CardsStatistics => Set<CardStatistics>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<VoiceActor> VoiceActors => Set<VoiceActor>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Deck>(entity => {
            entity.HasOne<User>().WithMany().HasForeignKey(d => d.OwnerId);
        });
    }
}