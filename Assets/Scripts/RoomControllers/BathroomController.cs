using UnityEngine;

namespace MainGame.RoomControllers
{
    public class BathroomController : MonoBehaviour
    {
        public GameObject bathtubFront;
        public GameObject bathtubShine;
        public Vector3 bathtubCameraPosition = new Vector3(48.5f, 0.5f, -10f);
        public float bathtubCameraZoomedSize = 3.7f;
        public SoapController soapController;

        Camera mainCamera;
        Vector3 ogCameraPosition;
        float ogCameraSize;
        bool inBathtub = false;

        public bool InBathtub => inBathtub;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            mainCamera = Camera.main;
            ogCameraPosition = mainCamera.transform.position;
            ogCameraSize = mainCamera.orthographicSize;
            GameState.Instance.onStateChanged.AddListener(() =>
            {
                if (inBathtub)
                    OnBathtubClick(false);
            });
        }

        void Update()
        {
            if (GameState.Instance.CurrentRoom == Room.Bathroom && Input.GetKeyDown(KeyCode.Escape))
            {
                OnBathtubClick(false);
            }
        }

        public void OnBathtubClick(bool isInTube)
        {
            inBathtub = isInTube;
            if (isInTube)
            {
                EnterBathtub();
            }
            else
            {
                LeaveBathtub();
            }

            bathtubFront.SetActive(isInTube);
            bathtubShine.SetActive(!isInTube);
            soapController.enabled = isInTube;
        }

        private void EnterBathtub()
        {
            ogCameraPosition = mainCamera.transform.position;
            mainCamera.transform.position = bathtubCameraPosition;
            mainCamera.orthographicSize = bathtubCameraZoomedSize;
        }

        private void LeaveBathtub()
        {
            mainCamera.transform.position = ogCameraPosition;
            mainCamera.orthographicSize = ogCameraSize;
        }
    }
}