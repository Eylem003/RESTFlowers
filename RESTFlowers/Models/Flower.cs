namespace RESTFlowers.Models;
// Namespace = mappe/struktur i projektet

public class Flower
// Klasse der repræsenterer en blomst (model)
{
    public int Id { get; set; }
    // Unik ID (primær nøgle)

    public string Name { get; set; }
    // Navn på blomsten

    public string Color { get; set; }
    // Farve på blomsten

    public override string ToString()
        // Override af ToString() → bruges til at vise objekt som tekst
    {
        return $"Flower Id: {Id}, Name : {Name}, Color: {Color}";
        // Returnerer en tekststreng med alle værdier
    }
}