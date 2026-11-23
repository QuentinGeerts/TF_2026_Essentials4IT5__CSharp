
// 1. Fonction vs Procédure

// 1.1.  Fonction → retourne une valeur
// 1.2.  Procédure → ne retourne pas de valeur

// 2.  Fonction vs méthode

// 2.1.  Fonction → Sous-programme indépendant
// 2.2.  Méthode → Sous-programme dans une classe / structure


// 3.  Procédure simple

/*
    Syntaxe :
    
    void NomProcedure ([type nomParametre [ = valeur] [, ...]])
    {
        // bloc d'instructions
    }
*/

// Déclaration de la procédure
// → Réservation en mémoire d'un emplacement (où on stocke du code)
// → Affectation du code dans l'emplacement
void DireBonjour()
{
    Console.WriteLine("Procédure:" + "Bonjour !");
}

// Exécution de la procédure
// → Appel (invocation)
DireBonjour();

Console.WriteLine($"DireBonjour: {DireBonjour}");
Console.WriteLine($"DireBonjour():");


// 4.  Fonction simple

/*
    Syntaxe:

    type NomFonction ([type nomParametre [ = valeur] [, ...]])
    {
        // bloc d'instructions
        return ...
    }
*/

int WordLength (string word) // paramètre
{
    return word.Length;
}

Console.WriteLine($"WordLength: {WordLength}");
Console.WriteLine($"WordLength(): {WordLength("Bonjour")}"); // argument

// 5.  Paramètres multiples

string DireBonjourA(string expediteur, string destinataire)
{
    return $"{expediteur} dit bonjour à {destinataire}";
}

Console.WriteLine(DireBonjourA("François", "Sarah"));
Console.WriteLine(DireBonjourA("Sarah", "François"));

// Paramètres nommés
Console.WriteLine(DireBonjourA(destinataire:"Sarah", expediteur:"François"));

// 6.  Paramètres optionnels
// Toujours à placer en dernier

string DireMessageA(string expediteur, string destinataire = "Sacha", string? message = null)
{
    if (message == null)
        return $"{expediteur} n'a rien à dire à {destinataire}";

    return $"{expediteur} dit {message} à {destinataire}";
}

Console.WriteLine(DireMessageA("Lorenzo", "Sacha", "T'as pas une feuille ?"));
Console.WriteLine(DireMessageA("Sacha", "Colin"));
Console.WriteLine(DireMessageA("Colin", message: "Coucou"));

// 7.  Mot-clef "params"
// Permet d'ajouter une infinité d'arguments
// Toujours à placer en dernier


int somme(int initialValue, params int[] ints)
{
    int res = initialValue;
    foreach (var value in ints)
    {
        res += value;
    }
    return res;
}
int[] ints1 = [6, 5, 4, 8, 9, 1];
int[] ints2 = [2, 3, 4, 5, 6, 7];
int[] ints3 = [8, 9, 4, 2];

//somme(0, ..ints1, ..ints2, ..ints3); // ..tab => spread operateur → éclate le tableau
somme(1, 2, 3);


// 8.  Passage par valeur vs passage par référence

void PassageParValeur (int valeur)
{
    Console.WriteLine($"[PassageParValeur] valeur: {valeur}"); // 0
    valeur = 42;
    Console.WriteLine($"[PassageParValeur] valeur: {valeur}"); // 42
}

void PassageParReference (int[] valeurs)
{
    Console.WriteLine($"[PassageParReference] valeur: {valeurs[0]}"); // 0
    valeurs[0] = 42;
    Console.WriteLine($"[PassageParReference] valeur: {valeurs[0]}"); // 42
}


int a = 0;

Console.WriteLine($"[Principal] a: {a}"); // 0
PassageParValeur(a);
Console.WriteLine($"[Principal] a: {a}"); // 0

int[] intsA = [0];

Console.WriteLine($"[Principal] intsA: {intsA[0]}"); // 0
PassageParReference(intsA);
Console.WriteLine($"[Principal] intsA: {intsA[0]}"); // 42


// 9.  Return dans une procédure

(double?, double?)? resoudreEquationQuadratique(double a, double b, double c)
{
    // Vérifier que l'équation est valide
    if (a == 0) return null;

    double delta = (b * b) - 4 * a * c;

    double? s1 = null, s2 = null;

    if (delta > 0)
    {
        // 2 solutions possibles
        s1 = (-b - Math.Sqrt(delta)) / (2 * a);
        s2 = (-b + Math.Sqrt(delta)) / (2 * a);
    }
    else if (delta == 0)
    {
        // 1 solution possible
        s1 = -b / (2 * a);
    }

    return (s1, s2);

}

(double? s1, double? s2)? r = resoudreEquationQuadratique(2, -5, -3);

Console.WriteLine($"Solutions: {r.Value.Item1} et {r.Value.Item2}");
Console.WriteLine($"Solutions: {r?.s1} et {r?.s2}");

Console.WriteLine($"2 solutions possibles: {resoudreEquationQuadratique(2, -5, -3)}");
Console.WriteLine($"1 solution possible: {resoudreEquationQuadratique(1, -6, 9)}");
Console.WriteLine($"Pas de solution: {resoudreEquationQuadratique(1, 2, 5)}");
