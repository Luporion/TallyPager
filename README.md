# TallyPager 0.17.1

Tally und Chat für mobile Kameras mit dem M5StickC Plus2. Die Windows-App kann ATEM und vMix direkt lesen oder Tally Arbiter als Quelle verwenden. CameraCue 0.1.4 bleibt als eigener [Build für Tally Arbiter](CameraCue/README.md) verfügbar.

## Start und Einrichtung

1. Für die portable Variante `TallyPager-Windows-x64.exe` und die benötigten Firmware-ZIPs aus `dist/0.17.1/` in denselben Ordner legen. Für die installierbare Variante `TallyPager-Setup-Windows-x64.exe` starten. Setup installiert die App sowie die reguläre M5Stick-Firmware und die ESP8266-Firmware für ESP-NOW. Die App läuft ab Windows 10 Version 2004 und benötigt keine separate .NET-Installation.
2. Unter **Stick einrichten/verwalten → USB** den Port, die **Adresse des Basis-Servers** im Kameranetz und den Sticknamen wählen. **Firmware lesen** zeigt die installierte Version und ihre Funktionen. **Firmware auswählen …** öffnet die passenden Pakete für das Gerät. **Stick einrichten** speichert die Einstellungen mit der bereits installierten Firmware.
3. WLAN-Name und Passwort eingeben oder beide Felder für das gespeicherte WLAN leer lassen. Der Stick benötigt ein lokales 2,4-GHz-WLAN und muss den Basis-Server per UDP auf Port 46224 erreichen.
4. Unter **Externe Verbindungen → Mixer und Zuordnung** die gewünschten Quellen verbinden. Einen Stick in der Tabelle auswählen, pro Ebene Quelle und Eingang wählen und die Zuordnung speichern. **Aus · ausblenden** entfernt Farbe und Quellzeile für diese Ebene. **Innen und außen tauschen** speichert den Tausch sofort. Der Stick zeigt die zugeordnete Quelle an, zum Beispiel `ATEM: LIVE`.
5. Unter **Regie** einen oder mehrere Sticks auswählen. **Enter** sendet den Inhalt der gerade bearbeiteten Zeile. Jede Zeile hat **Leeren** und **Senden**. **Chat und Next senden** überträgt beide Felder. Einzelaktionen erhalten den jeweils anderen Text pro Stick.

Für die Kaskade kann pro Stick innen sein physischer ATEM-Eingang und außen der in vMix eingespeiste ATEM-Ausgang gewählt werden. Bei direkter vMix-Kamera kann der vMix-Eingang auf jede gewünschte Ebene gelegt werden. Fehlende Quellen oder Zuordnungen zeigen Grau, bestätigter inaktiver Zustand Blau, Preview Grün, Program Rot.

### vMix verbinden

