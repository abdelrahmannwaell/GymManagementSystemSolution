using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagementSystemOnline.Contexts
{

    //scoped
    public class GymDbContext:IdentityDbContext<ApplicationUser>
    {

        public GymDbContext(DbContextOptions options):base(options)
        {
            
        }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); //take configurations of Parent Context
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

          


        }



        #region DbSets
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }

        #endregion
    }
}
