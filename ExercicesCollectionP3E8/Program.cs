Dictionary<string, string> PaysCapitale = new() // new() typé par la cible (C# 9)
{
    ["Belgique"] = "Bruxelles",
    ["France"] = "Paris",
    ["Allemagne"] = "Berlin",
    ["Espagne"] = "Madrid",
    ["Italie"] = "Rome",
    ["Pays-Bas"] = "Amsterdam",
    ["Luxembourg"] = "Luxembourg",
    ["Suisse"] = "Berne",
    ["Portugal"] = "Lisbonne",
    ["Canada"] = "Ottawa",
    ["Maroc"] = "Rabat",
    ["Japon"] = "Tokyo"
};

List<string> PaysRates = new();

int score = 0;

foreach (KeyValuePair<string, string> kvp in PaysCapitale)
{
    //Console.WriteLine($"{kvp.Key} => {kvp.Value}");
    Console.WriteLine($"Quelle est la capitale de {kvp.Key}: ");
    string reponse = (Console.ReadLine() ?? "").ToLower();

    if (reponse == kvp.Value.ToLower())
    {
        score = score + 1; // score += 1; // score ++;
        Console.WriteLine($"Correct !");
    }
    else
    {
        Console.WriteLine($"Dommage, la réponse était {kvp.Value}");
        PaysRates.Add(kvp.Key);
    }
}

Console.WriteLine($"Score: {score} / {PaysCapitale.Count}");
if (PaysRates.Count > 0)
    Console.WriteLine($"Pays ratés: {string.Join(", ", PaysRates)}");
