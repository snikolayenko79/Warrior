#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System.IO;

public class RingTextureGenerator
{
    [MenuItem("Tools/Generate Shockwave Ring")]
    public static void Generate()
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Нормализованные координаты от -1 до 1 от центра текстуры
                float nx = (x / (float)size) * 2f - 1f;
                float ny = (y / (float)size) * 2f - 1f;
                float dist = Mathf.Sqrt(nx * nx + ny * ny);

                // Кольцо проходит на радиусе 0.75: мягкий внутренний край и резковатый внешний
                float innerFade = Mathf.SmoothStep(0.45f, 0.75f, dist);
                float outerFade = 1f - Mathf.SmoothStep(0.75f, 0.95f, dist);
                
                // Усиливаем яркость центра самой дуги кольца
                float alpha = Mathf.Pow(innerFade * outerFade * 4f, 1.5f);
                alpha = Mathf.Clamp01(alpha);

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        byte[] pngData = tex.EncodeToPNG();
        string path = "Assets/ShockwaveRing.png";
        File.WriteAllBytes(path, pngData);
        AssetDatabase.Refresh();
        Debug.Log("Текстура ударной волны создана: " + path);
    }
}

#endif