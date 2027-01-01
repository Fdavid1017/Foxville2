namespace MainGame
{
    public enum FoxEmotion
    {
        None,
        Hungry,
        Tired,
        Sad
    }

    public sealed class FoxEmotionState
    {
        bool hungry;
        bool tired;
        bool sad;

        public FoxEmotion Update(float hunger, float fatigue, float mood, float enter, float exit)
        {
            exit = UnityEngine.Mathf.Max(enter, exit);
            hungry = hunger <= (hungry ? exit : enter);
            tired = fatigue <= (tired ? exit : enter);
            sad = mood <= (sad ? exit : enter);
            return sad ? FoxEmotion.Sad : tired ? FoxEmotion.Tired : hungry ? FoxEmotion.Hungry : FoxEmotion.None;
        }

        public void Reset()
        {
            hungry = tired = sad = false;
        }
    }
}
