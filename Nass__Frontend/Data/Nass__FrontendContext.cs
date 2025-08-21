using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Nass__Frontend.Models;

namespace Nass__Frontend.Data
{
    public class Nass__FrontendContext : DbContext
    {
        public Nass__FrontendContext (DbContextOptions<Nass__FrontendContext> options)
            : base(options)
        {
        }

        public DbSet<Nass__Frontend.Models.User> User { get; set; } = default!;
        public DbSet<Nass__Frontend.Models.Task_> Task_ { get; set; } = default!;
    }
}
