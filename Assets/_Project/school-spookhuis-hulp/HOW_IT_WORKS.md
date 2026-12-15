# Hoe Kamer vol spoken in elkaar zit (en hoe je iets verandert)

Voor het hele team (ontwerpers en technici). De mappen in §1 zijn op 27 nov opgeruimd en kloppen met het project. Verander je iets aan de structuur, pas dit bestand dan ook aan.

Eerst lezen: `GAME_DESIGN.md` (wat het spel doet) en `PROJECT_PLAN.md` (wanneer). Dit bestand zegt **waar het in het project staat** en **hoe je het aanpast**.

## 1. Mappen in Unity

Alles van ons staat onder één map, zodat het niet door de standaardbestanden van Unity heen loopt.

```
Assets/_Project/
  Scenes/        DDDTestScene (de scene van het prototype)
    Werk/        werkscenes per persoon: modelscene-raji, models-daan, Viktor, Placeholder_Huis (met hun lichtmappen)
    Test/        Pathway_Comparable (alle pathway-lessen in één ruimte) en later T00–T13 (zie TEST_SCENES.md), niet in de releasebuild
  Scripts/
    Core/        GameManager, GameManagerConfig, RoomManager, FearMeter, GameSettings
    Player/      Player, ComfortSettings, Flashlight, HapticsManager, NearbyHaptics (later GhostTrap, Belt)
    Ghosts/      LookAtPlayer (later Ghost, GhostData, HidingSpot)
    Puzzles/     BasicGhostPuzzleKit (basis), PuzzleBoe, PuzzelGiechel, PuzzelFluisteraar, PuzzelLaken, PuzzelRommelaar, PuzzelBewoner
    World/       InteractableTrigger, Grabable, PhysicsOnTouch, RoomDoorInteractable, ReturnToStart, Toggleable, PullRope (testscene); later LightSwitch
    UI/          GameMenu (start- en pauzemenu), EndScreen (met score), CatchFeedback ("Gevangen!" + geluid + trilling), PanelPlacement, ComfortMenu, FpsCounter, ButtonFeedback (later Watch)
    VFX/         Vfx (losse effecten en zuig-effect), DoorVfx, FearMeterPulse, FlickerLight
    Editor/      InteractableEditor (alleen in de editor, komt niet in de build)
  Data/          GameSettings.asset (later een GhostData per spook)
  Prefabs/       Player (de VR-speler), Zaklamp, Spookval_Placeholder
    Props/       meubels uit assetpackspookhuis.fbx, Lightswitch, Speelgoedbeer
    Kamers/      Kamer_Gang, Kamer_Woonkamer, Kamer_Keuken, Kamer_Zolder
    Spoken/      ghost (nu een placeholder-kubus)
    Deuren/      ZwarteDeur (met deurscript), door
    UI/          Menu (start- en pauzemenu), EindScherm, SwitchingRoomGUI, ComfortPanel, InfoPanel
  Art/
    Models/      Huis (assetpackspookhuis.fbx, Lightswitch.fbx), Daan (modelsDaan.fbx), Placeholder (oude GLB's)
    Materials/   Placeholder, Test
    UI/          Placeholder_Beer
    Fonts/       Cinzel (titels) en Nunito (tekst en knoppen), allebei SemiBold, met hun OFL-licentie; TMP-fonts "Cinzel SDF" en "Nunito SDF" (Nunito is de standaard voor nieuwe tekst)
  Audio/         Placeholder: gefluister, gekraak, Gevangen, Zuig, DeurOntgrendeld (later roep per spook, ambient per kamer)
  VFX/           placeholder-effecten per Trello-kaart (VFX_V02_Zuigen, VFX_V03_Gevangen, ...) met hun Materials, Textures en Meshes
  _Oud/          wat we niet meer gebruiken (template-resten, oude testscenes); niet in de build
  school-spookhuis-hulp/   deze documenten
```

Buiten `_Project` staan alleen Unity- en pluginmappen: `Plugins` (DOTween), `QuickOutline`, `Resources`, `Samples` (XRI Starter Assets), `Settings` (URP), `TextMesh Pro`, `XR`, `XRI` en `InputSystem_Actions`. `Resources` blijft in de hoofdmap: `GameManagerConfig` en `DOTweenSettings` worden op naam geladen en moeten in een map `Resources` staan.

Verplaats bestanden altijd **in Unity** (slepen in het Project-venster), nooit in Verkenner. Dan houdt elk bestand zijn GUID en blijven scenes en prefabs ernaar verwijzen.

De VR-speler komt uit de XRI Starter Assets (in `Assets/Samples/XR Interaction Toolkit/3.3.2/`; daar niets aan veranderen). `Prefabs/Player.prefab` is een variant van `XR Origin (XR Rig)` met het vignet en `ComfortSettings` erbij. Wil je de speler aanpassen, doe het dan in die variant, niet in het sample.

## 2. Hoe de onderdelen samenwerken

