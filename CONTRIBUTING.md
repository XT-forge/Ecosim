# Contribuer à Ecosim

## Le circuit

1. **Une issue** décrit ce qu'on va faire et les critères pour dire que c'est fini.
2. **Une branche** par issue, nommée `<numéro de l'issue>-<description>` en minuscules avec des tirets, par exemple `3-grille-herbe`. Le plus simple : sur la page de l'issue, bouton « Create a branch », puis en local :
   ```powershell
   git fetch
   git switch 3-grille-herbe
   ```
   Ou entièrement en local, depuis `main` à jour :
   ```powershell
   git switch main
   git pull
   git switch -c 3-grille-herbe
   ```
3. **Des commits** petits et fréquents, avec un message qui dit ce que fait le commit, au présent : `Ajoute la classe Cell`, `Corrige la pousse de l'herbe en bord de grille`.
4. **Une PR** vers `main`, dont la description ferme l'issue de la branche (`Closes #3`). On remplit le modèle de PR.
5. **Une revue** par l'autre, avec au moins une approbation.
6. **La fusion** une fois la revue approuvée, les conversations résolues et la CI au vert.

## Ce que GitHub impose sur `main`

Ces règles sont bloquantes, pour tout le monde, propriétaire de l'organisation compris :

- on ne pousse jamais directement sur `main` : tout passe par une PR ;
- une approbation de l'autre est obligatoire (on ne peut pas approuver sa propre PR) ;
- une approbation tombe si on pousse de nouveaux commits après ;
- toutes les conversations de revue doivent être résolues ;
- les contrôles `build-et-tests` et `conventions` doivent être au vert ;
- pas de force push ni de suppression de `main`.

Le contrôle `conventions` refuse une PR si la branche ne suit pas le format `<numéro>-<description>`, ou si la description ne contient pas `Closes #<numéro>` avec le même numéro.

## Règles de code

- **Le code en anglais, les commentaires en français.** Tous les identifiants (classes, interfaces, méthodes, propriétés, variables, paramètres, fichiers de code, projets) sont en anglais. Les commentaires, la documentation `///` et les textes affichés à l'écran sont en français. Voir [ADR 0002](docs/adr/0002-identifiants-en-anglais.md).
- Conventions de nommage C# : `PascalCase` pour les classes, méthodes, propriétés et constantes, `camelCase` pour les variables locales et les paramètres, `_camelCase` pour les champs privés, `I` devant le nom d'une interface. Une méthode commence par un verbe (`Move`, `CountGrass`), un booléen se lit comme une question (`IsAlive`, `HasEaten`).
- Chaque classe et chaque méthode publique a un commentaire de documentation `///`, en français.
- Un seul `return` par méthode.
- Pas de nombres magiques : une valeur qui a un sens porte un nom (constante ou paramètre).
- Les principes SOLID s'appliquent au fil des étapes (voir les leçons).
- Toute règle du jeu a un test. Le nom d'un test suit le format `Méthode_Situation_RésultatAttendu`, en anglais : `Eat_WhenGrassOnCell_GainsEnergy`.

## Lexique de la simulation

Pour que nous utilisions tous les deux les mêmes mots dans le code :

| En français | Dans le code |
|---|---|
| monde | `World` |
| grille, case | `Grid`, `Cell` |
| tour (de simulation) | `Turn` |
| largeur, hauteur | `Width`, `Height` |
| être vivant | `LivingBeing` |
| herbe | `Grass` |
| animal, lapin, renard | `Animal`, `Rabbit`, `Fox` |
| énergie | `Energy` |
| se déplacer, manger, agir | `Move`, `Eat`, `Act` |
| est vivant | `IsAlive` |
| mangeable, valeur nutritive | `IEdible`, `NutritionalValue` |
| se reproduire, petit | `Reproduce`, `offspring` |
| génome, gène, mutation | `Genome`, `Gene`, `Mutate` |
| vitesse, vision | `Speed`, `Vision` |
| statistiques | `Statistics` |
| paramètres (fichier) | `Settings` (`settings.json`) |
| affichage | `Display`, `IDisplay` |
| domaine (projet) | `Ecosim.Domain` |

Un mot manque ? On choisit ensemble le mot anglais, et on l'ajoute ici dans la même PR.

## Avant d'ouvrir une PR

```powershell
dotnet build
dotnet test
```

Les deux doivent passer sans erreur.

## Relire une PR

On relit pour comprendre, pas seulement pour valider :
- Est-ce que je comprends ce que fait chaque méthode, rien qu'en lisant son nom ?
- Est-ce qu'une classe fait plus d'une chose ?
- Est-ce qu'il y a du copier-coller ?
- Est-ce qu'il y a des tests pour les nouvelles règles ?

Un commentaire de revue propose ou pose une question, il ne juge pas la personne.
