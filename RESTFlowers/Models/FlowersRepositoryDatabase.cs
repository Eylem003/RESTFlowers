using RESTflowers.Models;

namespace RESTFlowers.Models
{
    public class FlowersRepositoryDatabase : IFlowersRepository
    // Implementerer interface
    {
        private readonly FlowersDbContext _context;
        // DbContext (database forbindelse)

        public FlowersRepositoryDatabase(FlowersDbContext context)
        {
            _context = context;
        }

        public Flower AddFlower(Flower flower)
        {
            if (flower is null)
            {
                throw new ArgumentNullException(nameof(flower));
                // Exception hvis null
            }

            _context.Flowers.Add(flower);
            // Tilføjer til database

            _context.SaveChanges();
            // Gemmer ændringer

            return flower;
        }

        public IEnumerable<Flower> GetAllFlowers(string? nameFilter, string? colorFilter)
        {
            return (IEnumerable<Flower>)_context.Flowers;
            // Returnerer alle blomster (⚠️ filter bruges ikke her)
        }

        public Flower? GetFlowerById(int id)
        {
            return _context.Flowers.Find(id);
            // Finder blomst via ID
        }

        public Flower? RemoveFlower(int id)
        {
            var flower = GetFlowerById(id);

            if (flower != null)
            {
                _context.Flowers.Remove(flower);
                _context.SaveChanges();
                return flower;
            }

            return null;
        }

        public Flower? UpdateFlower(int id, Flower updatedFlower)
        {
            var existingFlower = GetFlowerById(id);

            if (existingFlower != null)
            {
                existingFlower.Name = updatedFlower.Name;
                existingFlower.Color = updatedFlower.Color;

                _context.SaveChanges();
                return existingFlower;
            }

            return null;
        }
    }
}