# Foxville2 kódaudit · #114

## Ellenőrzött útvonalak

- Főjáték mentése és betöltése, offline statváltozás, alvás, etetés, készlet, konyhai és ruhabolti vásárlás, kedvezmények és pénzjelzések.
- Szobaváltás, újranyitott felületek eseményfeliratkozásai, minijáték-indítás és visszalépés. A buildbeállítás kilenc scene-je mind tartalmazza az `ASyncManager` prefabot. A prefabban a töltőképernyő, a rókatény és a lokalizált állapot mezője be van kötve.
- Hangman, TicTacToe, Pixel Coloring, Fox Runner, Moonlight Cave, Moonhopp, Rock Paper Scissors és Fox Sorting. A kezdő és befejező állapot, a kijárat, a pontszám és a jutalommentés útvonalait ellenőriztem.
- Saját editor-inspectorok, fájlmegnyitás, PNG-export, sprite-animáció generálása és Windows-build belépési pontja.

## Megállapítások és javítások

| Súlyosság | Hely | Reprodukció és következmény | Javítás |
|---|---|---|---|
| Magas | `SaveController`, `PetController`, `PetStatsHelper`, `GameState` | Ép `.bak` mellett cseréld a fő mentést `null` értékre vagy csonka JSON-ra. A pet és a szoba inicializálása hibás lehetett. Érvénytelen sorszámú szobánál a kamera is kivételt dobott. | A mentés olvasható és ellenőrzött backupra esik vissza. A helyreállítás első írása megőrzi ezt a backupot. A pet és a szoba atomikusan ír, ugyanazokkal a JSON-mezőkkel. Ha mindkét változat hiányzik vagy érvénytelen, a pet és a szoba alapértékekkel indul. |
| Magas | `PixelColoringSaveManager`, `MapData` | Fess tovább mentés közben. A háttérszál ugyanazokat a `Pixel` példányokat olvasta, amelyeket a főszál írt. Íráshiba után a hibás Task a további mentéseket és a kilépést is blokkolta. | A háttérírás saját pillanatképet kap és atomikusan cseréli a képfájlt. Újabb mentés futtatható egy korábbi hiba után. A jóváírás a sikeres képírás után történik, a sikertelen jóváírás az adott munkamenetben újrapróbálható. |
| Közepes | `CameraController.MoveToPreviousRoom` | Lépj a Konyhából balra, és számold az `onStateChanged` hívásokat. Az előző szoba elérése két eseményt és két mentést okozott. | Az egyetlen szobaállapot-írás a közös `MoveToRoom` útvonalon fut. |
| Közepes | `PetStatsBase.UpdateByConsumable` | Etess pozitív módosítójú tárggyal teljes statnál, vagy negatív módosítójú tárggyal alacsony statnál. A régi közvetlen írás átléphette a 0–100 tartományt. | A #98 megvalósítása mind a négy statot határolja, egy eseménnyel. A #114 regressziós teszt lefedi. |
| Közepes | Hangman `WordController` | Török (`tr-TR`) rendszerkultúrán válassz `i` betűs szót, például `fish`. A `FİSH` második betűje az A–Z billentyűzetről elérhetetlen volt. | Invariáns nagybetűsítés a szó és a találat összehasonlításakor. |
| Magas (editor) | `SpriteToAnimation` | Generálj kétszer azonos névre vagy több kiválasztott textúrából ugyanazzal a névvel. A generátor ugyanazt az `.anim` útvonalat használta, így az előző klip lecserélődhetett. | Egyedi kimeneti útvonal, valamint a célmappa, fájlnév és képkockasebesség ellenőrzése. |
| Közepes (editor) | `Snapshot.SavePNG` | Adj a kamerának saját RenderTexture-t, majd exportálj a Snapshot másik RenderTexture-jéből. Sikeres export után a kamera célja törlődött. Íráshiba esetén a cél és az aktív textúra is beragadhatott. | Az eredeti kamera- és renderállapot `finally` ágban áll vissza, az ideiglenes textúra felszabadul. |

## Ismétlődő kód

| Összevont rész | Korábbi ismétlés | Megőrzött viselkedés |
|---|---|---|
| `CameraController.GetAdjacentRoom` | A bal és jobb irány külön gyűjtötte ki a szobákat és külön kereste az aktuális szobát. | Az Inspector sorrendje, a végállomáson megállás, a nyilvános metódusok és az egyszeri szobaesemény. |
| `MapData.CreateSnapshot` | A kép megnyitása JSON-írásból és -visszaolvasásból készített másolatot, a mentés közvetlenül másolta a képpontokat. | A megnyitás és a mentés külön pixelpéldányokkal dolgozik. Az azonosító, név, paletta, méret és elkészültség átkerül. A megnyitás a saját megjelenítési cellaméretét állítja be. |
| `FoxRunner.OrchardSprites.Load` | A játékos és az akadálykezelő ugyanazzal a képlettel készített sprite-ot az Orchard textúráiból. | Az erőforrásútvonalak, a méretek, az alsó középső pivot és a sprite-ok felszabadítása. |

