# Save and Settings

Last updated: 2026-12-07

- Easy Save 3 usa `Game.es3` e gli `ES3AutoSaveMgr` presenti nelle scene per la progressione.
- `UIMenu` controlla l’esistenza del salvataggio, consente cancellazione e salva il giorno tramite `InGameMenu` o eventi tutorial.
- PlayerPrefs conserva `NomeScena`, altezza, tipo di rotazione/locomozione, remote grab, sottotitoli e volume.
- `CambiaLocale.cs` applica il locale corrente e quelli acquistati; il file usa una codepage legacy e va modificato preservandone deliberatamente encoding e contenuto.
- `EasySaveBarbershop.cs` è attualmente un componente vuoto; il salvataggio reale è fornito da Easy Save e dai richiami nei manager.

Non aggiornare Easy Save o riscrivere i suoi riferimenti globali come effetto collaterale dell’upgrade Meta/BNG.