- Unter **Settings → Web Controller** muss für den TCP-Weg **TCP API → Enabled** aktiv sein. Läuft TallyPager auf dem vMix-PC, unter **Externe Verbindungen → vMix** `127.0.0.1` eintragen. Ein Hostname oder eine IP aktiviert TCP auf Port 8099. Falls `SUBSCRIBE TALLY` ausbleibt oder abgelehnt wird, fragt TallyPager `TALLY` und `XML` direkt ab. [vMix TCP API](https://www.vmix.com/help30/TCPAPI.html)
- Mit `http://127.0.0.1:8088` im selben Feld verwendet TallyPager den Web Controller. Den Port aus vMix übernehmen und für lokalen Zugriff **Allow software on this computer access without login** aktivieren. Auf einem zweiten PC die erreichbare Web-Adresse des vMix-PCs und die API-Zugriffsfreigabe in vMix prüfen. Die Web-API zeigt Program, Preview und die gemeldeten Overlays aus dem aktuellen XML-Zustand. [vMix Web Controller](https://www.vmix.com/help30/WebController.html) · [vMix HTTP Web API](https://www.vmix.com/help30/DeveloperAPI.html)

## Updates über GitHub

1. **Updates** oben im Programm öffnen. Die App fragt das als neuestes stabile Release markierte GitHub-Release ab.
2. **Programm und Firmware laden** lädt die Windows-EXE und das passende Firmware-ZIP gemeinsam. Die App prüft beide SHA-256-Prüfsummen, die EXE-Version und das Firmware-Manifest. Sie legt die Dateien in einem eigenen Versionsordner ab und zeigt dessen Pfad an. Die bisherige EXE bleibt als Rückfall verfügbar.
3. **Neue Version starten** beendet die bisherige App und öffnet die neue. Regieprofile und Pairings liegen weiterhin im Windows-Benutzerprofil. Die Firmware-Auswahl berücksichtigt die mitgelieferten ZIPs.
4. Das gewünschte Gerät per USB verbinden und unter **Stick einrichten/verwalten → USB → Firmware auswählen …** die passende Firmware-Art und Version wählen.

Der Updater lädt aus den öffentlichen [TallyPager-Releases](https://github.com/Luporion/TallyPager/releases). Der GitHub-Workflow veröffentlicht zu einem passenden stabilen Git-Tag beide Dateien samt Prüfsummen. Der erste Build mit Updater wird einmal als EXE geöffnet.

## Flotteneinrichtung und Geräteprofile

- **Stick einrichten/verwalten → USB** meldet hinzugekommene und getrennte COM-Ports. **Stick auslesen** übernimmt ab Firmware 0.7.0 das aktive Geräteprofil direkt in die Bearbeitungsfelder, einschließlich Funkmodus, Basis-Server, Name, WLAN, Passwort, Basisadresse und Kanal. Das Passwort lässt sich mit **Anzeigen** einblenden. **Stick einrichten** speichert die bearbeiteten Einstellungen am Gerät.
- Direkt unter **Firmware lesen** und **Stick auslesen** lädt der Bereich **Vorlagen** auf diesem PC gespeicherte Einstellungen in das Formular. **Als Vorlage speichern** merkt sich die Felder und den Verweis auf ein gespeichertes WLAN. Im Bereich **Wireless → Gespeichertes WLAN → Aktuelles merken** speicherst du WLAN-Name und Passwort verschlüsselt im Windows-Konto. Erst **Stick einrichten** überträgt das Formular auf den Stick.
- **WLAN-Daten für weitere Sticks behalten** lässt die Eingaben nach erfolgreicher Einrichtung stehen. Mit **Stick-Nummer nach erfolgreicher Einrichtung erhöhen** folgt auf `Stick 1` der Name `Stick 2`.
- Auf jedem M5StickC Plus2 können durch USB-Einrichtung bis zu vier **Geräteprofile** vorbereitet werden. Jedes Profil speichert auch WLAN, Core-Adresse und Funkmodus. Beide Tasten rund zwei Sekunden halten, beide loslassen und mit **A** das Profil wählen. **B** bestätigt den Wechsel. Das Gerät startet mit dem gewählten Profil neu.
- Das Feld **Geräteprofil am Stick** wählt den Speicherplatz 1–4 aus, in den **Stick einrichten** schreibt. Nach dem Speichern startet der Stick in diesem Profil. Für einen normalen Aufbau genügt Platz 1. Weitere Plätze können etwa WLAN und BLE oder unterschiedliche Einsatzorte vorbereiten. **Profile erklärt** beschreibt auch die Regieprofile mit Mixerquellen, Kamerarollen und Schnelltexten.
- Die simulierte Vorschau rechts neben der Gerätetabelle folgt dem ausgewählten Stick. Sie zeichnet den gesendeten Anzeigezustand nach und kennzeichnet seine Bestätigung. Eine M5StickC Plus2 Funkbasis mit Firmware 0.10.0 zeigt bis zu vier Pager ihres Funkmodus als Mini-Vorschauen mit beiden Tally-Ebenen, Chat-Ausschnitt oder Großtext und Kennzeichen für Simulation oder Beamer.

### Funkmodus ohne USB wechseln

1. Den Pager einmal per USB auf Firmware **0.8.0** aktualisieren. Unter **Stick einrichten/verwalten → USB** pro gewünschtem Funkmodus ein anderes **Geräteprofil am Stick** speichern. Der Stick startet nach jedem Speichern im gerade bearbeiteten Profil. Der zuletzt eingerichtete Modus dient als Ausgangspunkt.
2. Die Verbindungen für beide Modi bereitstellen. Bei WLAN + UDP muss der Stick den Basis-Server im gespeicherten Netz erreichen. Bei BLE **Einstellungen Funkbasis-Modus → BLE direkt verbinden** oder eine USB-BLE-Funkbasis verwenden. Bei ESP-NOW und ESP-NOW LR müssen Adresse, Kanal und Modus der USB-Basis zum Zielprofil passen.
3. Den Stick in der Gerätetabelle auswählen und rechts unter der Tabelle **Funkmodus wechseln …** öffnen. Das gewünschte **Geräteprofil** wählen und **Ausgewählten Stick umstellen** drücken. **Alle erreichbaren Sticks umstellen** wechselt eine Flotte zu einem Zielmodus. Sticks mit mehreren passenden Profilen lassen sich einzeln umstellen. Die Ergebnisliste zeigt für jeden betroffenen Stick den bestätigten Wechsel, einen Rückfall oder die Ursache, warum er übersprungen wurde.
4. Der Pager startet neu und wartet bis zu 30 Sekunden auf Tally vom authentifizierten Basis-Server. Wenn es ankommt, übernimmt er das Profil dauerhaft. Sonst startet er wieder im vorherigen Profil. Die Funkbasis bleibt für ESP-NOW und ESP-NOW LR separat unter **Einstellungen Funkbasis-Modus** umstellbar.

Ab Firmware 0.10.1 zeigt der M5Stick bei einem Wechsel des Funkmodus vor dem Neustart **Funkmoduswechsel zu** und nach dem Neustart **Funkmodus gewechselt zu**, jeweils mit dem Namen des Zielmodus. Bei einem gescheiterten Fernwechsel zeigt der Stick nach dem Rückfall den wieder aktiven Modus.

## Funkmodi und WLAN-Verwaltung

Bei 15 % Akku oder weniger blinkt die Akkuzelle eines verbundenen Pagers rot. Beim ersten gemeldeten Akkustand pro Pager und Programmstart erscheint unterhalb der Geräteliste ein Hinweis, falls der Wert unter dem **Startakku-Richtwert** liegt. Der Richtwert steht im Regie-Tab, beträgt anfangs 50 % und wird lokal gespeichert. Die Prozentanzeige dient als Richtwert für die Vorbereitung der Veranstaltung.

Im Regie-Tab zeigt **Aufmerksamkeit senden** auf den ausgewählten Pagern ab Firmware 0.17.0 einen gelben Indikator rechts. Alternativ lässt sich der ganze Bildschirm kurz gelb blinken. **Bei neuem Chat blinken** und **Bestätigung mit großer Taste A anfordern** sind separat zuschaltbar und starten ausgeschaltet. Unbestätigte Signale mit Bestätigungsanforderung enden nach zwei Minuten. Die Chat-Quittierung über Taste B ist eine eigene Funktion. Längere Chat-Nachrichten erscheinen in großer Schrift auf Seiten, die alle drei Sekunden weiterwechseln.

Bei manueller Auswahl eines COM-Ports unter **Stick einrichten/verwalten → USB** oder **Einstellungen Funkbasis-Modus** liest die App die Gerätedaten. Auf einem Gerät ohne antwortende TallyPager-Firmware versucht sie, Chip und Flashgröße über den Bootloader zu ermitteln. **Firmware auswählen …** verwendet die Geräteerkennung für die kompatiblen Firmwarepakete.

| Modus | Aufbau |
| --- | --- |
| **WLAN + UDP** | Verwendet die Windows-Netzwerkadapter. Stick und Basis-Server brauchen ein erreichbares lokales Netz. UDP 46224 trägt Tally, Chat, Status und Quittierungen. |
| **Tally-WLAN (Altmodus)** | Ein M5StickC Plus2 oder ESP8266MOD stellt ein eigenes 2,4-GHz-WLAN für bis zu vier Geräte bereit. Die USB-Verbindung überträgt ausschließlich TallyPager-Daten. |
| **ESP-NOW** | Ein M5StickC Plus2 oder ESP8266MOD mit 4 MB Flash bleibt per USB als Funkbasis am Regie-PC. Basis und Pager brauchen denselben Kanal und der Pager die Adresse der Funkbasis. |
| **ESP-NOW + Tally-WLAN (Altmodus)** | Eine ESP8266MOD-Basis bedient WLAN- und ESP-NOW-Pager über denselben USB-Anschluss und Funkkanal. |
| **ESP-NOW + WLAN + Mumble** | Übergangslösung auf dem ESP8266MOD. Die Basis bedient Pager und leitet die Mumble-Verbindungen von bis zu zwei WLAN-Geräten per USB an den Server auf dem PC weiter. |
| **ESP-NOW LR** | Gleicher Aufbau mit dem Espressif-LR-Modus auf beiden Geräten. Die Reichweite im Saal muss gemessen werden. |
| **BLE** | Windows-Bluetooth-LE-Adapter oder USB-BLE-Funkbasis. Unter **Einstellungen Funkbasis-Modus → BLE direkt verbinden** sucht und verbindet die App BLE-Pager über den Windows-Adapter. Eine ESP-NOW-Funkbasis und WLAN-Pager können parallel laufen. |

Die eigenständige Windows-App nutzt die obigen Modi. Die ältere CameraCue-Firmware mit Tally Arbiter nutzt WebSocket und bleibt als eigenes Paket verfügbar.

In der Tabelle zeigt **Adresse** die IPv4-Adresse bzw. die Bluetooth- oder ESP-NOW-Adresse des Sticks. Bei getrennten Geräten bleibt die letzte bekannte Adresse sichtbar. Unten rechts stehen die aktiven Netzwerkadapter des Basis-Servers und ihre IPv4-Adressen. Ein Klick zeigt die komplette Liste inklusive IPv6 und inaktiver Adapter.

1. **Einstellungen Funkbasis-Modus** öffnen und den USB-Port der Basis wählen. **Firmware lesen** zeigt Modell, Firmware und unterstützte Funktionen. Bei einem M5StickC Plus2 den Funkmodus und gegebenenfalls den Kanal wählen. **Funkbasis einrichten** ändert die Rolle. **Wieder als Pager starten** lädt seine vorhandene Pager-Konfiguration.
   Für den ESP8266MOD die USB-Firmware auswählen und flashen. Für den regulären Betrieb oben **ESP-NOW** und den Kanal wählen. **Funkbasis einrichten** und danach **Funkbasis verbinden** drücken.
2. Einen weiteren Stick für die Kamerarolle per USB verbinden. Unter **Stick einrichten/verwalten → USB** den gewünschten Funkmodus wählen. Bei ESP-NOW und ESP-NOW LR übernimmt die App von einer angeschlossenen Basis deren Adresse und Kanal in die USB-Einrichtung. Bei BLE findet die Basis den Pager automatisch. WLAN-Pager im Gemeinde-LAN können parallel verbunden bleiben.
3. **Stick einrichten/verwalten → WLAN** funktioniert mit bereits gepaarten Sticks im Modus **WLAN + UDP**. Den Stick oben auswählen und **Einstellungen laden** anklicken. Wenn die Tally-Verbindung fehlt, zuerst **Im WLAN suchen** wählen. Bei gesperrtem Broadcast die Stick-IP aus der Diagnoseansicht eingeben. Die Suche und der direkte Zugriff verwenden UDP 46226 auf dem Stick.
4. Name, PC-Adresse oder WLAN-Zugangsdaten aktualisieren. Ein leeres WLAN-Feld behält das bisherige WLAN. Das Passwort wird bei der Übertragung verschlüsselt und beim Laden der Einstellungen nicht angezeigt. Neue Netzwerkdaten probiert der Stick bis zu 30 Sekunden aus und speichert sie erst nach Wiederaufbau einer authentifizierten Tally-Verbindung. Bei Fehlschlag stellt er die vorherige Verbindung wieder her. Firmware-Update und Erstpairing erfolgen per USB.

Für den Vergleich kann die Regie den aktiven Funkmodus und die RTT in der Stick-Tabelle ablesen. RSSI bleibt auf WLAN beschränkt. Den gleichen Laufweg und dieselbe Simulation je Modus verwenden. Die RTT misst den Rundlauf des Protokolls. Die sichtbare Umschaltzeit am Display separat erfassen. [Espressif ESP-NOW für ESP-IDF 4.4](https://docs.espressif.com/projects/esp-idf/en/v4.4.8/esp32/api-reference/network/esp_now.html) · [Espressif Wi-Fi Long Range](https://docs.espressif.com/projects/esp-idf/en/v4.4.8/esp32/api-guides/wifi.html)

### Bestehendes Tally-WLAN verwalten

Für den regulären Betrieb sind **ESP-NOW** oder **WLAN + UDP** über einen eigenen Access Point oder die WLAN-Karte des PCs vorgesehen. Die bisherigen Tally-WLAN-Modi bleiben für bestehende Geräte und ältere Firmwarepakete verfügbar. Die allgemeine IP-Verbindung über eine ESP-USB-Funkbasis ist noch offen.

1. Die bisherige Basis per USB am Regie-PC anschließen und unter **Einstellungen Funkbasis-Modus** den COM-Port wählen. Über **Firmware lesen** lässt sich der aktive Altmodus prüfen. Beim M5Stick ist das Tally-WLAN eine separate Firmware-Art, die über die USB-Firmware-Auswahl erreichbar ist.
2. Oben **Funkbasis verbinden** anklicken. Die Brücke stellt ein eigenes 2,4-GHz-WLAN mit gerätespezifischem Namen bereit. Standardmäßig schützt ein automatisch erzeugtes, gespeichertes WPA2-Passwort den Hotspot. Die App zeigt diese Daten auch beim ESP8266 ohne Display. Der Windows-PC bleibt für Tally per USB angeschlossen. ATEM und vMix bleiben über die gewohnte PC-Netzwerkverbindung erreichbar.
3. **In Stick-Einrichtung übernehmen** füllt Modus, WLAN-Name, Passwort und Basis-Server aus. Den Pager zusätzlich per USB anschließen, seinen COM-Port wählen und **Stick einrichten** drücken. Bereits installierte Pager-Firmware mit WLAN + UDP genügt. Als Basis-Server ist im separaten WLAN `192.168.4.1` eingetragen. In der Gerätetabelle erscheint der Empfangsweg **WLAN-Brücke**.
4. Ein zusätzlicher Geräteprofilplatz am Pager kann das bisherige Gemeinde-WLAN behalten. Der Hotspot unterstützt Kanal 1, 6 oder 11. Beim Kanalwechsel startet die Basis neu. Im Kombimodus müssen auch alle ESP-NOW-Pager auf dem neuen Kanal funken. Der ESP8266 verwendet in diesem Modus die MAC-Adresse seines Hotspots für ESP-NOW. Wer vom bisherigen reinen ESP-NOW-Modus wechselt, übernimmt die jetzt angezeigte Basisadresse in die ESP-NOW-Profile.

Mit der ESP8266-Firmware **0.14.0 oder 0.15.0** lässt sich beim Hotspot unter **WLAN-Schutz (ESP82)** ein eigenes WPA2-Passwort mit 8 bis 63 druckbaren ASCII-Zeichen einstellen oder ein offenes WLAN wählen. Das funktioniert auch im Kombimodus. **WLAN-Schutz speichern** startet die Basis neu. Anschließend die WLAN-Pager mit den neuen Zugangsdaten einrichten. Über **WPA2 · automatisches Passwort** lässt sich das ursprüngliche automatisch erzeugte Passwort wieder aktivieren.

Bei verbundener Brücke können bereits aktive Pager weiter über **Stick einrichten/verwalten → WLAN** verwaltet werden. Die separate WLAN-Suche über Windows durchsucht die Netzwerke des PCs. Um den M5Stick mit Brücken-Firmware wieder als Pager oder ESP-NOW-/BLE-Funkbasis zu verwenden, die Brücke in Windows trennen und unter **Stick einrichten/verwalten → USB → Firmware auswählen …** den Typ **M5StickC Plus2 · Pager und Funkbasis** flashen.

### Mumble und ESP-NOW auf demselben ESP82

1. Im Tab **Einstellungen Funkbasis-Modus** den ESP82 per USB auswählen und über **Firmware auswählen …** die Archivversion **0.15.0 · mit Mumble** flashen. Die Windows-App 0.16.0 unterstützt diese Firmware weiterhin.
2. **ESP-NOW + WLAN + Mumble** auswählen, den bisherigen Funkkanal (1, 6 oder 11) beibehalten und **Funkbasis einrichten** anklicken. Die Basisadresse und die WLAN-Zugangsdaten bleiben beim Wechsel aus dem bisherigen Kombimodus gleich.
3. Bei **Mumble-Server am PC** `127.0.0.1` wählen, wenn der Server dort erreichbar ist. Ist der Server nur an die LAN-Adresse des PCs gebunden, diese Adresse auswählen. Mumble muss auf TCP und UDP 64738 lauschen. Anschließend **Funkbasis verbinden** anklicken. TallyPager übernimmt die Weiterleitung im Windows-Programm.
4. Das Handy mit dem WLAN der Funkbasis verbinden und in Mumble den Server `192.168.4.1` mit Port `64738` eintragen. Die Basis leitet die TLS-Verbindung und die UDP-Sprachpakete weiter. Ein Zertifikat des Servers kann für dessen bisherigen Namen statt der Hotspot-IP ausgestellt sein.

Die Basis unterstützt zwei Mumble-Geräte mit eigenen WLAN-IP-Adressen gleichzeitig. Geht USB verloren, werden die Verbindungen geschlossen und können nach dem erneuten Verbinden der Basis wieder aufgebaut werden. Für ein Downgrade auf 0.14.0 startet derselbe Funkkanal im bisherigen WLAN-/ESP-NOW-Kombimodus.

### Tally Arbiter

Unter **Externe Verbindungen → Tally Arbiter** den Host, `Host:Port` oder die HTTP-/HTTPS-Adresse des laufenden Servers eingeben und verbinden. Ein reiner Host verwendet Port 4455. Danach für die Ebene **Tally Arbiter · Gerät**, **Tally Arbiter · ATEM** oder **Tally Arbiter · vMix** wählen und das gewünschte Gerät aus dessen Liste übernehmen. **Gerät** wertet die aktiven Beiträge aller erreichbaren, zugeordneten Quellen aus. **ATEM** und **vMix** filtern auf den jeweiligen Mischertyp. Programm hat Vorrang vor Preview. Die App liest Tally und Gerätezuordnungen über Socket.IO. Chat und Next kommen weiterhin aus der Windows-App.

### Firmware-Arten und Versionswahl

| Firmware-Art | Gerät und Einsatz |
| --- | --- |
| **M5StickC Plus2 · Pager und Funkbasis** | Normaler Kamera-Pager mit Display. Neuere Versionen unterstützen auch die USB-Funkbasis für ESP-NOW, ESP-NOW LR oder BLE. Mit **Funkbasis einrichten** und **Wieder als Pager starten** lässt sich in dieser Firmware die Rolle wechseln. |
| **M5StickC Plus2 · Tally-WLAN (Altmodus)** | Für vorhandene Installationen mit separatem Pager-WLAN. Beim Rückwechsel zum Kamera-Pager oder zur ESP-NOW-/BLE-Funkbasis wieder die normale M5Stick-Firmware flashen. |
| **ESP8266MOD · USB-Funkbasis** | Displaylose Basis mit 4 MB Flash. Die reguläre Firmware ab 0.16.0 bietet ESP-NOW. Für den früheren Mumble-Notfallmodus steht 0.15.0 in der Versionsauswahl bereit. |

Nach Auswahl des COM-Ports zeigt **Firmware auswählen …** die zum Gerät passenden TallyPager-Pakete. Lokale Versionsordner, bereits geladene Pakete und stabile GitHub-Releases werden berücksichtigt. Pro Firmware-Art steht die neueste verfügbare Version oben und ist vorausgewählt. Ältere Versionen lassen sich bewusst wählen. Bei einem Downgrade weist die App auf mögliche fehlende Funktionen oder abweichende Einstellungen hin und verlangt eine Bestätigung. **Eigenes ZIP auswählen …** ergänzt lokale Wiederherstellungspakete. GitHub-Pakete werden erst bei Bedarf geladen und für die Offline-Nutzung gespeichert. Vor dem Schreiben prüft die App das Paket, die Prüfsummen und den Chip. Nach dem Neustart liest sie Firmware-Art und Version zurück.

Der **Firmware-Changelog** zeigt die Hinweise für die ausgewählte Hardware und Version. Die Hinweise zu den bisherigen TallyPager-Paketen stehen auch offline bereit. Das separate M5-Tally-WLAN-Paket endet mit 0.15.0. Wechselt ein ESP8266 vom alten Kombimodus zu 0.16.0, nutzt seine ESP-NOW-Basis die Stations-MAC. In diesem Fall die neue Funkadresse in die Profile der ESP-NOW-Pager übernehmen. Die ab 0.16.0 gespeicherten Funkkanäle werden getrennt von den Altmodus-Einstellungen gehalten.

CameraCue und M5Mumble sind eigenständige Projekte mit eigenen Installationswegen. Die Versionsauswahl unterstützt TallyPager-ZIPs mit passendem Manifest.

Die Spalte **Firmware** zeigt pro Stick die gemeldete Version. Beim Auswählen zeigt die App fehlende Funktionen und Funktionskennungen, die sie noch nicht kennt. Updates sind separat startbar. Firmware **0.6.0** funktioniert weiterhin. Wenn ein ungeprüfter 0.6.0-Pager nur per ESP-NOW oder BLE verbunden ist, kann die App seine genaue Version erst über **Firmware lesen** per USB ermitteln. Der Funkstatus zeigt bis dahin eine Mindestversion an.

Ab **0.6.1** meldet jeder Stick seine Version und optionalen Funktionen über USB und im authentifizierten Paket `TP1|firmware|Gerät|Sitzung|Version|Funktionen` über alle Tally-Transporte und bei der WLAN-Suche. `Version` besteht aus drei Zahlen. `Funktionen` ist eine durch Kommas getrennte Liste stabiler Kennungen. Bei späteren Releases bleiben die bestehenden TP1-Pakete und USB-Befehle kompatibel. Neue optionale Funktionen erhalten neue Kennungen. Clients zeigen unbekannte Kennungen an und verwenden weiterhin die bekannten Funktionen, die das Gerät anbietet.

## Regieprofile, Sicherung und Schnelltexte

- Beim ersten Start übernimmt **Standard** die bisherigen Gerätezuordnungen und die gespeicherte Tally-Arbiter-Adresse. Die App verwendet lokal DPAPI im Windows-Benutzerkonto für Geräteschlüssel und das Companion-Token. Nach der Schlüsselmigration benötigt ein PC-Rollback auf 0.4.0 erneutes Pairing.
- Im Tab **Regieprofile** ein Profil kopieren, auswählen und mit **Aktivieren** übernehmen. Das Profil speichert Quellenadressen samt Verbindungswahl, Kamera-Rollen, beide Tally-Ebenen, Zielgruppen und Schnelltexte. Der Profilwechsel beendet laufende Regietexte und Simulationen. Im neuen Aufbau stellen die im Profil aktivierten Quellen ihre Verbindungen wieder her.
- **Profil exportieren** gibt den gerade aktiven Aufbau weiter. **Sicherung exportieren** sichert alle Profile. Der Import bietet eine Vorschau, neue Kopien oder Ersatz des vorhandenen Aufbaus mit automatischer lokaler Vorsicherung. Portable Backups enthalten Profile samt Vorlagen. Am Ersatz-PC die Sticks per USB einrichten und zu den importierten Rollen binden. Formatdetails stehen im [JSON Schema](docs/profile-backup.schema.json).
- In **Regieprofile** einen Schnelltext mit Chat und/oder Next anlegen und Rollen oder eine Gruppe wählen. In **Regie** lässt er sich direkt senden oder zur Bearbeitung in die Felder übernehmen. Nutze **Chat-Quittierung anfordern** auch beim manuellen Senden. Die Standardfrist dafür beträgt 120 Sekunden. Ein M5Stick mit 0.5.0 quittiert mit **B** im Hauptbild. Die Regie sieht in der Spalte **Chat** unter anderem **Ausstehend**, **Gesendet**, **Empfangen** und **Quittiert**. **Diagnose** zeigt abgeschlossene Anweisungen.

## Bitfocus Companion und Middle Control

1. Companion und TallyPager auf demselben Windows-PC starten. Unter **Externe Verbindungen → Bitfocus Companion und Middle Control** die **Lokale API starten** und den Authorization-Wert kopieren. Für die Stream-Deck-Nutzung kann die API bei jedem Programmstart automatisch angehen.
2. In Bitfocus Companion eine Verbindung **Generic HTTP** anlegen. Für eine Schnelltext-Aktion **POST** und die **POST-URL** aus TallyPager eintragen. Als Header `Authorization` setzen und den kopierten Wert einschließlich `Bearer` einfügen. Der POST braucht keinen Body. Weitere Aufrufe und Rückgaben stehen in der [OpenAPI-Datei](docs/companion.openapi.yaml).
3. Für Middle Control 4.2.0 unter Windows in Companion zusätzlich die Verbindung **Middle Things Middle Control** auf TCP **11580** konfigurieren. Auf einem Stream-Deck-Taster das Middle-Control-Preset für die richtige Camera ID und die Generic-HTTP-Aktion für den TallyPager-Schnelltext hinterlegen. Die optionale Middle Camera ID im Profil hilft bei der Zuordnung. Das Tally liest die App weiterhin aus den ausgewählten Mixern. [Middle Things Companion-Anleitung](https://www.middlethings.co/support/docs/joysticks-and-controllers/bitfocus-companion/)

## Simulation und Verbindungsanzeige

### Tally und Anzeige im Regie-Tab

- Die Tabelle hat eine Zeile pro Pager. **Manuell** in der Spalte **ATEM** oder **vMix** gibt die Tasten **LIVE**, **PREVIEW** und **SAFE** für diesen Stick frei. Die Zustände folgen seiner Innen-/Außen-Quellenzuordnung. Der Schalter **ATEM / vMix für alle manuell** stellt die ganze Flotte um. Einzelne Quellen pro Gerät können anschließend wieder automatisch arbeiten. Der Gesamtschalter zeigt dann einen gemischten Zustand.
- Im automatischen Betrieb lesen die Pager die externen Mixer. Bei manueller Steuerung bleiben die ausgewählten Zustände auch bei Ausfall der Mixer-Verbindung bestehen. Neue manuelle Zustände beginnen mit **SAFE**. Manuelle Steuerung, Beamerstatus und Displaywahl gelten für die laufende Sitzung. Beim Programmstart und beim Wechsel des Regieprofils gelten wieder die Standardwerte.
- **Beamer → LIVE** setzt unabhängig von ATEM und vMix den Indikator **LIVE auf BEAMER** direkt unter der Verbindungsanzeige. **SAFE** blendet ihn aus. Damit lässt sich auch eine direkte Kamera-Verbindung über Splitter und Beamer-Mixer melden. Die Beamerbedienung erfolgt derzeit über die Regie-Tabelle. Eine Companion-Aktion ist für die spätere Erweiterung vorgesehen.
- **Großer Text** wechselt zwischen **Regiechat**, **Tally außen** und **Tally innen**. Tally zeigt groß **LIVE**, **PREVIEW** oder **SAFE** aus der gewählten Ebene. Bei unbekanntem Zustand erscheint **?**. Wenn die gewählte Ebene ausgeblendet ist, wird die andere Ebene verwendet. Chattexte bleiben im Core erhalten und werden nach dem Zurückschalten wieder angezeigt. Verdeckte Chattexte werden am Stick erst nach dem Anzeigen als empfangen gemeldet und können im Tally-Modus keine Quittierung auslösen.
- **Live-Inputs → Anzeigen** ergänzt unten mittig zwei Zeilen für andere aktuell aktive Inputs, zuerst aus der Innen-Quelle und darunter aus der Außen-Quelle. Bei mehreren aktiven Inputs wird der erste mit einem Hinweis auf weitere angezeigt. In manueller Steuerung steht bei der jeweiligen Quelle **manuell**, bei fehlenden Quelldaten **unbekannt**.
- Ab Firmware 0.10.1 blendet **Eigener Tally → Anzeigen** die Statusbeschriftungen unten links für Innen und Außen ein oder aus. Sobald die eigene Kamera auf einer Ebene **LIVE** ist, blendet der Stick dort die Zeile für andere Live-Inputs aus. Die Außen-Zeile ist mittig im unteren Rahmen. Der Beamer-Indikator erscheint als gelbe Fläche mit Projektorsymbol rechts unter der Verbindungsanzeige.
- Ab Firmware 0.10.2 lässt sich unter **Display und Akku …** die Helligkeit eines verbundenen M5StickC Plus2 zwischen 10 und 100 % einstellen. Dazu den Stick oben in der Tabelle auswählen. Die Einstellungen bleiben nach dem Neustart auf diesem Stick erhalten. Die Dimmoptionen sind zunächst ausgeschaltet. **Bei SAFE dimmen** greift nach 30 Sekunden, wenn alle aktiven Tally-Ebenen auf SAFE stehen und kein Beamer-Signal anliegt. **Nach 2 Minuten ohne Zustandswechsel dimmen** gilt auch für einen stabilen LIVE- oder PREVIEW-Zustand. Das Display dimmt auf die halbe eingestellte Helligkeit und wird bei Tally-Wechsel, neuem Chat oder Next, Beamer-Wechsel oder Tastendruck wieder heller.
- Jede Simulation zeigt am Stick **Simulationssignal vom Rechner**. Sie hat Vorrang vor manuellen Tally-Zuständen. Beim Stoppen der Simulation übernimmt der Pager wieder die gewählte automatische oder manuelle Steuerung.
- Großtext, Beamer und Live-Inputs benötigen Firmware **0.9.0** mit der Funktionskennung **presentation**. Die App überträgt sie als signierten, regelmäßig wiederholten Zusatz zur jeweiligen Tally-Sequenz. Die Bestätigung in der Gerätetabelle umfasst auch diesen Zusatz. Ältere Firmware verwendet weiterhin die bestehenden Tally-Pakete.

**Regie → Regiecheck** prüft das aktive Profil auf erreichbare Mixerquellen, gültige Eingangszuordnungen, gebundene und erreichbare Sticks sowie Firmware und USB-Funkbasis. Für ein sichtbares Prüfsignal zuerst genau einen erreichbaren Stick in der Tabelle auswählen und im Regiecheck **Tally-Test (6 s)** drücken. Nur dieser Stick zeigt die mit **TEST** gekennzeichneten Farben. Danach zeigt er wieder die aktuellen Mixerzustände. Der Test schaltet am Mixer nichts um.

- Die Simulation läuft nur für die ausgewählten Sticks. Sie bietet manuelle Zustände, vMix Program ↔ Inaktiv, vMix Program ↔ Quellausfall, wechselndes Program/Preview, ATEM Preview → Program → Inaktiv und eine Unterbrechung des Tally-Versands zum Stick. In den Intervall-Szenarien ist das Intervall die Dauer eines Schritts. Für die Anzeige beider Ausfallstufen am Stick und am PC eignen sich im Unterbrechungsszenario mindestens fünf Sekunden.
- Die simulierte Anzeige ist auf dem Stick mit **TEST** und am PC mit **Simulation** markiert. **Auswahl stoppen** oder **Alle stoppen** stellt die aktuellen Mixerwerte wieder her. Mit der neuen Firmware testen, damit die Markierung auf dem Stick erscheint.
- Der Stick zeigt oben rechts WLAN-Balken und RTT. **Verbunden** erscheint nach dem Aufbau der Verbindung für etwa zwei Sekunden. **Delayed** und **Getrennt** bleiben sichtbar, solange der Zustand anhält. Der PC zeigt pro Stick Signalstufen, RSSI in dBm, Verbindungsstatus, RTT und Akku. **A** öffnet und schließt die Diagnoseansicht am Stick.
- **RTT** ist die UDP-Rundlaufzeit zwischen Stick und PC. Der Stick sendet alle zwei Sekunden einen kurzen Ping und meldet den Wert mit der vorhandenen Statusmeldung zurück. Der Wert enthält die Verarbeitungszeit und ist keine Messung der Zeit vom Umschalten am Mixer bis zur Displayanzeige.
- Der Stick meldet **Delayed** ab 750 ms ohne neuen Zustand oder ab 250 ms RTT. Nach etwa 1,5 s ohne neuen Zustand werden beide Ebenen grau. Der PC kann nur aus empfangener Telemetrie schließen und zeigt bei etwa 3,5 s ohne Statusmeldung **Getrennt**.
- Der Tab **Diagnose** unterscheidet WLAN-Ereignisse des Sticks, fehlende PC-Zustände, Pausen im PC-Sendezyklus und Mixerfehler. Die letzten 1.000 Netzwerkereignisse werden lokal in `%LOCALAPPDATA%\TallyPager\Pilot\diagnostics.json` abgelegt und beim nächsten Start wieder eingelesen. Die Datei und der JSON-Export enthalten keine Chat- oder Next-Texte. Die Liste abgeschlossener Chat-Anweisungen gehört zur laufenden Sitzung. Bei vMix auf demselben PC zunächst `127.0.0.1` als Host verwenden. Die Anzeige unterscheidet TCP auf Port **8099**, die Antwort auf `SUBSCRIBE TALLY`, TALLY/XML und eine fehlende Eingangszuteilung.

## Build und Prüfung

Entwicklung erfordert das .NET-10-SDK und PlatformIO. `desktop/build-release.ps1` erstellt die EXE und das separate Firmware-ZIP mit SHA-256-Prüfsummen. Die EXE enthält das Espressif-Flashwerkzeug. Drittanbieterhinweise stehen im Release-Ordner.

`dotnet run --project tests/ProtocolSmoke` prüft UDP-Pairing, Funkbasis-Routing, WLAN-Suche und verschlüsselte Einstellungen, Chat-Quittierungen bei Sitzungswechsel, Profile und Wiederherstellung, Companion HTTP, Simulation, vMix-TCP und Tally-Arbiter-Snapshots. Mit dem Pfad zum Firmware-ZIP als zusätzlichem Argument prüft es auch die Paketstruktur und Prüfsummen. Der [Plan für 0.5](docs/Plan-0.5.md) beschreibt die Feldabnahme und weiteren Integrationen.
