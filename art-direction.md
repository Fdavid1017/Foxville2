# Foxville2 — Art direction és asset-generálási útmutató agenteknek

## 1. Feladatindítás

Ez az útmutató a Foxville2 **új, jóváhagyott rókakarakteréből és az ahhoz kialakított assetekből** vezeti le a vizuális nyelvet. Használd karakter, arckifejezés, animációs sprite, ruha, kiegészítő, étel, tárgy és egyéb új grafika generálásakor vagy szerkesztésekor. A jelenlegi szobák, UI és minijátékok még nem határozzák meg az új art directiont; ne használd őket stílusreferenciaként. Ez az útmutató nem kér automatikus átalakítást vagy cserét a meglévő grafikákon. Az általános projektszabályokat az `instructions.md` tartalmazza.

1. Azonosítsd az asset kategóriáját, funkcióját és szükséges nézetét.
2. Nyisd meg a jóváhagyott rókát vagy a megfelelő részét a lenti táblázatból, és használd képi referenciaként is a generálásban. Ne pusztán szöveges leírásból próbáld újrateremteni a már kialakított megjelenést.
3. Döntsd el, hogy önálló sprite, egy meglévő sprite javítása, rétegelt karakterrész vagy teljes kompozíció szükséges. Meglévő karakter szerkesztésekor őrizd meg a változtatással nem érintett részeket és arányokat.
4. Generálj eredeti grafikát képgeneráló eszközzel, ha elérhető. Add meg a megfelelő konkrét vizuális referenciát, a funkciót, a nézetet, a megőrzendő jellemzőket és a kimenetet. A 3D-s hatás nem jelent 3D modellt: alapértelmezésben Unity 2D sprite készül.
5. Végezd el a 6. fejezet vizuális és technikai ellenőrzését. Hibás generálást javíts vagy generálj újra; ne tekintsd kész assetnek pusztán azért, mert az eszköz képet adott vissza.

## 2. Elsődleges vizuális referenciák

Az útvonalak a projekt gyökeréhez képest értendők. Mindig a ténylegesen használt, aktuális assetet ellenőrizd. Ha egy elérési út megváltozott, keresd meg a megfelelő assetet a projektben.

| Kategória | Referencia | Mit kell belőle megtartani? |
|---|---|---|
| Fő róka, testrészek | `Assets/Characters/FoxSpriteSheet.png`, `Assets/Characters/FoxParts/` | Karakterazonosság, színek, anyagérzet, arányok, kontúr, szétbonthatóság |
| Arckifejezések | `Assets/Characters/FoxParts/Mouth.png`, `MouthOpen.png`, `HeartEye.png`, `Eye_L.png`, `Eye_R.png`, `Pupil_L.png`, `Pupil_R.png` | Arckifejezés formája, szájüreg és nyelv színe, szemek fényessége |

Az aktuális főróka a jóváhagyott, polírozott, játékos 3D cartoon megjelenés. Ha rendelkezésre áll a jóváhagyott teljes alakos, szemből ülő róka képe, az legyen az elsődleges referencia a karakter megjelenéséhez. A sprite sheet a moduláris felosztás referenciája. A túlzottan szálas vagy durvábban festményszerű első rókakoncepció helyett az új karaktert kövesd. Új assethez ne másolj le külső játék karakterét vagy konkrét grafikáját.

## 3. Fő art style — polished 3D cartoon / casual pet game

A minijátékok vizuális stílusa alapértelmezés szerint pixel art, kivéve, ha a felhasználó külön más stílust kér. Ez a minijátékok esetében felülírja az alábbi 3D cartoon stílusra és anti-aliasingra vonatkozó alapértelmezéseket.

**Vizuális cél:** barátságos, kifejező, élénk, minőségi mobil-/casual játékhangulat; jól olvasható, organikus, lekerekített formák, 3D-s térhatás 2D képen.

