using Microsoft.EntityFrameworkCore;
using NASS_BackEnd.Models;
using System.Collections.Generic;

namespace NASS_BackEnd.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Task_> Tasks_ { get; set; }
        public DbSet<RevokedToken> RevokedTokens { get; set; }

    }
}
