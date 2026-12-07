# Hair and Tools

Last updated: 2026-12-07

- `Cliente/HairManager.cs` è il punto centrale: raccoglie capelli e sopracciglia, combina le mesh per materiale/chunk, gestisce spray, olio, schiuma, taglio, punteggio e pagamento.
- `HairStyleSO.cs` definisce lo stile obiettivo; gli asset sono caricati da `Resources/Style` oppure assegnati al prefab. I Context Menu editor leggono/applicano e salvano lo stile.
- `SingleHair.cs`, `HairData.cs` e `CambiaColoreTrigger.cs` supportano i dati e le trasformazioni dei capelli.
- `LamaTrigger.cs` collega i collider degli strumenti al taglio/dolore e alle particelle; `Forbice`, `Rasoio` e `RasoioElettrico` derivano da `GrabbableEvents`.
- `Spray`, `Liquido`, `Tappo`, `SostituzioneSchiuma` e `Particelle_Hit` gestiscono prodotti, tappi nelle SnapZone e effetti sui capelli.

I renderer combinati e l’optimizer dipendono dalla registrazione fatta da HairManager. Non cambiare i layer dei singoli capelli estratti: i trigger di spray e schiuma li utilizzano.
