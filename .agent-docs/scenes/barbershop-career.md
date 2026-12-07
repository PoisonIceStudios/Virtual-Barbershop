# BarberShopCarrerMode

Last updated: 2026-12-07

- Path: `Assets/# Progetto/Scenes/BarberShopCarrerMode.unity`.
- Scena principale della carriera: giornate, clienti, incassi, affitto, negozio, consegne, locale e salvataggio.
- Il GameObject `# Script` aggrega i manager principali, incluso `OculusQuestOptimizer`; `CenterEyeAnchor` ospita fade, camera e riferimento usato dall’optimizer.
- Usa `XR Rig Barbiere + RemoteGrab.prefab`, prefab cliente e strumenti, computer e scatole.
- Al termine del giorno `InGameMenu` consente il giorno successivo o il ritorno al Menu in caso di bancarotta.
- La scena aveva modifiche locali non salvate nell’Editor all’inizio dell’upgrade: non ricrearla o sovrascriverla wholesale.
