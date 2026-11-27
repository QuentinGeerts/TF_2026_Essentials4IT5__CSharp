# C# – Essentials4IT5

> Démonstrations et exercices corrigés du module **C#** de la formation **Essentials4IT5** chez **Technofutur** (session de novembre 2026).

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Licence MIT](https://img.shields.io/badge/licence-MIT-blue)

---

## 🎯 Objectifs

À la fin de ce module, l'apprenant est capable de :

- découper un programme en **fonctions** et en **procédures** réutilisables ;
- maîtriser les **paramètres** : nommés, optionnels, `params`, passage par valeur ou par référence ;
- manipuler les **collections génériques** (`List<T>`, `Dictionary<TKey, TValue>`) ;
- créer ses propres types avec les **structures** (`struct`) et comprendre la copie par valeur.

## 📋 Prérequis

- Les bases de la programmation en C# : variables, conditions, boucles, tableaux.
- Le [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
- Un IDE : [Visual Studio](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/) avec l'extension *C# Dev Kit*.

## 📂 Contenu

La solution `TF_Essentials4IT5__CSharp.slnx` regroupe les projets en deux dossiers.

### Démonstrations

| Projet | Notions abordées |
|---|---|
| [`DemoFonctions`](./DemoFonctions/Program.cs) | Fonction / procédure / méthode, paramètres nommés et optionnels, `params`, passage par valeur ou par référence, retour de tuple nullable (équation du second degré) |
| [`DemoStructures`](./DemoStructures/Program.cs) | Déclaration d'une `struct` (champs, constructeur, méthodes, `ToString`), copie par valeur, stockage dans un `Dictionary` |

### Exercices

Le nom de chaque projet suit la numérotation de l'énoncé : `P1E2` signifie *Partie 1, Exercice 2*.

| Projet | Énoncé | Notions travaillées |
|---|---|---|
| [`ExerciceFunctionsP1E1`](./ExerciceFunctionsP1E1/Program.cs) | Le menu du jour | Procédures (`void`) qui s'appellent entre elles, formatage `{prix:F2}` |
| [`ExerciceFunctionsP1E2`](./ExerciceFunctionsP1E2/Program.cs) | La boîte à outils mathématique | Fonctions qui retournent une valeur, `int.TryParse`, nombres premiers (bonus) |
| [`ExerciceFunctionsP3E7`](./ExerciceFunctionsP3E7/Program.cs) | Les notes d'un étudiant | Découper un programme en fonctions, paramètre optionnel, statistiques sans LINQ |
| [`ExercicesCollectionP1E4`](./ExercicesCollectionP1E4/Program.cs) | Supprimer les doublons | Construire une `List<T>` à partir d'une autre, avec et sans `Contains` |
| [`ExercicesCollectionP3E8`](./ExercicesCollectionP3E8/Program.cs) | Quiz des capitales | Parcours d'un `Dictionary<string, string>`, `KeyValuePair`, score |

> 💡 L'énoncé de chaque exercice se trouve en commentaire au début de son `Program.cs`.

## ▶️ Lancer le code

```bash
# Cloner le dépôt
git clone https://github.com/QuentinGeerts/TF_2026_Essentials4IT5__CSharp.git
cd TF_2026_Essentials4IT5__CSharp

# Exécuter un projet précis
dotnet run --project DemoFonctions
```

Dans Visual Studio, ouvre `TF_Essentials4IT5__CSharp.slnx`, fais un clic droit sur un projet, choisis **Définir comme projet de démarrage**, puis appuie sur `F5`.

## 📚 Ressources

- [Documentation officielle C#](https://learn.microsoft.com/fr-fr/dotnet/csharp/)
- [Méthodes et paramètres](https://learn.microsoft.com/fr-fr/dotnet/csharp/programming-guide/classes-and-structs/methods)
- [Types structure (`struct`)](https://learn.microsoft.com/fr-fr/dotnet/csharp/language-reference/builtin-types/struct)
- [Collections en .NET](https://learn.microsoft.com/fr-fr/dotnet/standard/collections/)

## 🏫 Contexte

| | |
|---|---|
| **Organisme** | Technofutur |
| **Formation** | Essentials4IT5 |
| **Module** | C# |
| **Session** | Novembre 2026 |
| **Formateur** | Quentin Geerts |

## 📄 Licence

Ce projet est distribué sous licence [MIT](./LICENSE.txt).
