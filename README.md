# FixCore Spike: Hardware-Schnittstellen-Überwachung

Dieser Spike baut die Grundlage für einen neuen Aufgabenbereich in FixCore:
**Schnittstellen** — USB-Sticks, Thunderbolt-Kabel, SD-Karten, Bluetooth,
Drucker-Verbindungen sichtbar machen, erklären und, wo nötig, einschränken.

Vollständiges Konzept:
[konzepte/hardware-schnittstellen-ueberwachung.md](https://github.com/Qu4ntmSh4dow/fixcore-spike-hardware-ports/blob/main/konzepte-hardware-schnittstellen-ueberwachung.md)

## Drei Stufen
1. **Sehen** — welche Geräte gesteckt sind, Ereignis-Timeline.
2. **Erklären** — grün/gelb/rot pro Gerät, Alltagssprache.
3. **Handeln** — Richtlinien pro Client oder Gerätegruppe:
   Vollzugriff · Nur Lesen · Nur Laden · Komplett gesperrt · Whitelist.

## Warum das wichtig ist
- **Zahnarztpraxen**: Behandlungs-PCs dürfen in der Regel keinen fremden
  USB-Stick akzeptieren. Datenschutzbehörde und KZV sind da streng.
- **Tablets**: Oft öffentlich zugänglich, dürfen nur geladen werden,
  nicht als Daten-Ausgangstür dienen.
- **Büro-PCs**: Weiches Bitlocker-Komplement — wer einen USB mitbringt,
  taucht in einer Liste auf, keine Fragen mehr später.

## Was hier drin ist
- `src/FixCore.HardwarePorts` — Kern-Projekt (.NET 8), Interfaces,
  Windows-WMI-Implementierung, Policy-Engine.
- `tests/FixCore.HardwarePorts.Tests` — Tests gegen Mock-Events.

## Was NICHT hier drin ist
- UI (kommt im Haupt-Repo `FixCore-Development` — Stand v0.14, Tag `v0.2-ui-demo`).
- Datenbank-Migration (kommt im Haupt-Repo).
- Zentrale Flotten-Verwaltung (eigenes späteres Projekt).

## v0.2-ui-demo — Was seit v0.1 dazugekommen ist
- **UI-Seite „Schnittstellen"** im Haupt-Repo unter SUPPORT:
  Ampel mit Alltagssatz, KPI-Reihe, Clients-Tabelle mit Trust-Badge
  und Rolle-Vorschlag, Timeline, Richtlinien-Panel.
- **DemoPortMonitor** — 8 plausible Geräte + 24h-Ereignis-Historie,
  damit Screenshots und Demos sofort echt wirken.
- **Policy-Durchsetzung light**: Preset-Klick schreibt die Richtlinie
  in `fixcore.settings.json`. Noch keine Registry/GroupPolicy-Änderung.

### Alltagsbeispiel: Behandlungszimmer-PC
> Zahnarzt Hendrik stellt den Behandlungszimmer-PC auf **Komplett gesperrt**.
> Ab sofort funktioniert nur noch die Praxis-Tastatur und -Maus. Steckt
> ein Mitarbeiter versehentlich einen USB-Stick an, taucht der Versuch
> rot in der Timeline auf — wird aber nicht gelesen oder beschrieben.
> Umschalten auf **Vollzugriff** dauert einen Klick — und alles ist
> protokolliert.

## Screenshots
_Platzhalter — Screenshots folgen mit dem nächsten Pre-Release._

## Grenzen
- Keine Dateiinhalte, nur Metadaten.
- Keine Kernel-Treiber in der ersten Welle.
- Alles opt-in: neue Clients starten mit „Vollzugriff überall".
- Marco-Regel: Eigener Sidebar-Eintrag, keine Verquickung mit anderen
  Seiten.
