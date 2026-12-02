# Day 26 State / Transition Table

| State | Behaviour | Transition Condition | Next State |
|---|---|---|---|
| Patrol | A* between repeating room points; remember Chest if seen | Key visible | Chase Key |
| Chase Key | Contextual movement toward visible Key | Key collected + Chest known | Chase Chest |
| Chase Key | Contextual movement toward visible Key | Key collected + Chest unknown | Search Chest |
| Search Chest | A* between ordered room points | Chest visible | Chase Chest |
| Chase Chest | A* toward memory, contextual movement when Chest visible | Chest opened | Complete |
| Complete | Stop navigation | None | None |

Seeing the Chest during Patrol or Chase Key updates memory without forcing a transition.
