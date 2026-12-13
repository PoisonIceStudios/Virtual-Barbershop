# Meta XR / BNG Upgrade Report

Last updated: 2026-12-08

## Scope e versioni iniziali

- Unity `6000.3.11f1`, URP `17.3.0`, OpenXR `1.16.1`, Input System `1.19.0`.
- Meta XR All-in-One `201.0.0`; target ufficiale `210.0.0`.
- BNG locale precedente; target VRIF `3.0.4`, ultima release Asset Store disponibile.
- Backup: `Builds/UpgradeWork/pre-meta210-bng304`.
- Branch di riferimento, non unito: `update/unity-meta-vrift-2026-12-06`.

## Documentazione verificata

- https://developers.meta.com/vr/downloads/package/meta-xr-sdk-all-in-one-upm/ — release 210 e requisito Unity minimo 6000.0.66f2.
- https://developers.meta.com/vr/downloads/package/meta-xr-core-sdk/ — Runtime Optimizer integrato dal Core 203; compatibilità Unity 6000.6 nella 210.
- https://developers.meta.com/vr/documentation/unity/ps-migrate-to-horizon-platform-sdk — cambio runtime Platform dopo 201; nessun consumatore delle API interessate trovato negli script del progetto.
- https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility — OpenXR è il provider supportato; i nomi OVR non implicano il vecchio Oculus XR provider.
- https://assetstore.unity.com/packages/templates/systems/vr-interaction-framework-161066 — VRIF 3.0.4, 19 ottobre 2024.

## Baseline

- Backup dei package, ProjectSettings, BNG, FixedScript e delle due scene locali completato prima delle modifiche.
- Editor già aperto: nessun secondo processo avviato per la validazione; Unity Pipeline `1.0.1` installato per l’automazione.
- Prima compilazione dopo l’installazione Pipeline: successo; sei warning CS0618 preesistenti in Easy Save 3.
- Richiesta esplicita `CompilationPipeline.RequestScriptCompilation()`: `completed`, `failed=false`, nessun errore. La console è stata poi azzerata; i precedenti errori di nomi comando CLI erano strumentali, non del progetto.
- Nessun Meta XR Simulator o emulatore avviato per questo intervento. `metavr device list`: nessun dispositivo connesso.

## Package e migrazione eseguiti nella copia di lavoro

- `com.meta.xr.sdk.all` `210.0.0`; Core/Interaction/Interaction.OVR/Platform/Haptics/MRUK `210.0.0`, Audio `209.0.0`, Voice `85.0.1`.
- Runtime Optimizer standalone rimosso: Core 210 contiene `Meta.XR.RuntimeOptimizer`, `.Core` e `.Editor`.
- VRIF/BNG `3.0.4` importato dal pacchetto originale. Sono stati preservati 641 `.meta` esistenti; il `RemoteGrabber` ufficiale usa il GUID storico `41d0df6a3b401c64583949696b1dba43` e il duplicato FixedScript è stato rimosso.
- API Updater Unity eseguito con backup; adattati anche gli usi Input System e XR Display in `InputBridge` usando i subsystem supportati da Unity 6000.3, non la proprietà `activeSubsystemOrStub` disponibile solo più di recente.
- `ScatolaDynamic` e `BoxController` chiamano `Grabbable.UpdateRigidbodyReference()` dopo la creazione del Rigidbody.

## Classi personalizzate

- `SnapZone_Backup : SnapZone`: preserva scala, filtri HashSet e comportamento iniziale di suoni/detach.
- `HandleHelperFixed : HandleHelper`: ritorno graduale, collider e BreakDistance.
- `VelocityTrackerFixed : VelocityTracker`: `Time.fixedDeltaTime` tramite hook `DeltaTime`.
- `HandControllerFixed : HandController`: fallback Animator per pose/poser mancanti.
- Hook generici minimi nei vendor: `UpdateHeldItemScale`, `ResetHeldItemScale`, `MatchesNameFilters`, `PlaySnapSound`, `NotifyItemDetached` in SnapZone; `UpdateReleaseState`/`UpdateGrabbedState` e campi protected in HandleHelper; `DeltaTime` in VelocityTracker.
- Migrazione tramite `SerializedObject` sullo stesso componente, senza cambiare fileID. Sono stati aggiunti tracker derivati ai Grabber e assegnati `velocityTracker` e `controllerHand`.
- Audit delle scene di build: 29 SnapZone derivate, 40 HandController derivati, 4 HandleHelper derivati nei prefab interessati, 46 tracker derivati, 30 Grabber validi, 18 RemoteGrabber con `TriggerRequiresRaycast=false`; zero Missing Script e zero componenti base residui nell’ambito migrato.

