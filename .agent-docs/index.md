# Virtual Barbershop — Agent Documentation

> Last updated: 2026-12-07

## Quick Context

Gioco VR per Meta Quest sviluppato in Unity 6000.3.11f1. Il giocatore gestisce un barbershop, usa strumenti fisici tramite BNG/VRIF, serve clienti, acquista oggetti e migliora il locale. Il rendering usa URP e OpenXR.

## Document Map

- [Project Overview](project-overview.md)
- Scenes
  - [Scene Flow](scenes/_flow.md)
  - [Intro](scenes/intro.md)
  - [Menu](scenes/menu.md)
  - [Loading](scenes/loading.md)
  - [Career Mode](scenes/barbershop-career.md)
  - [Tutorial](scenes/barbershop-tutorial.md)
  - [Auxiliary Scenes](scenes/auxiliary.md)
- Systems
  - [XR and BNG Interaction](systems/xr-interaction.md)
  - [Gameplay](systems/gameplay.md)
  - [Hair and Tools](systems/hair-and-tools.md)
  - [UI and Computer](systems/ui-and-computer.md)
  - [Save and Settings](systems/save-and-settings.md)
  - [Boxes and Delivery](systems/boxes-and-delivery.md)
  - [Rendering Optimization](systems/rendering-optimization.md)
  - [BNG Customizations](systems/bng-customizations.md)
  - [Development Tools](systems/development-tools.md)
- Prefabs
  - [Player Rigs](prefabs/player-rigs.md)
  - [Gameplay Objects](prefabs/gameplay-objects.md)
  - [Characters and Environment](prefabs/characters-and-environment.md)
- Assets
  - [Project Assets](assets/project-assets.md)
  - [Third-party Assets](assets/third-party.md)
- [Scripts Reference](scripts/project-scripts.md)
- [Meta/BNG Upgrade Report](upgrades/meta-bng-210.md)

## Runtime Flow

`Intro` passa a `Menu`. La scelta di una partita salva la destinazione in `PlayerPrefs` e apre `Loading`, che carica Career o Tutorial. Durante il gioco `Gameplay`, `InGameMenu`, `ComputerOS`, `HairManager` e i componenti BNG cooperano nella stessa scena; Easy Save conserva la progressione.
