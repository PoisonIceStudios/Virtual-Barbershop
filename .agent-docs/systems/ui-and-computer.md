# UI and Computer

Last updated: 2026-12-07

- `UIMenu.cs` gestisce i menu globali e le preferenze; `InGameMenu.cs` gestisce pausa/fine giornata.
- BNG `VRUISystem` fornisce raycast e input ai canvas VR. La `worldCamera` dei canvas computer viene scambiata fra il cursore di `FunzioniMouse` e il pointer di pausa.
- `FunzioniMouse.cs` muove il cursore sul computer, seleziona controlli UI e usa lo stick tramite BNG InputBridge.
- `ComputerOS.cs` implementa store Hair/AllBay, finestre, spedizioni, premi e spawn della scatola.
- `Sottotitoli.cs` pilota il tutorial con array indicizzati di clip, testi, oggetti ed eventi; gli array devono restare allineati.

La modifica BNG storica che cercava sempre `CanvasPausa` è da sostituire con assegnazioni esplicite nei componenti di gioco quando si estrae il fix dal vendor.
