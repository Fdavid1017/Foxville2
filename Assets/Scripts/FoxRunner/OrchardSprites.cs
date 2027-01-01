using UnityEngine;

namespace FoxRunner
{
    internal static class OrchardSprites
    {
        internal static Sprite Load(string key, float width)
        {
            var texture = Resources.Load<Texture2D>("Orchard/" + key);
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, 0), texture.width / width);
        }
    }
}
