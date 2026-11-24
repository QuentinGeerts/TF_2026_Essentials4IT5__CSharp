namespace DemoStructures.Models;

internal struct Contact
{
    // Caractéristiques (champs)
    public string Nom, Prenom;
    public string? Email;
    public string? Telephone;

    // Constructeurs
    public Contact(string nom, string prenom, string telephone, string? email = null)
    {
        Console.WriteLine($"Création du contact...");
        Nom = nom;
        Prenom = prenom;
        Telephone = telephone;
        Email = email;
    }

    // Comportements (méthodes)

    public void AfficherDetails()
    {
        Console.WriteLine($"Détails du contact :");
        Console.WriteLine($" - {Nom} {Prenom}");
        if (Email != null)
            Console.WriteLine($" - Email: {Email}");
        if (Telephone != null)
            Console.WriteLine($" - Telephone: {Telephone}");
    }

    public override string ToString()
    {
        return $"{Nom} {Prenom}";
    }

}
