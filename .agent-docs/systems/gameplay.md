# Gameplay

Last updated: 2026-12-14

- `Script/Sistema/Gameplay.cs`: timer giornata/cliente, spawn e transizione clienti, incassi, spese, affitto, vittoria e fine giornata.
- `NuovoCliente()` usa `InstantiateAsync` con `Sedia` come parent e attende l’operazione prima di aggiornare occlusione e timer. Il risultato viene verificato prima dell’uso; non ripristinare l’istanziazione sincrona per Cliente1.
- Il test reale di `NuovoCliente()` con Cliente1 è terminato in 3,21 secondi, inclusi circa 2,97 secondi di dissolvenze/attese già presenti. Ha prodotto 10.960 ciocche con 10.960 collider, zero Rigidbody e 110 gruppi combinati; il baseline precedente bloccava il main thread per circa 75 secondi.
- `LocaleGenerale.cs`: denaro, qualità, interni, progresso, clienti/giorni e aggiornamento advisor/cassa.
- `InGameMenu.cs`: pausa, fine giornata, bancarotta, salvataggio e giorno successivo.
- `Cliente/RisultatiClienti.cs`, `DoloreCliente.cs`, `OcchiCliente.cs`: feedback e stato dei clienti.
- `Corriere.cs`, `Radio.cs`, `Automobili.cs`, campanelli e collider completano le interazioni ambientali.

Dipendenze: BNG ScreenFader e input, Easy Save, HairManager per il pagamento, ComputerOS per spese/consegne, CambiaLocale per i locali acquistati. Le scene coinvolte sono Career e Tutorial.
