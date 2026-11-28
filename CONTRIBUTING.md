# Contribuer à Ecosim

## Le circuit

1. **Une issue** décrit ce qu'on va faire et les critères pour dire que c'est fini.
2. **Une branche** par issue, créée depuis `main` à jour :
   ```powershell
   git switch main
   git pull
   git switch -c e1-grille-herbe
   ```
   Nom de branche : le numéro d'étape ou de l'issue, puis quelques mots en minuscules séparés par des tirets.
3. **Des commits** petits et fréquents, avec un message qui dit ce que fait le commit, au présent : `Ajoute la classe Case`, `Corrige la pousse de l'herbe en bord de grille`.
4. **Une PR** vers `main`, qui cite l'issue (`Closes #3`). On remplit le modèle de PR.
5. **Une revue** par l'autre. On ne fusionne jamais sa propre PR sans relecture.
6. **La fusion** une fois la revue validée et la CI au vert.

## Règles de code

- Code et documentation en français (noms de classes, méthodes, commentaires).
- Chaque classe et chaque méthode publique a un commentaire de documentation `///`.
- Un seul `return` par méthode.
- Pas de nombres magiques : une valeur qui a un sens porte un nom (constante ou paramètre).
- Les principes SOLID s'appliquent au fil des étapes (voir les leçons).
- Toute règle du jeu a un test.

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
