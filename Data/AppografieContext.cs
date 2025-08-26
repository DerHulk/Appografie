using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Appografie.Models;

namespace Appografie.Data
{
    public class AppografieContext : DbContext
    {
        public AppografieContext (DbContextOptions<AppografieContext> options)
            : base(options)
        {
        }

        public DbSet<Appografie.Models.NodeModel> NodeModel { get; set; } = default!;
    }
}
