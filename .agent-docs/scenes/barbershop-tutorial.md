# BarberShopTutorial

Last updated: 2026-12-07

- Path: `Assets/# Progetto/Scenes/BarberShopTutorial.unity`.
- Tutorial guidato da `Sottotitoli.cs`: audio, testi, highlight, spawn e azioni sono organizzati per indice.
- Usa `XR Rig Barbiere Tutorial + RemoteGrab.prefab` e prefab specifici in `Prefabs/Tutorial`.
- Condivide molti manager con Career ma distingue il GameObject `# ScriptTutorial`; `OculusQuestOptimizer` è sul GameObject `# Script`, insieme agli altri manager.
- HairOcclusion usa `Hair` (11) e `InvisibleHair` (21), con InvisibleHair escluso dalla camera.
- L’uscita carica `Menu`; alcuni eventi possono avviare il gameplay dopo la vittoria o salvare tramite Easy Save.
- La scena aveva modifiche locali su disco prima dell’upgrade, conservate nel backup `Builds/UpgradeWork/pre-meta210-bng304`.
