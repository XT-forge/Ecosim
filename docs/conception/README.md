# Conception

Ce dossier garde la conception du projet : le diagramme de classes, tenu à jour à chaque étape, et les notes sur les choix de modélisation.

## Comment on s'en sert

À chaque étape, avant la première ligne de code :

1. **Concevoir à deux**, 20 à 30 minutes, sur papier ou sur un tableau blanc en ligne (Excalidraw) : quelles classes, ce que chacune sait et sait faire, qui crée qui. La méthode est dans la fiche « Concevoir une étape » du coffre Ecosim-Cours, la notation dans la fiche « Diagramme de classes UML ».
2. **Recopier le dessin retenu** en Mermaid dans « Diagramme actuel », plus bas. Il montre le code tel qu'il sera à la fin de l'étape, pas plus.
3. **Noter chaque choix discuté** dans « Notes de conception », avec le modèle donné.
4. **En revue**, comparer le diagramme et le code : un écart est soit une erreur dans le code, soit une meilleure idée à reporter sur le dessin, dans la même PR.

Pour voir le dessin pendant qu'on écrit : dans Visual Studio 2026, ouvrir ce fichier (`Ctrl+O`), l'aperçu s'affiche à côté du texte. Sur GitHub, le fichier s'affiche dessiné. Une erreur de syntaxe remplace le dessin par un message : vérifier l'aperçu avant de commiter.

## Diagramme actuel

Pas encore de code : le premier diagramme arrive avec E1. Il se met à jour à chaque étape, dans la PR de l'étape.

## Diagramme de classes visé (après E5)

C'est une cible, pas une obligation : il sera rediscuté à chaque étape. Il est écrit en Mermaid, que GitHub et Obsidian affichent directement. Les noms sont en anglais, comme dans le code (voir le lexique de `CONTRIBUTING.md`).

```mermaid
classDiagram
    class World {
        -Cell[,] _cells
        +int Width
        +int Height
        +NextTurn()
    }
    class Cell {
        +int X
        +int Y
        +Grass? Grass
        +Animal? Occupant
    }
    class LivingBeing {
        <<abstract>>
        +bool IsAlive
        +Act(World world)*
    }
    class Grass {
        +int Quantity
        +Grow()
    }
    class Animal {
        <<abstract>>
        -int _energy
        +int Energy
        +Move(World world)
        +Eat(IEdible food)
    }
    class Rabbit
    class Fox
    class IEdible {
        <<interface>>
        +int NutritionalValue
        +BeEaten()
    }

    World "1" *-- "*" Cell
    Cell o-- "0..1" Grass
    Cell o-- "0..1" Animal
    LivingBeing <|-- Grass
    LivingBeing <|-- Animal
    Animal <|-- Rabbit
    Animal <|-- Fox
    IEdible <|.. Grass
    IEdible <|.. Rabbit
```

## Notes de conception

Chaque choix de modélisation discuté en séance est noté ici, avec sa raison, la note la plus récente en bas. Les décisions plus lourdes (architecture, techno, découpage du projet) vont dans `docs/adr`.

Une note se copie depuis ce modèle :

```markdown
### JJ/MM/AAAA, étape EN : la question en une ligne

- Options : les deux ou trois façons de faire envisagées.
- Choix : celle qu'on retient.
- Raison : pourquoi, en une ou deux phrases.
- À revoir si : ce qui nous ferait changer d'avis.
```

Aucune note pour l'instant.
