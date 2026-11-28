# ADR 0001 : C# en console, sur .NET 10

- Statut : accepté
- Date : 28/11/2026

## Contexte

Le projet sert à apprendre le C# et la programmation objet en partant de zéro. Il faut un environnement qui laisse toute la place au langage et à la conception, sans interface graphique à apprendre en même temps.

## Décision

- Langage C#, sur .NET 10 (version LTS, supportée jusqu'en novembre 2028).
- Application console pour les étapes E1 à E9.
- Tests unitaires avec xUnit.
- Un seul projet applicatif au départ. Le découpage en couches (domaine, affichage) se fera à l'étape E10, sous forme de refactoring.

## Conséquences

- L'affichage reste rudimentaire (caractères dans la console) jusqu'à E10.
- Commencer avec un seul projet laisse apparaître le mélange entre règles et affichage. Ce mélange justifiera ensuite le découpage en couches, au lieu d'imposer une architecture qu'on ne comprend pas encore.
- Un affichage graphique (Godot en C#, par exemple) pourra venir après E10 sans réécrire le moteur.
