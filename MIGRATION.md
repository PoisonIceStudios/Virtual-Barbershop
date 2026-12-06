# Migrazione Unity, Meta XR e VRift

Documento tecnico degli aggiornamenti e delle personalizzazioni da preservare nei futuri upgrade. Progetto: **Virtual Barbershop**. Editor usato: **Unity `6000.6.6f1`**.

## Versioni dei pacchetti

| Componente | Prima | Dopo | Note |
|---|---:|---:|---|
| Meta XR All-in-One SDK (`com.meta.xr.sdk.all`) | `201.0.0` | `210.0.0` | Ultima release stabile disponibile durante la migrazione; dipendenze Core, Interaction, MRUK, Haptics e Platform alla `210.0.0`, Audio `209.0.0`, Voice `85.0.1`. |
| Meta Quest Runtime Optimizer | `0.2.2` standalone | Integrato in Meta XR Core `210.0.0` | La dipendenza separata è stata rimossa perché duplicava classi e plugin già inclusi nel Core. Non reinstallarla senza verificare che non sia già presente. |
| VR Interaction Framework / VRift (BNG) | Versione locale 1.x | `3.0.4` | Aggiornamento completo da `.unitypackage` ufficiale, con merge manuale delle personalizzazioni e GUID preservati. |
| Unity Pipeline (`com.unity.pipeline`) | Non installato | `1.0.1` | Usato da Unity CLI per compilazione, scene, Play Mode e build. |

### Aggiornamenti UPM selezionati

Le seguenti versioni sono state scelte perché compatibili con Unity `6000.6` e mantengono lo stesso major della versione preesistente. La tabella finale viene verificata anche in `Packages/manifest.json` e `Packages/packages-lock.json`.

| Pacchetto | Prima | Versione selezionata |
|---|---:|---:|
| `com.unity.ai.navigation` | `2.0.15` | `2.0.17` |
| `com.unity.collab-proxy` | `2.13.6` | `2.15.0` |
| `com.unity.formats.fbx` | `5.1.6` | `5.1.7` |
| `com.unity.ide.rider` | `3.0.39` | `3.1.1` |
| `com.unity.ide.visualstudio` | `2.0.26` | `2.0.29` |
| `com.unity.inputsystem` | `1.20.0` | `1.20.2` |
| `com.unity.recorder` | `5.1.7` | `5.1.8` |
| `com.unity.xr.interaction.toolkit` | `3.6.1` | `3.7.0` |
| `com.unity.xr.openxr` | `1.18.0` | `1.19.0` |
| `com.unity.xr.hands` | `1.9.0` | `1.10.0` | Risolve inoltre la compatibilità con XRI `3.7.0`; dopo il riavvio il modulo Android viene caricato correttamente. |
| `com.unity.visualscripting` | Non installato | `1.9.13` | Richiesto dagli helper di URP Mirror `5.13`. |
| Easy Save | `3.5.4` | `3.5.27` | Aggiornamento da Asset Store con mantenimento del formato di serializzazione e delle impostazioni locali. |
| URP Mirror Shaders / AR-VR Ready | Versione locale precedente | `5.13` | Merge delle correzioni Unity 6.6 e delle impostazioni di importazione. |
| Easy Collider Editor | Versione locale precedente | `6.20.3` | Merge delle liste `EntityId` e delle API Editor aggiornate. |

Non sono stati aggiornati indiscriminatamente asset grafici, musicali o pacchetti che avrebbero richiesto un major upgrade o una versione Unity più recente.

## Personalizzazioni VRift da preservare

Questi sono i comportamenti modificati nel tempo nel progetto e mantenuti dopo l'importazione di VRift `3.0.4`. In un futuro aggiornamento BNG, confrontare prima questi file e riapplicare solo le differenze necessarie.

### Snap zone

File: `Assets/# Asset Store/BNG Framework/Scripts/Core/SnapZone.cs`

