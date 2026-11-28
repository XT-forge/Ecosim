# Conception

Ce dossier garde la conception du projet : le diagramme de classes, tenu à jour à chaque étape, et les notes sur les choix de modélisation.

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

Chaque choix de modélisation discuté en séance est noté ici, avec sa raison. Les décisions plus lourdes (architecture, techno) vont dans `docs/adr`.
