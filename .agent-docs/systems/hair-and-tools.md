# Hair and Tools

Last updated: 2026-12-14

- `Cliente/HairManager.cs` è il punto centrale: raccoglie capelli e sopracciglia, combina le mesh per materiale/chunk, gestisce spray, olio, schiuma, taglio, punteggio e pagamento. Ricostruisce al massimo un gruppo modificato per `LateUpdate`, evitando burst di rebuild.
- `HairStyleSO.cs` definisce lo stile obiettivo; gli asset sono caricati da `Resources/Style` oppure assegnati al prefab. L’ordine è LongHair e poi ShortHair, ordinato alfanumericamente.
- In `Cliente1.prefab`, `meshObject` contiene la cache ordinata di 10.960 ciocche e `sopracciglia` i 6 riferimenti. `HairManager.Awake` la rigenera automaticamente se contiene null o se il numero di elementi non coincide con la gerarchia; questa validazione ha corretto 10.902 riferimenti `LongHair` nulli che causavano migliaia di batch.
- Le ciocche non devono avere Rigidbody: i 10.966 Rigidbody kinematic sono stati rimossi, mentre tutti i 10.966 collider trigger restano attivi. Il Rigidbody dello strumento/particle è sufficiente per generare i trigger e non va duplicato sulle lame.
- Restano 10.937 BoxCollider. Ventinove BoxCollider con scala negativa sono stati convertiti in MeshCollider convessi usando `Mesh/HairColliders/ShortHairBox_0.asset`, senza modificare tag, nomi o gerarchia.
- `ProjectSettings/DynamicsManager.asset` abilita la sola coppia layer 12/16 necessaria al rasoio elettrico sulle sopracciglia; le altre coppie restano invariate.
- `LamaTrigger.cs` collega i collider degli strumenti a taglio/dolore e particelle; `Forbice`, `Rasoio` e `RasoioElettrico` derivano da `GrabbableEvents`. Prima di `Destroy`, chiama `MarkHairDeleted`; anche `DepilSpray` in `Particelle_Hit` usa la stessa notifica immediata. La scansione progressiva resta come fallback per distruzioni esterne.
- `Particelle_Hit` gestisce Spray, Oil, Schiuma, SprayColor e DepilSpray. `SingleHair.cs`, `HairData.cs` e `CambiaColoreTrigger.cs` sono riferimenti legacy, non il percorso principale dei nuovi prefab particella.
- Verifiche Play Mode superate dopo la riparazione della cache: collisioni fisiche di forbice su LongHair, rasoio su ShortHair, rasoio elettrico su LongHair e sopracciglia; colorazione con remerge e schiuma tramite entry point esistenti; occlusione e stabilità dopo taglio distribuito.
- Dopo l’aggiornamento FBX, tutte le 10.966 mesh e tutti i materiali sono validi. Sono stati ricreati 10.902 BoxCollider mancanti sui LongHair usando le bounds delle nuove mesh e rigenerata la cache senza riferimenti nulli o obsoleti. L’audit finale non rileva mesh, renderer, materiali o script mancanti.
- Il `HairStyleSO` assegnato contiene 509 entry contro 10.960 ciocche. `Confronta` usa il minimo tra questi valori: se lo stile deve coprire tutta la capigliatura, va aggiornato manualmente mantenendo l’acconciatura obiettivo; non generare entry automaticamente dai capelli correnti.

Backup precedenti: `Builds/UpgradeWork/pre-hair-optimization-2026-12-14`, `Builds/UpgradeWork/pre-hair-recheck-2026-12-14` e `Builds/UpgradeWork/pre-hair-merge-fix-2026-12-14`.
