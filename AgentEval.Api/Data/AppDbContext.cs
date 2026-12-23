
using AgentEval.Api.Models;

using Microsoft.EntityFrameworkCore;



namespace AgentEval.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


       
        public DbSet<Agents> Agents => Set<Agents>();

        public DbSet<Evaluation> Evaluation => Set<Evaluation>();






        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Evaluation>()



               .HasIndex(e => new { e.AgentId, e.Month, e.Year })

               


               .IsUnique();




            modelBuilder.Entity<Evaluation>()

                 .Property(e => e.QualityScore)
        .HasPrecision(5, 2);



        }


      







    }
}
