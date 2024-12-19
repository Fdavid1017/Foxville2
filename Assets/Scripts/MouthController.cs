using UnityEngine;

namespace MainGame
{
    public class MouthController : SingletonBehaviour<MouthController>
    {
        public bool IsMouseOver { get; private set; } = false;

        private void OnMouseEnter()
        {
            IsMouseOver = true;
        }

        private void OnMouseExit()
        {
            IsMouseOver = false;
        }
    }
}