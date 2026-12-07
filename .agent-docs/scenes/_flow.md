# Scene Flow

Last updated: 2026-12-07

```mermaid
graph LR
    Intro --> Menu
    Menu --> Loading
    Loading --> Career[BarberShopCarrerMode]
    Loading --> Tutorial[BarberShopTutorial]
    Tutorial --> Menu
    Career --> Career
    Career --> Menu
```

Le cinque scene sopra sono le sole abilitate in `ProjectSettings/EditorBuildSettings.asset`. `Recording`, `_Recovery`, `_TEMP` e `Scenes/_Test` sono contenuti ausiliari e non fanno parte del flusso di build. `SubScenes/Barbershop` contiene contenuto riutilizzabile, non una destinazione autonoma nel flusso principale.