- Non applicare `SnapZoneScale`, `ScaleItem` o interpolazioni di scala agli oggetti agganciati.
- Non chiamare `HeldItem.ResetScale()` durante il rilascio: la scala corrente deve restare invariata.
- Sopprimere suono, detach event ed eventi `OnSnapZoneExit` durante il setup iniziale della scena tramite `firstTime` e `firstTime_Release`.
- Mantenere i filtri nomi con `HashSet<string>` costruiti da `OnlyAllowNames` ed `ExcludeTransformNames` in `RebuildNameSets()`.
- Le nuove funzioni BNG `AutoSnapItem`, `StartingItem`, `ParentObjectToSnapZone` e `LastUnsnapTime` restano attive e non devono essere perse nel merge.

File: `Assets/# Progetto/Script/FixedScript/SnapZone_Backup.cs`

- Mantenuto come compatibilità: ora eredita da `BNG.SnapZone` e non duplica più una copia obsoleta dell'intera classe.

### Handle

File: `Assets/# Asset Store/BNG Framework/Scripts/Helpers/HandleHelper.cs`

- Ripristinare `ReturnVelocity = 10f` e `ReturnMinDistance = 0.1f` se BNG li rimuove.
- Il ritorno a `Vector3.zero` deve essere graduale in `FixedUpdate`, non un reset immediato.
- Quando la distanza è inferiore a `ReturnMinDistance`, completare il ritorno, riattivare il collider e avviare `doRelease()`.
- Mentre l'handle è afferrato, disattivare il collider e mantenere il controllo di `BreakDistance`.
- Mantenere la gestione di `lastAngularVelocity` e `ParentRigid` introdotta da BNG.

File: `Assets/# Progetto/Script/FixedScript/FixHandleHelper.cs`

- Componente progettuale distinto: conservare `FixClose`, `IsPosition`, `CloseValue`, blocco dei constraint a `FreezeAll` al valore richiesto e ritorno graduale.
- Non sostituirlo automaticamente con il nuovo `HandleHelper` BNG.

### Remote grab

File precedente: `Assets/# Progetto/Script/FixedScript/RemoteGrabber.cs`.

- VRift `3.0.4` include finalmente `BNG.RemoteGrabber` in `Scripts/Core/RemoteGrabber.cs` con lo **stesso GUID** del vecchio script progettuale (`41d0df6a3b401c64583949696b1dba43`). Il duplicato è stato rimosso e i riferimenti si collegano alla nuova versione ufficiale senza modificare scene o prefab.
- Nei componenti preesistenti `TriggerRequiresRaycast` deve essere `false` per mantenere il comportamento precedente. Il valore è stato salvato nei prefab e negli override delle scene.
- Non ripristinare il vecchio duplicato: aggiornare il file ufficiale.

### VelocityTracker

File: `Assets/# Asset Store/BNG Framework/Scripts/Components/VelocityTracker.cs`

- `UpdateVelocity()` e `UpdateAngularVelocity()` devono usare `Time.fixedDeltaTime`, non `Time.deltaTime`, perché vengono eseguiti in `FixedUpdate`.
- Questa modifica preesistente evita velocità errate e jitter fra rendering VR e physics tick.

### Altri adattamenti BNG

- `InputBridge.cs`, `PlayerScaler.cs`, `VREmulator.cs`: input da tastiera/mouse tramite `UnityEngine.InputSystem`, non `UnityEngine.Input`.
- `InputBridge.cs`, `TimeController.cs`: refresh rate tramite `XRDisplaySubsystem.activeSubsystemOrStub.TryGetDisplayRefreshRate`, con fallback `0.0138889f` (72 Hz).
- Ricerche oggetti migrate a `FindAnyObjectByType` / `FindObjectsByType(FindObjectsInactive.ActiveOnly)`.
- `Editor/IntegrationsEditor.cs`: scripting defines tramite `PlayerSettings.Get/SetScriptingDefineSymbols` e `NamedBuildTarget.FromBuildTargetGroup`.
- `ScatolaDynamic.cs`: dopo l'aggiunta di un Rigidbody chiamare `Grabbable.UpdateRigidbodyReference()`; il campo `rigid` non è più pubblico.

