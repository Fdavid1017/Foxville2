using System;
using UnityEngine;

namespace UI.RoomControllers
{
    public class KitchenMainUIController : MonoBehaviour
    {
        public GameObject consumablesShopUI;

        public void ShowShopUI()
        {
            consumablesShopUI.SetActive(true);
        }

        public void HideShopUI()
        {
            consumablesShopUI.SetActive(false);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) HideShopUI();
        }
    }
}