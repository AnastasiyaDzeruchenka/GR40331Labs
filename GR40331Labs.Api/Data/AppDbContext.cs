using GR40331Labs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR40331Labs.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt)
        {        
        }
        // Этот конструктор нужен для фабрики
        public AppDbContext()
        {
        }
        
        public DbSet<ContestParticipant> Participants { get; set; }
        public DbSet<ContestNomination> Nominations { get; set; } // Множественное число!
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ContestParticipant>()
                .HasOne(p => p.ContestNomination)
                .WithMany(n => n.Participants)
                .HasForeignKey(p => p.ContestNominationId);

            // Отключаем автоматическую загрузку связанных данных
            modelBuilder.Entity<ContestNomination>()
                .HasMany(n => n.Participants)
                .WithOne(p => p.ContestNomination)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}



    

