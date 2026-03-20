using Microsoft.EntityFrameworkCore;
// Importerer Entity Framework

using RESTFlowers.Models;
// Importerer Flower model

namespace RESTflowers.Models
// Namespace (⚠️ lille fejl: RESTflowers vs RESTFlowers)
{
    public class FlowersDbContext : DbContext
    // Arver fra DbContext → bruges til database
    {
        public FlowersDbContext(DbContextOptions<FlowersDbContext> options) : base(options)
        {
            // Constructor → sender options til base class
        }

        public DbSet<Flower> Flowers { get; set; }
        // DbSet = tabel i databasen
    }
}