| Sorrend | További jelölt | Összevonható rész és ellenőrzés |
|---|---|---|
| 1 | `MoonhoppView.Box`, `RockPaperScissorsGame.Box` | Azonos RectTransform-építés. A szülő, méret és pozíció egy közös uGUI-függvénybe tehető. A feliratok tördelése, a raycast és a hátsó rétegek szabályai eltérnek. Ellenőrzés mindkét minijátékban több képarányon. |
| 2 | `MinigameRewardConfig.Load` és nyolc hívója | A konstruktor után minden hívó külön tölti be a jutalomkonfigurációt, a betöltő kézzel átmásolja a mezőket. Egyetlen betöltő visszaadhatja a beolvasott példányt. A hiányzó konfiguráció és a jutalomtáblák kezelése minijátékonként ellenőrizendő. |
| 3 | `ClothingUI.Close`, `WardrobeUI.Close` | Ismétlődik a HUD visszaállítása, az események leiratkozása és a dokumentum megsemmisítése. A közös életciklus kezeléséhez előbb a bolti blur, pénzjelzés és a külön felületi állapot sorrendjét kell rögzíteni. Ellenőrzés újranyitással és szobaváltással. |
| 4 | Minijátékok `Exit` és `Leave` metódusai | Ismétlődik a duplakattintás kivédése és a főjáték betöltése. A Pixel Coloring megvárja a mentést, a Fox Sorting menti a körét, a Rock Paper Scissors leállítja a coroutine-jait. Közös kilépés csak az eltérő előfeltételek és UI-állapot sorrendjének megőrzésével. |
| 5 | Konyhai és ruhabolti vásárlás | A fedezet, kedvezmény és egyenleg frissítése közös. A külön mentett állapotok miatt az összevonás a vásárlási tranzakció javításával együtt érdemes, megszakításos teszttel. |

## Fennmaradó konkrét tételek

| Súlyosság | Hely | Reprodukció és következmény | Következő módosítás |
|---|---|---|---|
| Magas | `ConsumablesShopUIController.BuySelection`, `ClothingManager.Buy` | Másolt tesztprofilban akadályozd meg csak a `PetStats.json` cseréjét, majd vásárolj ételt. A készlet és az akció fájlja már változott, a számla újraindításkor még a régi lehet. Ruhánál akadályozd meg a `Clothing.json` írását. Az egyenleget már elmentette a játék, a ruha újraindítás után hiányozhat. | Közös atomi mentés vagy tartós, újrajátszható vásárlási napló. A több fájl közötti megszakítás rendezése ugyanazt a tranzakciót egyszer számolja el. |
| Közepes | `PixelColoringSaveManager`, `WorkshopMenus`, `PetStatsHelper` | Szakítsd meg a folyamatot a festmény sikeres írása és az érte járó érmék jóváírása között. A festmény állása megmarad, az utolsó jóváírás elveszhet. Külsőleg sérült festménymentésnél a galéria a külön `.bak` fájlt jelenleg nem olvassa. | A jóváírást tartósan rögzítő elszámolás és galériaszintű backup-betöltés. |

## Ellenőrzés

- Az `Assets/Tests/EditMode/CodeAudit` a csonka és `null` elsődleges mentést, a backup megőrzését, a statok határolását, a török kultúrát, a képmentés pillanatképét és az újrapróbálható mentést fedi le.
- Kézi smoke másolt mentéssel. Indítsd a főjátékot két egymást követő, eltérő mentés után, majd sérült elsődleges PetStats- és GameState-fájllal. A szoba és az egyenleg az ép backupból álljon helyre. Lépj balra, majd jobbra. Nyiss minijátékot, térj vissza, és figyeld a rókás töltőképernyőt.
- A festőműhelyben fess, amíg az automentés fut, majd térj vissza a galériába. A visszanyitott képen és a főjáték egyenlegén ellenőrizd a mentett eredményt. Külön próbáld meg a kilépést átmeneti íráshiba után.
- Szerkesztői smoke. Generálj két azonos nevű sprite-klipet, majd exportálj PNG-t olyan kamerával, amelynek másik RenderTexture van beállítva.
- Az összevonás EditMode esetei ellenőrzik a szobasorrendet és a két határt, a festmény másolatának mezőit és elkülönített képpontjait, valamint a Fox Runner játékosának, madarának és két akadálytípusának méretét és pivotját. Kézi smoke a Fox Runner indítása és egy kör, valamint gyári és saját festmény megnyitása, mentése és újranyitása.
- Igazolt teljesítményjavítást ez a változáscsomag nem tartalmaz. A kameraesemény hívásszáma kód szerint kettőről egyre csökkent. A `MethodMeasure` által naplózható festőműhelyi rácsrajzolás és a kvantálás előtt–után összehasonlításához Unity-futásból származó mérés szükséges.
