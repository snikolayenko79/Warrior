#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System.IO;

public class SmokeTextureGenerator
{
    [MenuItem("Tools/Generate Smoke Texture")]
    public static void Generate()
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float offsetX = Random.Range(0f, 100f);
        float offsetY = Random.Range(0f, 100f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Координаты от -1 до 1 для круглой маски
                float nx = (x / (float)size) * 2f - 1f;
                float ny = (y / (float)size) * 2f - 1f;
                float dist = Mathf.Sqrt(nx * nx + ny * ny);
                
                // Плавное затухание к краям, чтобы не было видно границ квадрата
                float radialMask = Mathf.Clamp01(1f - Mathf.SmoothStep(0.3f, 1f, dist));

                // Многослойный шум Перлина для клубов дыма
                float n1 = Mathf.PerlinNoise(x * 0.02f + offsetX, y * 0.02f + offsetY);
                float n2 = Mathf.PerlinNoise(x * 0.05f + offsetX, y * 0.05f + offsetY) * 0.5f;
                float noise = Mathf.Clamp01((n1 + n2) / 1.3f);

                float alpha = radialMask * noise;
                // Цвет белый (чтобы красился через Start Color), прозрачность из шума
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        byte[] pngData = tex.EncodeToPNG();
        string path = "Assets/SmokeCloud.png";
        File.WriteAllBytes(path, pngData);
        AssetDatabase.Refresh();
        Debug.Log("Текстура дыма создана: " + path);
    }
}

#endif