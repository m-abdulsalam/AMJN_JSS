using Microsoft.EntityFrameworkCore;
using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.JSSDBContext
{
    public class JSSContext : DbContext
    {
        public JSSContext(DbContextOptions<JSSContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Jamaat> Jamaats { get; set; }
        public DbSet<DonationRequest> DonationRequests { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.MyJamaat)
                .WithMany(j => j.Members)
                .HasForeignKey(u => u.JamaatId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<DonationRequest>()
                .HasOne(dr => dr.Creator)
                .WithMany(u => u.CreatedRequests)
                .HasForeignKey(dr => dr.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DonationRequest>()
                .HasOne(dr => dr.OriginatingJamaat)
                .WithMany(j => j.DonationRequests)
                .HasForeignKey(dr => dr.JamaatId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DonationRequest>()
                .Property(dr => dr.Status)
                .HasConversion<string>();  
        }
    }
}