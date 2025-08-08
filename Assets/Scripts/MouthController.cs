using UnityEngine.Events;

namespace MainGame
{
    public class MouthController : SingletonBehaviour<MouthController>
    {
        public UnityEvent OnMouseEnterMouth = new UnityEvent();
        public UnityEvent OnMouseLeaveMouth = new UnityEvent();
        public bool IsMouseOver { get; private set; }

        void OnMouseEnter()
        {
            IsMouseOver = true;
            OnMouseEnterMouth?.Invoke();
        }

        void OnMouseExit()
        {
            IsMouseOver = false;
            OnMouseLeaveMouth?.Invoke();
        }
    }
}