- Formanyelv: nagy, lekerekített, enyhén eltúlzott fő tömegek, letisztult sziluett, puha ívek és kevés, tudatosan elhelyezett formakiemelés. A fő formákat kis kijelzőn is azonnal fel lehessen ismerni.
- Szín: telített, meleg, derűs színek; árnyékban ugyanannak a színcsaládnak a mélyebb, melegebb tónusait használd. A róka színeit az aktuális sprite-ból mintázd. Rókánál a narancs–réz bunda, meleg krémszínű pofa és mellkas, csokoládébarna mancs/orr/szemöldök, borostyánbarna írisz a karakterazonosság része.
- Fény: lágy, szórt, meleg, elsősorban felülről és enyhén oldalról érkező megvilágítás. Lágy átmenetek, visszafogott mélységi árnyékolás, konzisztens fénycsillanások; az asset belsejében maradjon a térhatás. A szem és egy fényes ikon kaphat erősebb specular highlightot, a bunda és textil inkább puha, matt/szatén.
- Textúra: finom, az alakot követő stylized ecset-/szőrtextúra, visszafogott részletekkel. A bunda faragott, nagyobb szőrcsomók benyomását kelti, nem egyenként kirajzolt szőrszálakat. A tárgy saját anyaga (szövet, gyümölcs, fa, fém) felismerhető, de stilizált legyen.
- Kontúr: a megvilágítás és a színkülönbség adja a határt; a fő karakterhez ne adj vastag fekete körvonalat. A teljes test ruházható részei sima alakhatárral készüljenek. A karakter jellegzetes, nagyobb szőrtincsei a fej, mellkas és farok esetén megőrizhetők.
- Kimenet: nagy felbontású, anti-aliased, jól körülhatárolt 2D artwork. A fő karakterhez és önálló tárgyakhoz a háttér valódi alfa legyen; egyszínű zöld háttér csak külön kért koncepció- vagy chroma-key munkapéldányként használható.

Kerüld a fotórealizmust, a teljesen lapos geometrikus vektorjellegű fő karaktert, a vastag képregényvonalakat, a túlzó neonfényt, a szemcsés zajt, a ködös peremet, a külső fényudvart és az assetet körülvevő beégetett talajárnyékot. Ezek a fő rókán és a külön mozgatható sprite-okon stílus- vagy kompozitálási hibát okoznak.

## 4. Fő karakter és modularitás

### A róka alapállása és sziluettje

- Teljes alakos, a kamerával pontosan szemben ülő róka, egyenes fejjel és előre néző szemekkel. Ne váljon háromnegyedes nézetté, ne változzon az arc karaktere vagy a testarány, ha a feladat csak egy részt érint.
- Nagy, kifejező, csillogó szemek; nagy fülek, puha krémszínű pofa és mellkasi szőr, jellegzetes nagy, fehér végű farok. A fej és test természetesen lekerekített, barátságos.
- A törzs, csípő és két hátsó comb külső körvonala sima, folytonos, tüskék és kiálló szőrbundacsomók nélkül. Ez a ruhák egyszerű illesztéséhez szükséges. A két hátsó láb azonos méretű és egymáshoz illeszkedő alakú legyen.
- A mellkas, fej és farok jellegzetes szőrtincsei külön rétegként őrizhetők meg; ne vigyél fölösleges fogazott körvonalat a ruházható testrészekre.

### Rétegelt sprite-ok

A meglévő `Assets/Characters/FoxParts/` felosztás a kiindulópont. A jelenlegi készletben van `Head`, `Body`, `Chest`, `Tail`, két `Ear`, `Arm`, `Leg`, `Eye`, `Eyebrow`, `Pupil`, `EyeMask`, valamint `Mouth`, `MouthOpen` és `HeartEye`. A bal/jobb suffixet (`_L`, `_R`) a meglévő prefab és elnevezés értelmében használd; ne találgasd, hogy a képen vagy a karakter nézőpontjából értendő.

