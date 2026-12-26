using UnityEngine;

namespace MainGame.RoomControllers
{
    public class BathroomController : MonoBehaviour
    {
        public GameObject bathtubFront;
        public GameObject bathtubShine;
        public Vector3 bathtubCameraPosition = new(48.5f, 0.5f, -10f);
        public float bathtubCameraZoomedSize = 3.7f;
        public SoapController soapController;

        Camera mainCamera;
        Vector3 ogCameraPosition;
        float ogCameraSize;
        bool subscribed;

        public bool InBathtub { get; private set; }

        void Start()
        {
            mainCamera = Camera.main;
            GameState.Instance.onStateChanged.AddListener(OnRoomChanged);
            subscribed = true;
            if (soapController != null) soapController.enabled = false;
        }

        void OnRoomChanged()
        {
            if (InBathtub) OnBathtubClick(false);
        }

        void OnDestroy()
        {
            if (subscribed) GameState.Instance.onStateChanged.RemoveListener(OnRoomChanged);
        }

        void OnDisable()
        {
            if (InBathtub) OnBathtubClick(false);
        }

        void Update()
        {
            if (InBathtub && Input.GetKeyDown(KeyCode.Escape)) OnBathtubClick(false);
        }

        public void OnBathtubClick(bool isInTube)
        {
            if (InBathtub == isInTube || mainCamera == null || soapController == null) return;
            if (isInTube && (GameState.Instance.CurrentRoom != Room.Bathroom || PetController.Instance == null ||
                             PetController.Instance.PetStats == null || PetController.Instance.PetStats.IsSleeping)) return;
            InBathtub = isInTube;
            if (isInTube)
            {
                if (LeanTween.isTweening(mainCamera.gameObject)) LeanTween.cancel(mainCamera.gameObject);
                ogCameraPosition = mainCamera.transform.position;
                ogCameraSize = mainCamera.orthographicSize;
                mainCamera.transform.position = bathtubCameraPosition;
                mainCamera.orthographicSize = bathtubCameraZoomedSize;
                soapController.enabled = true;
                soapController.BeginBath();
            }
            else
            {
                soapController.EndBath();
                soapController.enabled = false;
                mainCamera.transform.position = ogCameraPosition;
                mainCamera.orthographicSize = ogCameraSize;
            }

            bathtubFront.SetActive(isInTube);
            bathtubShine.SetActive(!isInTube);
        }
    }
}
