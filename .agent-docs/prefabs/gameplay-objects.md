# Gameplay Objects

Last updated: 2026-12-07

- `Prefabs/Barbershop`: forbice, rasoi, spray, schiuma, lozione, lacca e crema; molti contengono Grabbable, SnapZone, GrabbableEvents e particelle.
- `Prefabs/AllBay`: oggetti acquistabili/interagibili; `Prefabs/Tutorial` contiene le varianti guidate.
- `Prefabs/Scatola/Scatola.prefab`: scatola di consegna, ante e contenuto dinamico.
- `Prefabs/Particelle`: effetti di taglio, spray, schiuma, liquido e capelli.
- `Dinamici.prefab`, `Sedia.prefab`, `FadeCube.prefab` e `Sistema/SistemaPerFoto.prefab` forniscono supporto rispettivamente a oggetti, cliente, transizioni e foto editor.

Le modifiche ai componenti BNG devono essere propagate sia agli asset prefab sia agli override presenti nelle scene.
