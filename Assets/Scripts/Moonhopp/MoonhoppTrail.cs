using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class MoonhoppTrail : MaskableGraphic
{
    static readonly Color32[] Bands =
    {
        new(255, 88, 123, 255), new(255, 164, 71, 255), new(255, 232, 96, 255),
        new(88, 226, 159, 255), new(86, 185, 255, 255), new(174, 114, 255, 255)
    };
    readonly Vector2[] path = new Vector2[27];
    int count;

    public void Clear() => count = 0;

    public void Follow(Vector2 point, float scroll)
    {
        for (int i = 0; i < count; i++)
            path[i].y -= scroll;
        if (count == 0) path[count++] = point;
        Vector2 delta = point - path[0];
        int steps = Mathf.CeilToInt(delta.magnitude / 5);
        if (steps > 1)
        {
            Vector2 start = path[0];
            for (int i = 1; i <= steps; i++)
            {
                count = Mathf.Min(count + 1, path.Length);
                System.Array.Copy(path, 0, path, 1, count - 1);
                path[0] = start + delta * ((float)i / steps);
            }
        }
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        for (int i = count - 1; i >= 0; i--)
        {
            Vector2 tangent = path[Mathf.Max(0, i - 1)] - path[Mathf.Min(count - 1, i + 1)];
            Vector2 normal = Vector2.Perpendicular(tangent.normalized);
            for (int j = 0; j < Bands.Length; j++)
            {
                Vector2 p = path[i] + normal * ((2.5f - j) * 4);
                float x = Mathf.Round(p.x / 3) * 3;
                float y = Mathf.Round(p.y / 3) * 3;
                var tint = Bands[j];
                tint.a = (byte)(255 - i * 9);
                int n = mesh.currentVertCount;
                mesh.AddVert(new Vector3(x - 4, y - 4), tint, Vector2.zero);
                mesh.AddVert(new Vector3(x - 4, y + 4), tint, Vector2.zero);
                mesh.AddVert(new Vector3(x + 4, y + 4), tint, Vector2.zero);
                mesh.AddVert(new Vector3(x + 4, y - 4), tint, Vector2.zero);
                mesh.AddTriangle(n, n + 1, n + 2);
                mesh.AddTriangle(n, n + 2, n + 3);
            }
        }
    }
}
