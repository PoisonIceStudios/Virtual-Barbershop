# Boxes and Delivery

Last updated: 2026-12-07

- `ScatolaDynamic.cs` e `Scatola/BoxController.cs` mantengono gli oggetti dentro la scatola, rimuovono/ripristinano Rigidbody, controllano chiusura, movimento e ribaltamento.
- Gli oggetti usano BNG `Grabbable.RemoteGrabbable`; il ripristino del Rigidbody deve aggiornare anche il riferimento interno del Grabbable con l’API disponibile nella versione VRIF installata.
- `CollidersScatoleManager`, `ColliderTappo`, `RimuoviScatola` e `RimuoviTappi` coordinano trigger e rimozione.
- `ComputerOS.cs` ordina prodotti e avvia la consegna; `Corriere.cs` e le animazioni gestiscono l’arrivo; `SpawnScatola` istanzia il prefab `Prefabs/Scatola/Scatola.prefab`.
- Le ante usano handle BNG e i fix in `FixedScript`: il ritorno graduale e il blocco dei constraint sono comportamenti da preservare nei test.
