# Foxville2 – útmutató fejlesztő ügynököknek

## Alapelvek

- Először olvasd el a feladathoz kapcsolódó kódot, scene-eket és prefabokat; a meglévő szerkezethez igazodj. A felhasználó közvetlen kérése elsőbbséget élvez.
- Kis, a feladathoz kötődő változtatásokat végezz. Ne formázd át, nevezd át vagy refaktoráld a projekt más részeit indokolatlanul. Őrizd meg a már meglévő, más által végzett módosításokat.
- A projekt Unity 6000.2.12f1-et használ; ellenőrizd a ProjectSettings/ProjectVersion.txt fájlt és a Packages/manifest.json fájlt, mert a verziók változhatnak. A projekt 2D funkciókat, URP-t, Unity Localizationt, Newtonsoft.Json-t és Unity Test Frameworköt használ.

## Hol találod a kódot és az asseteket?

- Assets/Scripts: játékkód. A gyökérben többek között PetController, GameStateManager és általános vezérlők találhatók.
- Assets/Scripts/Classes: állapot, mentés, konfiguráció, adatosztályok és különféle segédosztályok. A Classes/Configs és a feature-almappák a saját területükhöz tartoznak.
- Assets/Scripts/RoomControllers és UI: szobák és felület; FoxRunner, Hangman, PixelColoring és TicTacToe: minijátékok. Kapcsolódó enumok és interfészek az Enums és Interfaces alatt vannak.
- Assets/Scenes/MainScene.unity a fő scene; a minijátékok scene-jei Assets/Scenes/Minigames alatt találhatók. Vizsgáld meg a tényleges scene-, prefab- és inspector-hivatkozásokat a változtatás előtt.
- Assets/Editor: editor-only eszközök; Assets/Tests/EditMode/TicTacToe: meglévő NUnit EditMode tesztek. Assets/Prefabs, Animations, Characters, ScriptableObjects, Localization és Settings tartalmazzák a megfelelő Unity-asseteket.
- Assets/Plugins, SaintsField, LeanTween, JMO Assets és StandaloneFileBrowser külső vagy importált tartalmat is tartalmaznak. Ne módosítsd ezeket szükségtelenül; először keress projektoldali megoldást.

## C# és Unity konvenciók

- Az érintett fájl és közvetlen környezete stílusát kövesd. A kód vegyesen használ globális és feature-névtereket (például MainGame és TicTacToe), valamint privát mezőknél aláhúzásos és anélküli neveket. Ne vezess be egész projektre kiterjedő átnevezést.
- Az osztályok és nyilvános metódusok jellemzően PascalCase, a helyi változók camelCase nevűek; a kapcsos zárójelek általában új sorban állnak. Unity életciklus-metódusok gyakran explicit private nélkül szerepelnek. Új kódban is a közeli kódhoz igazodj.
- A MonoBehaviour-ek mezői, UnityEventjei, prefab- és scene-hivatkozásai szerializáltak lehetnek. Átnevezés, hozzáférés vagy típus módosítása előtt ellenőrizd a használatot és a migrációt; szükség esetén használj FormerlySerializedAs attribútumot. Ne feltételezd, hogy minden hivatkozás kódból látható.
- Már léteznek singletonok, UnityEventek, coroutine-ok, async kód és feature-specifikus konfigurációk; vizsgáld meg az érintett útvonalat, mielőtt új mintát vagy függőséget vezetnél be. A Unity API-kat a Unity által megkövetelt szálon használd.
- Mentési változtatás előtt vizsgáld meg a SaveController<T>, SaveData, az érintett config és mentési útvonal működését. Őrizd meg a meglévő mentések olvashatóságát, és kezeld tudatosan a hiányzó vagy régi adatokat.
- Minden játékosnak megjelenített szöveget a meglévő Unity Localization rendszerből tölts be. Ez a feliratokra, gombokra, elemnevekre, hibaüzenetekre, súgószövegekre és az akadálymentesítési címkékre is vonatkozik. A dinamikus mondatokhoz lokalizációs sablont használj. Az új kulcsokat a megfelelő string táblába vedd fel, és add meg az értéküket minden támogatott nyelvhez.
- Játék közbeni jelenetváltáskor, beleértve a minijátékok megnyitását és a főjátékba való visszalépést, jelenjen meg a rókás töltőképernyő véletlenszerű rókainformációkkal. Használd a meglévő `AsyncLoader.LoadLevel` folyamatot és az `Assets/Prefabs/ASyncManager.prefab` prefabot. Ellenőrizd, hogy a betöltő elérhető a kiinduló jelenetben, és a töltőképernyő ténylegesen látható a váltás során.

