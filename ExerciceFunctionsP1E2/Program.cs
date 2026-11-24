/*
    Exercice 2 — La boîte à outils mathématique
    Objectif : écrire des fonctions qui retournent une valeur au lieu de l'afficher.
    1.  Écrire les fonctions suivantes :
        ◦ int Carre(int nombre)
        ◦ bool EstPair(int nombre)
        ◦ int ValeurAbsolue(int nombre)
        ◦ int Maximum(int a, int b)
        ◦ double CelsiusEnFahrenheit(double celsius) (formule : F = C × 9 / 5 + 32)
    2.  Demander un entier à l'utilisateur et afficher son carré, s'il est pair ou impair, sa valeur absolue et le maximum entre ce nombre et 10.
    3.  Afficher une table de conversion de -10 °C à 40 °C, de 10 en 10.
    4.  Bonus : écrire bool EstPremier(int nombre) et afficher tous les nombres premiers de 0 à 30.
    Contrainte : ne pas utiliser Math.Abs ni Math.Max. Aucune de ces fonctions ne contient de Console.WriteLine.   
 */

using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int Carre(int nombre)
{
    return nombre * nombre;
}

bool EstPair(int nombre)
{
    return nombre % 2 == 0;
}

int ValeurAbsolue(int nombre)
{
    return nombre < 0 ? -nombre : nombre;
}

int Maximum(int a, int b)
{
    return a > b ? a : b;
}

double CelsiusEnFahrenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}

bool EstPremier(int nombre)
{
    if (nombre < 2) return false;

    for (int i = 2; i <= Math.Sqrt(nombre); i++)
    {
        if (nombre % i == 0) return false;
    }

    return true;
}


Console.WriteLine($"Entrez un nombre :");
int value = 0;

while(!int.TryParse(Console.ReadLine(), out value))
{
    Console.WriteLine($"Erreur, réessayez: ");
}

Console.WriteLine($"Value: {value}");
Console.WriteLine($"1. Carré: {Carre(value)}");
Console.WriteLine($"2. Est pair ?: {EstPair(value)}");
Console.WriteLine($"3. Valeur absolue: {ValeurAbsolue(value)}");
Console.WriteLine($"4. Maximum: {Maximum(value, 10)}");


for(int celsius = -10; celsius <= 40; celsius += 10)
{
    Console.WriteLine($"{celsius}°C → {CelsiusEnFahrenheit(celsius)}°F");
}


for (int i = 0; i <= 30; i++)
{
    if (EstPremier(i))
    {
        Console.Write($"{i}");
        if (i < 29) Console.Write(", ");
    }
}