```mermaid
flowchart LR
  P[Player] --> F[Flashlight]
  P --> T[GhostTrap]
  F -- bundel raakt --> G[Ghost]
  T -- 2 s bundel + val open --> G
  PZ[Puzzle] -- opgelost --> G
  G -- gevangen --> R[Room]
  R -- alle spoken gevangen --> D[Door]
  D -- laadt --> R2[Volgende ruimte]
  G -- dichtbij --> H[HapticsManager]
  G -- dichtbij + wegkijken --> FM[FearMeter]
  FM -- leeg --> GM[GameManager]
  R -- alles gevangen --> GM
```

In woorden: de speler richt de **zaklamp** op een **spook** en houdt de **spookval** open. Is een spook 2 seconden in de bundel, dan gaat het in de val (**Gevangen!**) en telt de **Room** het mee. Zijn alle spoken van de kamer gevangen, dan opent de **Door**. Een spook komt pas tevoorschijn als de **Puzzle** is opgelost. De **FearMeter** loopt los daarvan leeg; is hij leeg, dan verliest de **GameManager** het spel.

## 3. Waar staat wat?

| Onderdeel | Script | Waar zie je het in Unity |
| --- | --- | --- |
| Spelstand, win en verlies | `GameManager` | leeg object in elke scene |
| Alle instelbare getallen | `GameSettings` | `Data/GameSettings.asset` |
| VR-speler (teleport, snap turn, vloeiend lopen, vignet) | `ComfortSettings` op de `Player` | `Prefabs/Player.prefab` |
| Comfort-schakelaars | `ComfortMenu` | prefab `UI/ComfortPanel` |
| Uitlegpaneel van een testscene | (geen script; tekst in de prefab) | prefab `UI/InfoPanel` |
| Moed-meter | `FearMeter` | op de zaklamp-prefab |
| Zaklamp en lichtbundel | `Flashlight` (aan/uit met de trekker; spoken opsporen komt later) | prefab `Zaklamp` |
| Weggegooid voorwerp komt terug | `ReturnToStart` | op elk pakbaar voorwerp |
| Iets aan/uit zetten (radio, lampje, lichten) | `Toggleable` | op het voorwerp; koppel een knop of activation event aan `Toggle` |
| Trillen als iets dichtbij is | `NearbyHaptics` (via `HapticsManager`) | op het spook (nu: het groene spook in de testscene) |
| Spookval en "Gevangen!" | `GhostTrap` | prefab `Spookval` |
| Riem met holsters | `Belt` (met Socket Interactors) | aan de speler, op middelhoogte |
| Spook | `Ghost` + `GhostData` | prefab per spook |
| Verstopplek | `HidingSpot` | op kast, lade, bank, bed |
| Puzzel | `BringPuzzle`, `OpenRemovePuzzle` of `TogglePuzzle` | op de props in de kamer |
| Kamer | `Room` | root van elke kamer-scene |
| Zwarte deur | `Door` | prefab `ZwarteDeur` |
| Trillingen | `HapticsManager` | op de `Player`-prefab |
| Menu's, horloge, gedachtebel | scripts in `UI/` | world-space panelen |

Wie wat oppakt, staat op Trello.

## 4. Zo verander je iets

### Een getal aanpassen (meter, vangtijd, bundelhoek, vluchtsnelheid, hint)
Open `Data/GameSettings.asset` en pas het getal aan. Geen code nodig. Alle scripts lezen hun waarde hier; staat een getal ergens anders hard in de code, dan is dat een fout: zet het op Trello.

### Een spook toevoegen of veranderen
1. Maak een **GhostData** aan (Create → Spookhuis → Ghost Data): naam, prefab, roep (audio), plaatje voor de gedachtebel, puzzel en kamer.
2. Maak of kopieer een spook-prefab (basis `Ghost` + model) en koppel het aan de GhostData.
3. Zet het spook in de kamer en kies de `HidingSpot` waar het zich verstopt.
4. Voeg het spook toe aan de lijst in `Room`, zodat de deur het meetelt.
Een bestaand spook aanpassen (uiterlijk, roep, puzzel) doe je alleen in zijn GhostData en prefab.

### Een puzzel maken of veranderen
**Zo zit het nu (15 dec):** elk spook heeft een eigen prefab in `Prefabs/Spoken` met zijn puzzelscript erop. Welke prefab bij welk spook hoort, staat in `Resources/GameManagerConfig` (Ghost Info).

| Spook | Script | Voorwerpen (`Prefabs/Props`) |
| --- | --- | --- |
| Laken | `PuzzelLaken` | `Laken`: pak het en trek het `sheetPullDistance` meter weg (`GameSettings`, kopje Puzzels) |
| Rommelaar | `PuzzelRommelaar` | `Vaas` (in een kastje of krat) en `VaasPlek` (kleedje met een socket die alleen de vaas aanneemt) |
| De Bewoner | `PuzzelBewoner` | `Familiefoto` (in een kastje of krat, geef hem aan het spook) en `Kaars` (aanklikken) |

