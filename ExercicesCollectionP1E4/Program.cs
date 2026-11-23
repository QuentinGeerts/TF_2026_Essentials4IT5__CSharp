/*
    Exercice 4 — Supprimer les doublons
    Objectif : construire une nouvelle liste à partir d'une autre.
    Partir de la liste suivante :
    List<int> valeurs = new List<int> { 4, 8, 4, 15, 16, 8, 23, 42, 15, 4 };
    1. Créer une nouvelle liste sansDoublons qui contient chaque valeur une seule fois, en
    conservant l'ordre de première apparition.
    2. Afficher la liste d'origine et la liste résultat.
    3. Bonus : faire la même chose avec une List<string> de prénoms.
    Contrainte : ne pas utiliser LINQ ( Distinct ) pour cet exercice.
*/

List<int> valeurs = new List<int> { 4, 8, 4, 15, 16, 8, 23, 42, 15, 4 };
List<int> sansDoublons = new List<int>();

// Version 1 : En utilisant la méthode "Contains"
//foreach (int valeur in valeurs)
//{
//    if (!sansDoublons.Contains(valeur))
//    {
//        sansDoublons.Add(valeur);
//    }
//}

// Version 2 : En le faisant à la main
foreach (int valeur in valeurs)
{
    bool estDedans = false;
    foreach (int v in sansDoublons)
    {
        if (v == valeur) 
            estDedans = true;
    }

    if (!estDedans) sansDoublons.Add(valeur);
}


// Affichage des tableaux

Console.WriteLine("valeurs: " + string.Join(", ", valeurs) );
Console.WriteLine("sansDoublon: " + string.Join(", ", sansDoublons));


List<string> valeursString = new List<string> { "Quentin", "Sacha", "Alessio", "Lorenzo", "Sarah", "Sarah", "Quentin", "François" };
List<string> sansDoublonsString = new List<string>();

foreach (string valeur in valeursString)
{
    if (!sansDoublonsString.Contains(valeur))
    {
        sansDoublonsString.Add(valeur);
    }
}

// Affichage des tableaux
Console.WriteLine("valeursString: " + string.Join(", ", valeursString));
Console.WriteLine("sansDoublonsString: " + string.Join(", ", sansDoublonsString));