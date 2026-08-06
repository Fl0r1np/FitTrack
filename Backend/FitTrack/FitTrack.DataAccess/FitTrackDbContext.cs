using FitTrack.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess
{
    public class FitTrackDbContext(DbContextOptions<FitTrackDbContext> options) : IdentityDbContext<UserEM, IdentityRole<Guid>, Guid>(options)
    {

        public DbSet<UserCalorieLogEM> UserCalorieLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            // Auto-link the configurations in the assembly
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

    }
}
