# XR and BNG Interaction

Last updated: 2026-12-07

- Quattro rig in `Assets/# Progetto/Prefabs/XR Rig` coprono Career, Tutorial, Menu e Intro/Loading.
- BNG fornisce `BNGPlayerController`, `PlayerRotation`, `SmoothLocomotion`, `PlayerTeleport`, `Grabber`, `Grabbable`, `SnapZone`, `HandController`, `InputBridge`, `ScreenFader` e `VRUISystem`.
- Meta XR fornisce il runtime OpenXR e i componenti OVR; il progetto non contiene un albero SDK duplicato in `Assets/Oculus`, ma solo `OculusProjectConfig.asset`.
- `UIMenu` applica le preferenze al rig; `InGameMenu` rilascia gli oggetti e disabilita/abilita player e UI durante pausa e fine giornata.
- `FixedScript` contiene le personalizzazioni da preservare. Non importare upgrade BNG sopra questi comportamenti senza aggiornare i riferimenti serializzati.

Vincoli: mantenere un solo player attivo per scena, evitare doppio tracking e verificare tag `Player`, `GrabberLeft/Right`, `RemoteGrabberLeft/Right`, `Left/RightController`.

## Meta Camera Rig integrato

I quattro rig correnti, esclusa la cartella `Old`, contengono `OVRCameraRig`, `OVRManager` e `OVRHeadsetEmulator` sul `PlayerController/CameraRig` esistente. Gli anchor Meta aggiornati includono anche le varianti Detached, ControllerInHand e HandOnController. Le impostazioni copiate dal Building Block includono FloorLevel, tracking posizione/rotazione, LateControllerUpdate, AllowRecenter e local dimming. I componenti BNG `TrackedDevice` sugli stessi anchor restano disabilitati: Meta aggiorna le pose, mentre BNG continua a gestire input, presa e locomozione. Il componente editor `BuildingBlock` non viene copiato nei prefab e non resta nella scena Career.
