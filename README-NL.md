![Nova Lite - Your headset. Your mix.](docs/banner.png)
# Nova Lite

![Release](https://img.shields.io/github/v/release/Najinatorr/NovaLite)
![Downloads](https://img.shields.io/github/downloads/Najinatorr/NovaLite/total)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![License](https://img.shields.io/github/license/Najinatorr/NovaLite)
![Stars](https://img.shields.io/github/stars/Najinatorr/NovaLite)
![Languages](https://img.shields.io/badge/Languages-English%20%7C%20Dutch-purple)

[![Download](https://img.shields.io/badge/Download_Nova_Lite-Windows-00A98F?style=for-the-badge)](https://github.com/Najinatorr/NovaLite/releases/download/v1.1.0/NovaLite-1.1.0-Setup.zip)
[![Release Notes](https://img.shields.io/badge/Release_Notes-1.1.0-5865F2?style=for-the-badge)](https://github.com/Najinatorr/NovaLite/releases/tag/v1.1.0)

[English](README.md) · **Nederlands** · [Probleem melden](https://github.com/Najinatorr/NovaLite/issues/new/choose)

Met Nova Lite bedien je de **SteelSeries Arctis Nova Pro Wireless** op je Windows-pc. Bekijk tijdens het gamen beide accu’s in de Mini-HUD, zet Discord zachter zonder het spelvolume te veranderen of gebruik je telefoon als tweede scherm.

**Openbare testversie · Windows · .NET Framework 4.8**  
Getest met één USB-basisstation met hardwarecode `1038:12E0`. Controleer vóór installatie de [compatibiliteit](#compatibiliteit). De installer is niet digitaal ondertekend.

![Dashboard met beide accu’s, de equalizer en het volume per app](docs/dashboard.png)

[Functies](#functies) · [Schermvoorbeelden](#schermvoorbeelden) · [Installatie](#installatie) · [Telefoonbediening](#telefoonbediening) · [Sneltoetsen](#sneltoetsen) · [Prestaties](#prestaties) · [Veelgestelde vragen](#veelgestelde-vragen) · [Plannen](#plannen) · [Bijdragen](#bijdragen)

## Functies

| Wat wil je doen? | Waar vind je het? |
| --- | --- |
| Zien of de reserveaccu klaar is | Het hoofdscherm toont beide accu’s. **Studio → Activiteit** houdt het verbruik en de Bluetooth-afspeeltijd bij. |
| Het geluid aanpassen | Onder **2,4 GHz** stel je onder meer ruisonderdrukking, transparantie, eigen stem, microfoonvolume, microfoonled en de equalizer in. |
| Eén app zachter zetten | Verschuif het volume in de mixer of klik op het pictogram om de app te dempen. |
| Je teamgenoten beter horen | Met **Studio → ChatMix** regel je de balans tussen game en chat. |
| Muziek van je telefoon beluisteren | Met **Bluetooth → Telefoonmix** verlaag je het pc-geluid terwijl Discord gelijk blijft. Probeer eerst 50% voordat je automatisch schakelen aanzet. |
| Je microfoon controleren | **Studio → Microfoontest** toont een live meter. Neem 5 of 10 seconden op. De opname vervalt zodra je de pagina verlaat. |
| Met Windows starten | Kies onder **Studio → Opstarten** een weergave en vertraging. Schakel daarna starten met Windows in. |
| Het basisstation aanpassen | Stel de uitschakeltimer in of probeer de experimentele OLED-instellingen. Controleer het resultaat op het scherm van het basisstation. |

## Schermvoorbeelden

| Compacte mixer | Mini-HUD instellen in Studio |
| :---: | :---: |
| ![HUD met appvolumes en ChatMix](docs/hud.png) | ![Schaal, dekking, indeling en kleur van de Mini-HUD](docs/studio.png) |

![Horizontale Mini-HUD met accu, microfoon, Bluetooth en volume](docs/mini-hud.png)

De schermvoorbeelden gebruiken gesimuleerde waarden.

## Compatibiliteit

| Configuratie | Ondersteuning in 1.1.0 |
| --- | --- |
| Arctis Nova Pro Wireless, USB `1038:12E0`, interface `04`, collectie `01` | Getest op één opstelling. |
| Andere hardwarecodes, revisies of firmware | Nog niet bevestigd. Nova Lite slaat onbekende bedieningsinterfaces over. |
| Meerdere passende basisstations | USB-bediening stopt totdat er één aangesloten is. |
| Alleen Bluetooth | Voor de headsetinstellingen moet het basisstation via USB met de pc verbonden zijn. |

Controleer je model via **Studio → Verbinding → Apparaatcontrole en testrapport**. [Meld je hardware](https://github.com/Najinatorr/NovaLite/issues/new?template=compatibility.yml) als je een andere uitvoering hebt. Ook een werkende combinatie is waardevolle informatie.

## Installatie

1. Sluit één basisstation via USB aan en selecteer de juiste ingang. Sluit een eerdere versie van Nova Lite volledig af via het systeemvak.
2. [Download NovaLite-1.1.0-Setup.zip](https://github.com/Najinatorr/NovaLite/releases/download/v1.1.0/NovaLite-1.1.0-Setup.zip). De bestanden onder **Source code** zijn voor ontwikkelaars.
3. Pak de ZIP uit. Controleer de herkomst en lees **Leesmij.txt**. Open **NovaLite-1.1.0.msi** om de app voor je eigen Windows-account te installeren.
4. Open **Nova Lite** via Start. Klik op de animatie om die over te slaan.

<details>
<summary>Download controleren met PowerShell</summary>

Open PowerShell in de map met het ZIP-bestand en voer dit uit.

~~~powershell
Get-FileHash .\NovaLite-1.1.0-Setup.zip -Algorithm SHA256
~~~

De SHA-256 van het **ZIP-bestand** is `98059e4c41925a15e39872acad4b07b8df1be46fb4c6e9e2b515bdab1c62c818`. In **SHA256.txt** staat de aparte waarde voor het uitgepakte MSI-bestand. Stop als de waarden afwijken.

</details>

### Eerste gebruik

Kies **Opties → Taal → NL** of klik in Studio op **Nederlands**. De keuze blijft bewaard. Selecteer de Nova als afspeelapparaat in Windows, speel zachtjes muziek af en test één volumeschuif. Noteer de oorspronkelijke headsetinstellingen voordat je ze wijzigt. Wijzigingen kunnen direct ingaan.

<details>
<summary>Bekijk de taalkeuze</summary>

![Taalknoppen in het optiemenu](docs/language.png)

</details>

## Telefoonbediening

Je telefoon bedient de pc via je thuisnetwerk. Bluetooth zorgt apart voor het geluid van je telefoon naar je headset. Je kunt beide functies los van elkaar gebruiken.

1. Verbind de telefoon en pc met hetzelfde vertrouwde privénetwerk. Kies in **Studio → Telefoon** het lokale adres van je pc.
2. Klik op **Bediening starten** en scan de QR-code. Vergelijk de vingerafdruk van het certificaat met Studio voordat je koppelt. Stop als de gegevens afwijken of als je ze niet kunt controleren.
3. Maak verbinding en kies **Mixer**, **Headset** of **EQ**. Kies **Volg pc**, **NL** of **EN**. Laat alleen een eigen telefoon onthouden.
4. Open op de iPhone in Safari **Delen → Zet op beginscherm**. De webapp kan nog een keer om de toegangscode vragen.

Er is geen vaste tijdslimiet. Houd de pc aan en laat Nova Lite draaien. Als het pc-adres verandert, moet je mogelijk het certificaat, de koppeling en de snelkoppeling vernieuwen. Lees vóór installatie van een profiel de [iPhone-handleiding](Leesmij.txt). Het basiscertificaat en het servercertificaat hebben elk een eigen vingerafdruk.

### Privacy en toegang

Bij een nieuwe installatie zonder bestaand profiel staat de telefoonbediening uit. Na inschakeling gebruikt Nova Lite HTTPS op het gekozen privéadres en poort `8443`. Stel deze poort nooit open naar internet. Deel geen QR-codes, toegangscodes of privébestanden.

Bij afsluiten van Nova Lite blijft de koppeling bewaard. Kies **Studio → Telefoon → Bediening stoppen en toegang intrekken** om alle telefoons af te melden. Lees het [beveiligingsbeleid](SECURITY.md) voordat je diagnosegegevens deelt.

## Sneltoetsen

| Actie | Resultaat |
| --- | --- |
| Ctrl + Alt + M, indien ingeschakeld in Opties | Demp de Windows-microfoon of zet hem weer aan. De fysieke knop op de headset werkt onafhankelijk. |
| F8 ingedrukt houden, indien ingeschakeld in ChatMix | Verlaag pc-apps tijdelijk naar 20%. Laat los om volumes te herstellen die je tussendoor niet zelf hebt gewijzigd. Andere apps kunnen F8 ook ontvangen. |
| Eén klik / dubbelklik op de Mini-HUD | Open de HUD / ga terug naar het hoofdscherm. |
| Rechtsklik op de Mini-HUD | Open de snelkeuzes. |
| Enter / Esc in de kleurkiezer | Pas de kleur toe / annuleer de wijziging. |

Kies in **Studio → Mini-HUD** maximaal vier velden in de gewenste volgorde, bijvoorbeeld `Accu,Reserve,Mic,Volume`. Ook BT en Tijd zijn beschikbaar. Stel de schaal, dekking, richting, accentkleur en het uitklappen bij aanwijzen in. Open de Mini-HUD opnieuw om de wijzigingen te zien.

## Prestaties

Bij één meting op de oorspronkelijke test-pc met **Studio → Prestaties** open gebruikte Nova Lite gemiddeld **0,139% van de totale CPU-capaciteit** en **73,6 MiB fysiek geheugen**. Deze meting komt uit versie 1.0.1. Het verbruik van 1.1.0 kan verschillen.

Start op je eigen pc een nieuwe meting en laat de pagina zichtbaar. De app meet elke seconde. Vergelijk metingen met dezelfde duur en dezelfde actieve audio-apps.

## Veelgestelde vragen

<details>
<summary>Waarom staat Bluetooth op Onbekend terwijl de muziek speelt?</summary>

Na een USB-onderbreking kan het basisstation een oude status herhalen. Pauzeer en hervat de muziek op je telefoon voor een nieuwe meting. Nova Lite kan de firmware niet dwingen de status te verversen.

</details>

<details>
<summary>Waarom ontbreken mijn headset of apps in de mixer?</summary>

Controleer de USB-ingang en het apparaatrapport. Speel voor de mixer geluid af via de Nova en vernieuw de lijst. Hernoemde of moeilijk te onderscheiden Windows-audioapparaten kunnen de herkenning verstoren.

</details>

<details>
<summary>Waarom staat er nog steeds ‘Nog aan het leren’?</summary>

Nova Lite leert van volledige accudalingen van 12,5%. Opladen, een accuwissel of een verbroken verbinding kan een meting onderbreken. De eerste schatting is indicatief.

</details>

<details>
<summary>Kan ik SteelSeries GG tegelijk gebruiken?</summary>

Beide apps kunnen tegelijkertijd draaien. Verandert een instelling onverwacht, sluit dan tijdelijk de andere app en test één wijziging. Probeer ChatMix, Telefoonmix en F8 apart om de oorzaak van volumewijzigingen te vinden.

</details>

<details>
<summary>Hoe werk ik Nova Lite bij of verwijder ik het?</summary>

Updates installeer je handmatig. Sluit Nova Lite af via het systeemvak en installeer de [nieuwste versie](https://github.com/Najinatorr/NovaLite/releases/latest). Wil je de app verwijderen? Trek eerst de telefoontoegang in en verwijder een eventueel Nova-profiel van je telefoon. Verwijder daarna Nova Lite via Geïnstalleerde apps in Windows. De instellingen blijven in `%LOCALAPPDATA%\NovaLite` staan.

</details>

## Plannen

Voor deze ideeën zijn nog geen releasedatums vastgelegd.

- [x] Nederlandse en Engelse interface, Mini-HUD en lokale telefoonbediening
- [ ] Extra basisstations en firmwareversies testen met vrijwilligers
- [ ] Eerste gebruik en Bluetooth-herstel verbeteren
- [ ] Optionele controle op nieuwe GitHub-releases toevoegen
- [ ] Telefoontoegang en sessiebeheer verder controleren

## Bijdragen

[Bug melden](https://github.com/Najinatorr/NovaLite/issues/new?template=bug_report.md) · [Functie voorstellen](https://github.com/Najinatorr/NovaLite/issues/new?template=feature_request.md) · [Testlijst openen](docs/TESTING.md)

Meldingen in het Nederlands en Engels zijn welkom. Vermeld de appversie, Windows-versie, het model, de stappen en het verwachte resultaat. Verwijder persoonsgegevens en volledige apparaatpaden. Volg voor gevoelige bevindingen [SECURITY.md](SECURITY.md).

### Zelf bouwen

Gebruik een apart Windows-testaccount of een virtuele machine met PowerShell, de .NET Framework-compiler en Python 3.12. Sluit Nova Lite en houd lokale poort 8443 vrij. Voer deze opdrachten uit in de hoofdmap van de repository.

~~~powershell
python -m pip install -r requirements-build.txt
.\Build.ps1
~~~

Het script bouwt de app, test met gesimuleerde USB-antwoorden en controleert het MSI-pakket. Tests op echte hardware blijven nodig. Bekijk de [wijzigingsgeschiedenis](CHANGELOG.md) voor eerdere versies.

## Licentie en bronvermelding

Nova Lite valt onder de [GNU General Public License v3.0](LICENSE). Dit is een onafhankelijk communityproject zonder officiële band met of goedkeuring van SteelSeries. De merknamen geven aan voor welke hardware het programma bedoeld is. [USB-protocolreferentie](https://github.com/TimP4w/HaloDaemon-plugins/blob/main/steelseries_arctis/docs/protocol.md).

Helpt Nova Lite je? Geef het project een ster op GitHub of laat weten welke headset bij jou werkt.