## Hangeffektek

- Új játékelem, minijáték, UI-elem vagy interakció készítésekor adj hozzá illő hangeffektet, ha az segíti a játékos tájékozódását vagy erősíti a hangulatot.
- Először nézd át az `Assets/Resources/Audio` mappát és a `FoxAudio.Cue` listát. Ha nincs megfelelő effekt, generálj újat, vagy keress a játékban jogszerűen felhasználható hangot, és dokumentáld a forrását és a licencét.
- Az effektet a megfelelő eseménynél a `FoxAudio.Play` hívással játszd le. Ismétlődő effekteknél használd a rendszer beépített véletlen hangmagasság-változtatását és lejátszási időkorlátját.

## Assetek és biztonságos módosítás

- Ha a vizuális javításhoz új assetre vagy meglévő asset újragenerálására van szükség, kérj előzetes jóváhagyást a felhasználótól. A már kifejezetten kért assetkészítéshez vagy újrageneráláshoz nem kell újra rákérdezni. Jóváhagyás után az art direction alapján készítsd el és integráld a végleges assetet. Ne pótold az asset javítását futásidőben generált háttérrel vagy más, az eredeti grafika hibáját elfedő megoldással.

- A minijátékok vizuális stílusa alapértelmezés szerint pixel art; ettől csak külön kérésre térj el. A részleteket az art-direction.md tartalmazza.
- Az assetek .meta fájljai és GUID-jai szükségesek a Unity-hivatkozásokhoz. Áthelyezéshez és átnevezéshez lehetőség szerint Unity eszközt használj; ha fájlszinten dolgozol, a megfelelő .meta fájlt is kezeld. Ne generálj új GUID-ot meglévő assethez.
- Ne törölj generált, felhasználói vagy projektfájlokat és ne módosíts package-verziókat a feladat szükséglete nélkül. Library, Temp, obj, Logs, UserSettings és generált .csproj/.sln tartalom nem a játékkód elsődleges forrása.
- Scene- és prefab-szerkesztésnél ellenőrizd a kapcsolódó komponenseket és Inspector értékeket, kerüld a szükségtelen szerializált változásokat. Ne ments felül felhasználói munkát.

## Ellenőrzés

- A feladathoz illő mélységben ellenőrizd a módosítást: Unity-fordítás, Console hibák, releváns EditMode/PlayMode tesztek és szükség esetén célzott kézi vagy vizuális ellenőrzés. A meglévő tesztek NUnitot használnak; új tesztet érdemi viselkedésre írj a megfelelő teszt-assembly szabályai szerint.
- Ha a Pipeline elérhető, célozd a projektet a --project-path paraméterrel: `unity status --project-path "D:\Projects\Foxville2"`, illetve `unity command editor status --project-path "D:\Projects\Foxville2"`. A telepített CLI teljes útvonala szükség esetén `C:\Users\sonic\AppData\Local\Unity\bin\unity.exe`. Más környezetben az elérési út eltérhet. MCP-vel az editor status és console status is lekérdezhető.
- A tesztfuttatás vagy Play Mode megváltoztathat állapotot és mentéseket; indítás előtt mérlegeld a hatást. Ne állítsd, hogy egy teszt sikerült, ha nem futott le. Jelezd a meglévő hibákat, a nem ellenőrzött területeket és a tényleges mellékhatásokat.
- Munkakezdéskor nézd meg a Git állapotát, ha elérhető; ne állítsd vissza más módosításait. Ha a Git biztonsági vagy hozzáférési korlátba ütközik, jelezd, ne változtasd meg globálisan a konfigurációt kéretlenül.

## Art Direction

Before generating, editing, or importing any visual assets,
read and follow `art-direction.md` in the project root.

The approved fox character and its associated animation
sprites are the authoritative visual references.

Existing room, UI, and other legacy assets must not be
treated as authoritative art-style references.

All new visual assets must follow the approved art direction.

## Minijáték-választó képei

Monitorborító, kazettamatrica vagy ezekhez tartozó prompt készítéséhez használd a [`foxville-minigame-selector-art` skillt](.agents/skills/foxville-minigame-selector-art/SKILL.md).