Een puzzel kiest zijn plekken met `RoomManager.SpawnInStorage` (lade, kastje, krat) en `RoomManager.TakeHighestSpot` (spookplek op een meubel). Een kamer heeft dus genoeg plekken nodig: 2 per spook en 1 opbergplek per voorwerp.

Kies het type: **brengen** (voorwerp naar de geefzone), **openen of weghalen** (lade, laken) of **aan- of uitzetten** (licht, radio). Zet het juiste script op het prop, koppel het aan het spook en kies het plaatje voor de gedachtebel. Houd de regels aan: maximaal twee stappen, alles in dezelfde kamer, geen tekst, kan niet mislukken.

### Een verstopplek toevoegen
Zet `HidingSpot` op een object (kast, lade, onder het bed) en sleep het in de lijst van het spook. Zorg dat de plek in de zichtlijn van de speler blijft.

### Een kamer of deur toevoegen
Maak een nieuwe scene met een `Room`, koppel zijn spoken en zet een `Door` naar de gang. De `Door` is op slot tot `Room` meldt dat alle spoken gevangen zijn. Zet de scene in de Build Settings, anders laadt de deur hem niet.

### UI veranderen
Panelen zijn world-space en staan als prefab in `Prefabs/UI`. Tekst en plaatjes pas je in de prefab aan. De kleuren komen uit `Art/Palette` (donker, rustig, weinig tekst). Zet nooit een scherm vast aan het hoofd van de speler.

### Geluid, VFX en kleuren
- **Geluid:** de roep van een spook staat in zijn GhostData; ambient hoort bij de kamer. Houd alles onder het volumeplafond.
  De vaste geluiden (vangen, zuigen, deur van slot, deur open) staan in `Resources/GameManagerConfig`. Vervang daar een placeholder door het echte geluid, dan klopt het overal tegelijk.
- **Spoken per kamer:** `ghostCount` op de `RoomManager` van de kamer (nu 2). Moet een kamer wachten op andere kamers, sleep die kamers in `unlockAfter` (de zolder wacht op woonkamer en keuken).
- **Lettertypes:** titels in Cinzel SDF, de rest in Nunito SDF (`Art/Fonts`). Mist er een teken, dan valt TMP terug op LiberationSans.
- **VFX:** alles in `VFX/` is nu een placeholder. Een effect mooier maken: open de prefab in `VFX/Prefabs` en pas het Particle System aan.
  - Zuigen, Gevangen!, spookwolk, deur en lamp-aan staan in `Resources/GameManagerConfig` (kopje VFX) en werken in elke scene.
  - De bundel en het stof zitten in `Prefabs/Zaklamp`. Het pikzwarte deurblad (`M_PikZwart`) zit in `Prefabs/Deuren/ZwarteDeur`.
  - Mist, zolderstof, spinnenwebben (object `VFX` per kamer), `FlickerLight` op de lampen en `FearMeterPulse` staan alleen in `MVP scene`.
  - Snelheden, kleuren en sterktes staan in `Data/GameSettings` (kopje VFX).
- **Kleuren:** palet per kamer staat in `Art/Palette`.

## 5. Waar het pathway bij hoort

| Wil je ... | Dan helpt les ... van het Unity VR-pathway |
| --- | --- |
| pakken, gooien en holsters | 1.3 Grabbable GameObjects en 1.4 Sockets |
| bewegen (teleport, snap turn) | 1.2 VR Locomotion |
| comfort-instellingen | 3.1 Comfort and Accessibility (fade en instellingenpaneel). Het vignet zit niet in de lessen: gebruik de Tunneling Vignette uit de XRI Starter Assets |
| zaklamp aan/uit en haptiek | 2.1 Audio and Haptics en 2.2 Activation events (de zaklamp zelf staat in de extensies van 2.2) |
| op afstand pakken en klikken (zwarte deur, menu's) | 2.3 Near-Far and Ray Interactors (kastdeuren staan in een extensie; lades voegen we zelf toe) |
| menu's | 2.4 User Interface (het horloge aan de pols zit niet in de les; dat voegen we zelf toe) |
| prestaties en licht | 3.2 Optimization en 3.3 Lighting |
| de game op de Quest zetten | 1.1 VR Project Setup (Build and Run) en 3.4 Building and Sharing (build profiles, versie) |
| een eigen interactable (spookval, deurslot, LightSwitch) | missie 4 (Custom VR Development) |

## 6. Wil je het ontwerp zelf veranderen?

1. Bedenk wat je wilt en waarom, en bespreek het in de groep.
2. Pas eerst `GAME_DESIGN.md` aan, dan pas de code.
3. Zet de taak op Trello (lijst Scripts, Assets, UI of VFX) met een prioriteit: Must, Should of Could.
4. Test op de Quest 3 voordat je zegt dat het klaar is.

Past het niet binnen de planning of binnen de Musts, dan wordt het een Could. Een Could pak je pas op als alle Musts en Shoulds af zijn.