## Altre API aggiornate

- `Object.GetInstanceID()` -> `GetEntityId()`; `EditorUtility.InstanceIDToObject` -> `EntityIdToObject`; `objectReferenceInstanceIDValue` -> `objectReferenceEntityIdValue`. Confrontare un `EntityId` con `default`, non con l'intero `0`.
- Easy Save: `Light.cookieSize` -> `cookieSize2D` (lettura/scrittura mantenendo il formato scalare precedente); `RenderTexture.globalMipmapLimit` -> `QualitySettings.globalTextureMipmapLimit`; scripting defines tramite `NamedBuildTarget`.
- `GraphicsSettings.renderPipelineAsset` -> `GraphicsSettings.defaultRenderPipeline`.
- Rimosso `FlareLayer` dalle camere speculari AkilliMum: il progetto usa URP e il componente Built-in è deprecato.
- `UniversalRenderPipeline.RenderSingleCamera` -> `RenderPipeline.SubmitRenderRequest` con `UniversalRenderPipeline.SingleCameraRequest`.
- `AppDomain.CurrentDomain.GetAssemblies()` -> `UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies()`.
- Rimossi `OvrAvatarSettings.asset` e `ONSPSettings.asset`: configurazioni Oculus legacy con classi inesistenti e nessun riferimento nel progetto.
- Gli aggiornamenti automatici Unity alle API fisiche (`linearVelocity`, damping e simili) sono stati mantenuti.

## Stato preesistente conservato

La branch parte dal commit `f57ccc5`, che contiene la migrazione Android/Unity già presente prima di questo lavoro: centinaia di modifiche a importazioni, URP, OpenXR, impostazioni Android e script generati dall'Input System. Non sono stati eseguiti `reset`, `clean` o ripristini su tali file.

## Unity CLI, MetaXR CLI e MCP

- Unity CLI `1.0.0-beta.6` con Unity Pipeline `1.0.1`, auto-tick abilitato.
- `.kimi-code/mcp.json` dichiara i server `unity` e `metavr` per le prossime sessioni Kimi.
- MetaXR CLI `1.11.0.60.18` in `C:\Users\devda\.metavr\bin\metavr.exe`.
- Skill Meta `meta-quest/agentic-tools` `v1.8.0` installate in `C:\Users\devda\.agents\skills` e disponibili a Kimi.
- Meta XR Operator `207.0.1`: federazione abilitata; `XR_API_LAYER_PATH` e `XR_ENABLE_API_LAYERS=XR_APILAYER_METAX_operator` configurati per l'utente Windows.
- La build usa gli Android SDK/NDK/OpenJDK installati con Unity `6000.6.6f1`.

## CameraRig Meta, XR Operator e pose delle mani

### Struttura dei player

I prefab `XR Rig Barbiere + RemoteGrab`, `XR Rig Barbiere Tutorial + RemoteGrab`, `XR Rig Menu` e `XR Rig Loading_Intro` ora integrano nel loro `PlayerController/CameraRig` esistente:

- `OVRCameraRig`, `OVRManager` e `OVRHeadsetEmulator` del Camera Rig Building Block di Meta XR `210.0.0`.
- Gli anchor `Left/RightHandAnchorDetached`, `Left/RightControllerInHandAnchor` e `Left/RightHandOnControllerAnchor`, oltre agli anchor già presenti.
- Camera principale e `AudioListener` attivi sul `CenterEyeAnchor`.

I componenti `BNG.TrackedDevice` su camera e controller anchor restano nei prefab ma sono **disabilitati**: Meta aggiorna gli anchor e VRift continua a gestire input, locomozione, presa e modelli. Non riattivarli contemporaneamente all'`OVRCameraRig`, altrimenti le pose vengono sommate due volte.