## Verifiche eseguite

- Compilazione pulita dopo importazione e dopo migrazione.
- Play Mode isolato senza runtime simulato: passano SnapZone scala/eventi, VelocityTracker fixed delta, ritorno Handle, fallback HandController, HandsGraphics e aggiornamento Rigidbody. Seconda esecuzione: zero errori; un solo warning atteso per assenza di subsystem XR.
- Scene di build: `Intro` raggiunge `Menu`; `Menu`, `Loading → BarberShopCarrerMode`, `BarberShopCarrerMode` e `BarberShopTutorial` restano attivi senza errori.
- Compilazione finale prima della build: `completed`, zero errori e zero warning nella console pulita.
- Il Project Setup Tool ha aggiornato il manifest e le feature necessarie. La modifica opzionale On-Tile Post Process è stata ripristinata perché generava errori su DX11 e non era richiesta.
- Nessun Meta XR Simulator o input simulato usato; nessun visore connesso.

## Problemi preesistenti separati

- Gli asset ausiliari `Trailer/Recording.unity` e `SubScenes/Barbershop.unity` contengono riferimenti mancanti non legati alle classi migrate; non sono stati eliminati o riparati come effetto collaterale. Le cinque scene di build non presentano Missing Script.
- Il file legacy binario `Assets/XR/Settings/Open XR Package Settings.asset` ha prodotto un errore di caricamento nella copia; il settings attivo è il distinto `OpenXR Package Settings.asset`.

## Stato

La copia verificata è stata sincronizzata sul progetto principale: 781 voci aggiornate/aggiunte/rimosse, con backup aggiuntivo in `Builds/UpgradeWork/pre-sync-main`.

## Build Android

- Switch a Android: completato con successo; compilazione successiva `completed`, nessun errore.
- Dry-run della build: valido, con le cinque scene corrette.
- Build effettiva `build_75cb673c60ca`: **Failed prima del player build**, zero byte prodotti. Errore: `UnityException: Can not sign the application — please provide passwords!`.
- Non sono state lette o modificate password/keystore e non è stata aggirata la firma. Nessun APK viene dichiarato prodotto.
- Working tree principale: compilazione batch effettiva `Tundra build success`, uscita 0, nessun errore C#. Audit sullo stesso working tree: `AUDIT OK`, zero Missing Script e stessi conteggi della copia.
- Editor e processi di test sono stati chiusi normalmente. Copia temporanea, estrazione VRIF, script di prova e screenshot sono stati rimossi; backup e log restano in `Builds/UpgradeWork`.

Il lavoro di aggiornamento è presente nel progetto principale. L’unica validazione non completata è la generazione dell’APK firmato, bloccata dalle credenziali di firma non disponibili; nessun test su visore fisico è stato eseguito perché non risulta connesso.

## CLI, skill e AI Tools

Vedere [Development Tools](../systems/development-tools.md). Meta XR CLI `1.11.0.60.18` e Unity CLI/Pipeline sono installate; le skill Meta sono disponibili a livello utente. Non è stato usato o configurato MCP e non è stato usato il Meta XR Simulator.

## Integrazione Camera Rig successiva

- Analizzato il `[BuildingBlock] Camera Rig` creato nella scena Career e copiate le sue impostazioni OVRManager/OVRCameraRig/OVRHeadsetEmulator nei quattro rig correnti, escludendo `Old`.
- Aggiunti gli anchor Detached, ControllerInHand e HandOnController tramite `EnsureGameObjectIntegrity()`; mantenuti camera e AudioListener esistenti.
- Disabilitati i `TrackedDevice` BNG sugli anchor guidati da Meta per impedire doppio tracking.
- Rimosso il building block dalla scena Career; non copiato il componente editor BuildingBlock nei prefab.
- Rimossi 16 VelocityTracker duplicati presenti come override nelle scene; ogni Grabber ha ora un solo tracker Fixed assegnato.
- Audit: quattro prefab e cinque scene, un solo OVRManager/OVRCameraRig per scena, tutti gli anchor presenti, zero errori.
- Compilazione finale `completed`, zero errori/warning nella console pulita. Play Mode eseguito su Intro, Menu, Loading, Career e Tutorial senza errori e senza usare il Meta XR Simulator.

