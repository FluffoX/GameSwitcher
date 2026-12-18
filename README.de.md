# GameSwitcher

[![CI](https://github.com/FluffoX/GameSwitcher/actions/workflows/ci.yml/badge.svg)](https://github.com/FluffoX/GameSwitcher/actions/workflows/ci.yml) [![Release](https://img.shields.io/github/v/release/FluffoX/GameSwitcher)](https://github.com/FluffoX/GameSwitcher/releases/latest) [![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

[English](README.md) | **Deutsch**

Schaltet unter Windows 11 automatisch um, sobald du ein Spiel oder ein beliebiges anderes Programm startest – und auf Wunsch danach alles wieder zurück. Mit **Szenen** schaltest du dieselben Einstellungen auch von Hand ein, per Tastenkürzel oder **automatisch** – z. B. abends, am Akku, wenn das Headset steckt oder wenn du nicht am PC bist.

![GameSwitcher](assets/screenshot.png)

## Funktionen

**Beim Start eines Spiels oder Programms und beim Einschalten einer Szene (jede Aktion lässt sich am Ende zurücksetzen)**

| Anzeige | Audio | System | Maus und Tastatur | Programme |
|---|---|---|---|---|
| HDR an (alle oder ein gewählter Monitor) | Audioausgabe (z. B. Headset) | Energiesparplan | Zeigerbeschleunigung aus | Programme beenden (z. B. Wallpaper Engine) |
| SDR-Helligkeit im HDR | Mikrofon | Bildschirm-Standby verhindern | Zeigergeschwindigkeit | Programme starten (z. B. Discord) |
| Monitor-Helligkeit ² | Lautstärke | | Tastenkürzel der Bedienungshilfen aus (5× Umschalt) | Eigene Befehle vor und nach dem Spiel |
| Auflösung / Bildwiederholrate | | | Windows-Taste im Spiel sperren | |
| Weitere Monitore ausschalten | | | | |
| Nachtlicht aus ¹ | | | | |

**Grafik pro Spiel** (von Windows gespeichert, wie unter Einstellungen → Anzeige → Grafik): leistungsstarke Grafikkarte verwenden (bei PCs mit zwei Grafikchips) und Auto HDR für ein Spiel ein- oder ausschalten.

**Profile pro Spiel oder Programm** – ein Standardprofil für alle Spiele; jedes Spiel und jedes Programm kann eigene Einstellungen bekommen, jede Szene hat ihre eigenen.

**Spielerkennung**
- Installierte Spiele aus **Steam, Epic, GOG, Ubisoft, Xbox/Game Pass und EA** werden automatisch gefunden, dazu Spiele, die Windows über die Game Bar kennt. Eigene Spiele oder ganze Spieleordner lassen sich ergänzen.
- Optional reagiert GameSwitcher auf jedes Spiel, das Windows erkennt, ohne es vorher anzuhaken.
- **Start über GameSwitcher:** Spiele, die aus der Liste, über **Zuletzt gespielt** im Tray-Menü oder über eine Desktop-Verknüpfung von GameSwitcher (Rechtsklick auf ein Spiel) gestartet werden, bekommen ihr Profil *vor* dem Start – wichtig für Spiele, die HDR oder die Auflösung nur beim Start prüfen. Langsame Launcher bekommen bis zu zwei Minuten Zeit.
- **Tastenkürzel** (Standard Strg+Alt+G) für einen manuellen Spielmodus, z. B. für Emulatoren oder Browserspiele.
- **Nicht nur für Spiele:** Jedes Programm kann ein Profil bekommen, z. B. ein Videoplayer mit HDR oder Teams mit Headset und Mikrofon (siehe [Programme und Szenen](#programme-und-szenen)).
- **Szenen:** Profile ohne Programm, z. B. „Filmabend“ mit HDR und Ton über den Fernseher, die du im Fenster, im Tray-Menü oder per Tastenkürzel ein- und ausschaltest – oder die automatisch starten, nach Uhrzeit, Akku, Audiogerät oder Abwesenheit (siehe [Programme und Szenen](#programme-und-szenen)).
- Reagiert innerhalb von etwa einer Sekunde.

**Im Alltag**
- **Symbol im Infobereich** mit Status, Pause (1 Std., 2 Std., bis zum Neustart), HDR-Umschalter, manuellem Spielmodus und Szenen. Optional ist das Symbol selbst ein HDR-Schalter: Ein Klick schaltet HDR um, und das Symbol zeigt den Zustand (farbig mit grünem Punkt = an, grau = aus).
- **Benachrichtigungen**, wenn Einstellungen übernommen und zurückgesetzt werden.
- **Spielzeit** und „Zuletzt gespielt“ pro Spiel; Spiele direkt aus der Liste oder über **Zuletzt gespielt** im Tray-Menü starten. Nach dem Spiel zeigt eine Benachrichtigung, wie lange du gespielt hast.
- **Statistik:** Spielzeit pro Tag oder Monat für die letzten 7 Tage, 30 Tage oder 12 Monate, aufgeteilt nach Spielen.
- **Akkustände** von Controllern aller Marken (Xbox-kompatibel über XInput, PlayStation, Nintendo Switch), Logitech-Funkmäusen, -Tastaturen und -Headsets sowie allen Geräten, die ihren Akkustand auf dem Standardweg an Windows melden (HID-Akkuwert über USB oder Funkempfänger, oder Bluetooth) – im Fenster und im Tray-Menü, mit Warnung bei schwachem Akku und beim Spielstart mit schwachem Akku.
- **Couch-Modus:** Sobald ein Controller beliebiger Marke verbunden wird, auf den Fernseher umschalten (nur zweiter Bildschirm, duplizieren oder erweitern), seine Audioausgabe wählen und einen Befehl ausführen; zurückschalten, wenn der Controller ausgeschaltet wird. Solange der Couch-Modus aktiv ist, ändern Spielprofile weder Monitore, Auflösung und Helligkeit noch die Audioausgabe (abschaltbar) – die Fernseher-Einstellung bleibt also.
- **Alle Extras sind optional:** Jede dieser Funktionen lässt sich in den Einstellungen abschalten. Alles, was dein System verändert (Grafik, Helligkeit, Couch-Modus), ist aus, bis du es einschaltest.
- **Absturzsicher:** Jede Änderung wird sofort vermerkt und nach einem Absturz oder Stromausfall beim nächsten Start zurückgesetzt.
- **Deine Änderungen haben Vorrang:** Was du während des Spiels selbst umstellst, wird nicht zurückgesetzt.
- **12 Sprachen:** English, Deutsch, Español, Français, Italiano, Português, Polski, Türkçe, Русский, 中文（简体）, 日本語, 한국어.
- **Erklärungen mit Beispielen** unter den Optionen und als Tooltips (in den Einstellungen abschaltbar).
- **Einfache Ansicht:** Rechts stehen zunächst nur die häufigen Aktionen (HDR, Auflösung, Ton, Lautstärke, Energiesparplan, Standby, Programme). **„Weitere Aktionen anzeigen“** unter den Aktionen oder die **Expertenansicht** in den Einstellungen blendet den Rest ein (Mikrofon, Helligkeit, Maus und Tastatur, Grafik, Skripte), dazu die Prozess-Spalte und weitere Einstellungen. Was ein Profil schon nutzt, bleibt immer sichtbar; Unteroptionen (Akkuwarnung, Couch-Modus) erscheinen erst, wenn die Hauptoption an ist.
- **Dark Mode**, wie Windows oder fest eingestellt.
- **Update-Prüfung** gegen die GitHub-Releases (abschaltbar).

¹ Nur auf PCs, auf denen Windows den Nachtlicht-Zustand im bekannten Format speichert; sonst wird die Option als nicht unterstützt angezeigt.
² Externe Monitore über DDC/CI (die meisten Monitore; oft im Monitormenü einschaltbar) und eingebaute Laptop-Bildschirme.

<details><summary>Dark Mode</summary>

![GameSwitcher im Dark Mode](assets/screenshot-dark.png)
</details>

<details><summary>Statistik</summary>

![Spielzeit-Statistik](assets/screenshot-stats.png)
</details>

## Programme und Szenen

### Programme

GameSwitcher reagiert nicht nur auf Spiele. Klicke unten auf **„Hinzufügen…“** und wähle **„Aus laufenden Programmen…“** oder **„Programmdatei auswählen…“**. Das Programm erscheint angehakt in der Liste; wähle es rechts unter **Profil** und hake **„Eigene Einstellungen“** an. Beispiele:

- **Videoplayer** (VLC, mpv): HDR an, Bildschirm-Standby verhindern.
- **Teams, Zoom, Discord:** Headset als Audioausgabe und Mikrofon, Lautstärke 60 %.
- **Bildbearbeitung oder Videoschnitt:** Energiesparplan „Höchstleistung“, ablenkende Programme wie Discord schließen.

Wie bei Spielen wird alles angewendet, sobald das Programm läuft, und etwa 10 Sekunden nach dem Beenden zurückgesetzt.

### Szenen

Eine Szene ist ein Profil ohne Programm, das du von Hand ein- und ausschaltest – oder das sich mit **„Automatik…“** von selbst einschaltet.

1. **Anlegen:** unten auf **„Hinzufügen…“ → „Neue Szene…“** klicken und einen Namen eingeben, z. B. „Filmabend“. Die Szene startet als Kopie des Standardprofils und ist rechts unter **Profil** als „Szene: Filmabend“ ausgewählt.
2. **Einstellen:** rechts anhaken, was passieren soll, z. B. HDR einschalten, Ton über den Fernseher, Bildschirm-Standby verhindern. Mit „am Ende … wiederherstellen“ legst du fest, was beim Ausschalten zurückgesetzt wird. Alles wird sofort gespeichert.
3. **Ein- und ausschalten:** im Fenster mit **„Starten“** / **„Beenden“** unter dem Profil oder im Tray-Menü (Rechtsklick auf das Symbol) unter **„Szenen“** – die aktive Szene hat ein Häkchen, ein zweiter Klick schaltet sie aus. Oben im Fenster steht dann „Aktiv: Filmabend“.

Gut zu wissen:
- Eine von Hand gestartete Szene hat **Vorrang vor Spielen**. Schaltest du sie aus, bekommt ein laufendes Spiel sein Profil sofort zurück.
- Wählst du eine andere Szene, wechselt GameSwitcher direkt dorthin.
- Eine Szene läuft, bis du sie ausschaltest. Während einer Pause wird sie zurückgenommen und danach wieder angewendet.
- **„Szene umbenennen…“** und **„Szene löschen“** stehen neben „Starten“. Grafik pro Programm und die Sperre der Windows-Taste gibt es bei Szenen nicht, weil sie ein Programm brauchen.

Ideen: **Filmabend** (HDR, Ton über den Fernseher, kein Standby), **Videocall** (Headset und Mikrofon, Lautstärke 60 %), **Konzentriert arbeiten** (Discord und Steam schließen und am Ende wieder starten).

### Automatik

Mit **„Automatik…“** unter einer Szene legst du fest, wann sie von selbst startet. Sie läuft, solange **alle** gewählten Bedingungen zutreffen, und endet, sobald eine davon nicht mehr zutrifft:

| Bedingung | Beispiel |
| --- | --- |
| **Zeitraum** und Wochentage (auch über Mitternacht) | „Feierabend“ Mo–Fr 18:00–23:00: Nachtlicht an, Lautstärke 30 % |
| **Stromversorgung:** am Akku oder am Netzteil | „Unterwegs“ am Akku: Energiesparplan, 60 Hz, Helligkeit 50 % |
| **Audiogerät angeschlossen** (Ausgabe oder Mikrofon) | „Headset“: Ton und Mikrofon aufs Headset, sobald der Dongle steckt |
| **Abwesend** seit mindestens N Minuten | „Pause“: Lautstärke runter, Energiesparplan; endet bei der ersten Mausbewegung |

Dazu kann jede Szene ein **eigenes Tastenkürzel** bekommen, mit dem du sie von überall ein- und ausschaltest – auch ohne Bedingungen.

Gut zu wissen:
- **Vorrang:** von Hand gestartete Szenen und der manuelle Spielmodus > laufende Spiele und Programme > automatisch gestartete Szenen. Startet ein Spiel, übernimmt es; endet es, kommt die automatische Szene zurück.
- Schaltest du eine automatisch gestartete Szene von Hand aus, bleibt sie aus, bis ihre Bedingungen einmal enden (z. B. bis zum nächsten Abend).
- Eine Bedingung muss ein paar Sekunden stabil sein, damit kurzes Flackern (Netzteil, Gerät verbindet neu) nichts umschaltet.
- Im Tray-Menü sind automatische Szenen mit „· automatisch“ markiert; das Protokoll zeigt, wann eine Bedingung zutraf.

## Installation

1. **`GameSwitcher-Setup-<version>.exe`** unter [Releases](https://github.com/FluffoX/GameSwitcher/releases/latest) herunterladen und ausführen. Administratorrechte sind nicht nötig; GameSwitcher wird nach `%LocalAppData%\Programs\GameSwitcher` installiert.
2. Beim ersten Start fragt GameSwitcher, ob es mit Windows starten soll – mit **Ja** beantworten.
3. Spiele oder Programme anhaken und rechts festlegen, was beim Start passieren soll. Fertig.

> Windows kann *„Der Computer wurde durch Windows geschützt“* anzeigen, weil das Programm nicht code-signiert ist. Auf **Weitere Informationen → Trotzdem ausführen** klicken.

**Update:** das Setup der neuen Version ausführen – es ersetzt die alte und behält alle Einstellungen. GameSwitcher zeigt im Fenster an, wenn eine neue Version verfügbar ist.

**Deinstallieren:** Windows-Einstellungen → Apps → GameSwitcher → Deinstallieren. Dabei werden auch Autostart und Startmenü-Eintrag entfernt. Deine Einstellungen in `%AppData%\GameSwitcher` bleiben erhalten; den Ordner einfach löschen, wenn du sie nicht mehr brauchst.

**Portabel:** lieber ohne Installation? `GameSwitcher-<version>.zip` unter [Releases](https://github.com/FluffoX/GameSwitcher/releases/latest) (bei *Assets*) herunterladen, beliebig entpacken und `GameSwitcher.exe` starten – die Frage nach dem Autostart kommt genauso. Die Einstellungen liegen auch hier in `%AppData%\GameSwitcher`. Der Autostart merkt sich den Ordner: Wenn du ihn verschiebst, den Autostart in den Einstellungen einmal aus- und wieder einschalten.

Zu jedem Release gibt es die SHA-256-Prüfsummen der Dateien in `SHA256SUMS.txt`.

## Funktionsweise

Der Hintergrunddienst (`GameSwitcher.exe --watcher`, bei der Anmeldung über die Aufgabenplanung gestartet) prüft jede Sekunde, ob ein ausgewähltes Spiel oder Programm läuft oder eine Szene eingeschaltet ist, wendet die Aktionen des passenden Profils an und setzt sie etwa 10 Sekunden nach dem Beenden zurück (eine Szene sofort beim Ausschalten) (damit Launcher-Neustarts kein Hin und Her auslösen). GameSwitcher ist in C# (WinForms) geschrieben und nutzt das .NET Framework 4.8, das in Windows 10/11 enthalten ist – es braucht also keine zusätzliche Laufzeitumgebung: Das ganze Programm ist eine einzige kleine `GameSwitcher.exe` (etwa 250 KB) plus Übersetzungen und Symbol in `app\`. Der Hintergrunddienst braucht etwa 35 MB Arbeitsspeicher.

Einstellungen, Spielzeit und Protokolle liegen in `%AppData%\GameSwitcher` (`settings.json`, `playtime.json`, `watcher.log`; `battery.json` mit den letzten Akkuständen, `graphics.json` mit den von GameSwitcher geschriebenen Grafik-Einträgen; `state.json` und `couch.json` nur während eines Spiels, Programms oder einer Szene bzw. des Couch-Modus).

| Pfad | Aufgabe |
|---|---|
| `src/Gui/MainForm.cs` | Hauptfenster: Spieleliste, Profile, Aktionen, Status |
| `src/Gui/SettingsDialog.cs`, `StatsDialog.cs`, `ProcessPicker.cs`, `UpdateChecker.cs`, `Theme.cs` | Einstellungsfenster, Statistik, Programmauswahl, Update-Prüfung, helles/dunkles Design |
| `src/Gui/GameLibrary.cs`, `GuiSettings.cs` | Spielesuche (Steam, Epic, GOG, Ubisoft, Xbox, EA, Windows) und Speichern der Einstellungen |
| `src/Watcher.cs` | Hintergrunddienst: Tray-Symbol, Erkennung, Tastenkürzel, Pause, Spielzeit, Akkus, Couch-Modus |
| `src/GameActions.cs`, `Couch.cs`, `GraphicsSync.cs` | Aktionen bei Spielstart/-ende mit absturzsicherem Zustand, Couch-Modus, Grafik-Einstellungen pro Spiel |
| `src/Native/*.cs` | HDR, SDR, Monitore (DisplayConfig), Monitor-Helligkeit (DDC/CI, WMI), Audio (Core Audio), Anzeigemodus, Energiesparpläne, Nachtlicht, Tastenkürzel, HID-Geräte und Akkus, Grafik-Einstellungen |
| `src/Config.cs`, `Strings.cs`, `Paths.cs`, `Pause.cs`, `Autostart.cs` | Einstellungen und Profile, Übersetzungen, Ordner, Pause, Autostart und Startmenü-Eintrag |
| `app/lang/*.json`, `app/icon.ico` | Übersetzungen (eine Datei pro Sprache) und Symbol |
| `Build.ps1` | Baut `GameSwitcher.exe` |
| `installer/GameSwitcher.iss`, `Release.ps1` | Setup (Inno Setup), portables ZIP und Prüfsummen |
| `.github/workflows/` | Prüfungen bei jedem Push; Releases baut und veröffentlicht GitHub Actions, sobald ein Versions-Tag hochgeladen wird |

`GameSwitcher.exe` versteht außerdem `--watcher` (Hintergrunddienst), `--install` / `--uninstall` (Autostart und Startmenü-Eintrag), `--stop` (Dienst sauber beenden), `--launch "<Spielschlüssel>"` (Profil anwenden, dann Spiel starten; für Desktop-Verknüpfungen) und `--demo` (Beispieldaten für Screenshots).

### Aus dem Quellcode bauen

```powershell
powershell -ExecutionPolicy Bypass -File .\Build.ps1
.\GameSwitcher.exe
```

Zum Bauen wird das [.NET SDK](https://dotnet.microsoft.com/download) benötigt (ab Version 6, nur zum Bauen – das Programm selbst läuft mit dem in Windows enthaltenen .NET Framework; Internet oder Pakete sind nicht nötig). `.\Release.ps1` baut Setup und ZIP lokal (benötigt [Inno Setup 6](https://jrsoftware.org/isinfo.php)); `.\tools\Test-Project.ps1` führt dieselben Prüfungen aus wie GitHub Actions.

### Weitere Sprache hinzufügen

`app/lang/en.json` kopieren, nach dem zweistelligen Sprachcode benennen (z. B. `nl.json`), `_name` auf den Namen der Sprache in der Sprache selbst setzen und die Texte übersetzen. Platzhalter wie `{0}` müssen erhalten bleiben. Fehlende Einträge werden automatisch auf Englisch angezeigt. Für Schriften mit eigenen Zeichen kann `_font` eine passende Windows-Schrift angeben. Neue Sprachen erscheinen automatisch in den Einstellungen – ohne neu zu bauen.

## Hinweise

- Einige Funktionen nutzen undokumentierte, aber seit Langem stabile Windows-Schnittstellen: Audiogerät umschalten (`IPolicyConfig`), SDR-Helligkeit und Nachtlicht. Ändert Windows sie, funktioniert die betroffene Aktion nicht mehr; alles andere läuft weiter.
- „Weitere Monitore ausschalten“ behält den Monitor mit dem Hauptdesktop und stellt danach die zuletzt von Windows gemerkte erweiterte Anordnung wieder her.
- Wieder gestartete Programme starten ohne ihre ursprünglichen Startparameter.
- Die Sperre der Windows-Taste nutzt einen Tastatur-Hook im Hintergrunddienst und gilt nur, solange das Spielfenster im Vordergrund ist; per Alt+Tab auf dem Desktop funktioniert die Taste wieder. Maus- und Bedienungshilfen-Einstellungen sind dieselben wie in den Windows-Einstellungen und werden nach dem Spiel zurückgesetzt, sofern du sie nicht selbst geändert hast.
- Grafikkarte und Auto HDR nutzen die Programm-Einträge von Windows (`HKCU\Software\Microsoft\DirectX\UserGpuPreferences`). Windows wendet sie beim Start des Spiels an, eine Änderung wirkt also ab dem nächsten Start. GameSwitcher schreibt sie für das Hauptprogramm jedes ausgewählten Spiels und für die Programme, die es laufen sieht; beim Abwählen wird der vorherige Eintrag wiederhergestellt. Auto HDR „An“ wirkt nur, wenn Auto HDR in Windows eingeschaltet ist.
- Akkustände werden jede Minute gelesen, Logitech-Geräte nur alle fünf Minuten, weil eine Abfrage ein schlafendes Gerät aufweckt. PlayStation- und Nintendo-Controller über Bluetooth melden ihren Akku erst, nachdem ein Spiel oder Steam sie in ihren vollen Modus geschaltet hat. XInput meldet nur leer / niedrig / mittel / voll und nicht das Modell, daher heißen diese Controller Controller 1–4. Geräte mit eigenem Protokoll (z. B. Empfänger von Razer, Corsair, SteelSeries) erscheinen nur, wenn sie ihren Akkustand auch an Windows melden.
- Der Couch-Modus nutzt `DisplaySwitch.exe` (wie Win+P) und schaltet etwa 15 Sekunden nach dem letzten Controller zurück. Jeder Controller zählt – XInput (Xbox und kompatible) und jedes HID-Gamepad oder jeder Joystick. Controller, die beim Start des Dienstes schon verbunden sind, etwa ein dauerhaft angeschlossenes Lenkrad oder ein Flugsteuer, werden ignoriert, bis sie einmal getrennt wurden – sie blockieren den Couch-Modus also nicht und lösen ihn auch nicht aus.
- `GameSwitcher.exe` ist nicht code-signiert; der vollständige Quellcode liegt in `src/`.
- Die Update-Prüfung kontaktiert nur `api.github.com`.

## Lizenz

[MIT](LICENSE) – frei nutzbar, veränderbar und weitergebbar, solange der Lizenzhinweis erhalten bleibt.
