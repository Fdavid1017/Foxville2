namespace MainGame
{
    public class MouthController : SingletonBehaviour<MouthController>
    {
        public bool IsMouseOver { get; private set; }

        void OnMouseEnter()
        {
            IsMouseOver = true;
        }

        void OnMouseExit()
        {
            IsMouseOver = false;
        }
    }
}