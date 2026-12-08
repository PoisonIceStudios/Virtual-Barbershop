# UI and Computer

Last updated: 2026-12-07

- `UIMenu.cs` gestisce i menu globali e le preferenze; `InGameMenu.cs` gestisce pausa/fine giornata.
- BNG `VRUISystem` fornisce raycast e input ai canvas VR. La `worldCamera` dei canvas computer viene scambiata fra il cursore di `FunzioniMouse` e il pointer di pausa.
- `FunzioniMouse.cs` muove il cursore sul computer, seleziona controlli UI e usa lo stick tramite BNG InputBridge.
- `ComputerOS.cs` implementa store Hair/AllBay, finestre, spedizioni, premi e spawn della scatola.
- `Sottotitoli.cs` pilota il tutorial con array indicizzati di clip, testi, oggetti ed eventi; gli array devono restare allineati.
- `SubtitlesText` resta un `TextMeshPro` figlio di `# Subtitles`, ora sotto `CenterEyeAnchor` in Career e Tutorial. La vecchia camera Overlay `# Subtitles` e il suo ingresso nella camera stack sono stati rimossi; posizione locale `(0, -0.364, 0.881)` e scala `0.0005` sono preservate.
- Per impedire occlusione/compenetrazione senza ripristinare la camera stack, `SubtitlesOverlay.mat` usa lo shader dedicato `Virtual Barbershop/TextMeshPro/Subtitles Overlay` (`TMP_SDF_SubtitlesOverlay.shader`) con `ZTest Always`, `ZWrite Off` e coda Overlay (4000). Il materiale duplica il font LiberationSans SDF e conserva il contorno nero e tutte le impostazioni TMP originali; non modifica il font condiviso né usa OVROverlayCanvas.

La modifica BNG storica che cercava sempre `CanvasPausa` è da sostituire con assegnazioni esplicite nei componenti di gioco quando si estrae il fix dal vendor.
