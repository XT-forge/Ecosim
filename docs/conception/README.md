# Conception

Ce dossier garde la conception du projet : le diagramme de classes, tenu à jour à chaque étape, et les notes sur les choix de modélisation.

## Diagramme de classes visé (après E5)

C'est une cible, pas une obligation : il sera rediscuté à chaque étape. Il est écrit en Mermaid, que GitHub et Obsidian affichent directement.

```mermaid
classDiagram
    class Monde {
        -Case[,] cases
        +int Largeur
        +int Hauteur
        +AvancerUnTour()
    }
    class Case {
        +int X
        +int Y
        +Herbe? Herbe
        +Animal? Occupant
    }
    class EtreVivant {
        <<abstract>>
        +bool EstVivant
        +Agir(Monde monde)*
    }
    class Herbe {
        +int Quantite
        +Pousser()
    }
    class Animal {
        <<abstract>>
        -int energie
        +int Energie
        +SeDeplacer(Monde monde)
        +Manger(IMangeable proie)
    }
    class Lapin
    class Renard
    class IMangeable {
        <<interface>>
        +int ValeurNutritive
        +EtreMange()
    }

    Monde "1" *-- "*" Case
    Case o-- "0..1" Herbe
    Case o-- "0..1" Animal
    EtreVivant <|-- Herbe
    EtreVivant <|-- Animal
    Animal <|-- Lapin
    Animal <|-- Renard
    IMangeable <|.. Herbe
    IMangeable <|.. Lapin
```

## Notes de conception

Chaque choix de modélisation discuté en séance est noté ici, avec sa raison. Les décisions plus lourdes (architecture, techno) vont dans `docs/adr`.