- Minden mozgó testrész teljes, önállóan használható felület legyen, a takarásban lévő területet is rajzold meg. A törzs ne tartalmazzon a külön animált lábak helyén üres kivágást, beégetett lábárnyékot vagy egyéb testrész részletét. A fej ne tartalmazzon beégetett szemeket, pupillát, szemöldököt és cserélhető szájat; a meglévő fejhez tartozó pofa/orr maradjon a helyén, ha nem kérik a különválasztását.
- A csatlakozási felületeken legyen elegendő átfedés: enyhe forgatás, mozgás és scale esetén se nyíljon rés. Vizsgáld meg a tényleges pivotokat és sorting ordert; ne változtasd meg automatikusan a riget egy új sprite miatt.
- A két szemfehérje/szemkeret helyben marad, az írisz+pupilla önálló sprite-ként követi a kurzort. Az új szemformánál a pupillának a szemmaszkon belül kell maradnia. Tájékozódj a `Assets/Scripts/FoxEyeController.cs` és a meglévő `EyeMask` sprite-ok alapján.
- A szívszem a teljes normál szem helyett jelenik meg kedvelt ételnél, nem egy szív alakú pupilla a fehér szemen. A teljes szív követheti a kurzort a meglévő mechanika szerint; nézd meg a tényleges implementációt és prefab-referenciákat, ha a feladat integrációt igényel.
- Az O alakú etetési száj kizárólag a szájnyílás: sötét meleg bordóbarna belső, alul lekerekített rózsaszín nyelv. Pofa, orr, bunda vagy emberi ajak nélkül. A `MouthController` jelenleg mosolygó és etetési `SpriteRenderer` között vált; ugyanahhoz az arcponthoz és nézethez igazítsd a variánsokat.
- Az animációs variánsok legyenek azonos origóhoz igazíthatók, azonos vizuális léptékűek. Ne változtasd meg az egész fej méretét vagy a fej sprite-ját pusztán egy új arckifejezés miatt.

### Ruhák és kiegészítők

Tervezd a ténylegesen összeállított, aktuális főróka körvonalára. Első körben csak a kért önálló assetet add vissza, ha nem kértek integrációt. Sapka, szemüveg és ruha ne legyen a karakterrel egyetlen képre sütve. Igazítsd az arc, fülek, nyak, törzs vagy végtagok tényleges horgonyaihoz; a szükséges elő-/hátsó rétegeket külön készítsd el (pl. fül mögötti sapkarész vagy szemüvegszár). A szövet kövesse a meglévő puha, stilizált fényelést. Színvariánsnál a geometria, méret, varrások és részletek maradjanak azonosak, csak a kért szín változzon.

Új, még nem jóváhagyott tárgyak, ételek vagy egyéb grafikák esetén a jóváhagyott róka formanyelvéből indulj ki: puha, jól olvasható formák, egységes fényelés, felismerhető saját anyag és telített színek. Az asset funkciója szabja meg a nézetet. Ne alkalmazd automatikusan a róka bundatextúráját vagy narancsszínét minden tárgyra. Még nem kialakított grafikai kategóriánál az új megjelenést irányjavaslatként kezeld, ne állítsd, hogy annak már jóváhagyott külön stílusa van.

## 5. Újrafelhasználható generálási promptok

A szöveges modulokat a konkrét vizuális referenciákkal együtt használd. A szögletes zárójelben szereplő helyőrzőket töltsd ki, ne küldd szó szerint. Ne kérj a generátortól olyat, amit a konkrét asset funkciója nem igényel.

**Alapmodul — fő karakter, saját tárgyak és kiegészítők:**

> Create an original asset for Foxville2, a cozy 2D virtual pet game. Match the supplied existing project artwork: polished bright 3D cartoon rendering in a 2D sprite, chunky rounded sculpted forms, warm saturated colors, soft diffuse studio lighting, restrained dimensional shading, subtle stylized painterly surface texture, clean readable silhouette, professional casual game art. Keep the output visually consistent with the reference, not photorealistic. [Subject, material, form, camera view, size and function].

**Önálló sprite kimeneti modul:**

> One isolated game sprite, front-facing or in the specified reference view, centered, completely visible with transparent margin. Crisp anti-aliased silhouette. All pixels outside the silhouette fully transparent, true RGBA PNG. Shading and highlights only inside the object. No backdrop, platform, text, props, external glow, bloom, halo or cast shadow.

