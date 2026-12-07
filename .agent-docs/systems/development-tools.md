# Development Tools

Last updated: 2026-12-07

## CLI installate e usate

- **Meta XR CLI (`metavr`) `1.11.0.60.18`**: installata e disponibile nel PATH. Usata per documentazione ufficiale e rilevamento dei dispositivi; non richiede MCP.
- **Unity CLI `1.0.0-beta.6` con Unity Pipeline `1.0.1`**: usata per compilare, modificare componenti serializzati, salvare scene/prefab, eseguire Play Mode e avviare la build.
- **Nessun MCP** è stato installato, configurato o usato per questo aggiornamento. Le operazioni sono state svolte tramite CLI e chiamate C# nell’Editor.

## Skill

Le skill Meta per Unity/Quest risultano installate a livello utente in `C:/Users/devda/.agents/skills`, incluse quelle per Core SDK, upgrade, analisi progetto, interazione, debugging e pubblicazione. La directory progetto `.claude/skills` non esiste: le skill specifiche mostrate nel pannello AI Tools non risultano installate a livello progetto.

Le skill sono utili come guide aggiornate, ma non sono necessarie per il funzionamento del gioco. Per modifiche e verifiche Unity è sufficiente Unity CLI/Pipeline; Meta XR CLI resta utile per documentazione e dispositivi fisici.

## AI Tools

Nel pannello AI Tools mostrato dopo Meta XR 210 risultano XR Operator installato/attivato e AI Agent Bridge abilitato. Queste opzioni non richiedono l’adozione di MCP nel workflow corrente. Non è stato usato il Meta XR Simulator; per il progetto resta necessaria una Quest fisica per validare tracking e input reali.