## Spostamento OculusQuestOptimizer

- Rimosso il vincolo `RequireComponent(Camera)`; l’optimizer risiede ora su `# Script` in Career e Tutorial e risolve la camera da `CenterEyeAnchor`.
- Aggiornati `Gameplay` e `HairManager` per trovare il componente indipendentemente dalla gerarchia.
- Rimosso l’optimizer dai due prefab player correnti, senza modificare `Old`.
- Tutorial corretto con `Hair=11`, `InvisibleHair=21` e culling mask che esclude InvisibleHair.
- Test ripetuto su entrambe le scene: componente su `# Script`, camera collegata, 72 Hz, un cliente con 15 gruppi registrati e casi davanti/dietro la testa superati. Compilazione finale senza errori.
- Backup in `Builds/UpgradeWork/pre-optimizer-move`.

## Checklist Android e sottotitoli

- Entry point cambiato da GameActivity ad Activity per il problema ANR della versione Unity corrente; compressione ASTC e Vulkan configurati.
- Dynamic Resolution attivato sui quattro rig correnti, con i range Quest 2/Quest 3 suggeriti dalla checklist.
- On-Tile Post Process aggiunto a `ForwardRenderer-LowQuality` tramite `OnTilePostProcessFeatureSafe`: la classe derivata evita gli errori su DX11 e lascia il percorso base su Vulkan/Metal/D3D12.
- Subsampled Layout applicato. Il supporto Scene, non usato dal gioco, è stato disattivato invece di richiedere un permesso runtime inutile.
- AndroidManifest rigenerato tramite la SDK Store-compatible in silent mode; `IsManifestOutdated` restituisce `false`.
- Sottotitoli aggiornati senza cambiare il componente `TextMeshPro` o il flusso `Sottotitoli`: eliminata la camera Overlay dalla stack e spostato `# Subtitles` sotto `CenterEyeAnchor`, mantenendo posizione/scala originali.
- Play Mode e catture su Career e Tutorial: testo `TEST SOTTOTITOLI` visibile, stack vuota, posizione/scala confermate e zero errori.
- Dopo il primo test è stata aggiunta una soluzione anti-occlusione senza camera stack: materiale `SubtitlesOverlay.mat` con copia dello shader TMP Mobile, `ZTest Always`, `ZWrite Off` e coda Overlay. Font, atlas, contorno nero e impostazioni restano quelli originali.
- Verifica con un cubo opaco temporaneo posto tra camera e testo (`z=0.5` contro testo `z=0.881`): in entrambe le scene il testo resta visibile sopra l’ostacolo. Compilazione finale senza errori; nessun OVROverlayCanvas aggiunto.
- Eccezioni lasciate aperta scelta: Controllers Only, OVROverlayCanvas per UI/testi e Non-Directional lightmaps. Data Use Checkup e App ID/package restano attività manuali esterne.
- Nessun Meta XR Simulator o MCP usato.


## Cleanup warning BNG — 2026-12-08

- Rimossi tutti i warning CS0618 segnalati: ricerche di singoli oggetti migrate a `FindFirstObjectByType`, ricerche multiple a `FindObjectsByType` con soli oggetti attivi e ordinamento `InstanceID`, equivalente al comportamento precedente.
- `TimeController` usa `XRDisplaySubsystem.TryGetDisplayRefreshRate` e mantiene il fallback a 72 Hz. `IntegrationsEditor` usa `NamedBuildTarget` per leggere e scrivere gli scripting define.
- La guardia built-in per `VRUISystem.cameraCaster.stereoTargetEye` elimina anche il warning URP senza alterare il rendering supportato.
- Backup in `Builds/UpgradeWork/pre-bng-warning-cleanup`. Compilazione fresca: zero errori e zero warning. Test runtime dei Grabber, Canvas, VRUtils, VRUISystem e fixed delta superati; Play Mode verificato su Intro, Menu, Loading, Career e Tutorial senza errori.
- Nessun Meta XR Simulator, emulatore o MCP usato.
