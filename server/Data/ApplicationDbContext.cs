using Microsoft.EntityFrameworkCore;
using Svoi.API.Models;

namespace Svoi.API.Data {
    public class ApplicationDbContext : DbContext{
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Pin> Pins { get; set; }
        public DbSet<SharedPin> SharedPins { get; set; }
        public DbSet<Relation> Relations { get; set; }
        public DbSet<Group> Groups { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Group>()
                .ToTable("groups")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(g => g.owner_user_id)
                .OnDelete(DeleteBehavior.Cascade)
            ;

            modelBuilder.Entity<Relation>()
                .ToTable("relations")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.user_id)
                .OnDelete(DeleteBehavior.ClientCascade)
            ;

            modelBuilder.Entity<Relation>()
                .ToTable("relations")
                .HasOne<Group>()
                .WithMany()
                .HasForeignKey(r => r.group_id)
                .OnDelete(DeleteBehavior.Cascade)
            ;

            modelBuilder.Entity<Pin>()
                .ToTable("pins")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.owner_user_id)
                .OnDelete(DeleteBehavior.Cascade)
            ;

            modelBuilder.Entity<SharedPin>()
                .ToTable("pins_shared")
                .HasOne<Pin>()
                .WithMany()
                .HasForeignKey(p => p.pin_id)
                .OnDelete(DeleteBehavior.Cascade)
            ;

            modelBuilder.Entity<SharedPin>()
                .ToTable("pins_shared")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.user_id)
                .OnDelete(DeleteBehavior.ClientCascade)
            ;

            modelBuilder.Entity<Friend>()
                .ToTable("friends")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(f => f.user_id_requester)
                .OnDelete(DeleteBehavior.Cascade)
            ;

            modelBuilder.Entity<Friend>()
                .ToTable("friends")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(f => f.user_id_receiver)
                .OnDelete(DeleteBehavior.Cascade)
            ;
        }
    }
}
