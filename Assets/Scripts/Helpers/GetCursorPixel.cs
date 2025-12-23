using UnityEngine;

public static class GetCursorPixel
{
    /// <summary>
    ///     Megadja a Texture2D pixel koordinátáját, amin a kurzor éppen van.
    ///     Visszatér null értékkel, ha nem ütközik a mesh.
    /// </summary>
    public static Vector2Int? Get(MeshRenderer meshRenderer, Camera cam)
    {
        if (meshRenderer == null || meshRenderer.material == null)
            return null;

        Texture2D tex = meshRenderer.material.mainTexture as Texture2D;
        if (tex == null)
            return null;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject != meshRenderer.gameObject)
                return null;

            Vector2 uv = hit.textureCoord;

            int x = Mathf.FloorToInt(uv.x * tex.width);
            int y = Mathf.FloorToInt(uv.y * tex.height);

            // Ha a texture Y tengelye flipelve van a shaderben/materialban, használjuk ezt:
            // y = tex.height - y - 1;

            return new Vector2Int(x, y);
        }

        return null;
    }
}