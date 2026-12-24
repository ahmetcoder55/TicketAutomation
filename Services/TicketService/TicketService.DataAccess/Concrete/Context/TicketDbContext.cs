using Microsoft.EntityFrameworkCore;
using TicketService.Entities.Concrete;

namespace TicketService.DataAccess.Context
{
    public class TicketDbContext : DbContext
    {
        public TicketDbContext(DbContextOptions<TicketDbContext> options) : base(options)
        {
        }

        public DbSet<Venue> Venues => Set<Venue>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Seat> Seats => Set<Seat>();
        public DbSet<TicketOrder> TicketOrders => Set<TicketOrder>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Venue>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Event>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Seat>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<TicketOrder>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Ticket>().HasQueryFilter(x => !x.IsDeleted);

            modelBuilder.Entity<Event>()
                .Property(e => e.BasePrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Ticket>()
                .Property(t => t.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TicketOrder>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            // Aynı etkinlikte aynı koltuk için tek bilet kuralı
            modelBuilder.Entity<Ticket>()
                .HasIndex(t => new { t.EventId, t.SeatId })
                .IsUnique();

            // Cascade delete çakışmalarını önleme
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Venue)
                .WithMany(v => v.Events)
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Venue)
                .WithMany(v => v.Seats)
                .HasForeignKey(s => s.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Event)
                .WithMany(e => e.Tickets)
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Seat)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.TicketOrder)
                .WithMany(o => o.Tickets)
                .HasForeignKey(t => t.TicketOrderId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}