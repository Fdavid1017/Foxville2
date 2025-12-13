using UnityEngine;
using System.Collections;
using Newtonsoft.Json;
using SaintsField;
using Unity.VisualScripting;

namespace PixelColoring
{
    public enum GameState
    {
        Menu,
        Game
    }

    public class GameManager : SingletonBehaviour<GameManager>
    {
        static readonly int Appear = Animator.StringToHash("Appear");
        static readonly int Disappear = Animator.StringToHash("Disappear");

        [ReadOnly]
        public GameState gameState = GameState.Menu;

        public Animator fullscreenTransition;
        public AppearAnimController fullscreenTransitionController;
        public GameObject menuUI;
        public GameObject gameplayUI;
        public PaletteController paletteUI;

        bool appearAnimCompleted = false;
        bool disappearAnimCompleted = false;

        void Awake()
        {
            base.Awake();
            menuUI.SetActive(true);
            gameplayUI.SetActive(false);

            fullscreenTransitionController.onAppear.AddListener(() => appearAnimCompleted = true);
            fullscreenTransitionController.onDisappear.AddListener(() => disappearAnimCompleted = true);
        }

        public void StartGame(MapDataMinimal selectedMap)
        {
            StartGame(new(selectedMap));
        }

        public void StartGame(MapData selectedMap)
        {
            Debug.Log($"Starting game {selectedMap}");
            Debug.Log(JsonConvert.SerializeObject(selectedMap, Formatting.Indented));
            Debug.Log($"Width: {selectedMap.PixelatedImage.width}, Height: {selectedMap.PixelatedImage.height}");

            PixelArtController.Instance.SetupImage(selectedMap);

            // Animations
            FullscreenDisappear();
            StartCoroutine(PollLoading());
        }

        IEnumerator PollLoading()
        {
            while (PixelArtController.Instance.isLoading || !disappearAnimCompleted)
            {
                yield return null;
            }

            // Hidden and map generation is completed
            menuUI.SetActive(false);
            gameplayUI.SetActive(true);

            paletteUI.Setup(PixelArtController.Instance.MapData.Palette);

            gameState = GameState.Game;

            FullscreenAppear();
        }

        void FullscreenAppear()
        {
            appearAnimCompleted = false;
            fullscreenTransition.SetTrigger(Appear);
        }

        void FullscreenDisappear()
        {
            disappearAnimCompleted = false;
            fullscreenTransition.SetTrigger(Disappear);
        }
    }
}