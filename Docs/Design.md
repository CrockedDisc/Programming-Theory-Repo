# Critter Corner: design brief

A tiny prototype made to show the four pillars of object-oriented programming. The player types a name on the
title screen and then clicks three critters made from primitive shapes. Each critter reacts in its own way and
gets tired after five actions.

## 1. Inheritance: the objects

`Creature` (abstract parent)
- `Rabbit`: a white capsule with pink ears
- `Turtle`: a flat green sphere with a head
- `Bird`: a yellow sphere with wings and a beak

## 2. Polymorphism: the behaviours

| Method | Rabbit | Turtle | Bird |
|---|---|---|---|
| `Act()` (abstract, overridden) | two small hops and a big one | walks toward the camera and hides in its shell | flies up, does a loop, comes back |
| `Describe()` (virtual, overridden) | adds "Quick and bouncy..." | adds "Slow but steady..." | adds "The only one that flies..." |

Overloading: `MoveTo(Vector3 target)` and `MoveTo(Vector3 direction, float distance)` in `Creature`;
`ShowInfo(string)` and `ShowInfo(Creature)` in `MainUI`.

## 3. Encapsulation: the data

| Data | Rule |
|---|---|
| `GameManager.PlayerName` | public get; the setter trims it, uses "Keeper" if empty and keeps at most 12 letters |
| `Creature.DisplayName` | public get, protected set; an empty name is rejected |
| `Creature.Speed` | public get, protected set; clamped between 0.1 and 10 |
| `Creature.Energy`, `Status`, `IsBusy` | public get, private set: only `Creature` changes them |

## 4. Abstraction: the general methods

- `Creature.Interact()`: the only call the click handler needs. It spends energy, runs the action, starts a nap
  when there is no energy left, returns the critter home and updates the info panel.
- `Creature.Hop(height, duration)`, `Creature.MoveTo(...)`: movement helpers the children reuse.
- `MainUI.ShowInfo(...)`: one place that writes the info panel.

## Scenes and flow

1. **Title**: name field, Start, Quit. Built on the `title-screen` branch and merged into `main`.
2. **Main**: greeting with the name, the three critters, an info panel and a Menu button back to Title.

## Controls

Mouse click on a critter. Menu button to go back. Quit on the title screen.
