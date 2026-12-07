# Scripts Reference

Last updated: 2026-12-07

Gli script runtime del progetto sono sotto `Assets/# Progetto/Script` e compilano negli assembly Unity predefiniti.

- `Sistema`: flusso scene, gameplay, menu, stato del locale e persistenza delle preferenze.
- `Cliente` e `Capelli Script`: stato cliente, capelli, stili, confronto e pagamento.
- `Attrezzi` e `Particelle`: comportamento degli strumenti e feedback.
- `Computer Script`: negozio, ordini, mouse e cambio locale.
- `Scatola`, `Colliders`, script `Scatola*`: contenimento, trigger, consegna e rimozione.
- `FixedScript`: personalizzazioni BNG e comportamenti handle; vedere [BNG Customizations](../systems/bng-customizations.md).
- `Rendering`: optimizer Quest; `Memoria`: preload; `Sottotitoli`: sequenza tutorial.

`Assets/Editor` contiene strumenti di manutenzione per Missing Script, migrazione HairStyle/Input System e pulizia canvas. Non sono sistemi runtime e non vanno eseguiti automaticamente senza conoscerne l’ambito.
