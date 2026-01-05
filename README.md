# Interaktives Bewässerungssystem

Eine C# Desktop-Anwendung zur Überwachung und Pflege von Pflanzen mit einem ESP32 (Microcontroller)- entwickelt von drei Ingenieurinformatikern der HTW Berlin, die in ihrem 3. Semester (_WiSe 2024/25_) an diesem Programmierprojekt gearbeitet haben.

Zunächst eine kurze Zusammenfassung, worum es eigentlich geht:
- **Thema:** Bewässerungssystem
- **Ziel:** Eine C# Desktop-Anwendung zur Überwachung und Pflege von Pflanzen
- **Dauer:** ~3 Monate (_Halbsemester_)
- **Team:**
  - Tom Aschkowski (_HTTP-Server Development_ (REST-API), ESP32 Programmierung)
  - Tobias Leismann (_Hardware Build_)
  - Robert Koch (_Desktop App Development_)

## Outline
- [Start Guide](#start-guide)
  - [Hardware](#hardware)
  - [Software](#software)
- [Architekturen](#architektur)
  - [Repository](#repository)
  - [Design Patterns](#design-patterns)
    - [Layered Architecture](#layered-architecture)
    - [Model-View-Controller](#model-view-controller)
    - [Client-Server Architecture](#client-server-architecture)

## Start Guide

Hier sind paar wesentliche Schritte, die man am Anfang durchgehen sollte, um das Projekt richtig einzustellen.

### Hardware

Stell zunächst sicher, dass folgende Komponenten vorliegen:

- ESP micro Controller mit WLAN
- 5V Pumpen
- 5V Relaisboard
- Feuchtigkeitssensor
- Jumper Kabel
- Lichtabhängiger Widerstand (optional für Lichteinstellung)
- Beleuchtung
- Wasserstandssensor (optional)

und baue dein Stand wie folgt auf:

1. ESP mit PC verbinden
2. `ESP32.cpp` Datei mit dem Controller-Code aus GitLab ziehen
3. Den Code über die _Arduino IDE_ auf ESP32 spielen
4. WLAN-Netzwerkname und -Passwort eintragen (_im Abschnitt "WiFi credentials"_)
5. Programm ausführen
6. IP Adresse aus dem Terminal merken
7. Relaisboard mit jeweils einem Pol der Pumpen verbinden
8. Pumpen und Relais an Stromquelle anschliessen
9. Sensoren an digitale Pins des ESP schliessen

Schließlich musst du eine Liste von Pins mit daran angeschlossenen Pumpen/Sensoren vor Augen haben, die im nächsten Schritt (_mit der IP Adresse_) gebraucht werden.

### Software

Nachdem das notwendige Hardware installiert ist, öffne die Desktop App _Planties: IBS_
und folge die Hinweise auf dem (_Start-_)Hauptbildschirm:

1. Geb die IP-Adresse vom ESP32 über "_Settings_" Taste ein. _Optional: aktiviere die Option Auto-Care, um Pflanzen automatisch bewässern zu lassen_.
2. Trage Anlagen wie Pumpen, Lampen etc. mit dazugehörigen Sensoren ein (_beachte die Portnummern_).
3. Trage deine Pflanzen ein, indem jeder davon mind. einen zu überwachenden Attribut zugewiesen wird. Neue Pflanzen werden automatisch an ESP32 übergeben.
4. Am Ende sollten alle definierte Pflanzen dem ESP32 übergeben werden. Drücke die Taste "_Änderungen Hochladen_" (_kreisförmige Pfeilchen_), um den aktuellsten Stand von deinem Gewächshaus zu ermitteln.

Das war's! Die Pflanzen können nun automatisch bewässert werden.

## Architektur

Als nächstes wird die Struktur vom Repository erklärt, sowie im Code umgesetzten/verwendeten Techniken und Patterns.

### Repository

Unser Repository enthält drei .NET-Projekten:
1. Team Nilpferd - IBS (_das Hauptprojekt_)
2. Desktop-App (_das Projekt für die Desktop Anwendung_)
3. Items (_eine Klassenbibliothek zur Darstellung von zu verwaltenden Objekten_)

die jeweils in eigenen Ordnern liegen. Außer diesen, sind weitere Ordner und Dateien zu finden:
```
 .
[/] .gitlab (Templates für GitLab Issues/MRs)
[/] Desktop-App
[/] Docu (Tech. Dokumentation)
[/] Items
[/] Team Nilpferd - IBS
[+] ESP32Code.cpp (der entwickelte Code vom ESP32)
```
Der ESP32 Code wurde ursprünglich als eigenes Projekt vorgesehen, ist aber im Laufe der Zeit aus technischen Gründen (_Programmierung von Mikrocontrollern_) zu einer `.cpp` Datei abgeleitet worden.

### Design Patterns

Das IBS besteht grundsätzlich aus zwei Subsystemen, für jedes von denen ein Architektur Muster vorgesehen wurde. Diese werden demnächst betrachtet.

#### Layered Architecture

Wie im Pflichtenheft geplant, wurde die **Desktop-App** durch eine Schichtenarchitektur umgesetzt. Dies kann man anhand des Repository leicht erkennen:
```
[>]      Dateiname und Pfad   [</>]          Kurze Beschreibung der Funktion          [<]
 ./Desktop-App
[/] GUI------------------------[>] Benutzeroberfläche
 | [/] AttributeControls        - Zusatzmodule (Erstellung/Modifikation von Objekten) 
 | [/] ItemViewControls         - Zusatzmodule (Vorschau/Interaktion mit Objekten)
 | [/] SettingControls          - Zusatzmodule (Einstellung von Verbindung)
 | [+] MainScreen.cs            - Hauptfenster
 | [+] NewItemScreen.cs         - Erstellen von Objekten
 | [+] PropertiesItemScreen.cs  - Modifikation/Entfernung von Objekten
 | [+] SettingsScreen.cs        - Einstellung von Verbindung
 | [+] SkinsItemScreen.cs       - Einstellung von Objektdarstellung (Custom Assets)
[/] Logic----------------------[>] Logik- und Serverschicht
 | [/] Creators                 - Fabriken zur Objekterstellung (Factory Method)
 | [+] Connector.cs             - HTTP-Client
 | [+] ItemManager.cs           - Klasse zur Objektverwaltung (Erstellen/Modifizieren)
 | [+] ListManager.cs           - Klasse zur Listenverwaltung (Interface GUI<->Storage)
[/] Resources------------------[-] Standarte graphische Assets
[/] Storage--------------------[>] Datenschicht
 | [/] Serializers              - Fabriken zur (De-)Serialisierung (Factory Method)
 | [+] WareHouse.cs             - Klasse zum Laden und Speichern von Objekten
```
Notiz: unter _einem Objekt_ wird eine Instanz einer Pflanze/Pumpe oder eines Sensors gemeint.

#### Model-View-Controller

Der ESP32 Code ist ganz anders als in Desktop-App aufgebaut.
Dem Controller wurde zunächst der Model-View-Controller Muster zugewiesen, jedoch sind während der Entwicklung erhebliche (_auch erleichternde_) Änderungen vorgenommen.
Da eine am Anfang zur Implementierung angenommene Datenbank recht überflüssig war, hat man sie mit einem 2D-Array (`std::vector<std::vector<int>>` _in C++_) ersetzt, in dem eingetragene Pflanze gespeichert werden.
Der ESP32 soll somit keine Datenbank bearbeiten, sondern nur jeweilige Arrays und Sensordaten ablesen und bedingt entsprechende Pumpen betreiben.
Die einzige Datenverwaltung in diesem Subsystem erfolgt über von der Desktop-App eingehende HTTP-Befehle.
Hier zur Veranschaulichung die umgesetzte Struktur vom ESP32 Code mit einer Verteilung nach Komponenten:
```
------------------------------------
|            GreenHouse            |
|    Definition der Datenstruktur  |
|   std::vector<std::vector <int>> |
------------------------------------
|             Botanist             |
|  Methoden zur HTTP-Kommunikation |
void setup(){
   server.on() x 12
   // Bearbeitung des GreenHouse
   // Steuerung der Auto-Pflege
}
------------------------------------
|             Gardener             |
|    Methoden zur Pflanzenpflege   |
void loop(){
   // Autopflege
}
// + digitalWrite(Pin, LOW/HIGH);
------------------------------------
```

#### Client-Server Architecture

Wie bereits mehrmals erwähnt, kommunizieren beide Subsysteme mittels HTTP-Befehle.
Diese Verbindungsart hat sich für benötigte kurzfristige und kleine Anfragen am besten geeignet.
Die Rolle eines Clients wird vom Desktop-App übernommen (`Connector.cs`), während ESP32 als Server gekennzeichnet wird (Botanist / `server.on()` Methoden).
