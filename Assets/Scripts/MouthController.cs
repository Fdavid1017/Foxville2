namespace MainGame
{
    public class MouthController : SingletonBehaviour<MouthController>
    {
        public bool IsMouseOver { get; private set; } = false;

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