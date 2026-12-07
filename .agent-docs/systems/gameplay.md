# Gameplay

Last updated: 2026-12-07

- `Script/Sistema/Gameplay.cs`: timer giornata/cliente, spawn e transizione clienti, incassi, spese, affitto, vittoria e fine giornata.
- `LocaleGenerale.cs`: denaro, qualità, interni, progresso, clienti/giorni e aggiornamento advisor/cassa.
- `InGameMenu.cs`: pausa, fine giornata, bancarotta, salvataggio e giorno successivo.
- `Cliente/RisultatiClienti.cs`, `DoloreCliente.cs`, `OcchiCliente.cs`: feedback e stato dei clienti.
- `Corriere.cs`, `Radio.cs`, `Automobili.cs`, campanelli e collider completano le interazioni ambientali.

Dipendenze: BNG ScreenFader e input, Easy Save, HairManager per il pagamento, ComputerOS per spese/consegne, CambiaLocale per i locali acquistati. Le scene coinvolte sono Career e Tutorial.
