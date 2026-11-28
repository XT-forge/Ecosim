# ADR 0002 : identifiants en anglais, commentaires en français

- Statut : accepté
- Date : 28/11/2026

## Contexte

Au départ, tout le code devait être en français : noms et commentaires. Mais le C#, .NET et toutes les bibliothèques sont en anglais : un code en français mélange forcément les deux langues (`List<Lapin>`, `lapin.ToString()`), et les exemples, la documentation et les messages d'erreur qu'on trouve en ligne sont en anglais.

## Décision

- Tous les identifiants sont en anglais : classes, interfaces, méthodes, propriétés, variables, paramètres, fichiers de code, projets.
- On suit les conventions de nommage C# de Microsoft (`PascalCase`, `camelCase`, `_camelCase` pour les champs privés, `I` devant les interfaces).
- Les commentaires, la documentation `///` et les textes affichés à l'écran restent en français, comme les issues, les PR, les messages de commit et les leçons.
- Un lexique de la simulation, dans `CONTRIBUTING.md`, fixe les mots à utiliser.

## Conséquences

- Le code se lit d'un seul tenant avec le langage et ses bibliothèques, et ressemble à ce que l'élève rencontrera ailleurs.
- L'élève apprend un peu de vocabulaire anglais en plus : le lexique est là pour ça.
- Il faut veiller au mélange des deux langues dans un même nom (`CountHerbe`) : c'est un point de revue.
