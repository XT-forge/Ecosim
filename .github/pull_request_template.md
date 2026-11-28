## Ce que fait cette PR

<!-- En deux ou trois phrases. -->

<!-- Remplace <numéro de l'issue> par le numéro au début du nom de ta branche. Exemple : pour la branche 3-grille-herbe, on écrit 3 à la place. -->

Closes #<numéro de l'issue>

## Notions utilisées

<!-- Les notions de C# ou de conception mises en pratique (encapsulation, héritage...). -->

## Comment vérifier

```powershell
dotnet test
dotnet run --project src/Ecosim
```

## Avant de demander une revue

<!-- Ne coche une case qu'après l'avoir vérifiée toi-même. Une case qui ne te concerne pas reste vide, et tu dis pourquoi en dessous. -->

- [ ] `dotnet build` passe sans erreur
- [ ] `dotnet test` passe
- [ ] Chaque classe et méthode publique a sa documentation `///`
- [ ] Pas de nombre magique, pas de copier-coller
- [ ] Le diagramme de `docs/conception` est à jour si les classes ont changé