**Meglévő róka módosítása:**

> Edit the supplied Foxville2 fox reference. Preserve character identity, proportions, warm orange and cream colors, eye design, facial features, soft polished cartoon rendering, existing camera perspective and all unaffected components. Change only [requested feature]. Keep the torso and hips smoothly rounded for clothing overlays, with no outward fur spikes on dressable body edges. Maintain a straight frontal seated view unless explicitly requested otherwise.

**Szívszem:**

> A single upright symmetrical heart-shaped eye sprite, not a heart drawn on a normal eye. Rich warm red, softly inflated rounded shape, subtle glossy white highlight, soft dimensional shading, no external glow. Match the supplied Foxville2 HeartEye style. [Standalone sprite output module].

**Etetési száj:**

> Only the open O-shaped mouth for the supplied front-facing fox, a compact vertically oval mouth opening with dark warm burgundy-chocolate interior and small rounded pink tongue at the bottom, consistent with the existing smile sprite. The mouth boundary is the clean dark oval itself. No muzzle, nose, cheeks, fur, teeth or human lips; no halo or surrounding color. [Standalone sprite output module].

**Ruhadarab vagy kiegészítő:**

> Design [item] to fit the exact supplied Foxville2 assembled fox reference, matching the required anchor, frontal camera, scale and proportions. Render only the detached item, with complete geometry for independent layering and animation. Preserve readable rounded forms and material-specific texture. [Standalone sprite output module].

## 6. Kötelező minőség-ellenőrzés

Az ellenőrzést a kért terjedelemhez igazítsd. Pusztán kép készítésekor ne módosíts Unity-fájlokat; integráció esetén a megfelelő scene/prefab és jelenlegi animációs állapot is része az ellenőrzésnek.

- **Vizuális egyezés:** az aktuális referenciával egymás mellett nézd meg a képet. Egyezik a nézet, a karakterazonosság, szín, arány, forma, fényelés és az anyagérzet? Kis méretben is felismerhető? Nem került bele fölösleges elem?
- **Alfa:** az önálló végleges sprite legyen valódi átlátszó PNG (RGBA), ne zöld/fekete/fehér háttér vagy berajzolt sakktábla. Ellenőrizd az alfa-csatornát és világos, sötét, illetve célháttérre kompozitálva is nézd meg. A sziluetten túl ne maradjon félig átlátszó fényudvar, színes szemétpixel vagy chroma-key perem. A tényleges `MouthOpen.png` vizuális előnézetében észrevehető fényudvar: az O-forma és a szín jó kiindulópont, a külső fényudvar nem követendő tulajdonság.
- **Rétegzés:** az önálló alkatrész teljes, nem csonka az átfedéseknél; a páros részek azonos léptékűek; a cserélhető sprite-ok horgonyai egyeznek. A rétegekből a karakter illeszkedjen össze látható rés, idegen árnyék, véletlen dupla kontúr és nyújtás nélkül. Ruhánál ellenőrizd a takarásokat.
- **Unity import (ha szükséges):** illeszkedj az érintett karakterrész tényleges importbeállításaihoz. Tartsd meg a megfelelő sprite pivotokat, slice- és referenciaazonosítókat, `.meta`-fájlokat és GUID-okat.
- **Futtatott vizuális ellenőrzés (ha integrációt kértek):** a tényleges prefab vagy scene Game nézetében vizsgáld meg normál és érintett animációs állapotban a változást. Karakterarcnál próbáld a kurzort különböző irányokban, a kedvelt/nem kedvelt étel és etetési állapot váltását; ruhánál próbáld az érintett mozgásokat. Csak azt állítsd ellenőrzöttnek, amit ténylegesen megvizsgáltál.

**Kész állapot:** az asset szerepének megfelelő, a referenciához vizuálisan illeszkedő, tiszta és technikailag használható kimenet. Ha a szükséges referencia vagy képgenerálás nem érhető el, illetve az ellenőrzés nem végezhető el, jelöld meg a konkrét korlátot; ne helyettesítsd a hiányzó assetet egy stílusidegen megoldással.
