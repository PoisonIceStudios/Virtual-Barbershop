# Loading

Last updated: 2026-12-07

- Path: `Assets/# Progetto/Scenes/Loading.unity`.
- Scena intermedia con slider e player `XR Rig Loading_Intro`.
- La destinazione è letta dalla chiave PlayerPrefs `NomeScena`; `UIMenu.LoadingSceneAsync` avvia il caricamento asincrono e aggiorna la barra.
- `Loading.cs` contiene un vecchio percorso equivalente commentato: il flusso attivo è quello di `UIMenu`.
- Una destinazione assente o errata è un rischio runtime da verificare dopo gli upgrade.
