using DemoStructures.Models;

Contact c1 = new Contact();
Contact c2 = new Contact();
Contact c3 = c1;

Console.WriteLine(ReferenceEquals(c1, c2)); // False
Console.WriteLine(ReferenceEquals(c1, c3)); // False (copie)

c1.Nom = "Geerts";
c1.Prenom = "Quentin";
c1.Email = "quentin.geerts@bstorm.be";
c1.Telephone = "0123456789";

c2.Nom = "Morre";
c2.Prenom = "Thierry";
c2.Telephone = "1234567890";

c3.Nom = "Person";
c3.Prenom = "Michael";
c3.Telephone = "2345678901";

Console.WriteLine($"c1: {c1.Prenom}"); // Quentin
Console.WriteLine($"c2: {c2.Prenom}"); // Thierry

//c1.AfficherDetails();
//c2.AfficherDetails();
//c3.AfficherDetails();



Dictionary<string, Contact> contacts = new Dictionary<string, Contact>();
contacts.Add(c1.Telephone, c1);
contacts.Add(c2.Telephone, c2);
contacts.Add(c3.Telephone, c3);


Contact c4 = new Contact("Doe", "John", "34567890123");

contacts.Add(c4.Telephone, c4);

foreach (KeyValuePair<string, Contact> kvp in contacts)
{
    Console.WriteLine($"Numéro de téléphone: {kvp.Key}");
    Console.WriteLine($"Contact: {kvp.Value}");
    kvp.Value.AfficherDetails();
}