using UnityEngine.UIElements;

namespace UI
{
    internal static class InteractionAppearance
    {
        internal static void Play(VisualElement element)
        {
            element.AddToClassList("interaction-appearance");
            element.AddToClassList("interaction-entering");
            element.schedule.Execute(() => element.RemoveFromClassList("interaction-entering")).StartingIn(34);
        }
    }
}
