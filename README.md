# Ecosim

[![CI](https://github.com/XT-forge/Ecosim/actions/workflows/ci.yml/badge.svg)](https://github.com/XT-forge/Ecosim/actions/workflows/ci.yml)

Simulation d'écosystème en C# : une grille où l'herbe pousse, des herbivores la mangent, des prédateurs les chassent. Chaque animal a une énergie, se déplace, se reproduit et meurt. Plus tard, les petits héritent des gènes de leurs parents (vitesse, vision) avec de légères mutations, et l'évolution apparaît toute seule.

Le projet sert aussi de fil rouge pour apprendre le C# et la programmation objet, de zéro. Les leçons sont dans le dépôt [Ecosim-Cours](https://github.com/XT-forge/Ecosim-Cours).

## Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio Community 2026, avec la charge de travail « Développement .NET Desktop » (l'éditeur commun de l'équipe)
- Git

## Ouvrir le projet

Ouvrir la solution `Ecosim.slnx` dans Visual Studio, puis `Ctrl+F5` pour lancer, ou l'Explorateur de tests pour les tests. Les commandes équivalentes, utilisées aussi par la CI, sont ci-dessous.

## Lancer le projet

```powershell
dotnet run --project src/Ecosim
```

## Lancer les tests

```powershell
dotnet test
```

## Organisation du dépôt

| Dossier | Contenu |
|---|---|
| `src/Ecosim` | Le programme console (la simulation) |
| `tests/Ecosim.Tests` | Les tests unitaires (xUnit) |
| `docs/conception` | Diagramme de classes et notes de conception |
| `docs/adr` | Les décisions d'architecture, une note par décision |
| `.github` | Intégration continue, modèles d'issue et de PR |

## Feuille de route

| Étape | Fonctionnalité |
|---|---|
| E1 | Une grille où l'herbe pousse, affichée en console |
| E2 | Un lapin qui se déplace, mange et perd de l'énergie |
| E3 | `LivingBeing`, `Animal`, puis `Rabbit` et `Fox` |
| E4 | Chaque espèce agit à sa façon à chaque tour |
| E5 | Qui peut manger qui |
| E6 | Reproduction et gènes hérités avec mutation |
| E7 | Statistiques par tour |
| E8 | Paramètres dans un fichier JSON, sauvegarde du monde |
| E9 | Tests des règles avec un aléatoire à graine fixe |
| E10 | Moteur séparé de l'affichage, découpage en couches |

## Contribuer

Voir [CONTRIBUTING.md](CONTRIBUTING.md) : une issue, une branche, une PR relue par l'autre.