Il secondo `[BuildingBlock] Camera Rig` inserito manualmente nella `BarberShopTutorial` è stato analizzato e poi rimosso dopo averne trasferito la struttura nei prefab. Deve restare un solo player e un solo `OVRManager` per scena. Il componente `BuildingBlock` non va aggiunto dinamicamente ai prefab: contiene metadati Editor, non funzionalità runtime aggiuntive.

### Fallback delle pose VRift

File: `Assets/# Asset Store/BNG Framework/Scripts/Helpers/HandController.cs`

- Se un oggetto usa `HandPose` ma `SelectedHandPose` è nullo e la mano non ha un `HandPoser`, viene riattivato l'`Animator` con la chiusura predefinita invece di lasciare la mano aperta.
- Lo stesso fallback vale per `AutoPoseOnce` e `AutoPoseContinuous` quando manca l'`AutoPoser`.
- Le `HandPose` assegnate, gli `AnimatorID`, i blend e gli oggetti con `HandPoser`/`AutoPoser` validi mantengono il percorso originale.
- Il comportamento è verificato afferrando `HandleGrabbable`: `Animator.enabled = true`, `Flex = 1`, layer di presa attivi.

### Configurazione e warning

- Meta XR Simulator `207.1` installato tramite MetaXR CLI e attivato in Unity; XR Operator `207.0.1` attivato e registrato nelle OpenXR API Layers Standalone.
- Per questa iterazione si usano **solo Unity CLI e MetaXR CLI**, inclusi i test con `metavr xroperator call`; MCP non è richiesto.
- Le skill Meta installate dal pannello AI Tools sono disponibili anche in `.claude/skills`; le stesse convenzioni sono state applicate ai controlli su rig, pacchetti e runtime.
- `OculusTouchControllerProximityProfile` è disabilitato solo su Standalone perché il Simulator non supporta `proximity_fb`; la configurazione Android non viene disabilitata da questa modifica.
- `_localDimming` è disabilitato nei quattro player perché non supportato dal runtime di test.
- L'Agent Bridge remoto opzionale è fermo e non si avvia automaticamente: non serve al flusso locale Unity CLI + XR Operator e non richiede una regola firewall.
- `AndroidManifest.xml` è stato rigenerato con `OVRManifestPreprocessor.GenerateOrUpdateAndroidManifest(true)` dopo le modifiche OVR. Non sono state lette o cambiate impostazioni di firma.
- `VRUISystem` imposta `Camera.stereoTargetEye` solo con il renderer Built-in, evitando il warning URP.
- I modelli `b23.FBX` e `b28.FBX` usano `MaterialLocation.InPrefab`, non il valore `External` deprecato.
- `UIMenu.LoadingSceneAsync` usa `Menu` quando `NomeScena` è vuoto; prima `LoadSceneAsync` restituiva `null` e causava una `NullReferenceException`.
- La `BarberShopTutorial` ha un `ES3AutoSaveMgr` con `loadEvent` e `saveEvent` impostati a `None`: non esegue autosalvataggio, come avveniva prima, ma non genera più il warning per manager assente. Non aggiungere un `ES3ReferenceMgr` senza prima valutare che l'aggiornamento automatico Easy Save può riscrivere riferimenti e prefab dell'intero progetto.
- Dalla `BarberShopCarrerMode` sono stati eliminati 17 oggetti orfani `_LMA` con GUID `ec0b4dd729a12d046982652f834580a2` e i relativi riferimenti Easy Save. Lo script non esiste più e gli oggetti non contenevano dati oltre al nome. `LightingDataAsset`, impostazioni e lightmap non sono stati rimossi.
- Il progetto non presenta più warning di script o importazione nei test. Il Simulator può ancora segnalare funzioni Meta XR non supportate (`xrGetDeviceSampleRateFB`, Scene API, `xrStartSimulatorCompositorOutputCaptureMETAX1`) e il fallback del driver audio Windows: sono limiti del runtime esterno, non warning C# o asset da correggere nel gioco.

