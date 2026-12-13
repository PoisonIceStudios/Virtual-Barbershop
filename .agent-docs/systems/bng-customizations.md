# BNG Customizations

Last updated: 2026-12-08

## Metodo di inventario

Sono stati confrontati: working tree, documentazione `Assets/# Progetto/_Documentazione/Fix BNG.txt`, pacchetto ufficiale VRIF 3.0.4 nella cache Asset Store e branch `update/unity-meta-vrift-2026-12-06`. Il branch precedente contiene 186 script, tutti presenti nel pacchetto 3.0.4; 30 hanno differenze testuali. La lista seguente distingue fix funzionali da compatibilità, evitando di trattare ogni differenza come una personalizzazione.

## Fix funzionali da preservare

- **SnapZone.cs:** niente scala forzata o `ResetScale`; suoni/eventi iniziali soppressi; filtri nomi con `HashSet`; mantenere le nuove API 3.0.4. `SnapZone_Backup.cs` deve diventare la sottoclasse reale invece di una copia completa.
- **HandleHelper.cs / FixHandleHelper.cs:** ritorno graduale con `ReturnVelocity=10` e `ReturnMinDistance=0.1`, collider e BreakDistance, `lastAngularVelocity`; FixHandleHelper conserva inoltre `FixClose`, `IsPosition`, `CloseValue` e `FreezeAll`.
- **VelocityTracker.cs:** `UpdateVelocity` e `UpdateAngularVelocity` usano `Time.fixedDeltaTime`.
- **HandController.cs:** fallback all’Animator se mancano pose/poser; estensione coerente di `IsAnimatorGrabbable` e comportamento al grab.
- **RemoteGrabber.cs:** il duplicato FixedScript e il file ufficiale 3.0.4 condividono GUID `41d0df6a3b401c64583949696b1dba43`. Usare il file ufficiale e mantenere `TriggerRequiresRaycast=false` nei contenuti preesistenti.
- **Grabber.cs:** la vecchia documentazione richiede gestione di renderer/collider, ordine HandsGraphics e reset/parentela. Il branch VRIF 3.0.4 non ha differenze funzionali dal pacchetto ufficiale: verificare gli scenari prima di reintrodurre il vecchio hack.
- **Grabbable.cs / scatole:** il vecchio `Awake → OnEnable` non va copiato. In 3.0.4 usare `UpdateRigidbodyReference()` dopo aver ricreato un Rigidbody; aggiornare `ScatolaDynamic.cs` e gli altri consumatori.
- **VRUISystem / UI:** la worldCamera di pausa/computer deve restare corretta. Preferire assegnazioni esplicite in InGameMenu/FunzioniMouse al riferimento hardcoded `CanvasPausa`.

## Compatibilità Unity 6 presenti nel branch precedente

Queste differenze non sono automaticamente fix di gameplay e vanno ricreate solo se richieste dalla compilazione sulla versione Unity corrente:

- Editor: `IntegrationsEditor.cs`, `PluginsEditor.cs`.
- Core/input/player: `Grabbable.cs`, `HingeHelper.cs`, `InputBridge.cs`, `JoystickControl.cs`, `PlayerClimbing.cs`, `PlayerTeleport.cs`, `SmoothLocomotion.cs`.
- Extra: `Arrow.cs`, `GrappleShot.cs`, `HandModelSwitcher.cs`, `PlayerScaler.cs`, `SceneLoader.cs`, `TimeController.cs`, `VREmulator.cs`, `VehicleController.cs`.
- Helper/UI/utility: `GrabRingHelper.cs`, `HandPhysics.cs`, `RingHelper.cs`, `VRTextInput.cs`, `VRUISystem.cs`, `VRUtils.cs`.
- Demo/armi: `Scenes/XR Demo/DemoScript.cs`, `MagazineSlide.cs`, `Projectile.cs`.

Le differenze riguardano soprattutto Input System, ricerca oggetti, `linearVelocity`, scripting defines e refresh rate. Non importare il passaggio a Unity 6000.6 o gli altri aggiornamenti di asset presenti nello stesso branch.

## Regola di aggiornamento

Le nuove classi in FixedScript devono contenere la logica personalizzata e usare override. Se membri privati del vendor impediscono l’estensione, sono ammessi solo hook protetti/virtuali minimi e documentati. Ogni componente sostituito richiede migrazione dei valori/eventi e controllo dei GUID in scene, prefab e override; una compilazione pulita non è sufficiente.


## Cleanup compatibilità Unity 6 — 2026-12-08

- Migrate tutte le occorrenze segnalate di `FindObjectOfType` a `FindFirstObjectByType` e di `FindObjectsOfType` a `FindObjectsByType(FindObjectsInactive.Exclude, FindObjectsSortMode.InstanceID)`, conservando selezione degli oggetti attivi e ordinamento originale.
- `TimeController` legge il refresh rate tramite `XRDisplaySubsystem`, con fallback a 72 Hz; `IntegrationsEditor` usa `NamedBuildTarget` per gli scripting define.
- `VRUISystem` imposta `stereoTargetEye` soltanto con la pipeline built-in, evitando il warning non supportato da URP.
- Backup in `Builds/UpgradeWork/pre-bng-warning-cleanup`. Compilazione finale senza errori o warning; test runtime BNG e Play Mode di Intro, Menu, Loading, Career e Tutorial superati senza emulatore.
