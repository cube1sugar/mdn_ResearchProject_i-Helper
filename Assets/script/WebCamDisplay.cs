using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks; // UniTaskの使用
using System;

public class WebCamDisplay : MonoBehaviour
{
    [SerializeField] private RawImage rawImage; // RawImageに表示された画像を利用
    [SerializeField] private ImageAnalyzer imageAnalyzer; // ImageAnalyzerの参照
    private Texture2D snapTexture;

    private void Update()
    {
        
    }

    public void OnPushButton()
    {
        Invoke("PushButton", 0.3f);
    }
    public void PushButton()
    {
        CaptureAndAnalyzeImageAsync().Forget();
    }

    private async UniTaskVoid CaptureAndAnalyzeImageAsync()
    {
        // RawImageのテクスチャが存在するか確認
        if (rawImage.texture != null)
        {
            // RawImageのテクスチャをTexture2Dに変換
            RenderTexture renderTexture = RenderTexture.GetTemporary(rawImage.texture.width, rawImage.texture.height);
            Graphics.Blit(rawImage.texture, renderTexture);
            RenderTexture.active = renderTexture;

            snapTexture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
            snapTexture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            snapTexture.Apply();

            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(renderTexture);

            // Texture2DをBase64に変換
            byte[] bytes = snapTexture.EncodeToPNG();
            string base64Image = Convert.ToBase64String(bytes);

            Debug.Log("RawImageからキャプチャ完了: メモリに保存");

            // ImageAnalyzerにBase64画像を渡して解析
            await imageAnalyzer.AnalyzeImageAsync(base64Image);
        }
        else
        {
            Debug.LogError("RawImageにテクスチャが設定されていません。");
        }
    }
}
