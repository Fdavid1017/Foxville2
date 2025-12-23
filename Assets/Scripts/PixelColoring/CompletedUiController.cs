using SFB;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class CompletedUiController : MonoBehaviour
    {
        public RawImage preview;

        string mapName = string.Empty;
        Texture2D mapTexture;

        public void Setup(Texture2D texture, string mapName)
        {
            this.mapName = mapName;
            mapTexture = texture;
            Texture2dHelper.SetRawImageWithFit(preview, texture);
        }

        public void ToMainMenu()
        {
            Debug.Log("ToMainMenu");
        }

        public void ExportImage()
        {
            Debug.Log("ExportImage");
            string path = StandaloneFileBrowser.SaveFilePanel("Save File", "", $"{mapName}_pixelart", "png");

            if (string.IsNullOrEmpty(path))
                return;

            Debug.Log(path);
            Texture2dHelper.ExportTextureAsPng(mapTexture, path);
        }
    }
}