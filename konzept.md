# FixCore — Hardware-Schnittstellen-Überwachung

Stand: 29.12.2026 · Status: Spike startet heute, Umsetzung iterativ

## Was Joschka will
„Sobald FixCore auf dem Client installiert ist, soll getrackt werden,
ob und welche USB-Sticks, Kabel etc. verwendet werden. Und die Rechte
auf Knopfdruck für die Clients beschränken bzw. verschiedene Rechte
vergeben: USB-Sticks ja/nein, Datenkabel ja/nein. Wichtig bei
Behandlungs-PCs und Tablets, die so etwas niemals machen dürfen."

Heißt: FixCore bekommt einen eigenen Aufgabenbereich **Schnittstellen**
unter Sicherheit — sichtbar machen, dann steuern.

## Drei Stufen

### Stufe 1 — Sehen (sofort, diese Woche)
Was pro Client sichtbar wird:
- Angeschlossene **USB-Geräte** (Hersteller, Produkt, Seriennummer, Klasse
  — Speicher, Eingabegerät, Netzwerk, Smartphone, Drucker, Kamera).
- **Ereignisse** (zeitgestempelt): Gerät eingesteckt, Gerät entfernt.
- Angeschlossene **Thunderbolt/USB-C-Daten-Kabel** vs. reine Ladekabel
  (soweit Windows das meldet).
- **Bluetooth-Kopplungen** (Historie der letzten 30 Tage).
- Angeschlossene **PC-Card/SD-Card-Leser** und, falls Karte drin ist,
  Hersteller und Größe.
- Drucker-Anbindung (USB vs. Netz).

Alltagssprache-Beispiele:
- „Vor 4 Minuten: USB-Stick 'Kingston DataTraveler 32 GB' eingesteckt"
- „Seit gestern angeschlossen: iPhone von Joschka (Datenkabel)"

### Stufe 2 — Erklären (direkt danach)
Jedes Ereignis bekommt eine Alltags-Übersetzung und eine Bewertung:
- grün: bekannt und üblich (eigene Tastatur, eigener Drucker).
- gelb: neu, aber plausibel (Besucher-Handy am Ladekabel).
- rot: fremd und datenfähig (unbekannter Massenspeicher).

Geräte-Steckbrief:
- Welche Dateien wurden in den ersten 60 s nach dem Einstecken geschrieben
  oder gelesen (nur Dateinamen, keine Inhalte).
- War das Gerät schon mal hier? Wann zuletzt? Auf welchem anderen Client?

### Stufe 3 — Handeln (Richtlinien)
Pro Gerät oder Gerätegruppe eine **Richtlinie** setzen, zentral oder
pro Client:

| Richtlinie | Bedeutung |
|---|---|
| Vollzugriff | Alles erlaubt. |
| Nur Lesen | Kein Schreiben auf USB-Massenspeicher. |
| Nur Laden | USB-Datenleitung aus, nur Strom. |
| Komplett gesperrt | Keine USB-Geräte außer Tastatur und Maus. |
| Whitelist | Nur Geräte mit bekannter Seriennummer. |

Zusätzlich:
- **Behandlungszimmer-Preset** für die Zahnarzt-Pilotkunden: „Komplett
  gesperrt außer Tastatur, Maus, Intra-Oral-Kamera, Scanner mit
  hinterlegter Seriennummer".
- **Tablet-Preset**: „Nur Laden" — das vom Zahnarzt angesprochene
  Tablet-Szenario.
- **Admin-Override**: einzelner Admin kann in Stufe 3 für 30 Minuten
  freischalten, protokolliert.

Durchsetzung technisch:
- Windows **Device Installation Restrictions** per Gruppenrichtlinie
  (für Pro/Enterprise) oder lokale Policy per Registry:
  `HKLM\SOFTWARE\Policies\Microsoft\Windows\DeviceInstall\Restrictions`.
- USB Storage schreibschreibschutz: `HKLM\SYSTEM\CurrentControlSet\Control\StorageDevicePolicies\WriteProtect`.
- Thunderbolt-Sicherheits-Level per `tbtadm` (wo vorhanden).
- Später: eigene Mini-Kernel-Treiber nur, wenn es wirklich nötig wird —
  nicht für die ersten Monate.

## Datenmodell (Grobsicht)

```
PortDevice
  Id, Vendor, Product, SerialNumber, Class, FirstSeenUtc, LastSeenUtc,
  KnownAs (benutzer-vergebener Name), Trust (Known/New/Blocked)

PortEvent
  Id, DeviceId, HostId, EventKind (Connected/Disconnected/ReadStarted/
  WritesStarted/WriteBlocked), TimestampUtc, Notes

PortPolicy
  Id, Scope (GlobalFor<Tenant>/PerHost/PerDeviceGroup),
  Mode (FullAccess/ReadOnly/ChargeOnly/BlockAll/Whitelist),
  WhitelistSerials[], GraceWindowMinutesForAdmin
```

Alles in der bestehenden `fixcore.db` (SQLite), neue Migration.

## Technische Leitplanken
- **Keine Dateiinhalte** lesen oder sichern — nur Metadaten.
- **Keine Passwörter oder BitLocker-Keys** anfassen.
- **Alles optional** — ein neuer Client startet mit „Vollzugriff überall",
  Einschränkungen werden ausdrücklich eingeschaltet.
- **Keine Cloud** in Welle 1: Richtlinien und Ereignisse bleiben auf dem
  Client (später zentraler FixCore-Server als eigenes Projekt).
- **Marcos Regel**: Diese Erweiterung bekommt einen eigenen Sidebar-Eintrag
  unter SUPPORT → „Schnittstellen", nicht in bestehende Seiten gequetscht.

## Was Marco am Ende sehen will
- Sidebar-Eintrag „Schnittstellen" mit Icon.
- Übersichtsseite: Liste aller USB-Geräte dieses Clients, Trust-Status,
  Ereignis-Timeline der letzten 24 h.
- Richtlinien-Panel mit 4 Preset-Knöpfen (Vollzugriff / Nur Lesen /
  Nur Laden / Gesperrt) und einem Whitelist-Editor.
- Logging-Ansicht „Was wurde blockiert" — klein, ruhig, kein Alarm-Spam.

## Repo-Setup (heute)
- Neues öffentliches Repo: `Qu4ntmSh4dow/fixcore-spike-hardware-ports`.
- README mit Konzept-Kurzfassung.
- Erste Klassen: `IPortMonitor`, `WindowsUsbPortMonitor` (WMI/CIM
  `MSFT_PnPEntity`-Subscription), `PortPolicyEngine`.
- Unit-Tests gegen Mock-Events.
- Marco als Collaborator.