## Verifiche

- Compilazione C# senza errori dopo Meta XR `210.0.0`, VRift `3.0.4` e gli adattamenti Input System.
- Controllo di tutte le scene di build e dei prefab in `Assets/# Progetto`: nessun `Missing Script` dopo la migrazione.
- Play Mode eseguito senza errori su `Intro`, `Menu`, `Loading`, `BarberShopCarrerMode` e `BarberShopTutorial`.
- Test temporanei superati per snap/release, conservazione della scala, remote grab/raycast, ritorno handle e `VelocityTracker`.
- Nessun visore risulta connesso tramite `metavr device list`: tracking, input e comportamento su Quest fisico non sono verificati in questa sede.
- Prima build Android (`Builds/VirtualBarbershop-Unity6.apk`) completata con esito `Succeeded` e APK prodotto; il report iniziale includeva anche errori residui di importazione/compilazione che sono stati corretti prima della build finale.
- Le modifiche finali sono state ricompilate senza errori e senza warning `CS0618`. Restano avvisi dell’analizzatore di serializzazione e di importazione asset che non comportano sostituzioni di API obsolete.
- La build Android finale non viene ripetuta: il progetto richiede un keystore personalizzato. Il tentativo si è fermato durante la firma senza produrre un secondo APK. Nessuna password o impostazione di firma è stata letta o modificata. La validazione finale si limita quindi a compilazione, scene, Play Mode, test delle interazioni e alla prima build già prodotta.
- Dopo l'integrazione del CameraRig Meta, le cinque scene di build sono state rieseguite in Play Mode con frame effettivamente elaborati e zero errori. `Intro` raggiunge `Menu`; `Loading` gestisce anche la destinazione vuota; `BarberShopTutorial` non contiene più il player duplicato né warning Easy Save.
- La scansione dei 408 prefab non rileva `Missing Script`; i GUID di script della `BarberShopCarrerMode` risultano tutti risolti dopo la pulizia degli oggetti `_LMA` orfani.
- XR Operator pubblica 45 strumenti durante il Play Mode e consente input e pose simulati tramite MetaXR CLI. La presa della maniglia è stata verificata con dati runtime e acquisizione del compositor; nessun visore fisico è connesso.
- Anche questa seconda iterazione non esegue build Android e non modifica keystore o firma.

## Procedura per il prossimo aggiornamento

1. Leggere questo file e creare un branch/commit di checkpoint senza scartare modifiche locali.
2. Verificare Unity Editor, compatibilità dei pacchetti e changelog; non fare major upgrade impliciti.
3. Aggiornare prima Meta XR e risolvere il lockfile. Controllare che Runtime Optimizer non sia duplicato.
4. Ricompilare subito con Unity CLI e correggere gli errori prima di passare ad altri pacchetti.
5. Per BNG, scaricare il pacchetto ufficiale, estrarlo/confrontarlo in una copia temporanea e mantenere i `.meta` esistenti. Non importare ciecamente sopra `SnapZone`, `HandleHelper`, `VelocityTracker` o `FixedScript`.
6. Riapplicare solo le personalizzazioni ancora necessarie elencate sopra. Non duplicare `RemoteGrabber` o `SnapZone_Backup` se BNG offre già punti di estensione sufficienti.
7. Verificare che `TriggerRequiresRaycast` resti `false` nei componenti esistenti e che `Grabbable.UpdateRigidbodyReference()` venga usato dopo modifiche ai Rigidbody.
8. Controllare scene, prefab, GUID, impostazioni OpenXR e Input System, quindi eseguire Play Mode, test delle interazioni e build Android.
9. Registrare in questo documento nuove versioni, nuove patch e controlli effettuati. Distinguere sempre compilazione, Play Mode, build e test su visore fisico.
