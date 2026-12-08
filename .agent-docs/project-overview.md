# Project Overview

Last updated: 2026-12-07

- **Nome:** Virtual Barbershop; publisher configurato: PoisonIce Studios.
- **Piattaforma:** Meta Quest / Horizon OS, build Android ARM64 con IL2CPP, Vulkan, compressione ASTC e entry point Activity; configurazione Standalone presente per l’Editor.
- **Editor:** Unity `6000.3.11f1`.
- **Rendering:** URP `17.3.0`, shader Graph personalizzati, specchi e ottimizzazioni specifiche per capelli.
- **XR:** OpenXR `1.16.1`, XR Management `4.5.4`, Meta XR All-in-One `201.0.0` prima dell’upgrade; BNG/VRIF gestisce locomozione, presa, mani e UI VR.
- **Input:** Unity Input System `1.19.0`, Active Input Handling configurato sul nuovo Input System.
- **Persistenza:** Easy Save 3 per il gioco; PlayerPrefs per destinazione di caricamento e preferenze utente.
- **Struttura:** codice e contenuti del gioco in `Assets/# Progetto`; dipendenze Asset Store in `Assets/# Asset Store` e `Assets/Plugins`; nessun asmdef progettuale, quindi gli script usano gli assembly Unity predefiniti.

## Dipendenze principali

- Meta XR Core/Interaction/Platform/MRUK tramite All-in-One.
- BNG / VR Interaction Framework per il player e gli oggetti interagibili.
- Easy Save 3, TextMeshPro/uGUI, Unity Input System, XR Interaction Toolkit.
- AkilliMum Mirror, Easy Collider Editor, VRLogConsole e asset grafici/audio di terze parti.

## Convenzioni

- Molti riferimenti runtime sono risolti per nome o tag (`# Script`, `CenterEyeAnchor`, `Player`, `GrabberLeft/Right`): rinominare questi oggetti può rompere la scena anche senza errori di compilazione.
- Scene e prefab contengono riferimenti tramite GUID: gli upgrade dei framework devono preservare i `.meta` e verificare i componenti serializzati.
- Non avviare una seconda istanza Unity sul progetto. Unity Pipeline `1.0.1` è usato per compilazione e verifica dell’Editor già aperto.
