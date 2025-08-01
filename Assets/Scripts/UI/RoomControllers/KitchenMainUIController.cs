using UnityEngine;

namespace UI.RoomControllers
{
    public class KitchenMainUIController : MonoBehaviour
    {
        public GameObject consumablesShopUI;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) HideShopUI();
        }

        public void ShowShopUI()
        {
            consumablesShopUI.SetActive(true);
        }

        public void HideShopUI()
        {
            consumablesShopUI.SetActive(false);
        }
    }
}