namespace TallyPager;

internal static class FirmwareChangelog
{
    public static string For(FirmwareChoice choice) => (choice.Target, choice.Version.ToString()) switch
    {
        (FirmwareTarget.Pager, "0.3.0" or "0.4.0") =>
            "Frühe WLAN-Pager-Firmware mit zwei Tally-Ebenen, Chat/Next und Verbindungsanzeige. Einrichtung per USB.",
        (FirmwareTarget.Pager, "0.5.0") =>
            "Chat-Quittierung am Stick und zusätzliche Verbindungsdiagnose.",
        (FirmwareTarget.Pager, "0.6.0" or "0.6.1" or "0.6.2" or "0.6.3") =>
            "Versionsreihe 0.6: ESP-NOW, ESP-NOW LR und BLE ergänzen WLAN + UDP. Gepaarte Pager können über WLAN gefunden und eingerichtet werden.",
        (FirmwareTarget.Pager, "0.7.0") =>
            "Gespeicherte Stick-Einstellungen per USB auslesen. Uhrzeit, mehrere Geräteprofile und Pager-Vorschau auf der Funkbasis ergänzt.",
        (FirmwareTarget.Pager, "0.8.0") =>
            "Geräteprofile und Funkmodi lassen sich über Funk wechseln. Der Stick versucht das Zielprofil und kehrt bei ausbleibender Verbindung zum bisherigen Profil zurück.",
        (FirmwareTarget.Pager, "0.9.0") =>
            "Großer Tally-Text für Gefilmte, Beamer-Indikator und Namen der Live-Eingänge. Die Anzeige kennzeichnet simulierte Tally-Signale.",
        (FirmwareTarget.Pager, "0.10.0") =>
            "Detailliertere Pager-Vorschau auf der M5-Funkbasis mit Tally, Verbindungsstatus und Text.",
        (FirmwareTarget.Pager, "0.10.1") =>
            "Deutlicherer Beamer-Hinweis und überarbeitete Anordnung der Tally-Texte. Eigene Tally-Texte lassen sich per App ausblenden.",
        (FirmwareTarget.Pager, "0.10.2") =>
            "Helligkeit pro Pager fernsteuern. Bei ruhigem SAFE oder länger unverändertem Tally dimmen. Unveränderte Anzeige seltener neu zeichnen.",
        (FirmwareTarget.Pager, "0.11.0") =>
            "Normale Pager-Firmware. Das separat veröffentlichte Tally-WLAN-Paket bildet die USB-Variante für eine dedizierte M5-Funkbasis.",
        (FirmwareTarget.Pager, "0.12.0" or "0.13.0" or "0.14.0" or "0.15.0" or "0.16.0") =>
            "Reguläre Pager-Firmware mit WLAN + UDP sowie M5-Funkbasis für ESP-NOW, ESP-NOW LR und BLE. Seit 0.11.0 wurde für diese Firmware-Art nur die Versionsnummer aktualisiert.",
        (FirmwareTarget.Pager, "0.17.0") =>
            "Größerer Chat mit automatischem Seitenwechsel. Gelbes Aufmerksamkeitssignal mit optionaler Bestätigung über die große Taste A.",
        (FirmwareTarget.Pager or FirmwareTarget.Esp8266, "0.17.1") =>
            "Die Windows-App ergänzt Akkuwarnungen anhand der vorhandenen Telemetrie.",
        (FirmwareTarget.Esp8266, "0.10.0") =>
            "Erste Firmware für die bildschirmlose ESP8266MOD-USB-Funkbasis mit 4 MB Flash. Unterstützt ESP-NOW.",
        (FirmwareTarget.Esp8266, "0.10.2" or "0.11.0") =>
            "ESP-NOW-USB-Funkbasis. Die ESP8266-Firmware erhält in dieser Version keine Funktionsänderung.",
        (FirmwareTarget.Esp8266, "0.12.0") =>
            "Tally-WLAN und der Kombimodus für ESP-NOW und WLAN-Pager ergänzt. Beide Funkwege verwenden im Kombimodus denselben Kanal.",
        (FirmwareTarget.Esp8266, "0.13.0") =>
            "Funktionen der ESP8266-Firmware entsprechen 0.12.0. Die Windows-App ergänzt die Auswahl und den Downgrade von Firmware-Versionen.",
        (FirmwareTarget.Esp8266, "0.14.0") =>
            "WLAN-Schutz für den Hotspot einstellbar: automatisch erzeugtes WPA2-Passwort, eigenes WPA2-Passwort oder offenes WLAN.",
        (FirmwareTarget.Esp8266, "0.15.0") =>
            "Funkmodus ESP-NOW + WLAN + Mumble ergänzt. Leitet TCP und UDP für bis zu zwei Mumble-Geräte an den PC weiter. Letzte Version mit Tally-Hotspot und Mumble.",
        (FirmwareTarget.Esp8266, "0.16.0") =>
            "Reguläre ESP-NOW-Funkbasis. Tally-WLAN und Mumble sind in 0.15.0 verfügbar. Beim Wechsel aus einem Kombimodus die Basisadresse der ESP-NOW-Pager prüfen.",
        (FirmwareTarget.Esp8266, "0.17.0") =>
            "Reguläre ESP-NOW-Funkbasis. Die neue Chat-Anzeige und das Aufmerksamkeitssignal laufen auf der M5Stick-Pager-Firmware.",
        (FirmwareTarget.Hotspot, "0.11.0") =>
            "Erstes separates Paket für den M5Stick als Tally-WLAN. Leitet Tally-Daten zwischen WLAN-Pagern und der Windows-App per USB weiter.",
        (FirmwareTarget.Hotspot, "0.12.0") =>
            "Gemeinsame Implementierung der Tally-WLAN-Weiterleitung für M5Stick und ESP8266. Beim M5Stick bleibt dies eine dedizierte WLAN-Firmware.",
        (FirmwareTarget.Hotspot, "0.13.0" or "0.14.0" or "0.15.0") =>
            "Dedizierter Tally-WLAN-Altmodus. Seit 0.12.0 wurde für diese Firmware-Art nur die Versionsnummer aktualisiert. WPA2-Passwort und Mumble der ESP8266-Versionen gelten hier nicht.",
        _ => string.IsNullOrWhiteSpace(choice.Release?.Body)
            ? "Für dieses Firmwarepaket sind keine Versionshinweise hinterlegt."
            : "GitHub-Hinweise zur gesamten Version\r\n\r\n" + choice.Release!.Body!.Trim()
    };
}
