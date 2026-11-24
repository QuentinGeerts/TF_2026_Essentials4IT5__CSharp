//Partie 3 — Fonctions et collections
//Exercice 7 — Les notes d'un étudiant, version fonctions
//Objectif : découper un programme existant en fonctions. C'est l'exercice 2 des listes
//génériques, réorganisé.
//1. Écrire List<double> EncoderNotes() : demande des notes jusqu'à la saisie de -1 ,
//ignore (avec un message) les notes hors de 0–20 et retourne la liste. Elle réutilise
//LireNombre (exercice 4).
//2. Écrire double Moyenne(List<double> notes) , double Minimum(List<double>
//notes) et double Maximum(List<double> notes) .
//3. Écrire int CompterReussites(List<double> notes, double seuil = 10) .
//4. Écrire void AfficherStatistiques(List<double> notes) qui affiche le nombre de
//notes, la moyenne, le minimum, le maximum, le nombre de réussites (≥ 10) et de
//mentions (≥ 16). Si la liste est vide : « Aucune note ».
//5. Le programme principal ne contient que deux lignes.
//Contrainte : sans Average() , Min() ni Max() .


List<double> EncoderNotes()
{
    List<double> notes = new();


    while (true)
    {
        double nombre = LireNombre("Entrez une note entre 0 et 20:");

        if (nombre == -1) 
            break;

        if (nombre >= 0 && nombre <= 20) notes.Add(nombre);
        else 
        {
            Console.WriteLine($"Attention, la note doit être comprise entre 0 et 20.");
        }
    }

    return notes;
}

double Moyenne(List<double> notes) 
{
    double moyenne = 0;

    foreach (var note in notes)
    {
        moyenne += note;
    }

    return moyenne / notes.Count;
}

double Minimum(List<double> notes) 
{
    double min = notes.Count > 0 ? notes[0] : 0;

    foreach (var note in notes)
    {
        if (note < min) min = note;
    }

    return min;
}

double Maximum(List<double> notes) 
{
    double max = notes.Count > 0 ? notes[0] : 0;

    foreach (var note in notes)
    {
        if (note > max) max = note;
    }

    return max;
}

int CompterReussites(List<double> notes, double seuil = 10)
{
    int compteur = 0;

    foreach (var note in notes)
    {
        if (note >= seuil) compteur++;
    }

    return compteur;
}

void AfficherStatistiques(List<double> notes)
{
    if (notes.Count > 0)
    {
        Console.WriteLine($"Notes: {string.Join(", ", notes)}");
        Console.WriteLine($"Moyenne: {Moyenne(notes):F2}");
        Console.WriteLine($"Minimum: {Minimum(notes)}");
        Console.WriteLine($"Maximum: {Maximum(notes)}");
        Console.WriteLine($"Réussite: {CompterReussites(notes)}/{notes.Count}");
        Console.WriteLine($"Mentions: {CompterReussites(notes, 16)}/{notes.Count}");
    }
    else
    {
        Console.WriteLine($"Aucune note.");
    }
}


double LireNombre(string message)
{
    Console.WriteLine($"{message}");
    double nombre = 0;
    while (!double.TryParse(Console.ReadLine(), out nombre))
    {
        Console.WriteLine($"Erreur, réessayez :");
    }

    return nombre;
}



// Programme principal
//List<double> notes = [12, 16, 8.5, 9, 17, 19.5, 20, 2, 12, 15];
List<double> notes = EncoderNotes();
AfficherStatistiques(notes);
