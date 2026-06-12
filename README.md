# AR-Fernglas am See | OST Campus Visualisierung

Ein interaktiver Augmented-Reality-Prototyp, der im Rahmen der Blockwoche «Digitalisieren Hands-on» an der OST (Ostschweizer Fachhochschule) entwickelt wurde. Das Projekt schliesst die Lücke zwischen der Bevölkerung und der Campusplanung, indem es zukünftige Bauvorhaben und Forschungsaktivitäten direkt am Seeufer virtuell sichtbar macht.

## Projektidee & Vision
Passanten am Seeufer können unser physisches "AR-Fernglas" nutzen, um einen Blick in die Zukunft und hinter die Kulissen des Campus zu werfen. Das Konzept funktioniert als interaktives Fenster zur Welt: Die Smartphone-Kamera erfasst die reale Umgebung, während das Display die digitalen Erweiterungen nahtlos darüberlegt.

* **Visualisierung:** Massstabsgetreue 3D-Modelle geplanter Neubauten (z. B. das IRAP) und Einblicke in bestehende Forschungsbereiche (z. B. das IfS).
* **Interaktion:** Ein direkter, bidirektionaler Austausch, über den Bürger direkt vor Ort Kommentare abgeben, Feedback einreichen oder Fragen zu den Bauprojekten stellen können.

## Systemarchitektur & Tech-Stack

### Software (Mobile App)
* **Engine:** Unity (Game Engine & Editor).
* **Tracking & Lokalisierung:** Geo-AR via GPS-Koordinaten, kombiniert mit einem Visual Positioning System (VPS) auf Basis von Streetview-Daten. Dies ermöglicht ein zentimetergenaues Outdoor-Tracking auch auf grosse Distanzen.
* **Libraries:** ARCore-Unity & Cesium

### Hardware (Shell-Ansatz)
* **Gehäuse:** Ein massgefertigtes, im 3D-Druck hergestelltes Handheld-Gehäuse.
* **Funktionsweise:** Das Gehäuse dient als robuste, wetterfeste Hülle und ergonomischer Griff für das Smartphone. Es nutzt ausschliesslich die Hardware des eingelegten Geräts.

## Repository-Struktur
* `/Assets` – Unity-Projektdateien, Szenen, Skripte und 3D-Modelle.
* `/Packages` – Eingebundene AR- und GPS-Libraries für das Positions-Tracking.
* `/ProjectSettings` – Globale Konfigurationen für den mobilen Build-Prozess.

## Anforderungen & Setup
* **Entwicklungsumgebung:** Unity Editor mit installiertem Android/iOS Build Support.
* **Hardware-Anforderungen:** Ein Smartphone mit integriertem Gyroskop, GPS-Sensor, Kompass und einer soliden Kamera.
* **Entwicklungshinweis:** Aufgrund der Abhängigkeit von globaler Streetview-Coverage und stabilen GPS-Signalen muss das finale Testen der Applikation zwingend ortsabhängig im Freien an den realen Zielkoordinaten durchgeführt werden.
