# Menu

Last updated: 2026-12-07

- Path: `Assets/# Progetto/Scenes/Menu.unity`.
- Menu principale, continuazione/nuova partita e preferenze VR.
- `UIMenu.cs` gestisce canvas, avvio tramite `Loading`, PlayerPrefs, volume, altezza, rotazione, locomozione, remote grab e sottotitoli.
- Usa `XR Rig Menu.prefab`; Easy Save verifica la presenza di `Game.es3` per abilitare Continue.
- Le impostazioni vengono salvate anche alla pausa/chiusura quando la scena attiva è Menu.
