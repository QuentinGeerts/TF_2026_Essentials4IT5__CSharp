/*
    Exercice 1 — Le menu du jour
    Objectif : écrire des procédures ( void ) et les faire s'appeler entre elles.
    1. Écrire une procédure AfficherSeparateur() qui affiche une ligne de 30 caractères = .
    2. Écrire une procédure AfficherTitre(string titre) qui affiche un séparateur, le titre en majuscules, puis un séparateur. Elle doit réutiliser AfficherSeparateur .
    3. Écrire une procédure AfficherPlat(string nom, double prix) qui affiche - Soupe de légumes : 6,50 € (prix avec 2 décimales).
    4. Dans le programme principal : afficher le titre « Menu du jour », trois plats de ton choix, puis un séparateur final.
    Astuce : new string('=', 30) crée une chaîne de 30 caractères = . Pour 2 décimales : {prix:F2} .
*/

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

#region Déclaration des fonctions

void AfficherSeparateur()
{
    Console.WriteLine(new string('=', 30));
}

void AfficherTitre(string titre)
{
    AfficherSeparateur();
    Console.WriteLine($"{titre.ToUpper()}");
    AfficherSeparateur();
}

void AfficherPlat(string nom, double prix)
{
    Console.WriteLine($" - {nom} : {prix:F2} €");
}

#endregion


#region Exécution du programme

AfficherTitre("Menu du jour");
AfficherPlat("Soupe de légume", 6.5);
AfficherPlat("Steak frites", 15.60);
AfficherPlat("Jambonaux", 9.59);
AfficherSeparateur();

#endregion