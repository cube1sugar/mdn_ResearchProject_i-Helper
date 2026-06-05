using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class ScreenCaptureManager : MonoBehaviour
{
    public RawImage displayImage;
    private Texture2D screenTexture;

    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight,
                                      IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

    [DllImport("user32.dll")]
    private static extern IntPtr GetDesktopWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowDC(IntPtr hWnd);

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hdc);

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);

    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hdc, IntPtr h);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);

    private void Start()
    {

    }

    public void ImageAnalysis()
    {
        CaptureDesktopScreenshot();
    }
    private void CaptureDesktopScreenshot()
    {
        int screenWidth = Display.main.systemWidth;
        int screenHeight = Display.main.systemHeight;

        IntPtr desktopHandle = GetDesktopWindow();
        IntPtr desktopDC = GetWindowDC(desktopHandle);
        IntPtr memoryDC = CreateCompatibleDC(desktopDC);
        IntPtr bitmap = CreateCompatibleBitmap(desktopDC, screenWidth, screenHeight);
        IntPtr oldBitmap = SelectObject(memoryDC, bitmap);

        // デスクトップ画面をメモリDCにコピー
        BitBlt(memoryDC, 0, 0, screenWidth, screenHeight, desktopDC, 0, 0, 0x00CC0020);

        // ビットマップのバイトデータを取得
        byte[] bitmapData = GetBitmapData(bitmap, screenWidth, screenHeight);

        // Texture2Dにデータを読み込む
        screenTexture = new Texture2D(screenWidth, screenHeight, TextureFormat.BGRA32, false);
        screenTexture.LoadRawTextureData(bitmapData);
        screenTexture.Apply();

        // クリーンアップ
        SelectObject(memoryDC, oldBitmap);
        DeleteObject(bitmap);
        DeleteDC(memoryDC);
        DeleteDC(desktopDC);

        // UIに表示
        displayImage.texture = screenTexture;
    }



    private byte[] GetBitmapData(IntPtr bitmap, int width, int height)
    {
        // BITMAPINFOHEADER 構造体の設定
        BITMAPINFOHEADER infoHeader = new BITMAPINFOHEADER
        {
            biSize = (uint)Marshal.SizeOf(typeof(BITMAPINFOHEADER)),
            biWidth = width,
            biHeight = -height,  // 画像の上下を反転させる
            biPlanes = 1,
            biBitCount = 32,
            biCompression = 0, // BI_RGB
            biSizeImage = (uint)(width * height * 4)
        };

        IntPtr hdc = GetWindowDC(IntPtr.Zero);
        byte[] imageData = new byte[infoHeader.biSizeImage];
        //IntPtr pBits;

        // ビットマップデータを取得
        if (GetDIBits(hdc, bitmap, 0, (uint)height, imageData, ref infoHeader, 0))
        {
            return imageData;
        }
        return null;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BITMAPINFOHEADER
    {
        public uint biSize;
        public int biWidth;
        public int biHeight;
        public ushort biPlanes;
        public ushort biBitCount;
        public uint biCompression;
        public uint biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public uint biClrUsed;
        public uint biClrImportant;
    }

    [DllImport("gdi32.dll", SetLastError = true)]
    private static extern bool GetDIBits(IntPtr hdc, IntPtr hBitmap, uint uStartScan, uint cScanLines,
                                         [Out] byte[] lpvBits, ref BITMAPINFOHEADER lpbmi, uint uUsage);
}
