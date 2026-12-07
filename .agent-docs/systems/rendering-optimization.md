# Rendering Optimization

Last updated: 2026-12-07

- `Rendering/OculusQuestOptimizer.cs` imposta il target a 72 Hz quando richiesto e alterna i layer dei gruppi di capelli in base all’occlusione della testa.
- `HairManager` combina i capelli in chunk per materiale e ricostruisce solo i gruppi modificati; i capelli estratti per spray/schiuma restano renderer individuali.
- Gli shader in `Assets/# Progetto/Shader` coprono capelli Quest, specchi, schiuma, vetro, outline e trasparenze.
- AkilliMum fornisce shader/specchi aggiuntivi; il progetto usa URP, quindi API Built-in deprecate non vanno reintrodotte.
- `memoryPreloader.cs` e il preload/spawn differito in ComputerOS riducono hitch; `_TEMP/TestStaticBatchingRealtime` è materiale di prova, non il sistema principale.
