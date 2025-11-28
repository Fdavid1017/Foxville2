using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace PixelColoring
{
    // Ez a belső osztály tárolja az egyes oldalak beállításait. 
    // Mivel a PageGenerator tömbként látja, így tudsz két oldalt beállítani az Inspectorban.
    [System.Serializable]
    public class Page
    {
        public Transform contentContainer;
        public GameObject rowPrefab; // Opcionális: Ha NULL, akkor a SimpleVerticalStack logika lép életbe.

        [HideInInspector]
        public float maxRowWidth; // Kód által kiszámított hasznos szélesség.
    }

    public class LoadedPageController : MonoBehaviour
    {
        // 👈 Itt kell megadnod a két oldalt (Page 0 = bal lap, Page 1 = jobb lap)
        public Page[] pages = new Page[2];

        public float maxRotationAngle = 5f;

        [Header("Card prefabs")]
        public GameObject[] squarePrefabs;

        public GameObject[] landscapePrefabs;
        public GameObject[] verticalPrefabs;

        // Property-k a véletlenszerű prefab kiválasztáshoz, ahogy kérted.
        private GameObject squarePrefab => squarePrefabs.Length > 0
            ? squarePrefabs[UnityEngine.Random.Range(0, squarePrefabs.Length)]
            : null;

        private GameObject landscapePrefab => landscapePrefabs.Length > 0
            ? landscapePrefabs[UnityEngine.Random.Range(0, landscapePrefabs.Length)]
            : null;

        private GameObject verticalPrefab => verticalPrefabs.Length > 0
            ? verticalPrefabs[UnityEngine.Random.Range(0, verticalPrefabs.Length)]
            : null;

        private const float
            ROW_SPACING_OFFSET =
                20f; // A Horizontal Layout Group Spacing értékét vond ki ebből (pl. ha -20, akkor itt 20).

        private void Awake()
        {
            // Automatikus szélesség kalkuláció mindkét oldalra.
            for (int i = 0; i < pages.Length; i++)
            {
                Page page = pages[i];
                if (page.contentContainer != null)
                {
                    RectTransform rectTransform = page.contentContainer.GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        // A contentContainer aktuális RectTransform szélességének beállítása.
                        page.maxRowWidth = rectTransform.rect.width;
                    }
                }
            }
        }

        public void FillPage(ImageAspectType[] layoutList)
        {
            // Törlés és inicializálás
            foreach (var page in pages)
            {
                if (page.contentContainer != null)
                {
                    foreach (Transform child in page.contentContainer) Destroy(child.gameObject);
                }
            }

            int currentPageIndex = 0;
            Transform currentRow = null;
            float currentWidth = 0f;

            foreach (var type in layoutList)
            {
                GameObject prefabToSpawn = GetPrefabByType(type);
                if (prefabToSpawn == null) continue;

                float cardWidth = GetCardWidth(prefabToSpawn);

                // Megpróbáljuk elhelyezni a kártyát az aktuális oldalon
                bool placed = TryPlaceCard(
                    prefabToSpawn,
                    cardWidth,
                    pages[currentPageIndex],
                    ref currentRow,
                    ref currentWidth
                );

                // Ha nem fért el (és Flow Layout-ot használunk), megpróbálunk lapot váltani.
                // A lapváltás csak akkor történik meg, ha a Flow Layout logika jelzi, hogy betelt a sor.
                if (!placed &&
                    currentPageIndex + 1 < pages.Length &&
                    pages[currentPageIndex + 1].contentContainer != null)
                {
                    // Lapváltás a második oldalra
                    currentPageIndex++;

                    // Újra inicializáljuk a sor és szélesség állapotot az új laphoz
                    currentRow = null;
                    currentWidth = 0f;

                    // Újra megpróbáljuk elhelyezni az új lapon
                    TryPlaceCard(
                        prefabToSpawn,
                        cardWidth,
                        pages[currentPageIndex],
                        ref currentRow,
                        ref currentWidth
                    );
                }
            }
        }

        // --- Elhelyezési logika ---

        private bool TryPlaceCard(
            GameObject prefab,
            float cardWidth,
            Page page,
            ref Transform currentRow,
            ref float currentWidth)
        {
            if (page.contentContainer == null) return false;

            if (page.rowPrefab != null)
            {
                // DYNAMIC FLOW LAYOUT LOGIC (Sorok használatával)

                // Szükség van-e új sorra?
                if (currentRow == null || currentWidth + cardWidth > page.maxRowWidth)
                {
                    // Ha az első lap megtelt (illetve az első sorban már nem fér el), 
                    // és van második lap, a FillPage metódus lapot vált. 
                    // Itt csak azt ellenőrizzük, hogy a kártya befér-e az új sorba egyáltalán.
                    if (currentRow != null)
                    {
                        // Jelzi a FillPage-nek, hogy betelt az oldal. (Új sor már nem fér ide)
                        return false;
                    }

                    // Új sor létrehozása
                    currentRow = CreateNewRow(page.rowPrefab, page.contentContainer);
                    currentWidth = 0f;
                }

                // Kártya elhelyezése
                GameObject newCard = Instantiate(prefab, currentRow);
                ApplyRandomRotation(newCard);

                // Szélesség frissítése
                currentWidth += cardWidth - ROW_SPACING_OFFSET;
                return true;
            }
            else
            {
                // SIMPLE VERTICAL STACK LOGIC (Sorok nélkül, mint a legelső verzió)

                GameObject newCard = Instantiate(prefab, page.contentContainer);
                ApplyRandomRotation(newCard);
                return true;
            }
        }

        // --- Segédmetódusok ---

        private float GetCardWidth(GameObject prefab)
        {
            LayoutElement layout = prefab.GetComponent<LayoutElement>();
            return layout != null ? layout.preferredWidth : 0f;
        }

        private Transform CreateNewRow(GameObject rowPrefab, Transform parentContainer)
        {
            GameObject newRow = Instantiate(rowPrefab, parentContainer);
            return newRow.transform;
        }

        private void ApplyRandomRotation(GameObject card)
        {
            float randomZ = Random.Range(-maxRotationAngle, maxRotationAngle);
            card.transform.localRotation = Quaternion.Euler(0, 0, randomZ);
        }

        private GameObject GetPrefabByType(ImageAspectType type)
        {
            switch (type)
            {
                case ImageAspectType.Square: return squarePrefab;
                case ImageAspectType.Landscape: return landscapePrefab;
                case ImageAspectType.Vertical: return verticalPrefab;
                default: return null;
            }
        }
    }
}