namespace RESTFlowers.Models
{
    public interface IFlowersRepository
        // Interface = kontrakt (hvad klasser SKAL implementere)
    {
        Flower AddFlower(Flower flower);

        IEnumerable<Flower> GetAllFlowers(string? nameFilter, string? colorFilter);

        Flower? GetFlowerById(int id);

        Flower? RemoveFlower(int id);

        Flower? UpdateFlower(int id, Flower updatedFlower);
    }
}