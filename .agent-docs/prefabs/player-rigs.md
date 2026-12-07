# Player Rigs

Last updated: 2026-12-07

- `XR Rig Barbiere + RemoteGrab.prefab`: player Career, controller/mani, presa remota, locomozione, camera e UI.
- `XR Rig Barbiere Tutorial + RemoteGrab.prefab`: variante Tutorial.
- `XR Rig Menu.prefab`: menu e impostazioni.
- `XR Rig Loading_Intro.prefab`: Intro e Loading.
- `XR Rig/Old/XR Rig Barbiere.prefab`: versione storica, non sostituire automaticamente i rig correnti.

I riferimenti a `RemoteGrabber` condividono il GUID `41d0df6a3b401c64583949696b1dba43`. Le migrazioni a classi derivate devono aggiornare componenti e override dei prefab senza duplicare player, OVRManager o tracking.

Ogni rig corrente contiene un solo `VelocityTrackerFixed` per Grabber, assegnato al campo `velocityTracker`, e un solo gruppo Meta `OVRCameraRig`/`OVRManager`/`OVRHeadsetEmulator` sotto `PlayerController/CameraRig`. `Old/XR Rig Barbiere.prefab` è escluso da questa configurazione. `OculusQuestOptimizer` non risiede più nei prefab player: è un manager della scena sul GameObject `# Script`.
