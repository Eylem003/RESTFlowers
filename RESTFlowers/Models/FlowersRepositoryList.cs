using System.Collections.Generic;
using RESTFlowers.Models;

namespace RESTflowers.Models
{
    public class FlowersRepositoryList : IFlowersRepository
    // Implementerer interface (samme metode-signaturer)
    {
        private readonly List<Flower> flowers = new();
        // Liste i memory (ikke database)

        private int nextId = 1;
        // Bruges til at give unikke IDs

        public FlowersRepositoryList(bool includeData = false)
        {
            // Constructor

            if (includeData)
            {
                // Starter med test data
                AddFlower(new Flower { Name = "Rose", Color = "Red" });
                AddFlower(new Flower { Name = "Tulip", Color = "Yellow" });
                AddFlower(new Flower { Name = "Lily", Color = "White" });
            }
        }

        public IEnumerable<Flower> GetAllFlowers(string? nameFilter, string? colorFilter)
        {
            IEnumerable<Flower> result = flowers.AsReadOnly();
            // Returnerer liste som read-only

            if (nameFilter != null)
            {
                result = result.Where(f =>
                f.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));
                // Filtrerer på navn
            }

            if (colorFilter != null)
            {
                result = result.Where(f =>
                f.Color.Contains(colorFilter, StringComparison.OrdinalIgnoreCase));
                // Filtrerer på farve
            }

            return result;
        }

        public Flower? GetFlowerById(int id)
        {
            return flowers.FirstOrDefault(f => f.Id == id);
            // Finder første match
        }

        public Flower AddFlower(Flower flower)
        {
            if (flower is null)
            {
                throw new ArgumentNullException(nameof(flower));
            }

            flower.Id = nextId++;
            // Sætter ID automatisk

            flowers.Add(flower);
            return flower;
        }

        public Flower? RemoveFlower(int id)
        {
            var flower = GetFlowerById(id);

            if (flower != null)
            {
                flowers.Remove(flower);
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

                return existingFlower;
            }

            return null;
        }
    }
}