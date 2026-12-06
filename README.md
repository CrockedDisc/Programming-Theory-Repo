# Critter Corner (Programming Theory in Action)

Submission for the Unity Learn **Junior Programmer** pathway, Mission 8 *Apply object-oriented principles*.
Made with **Unity 6.6 (6000.6.11f1)**.

Type your name on the title screen, then click the critters. The rabbit hops, the turtle walks to you and hides in
its shell, and the bird flies a loop. Each critter has 5 energy; when it runs out, the next click makes it take a
nap and its energy comes back.

| Title screen | Main scene |
|---|---|
| ![Title](Docs/screenshots/01_title_screen.png) | ![Main](Docs/screenshots/02_main_scene.png) |
| ![Rabbit hops](Docs/screenshots/03_rabbit_hops.png) | ![Bird loop](Docs/screenshots/04_bird_loop.png) |

## The four pillars (search the code for these comments)

| Pillar | Where |
|---|---|
| `// INHERITANCE` | `Creature` is the abstract parent; `Rabbit`, `Turtle` and `Bird` inherit from it. |
| `// POLYMORPHISM` | Overriding: each child overrides `Act()`, `ActionName` and `Describe()`. Overloading: `Creature.MoveTo(Vector3)` / `MoveTo(Vector3, float)` and `MainUI.ShowInfo(string)` / `ShowInfo(Creature)`. |
| `// ENCAPSULATION` | `GameManager.PlayerName` (setter trims, defaults and limits the name), `Creature.DisplayName` and `Creature.Speed` (protected setters with checks), `Creature.Energy` and `Status` (private setters). |
| `// ABSTRACTION` | `Creature.Interact()` hides energy, actions, naps and UI updates behind one call; `Hop()` and `MoveTo()` are reusable movement helpers. |

## Branches

- `title-screen`: the title screen was built here (name input, Start, Quit, `GameManager`) and then merged into
  `main` with a merge commit.
- `main`: the critters, the Main scene and the docs.

The design brief is in [Docs/Design.md](Docs/Design.md).
