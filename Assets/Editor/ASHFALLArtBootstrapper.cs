using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Downloads fully rigged, non-stylized medieval knight reference models.
/// Models remain attributed under CC BY 4.0; see Assets/ASHFALL/CREDITS.txt.
/// </summary>
public static class ASHFALLArtBootstrapper
{
    private const string CharacterFolder = "Assets/ASHFALL/Characters";
    private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };

    private sealed class ModelDownload
    {
        public readonly string FileName;
        public readonly string Url;
        public ModelDownload(string fileName, string url) { FileName = fileName; Url = url; }
    }

    [MenuItem("ASHFALL/01 - Download Free Realistic Knight Models")]
    public static async void DownloadKnightModels()
    {
        try
        {
            Directory.CreateDirectory(CharacterFolder);
            string[] modelFiles =
            {
                "plate-armour-knight.glb",
                "black-knight.glb",
                "chain-mail-knight.glb"
            };

            ModelDownload[] downloads =
            {
                new ModelDownload(modelFiles[0], "https://vinish-models.pages.dev/knights/plate-armour-knight.glb"),
                new ModelDownload(modelFiles[1], "https://vinish-models.pages.dev/knights/black-knight.glb"),
                new ModelDownload(modelFiles[2], "https://vinish-models.pages.dev/knights/chain-mail-knight.glb")
            };

            foreach (ModelDownload item in downloads)
            {
                string destination = Path.Combine(CharacterFolder, item.FileName);
                if (File.Exists(destination) && new FileInfo(destination).Length > 250000)
                {
                    Debug.Log("ASHFALL model already downloaded: " + item.FileName);
                    continue;
                }

                EditorUtility.DisplayProgressBar("ASHFALL - Free character assets",
                    "Downloading " + item.FileName, 0.25f);

                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, item.Url))
                {
                    request.Headers.UserAgent.ParseAdd("ASHFALLUnityAssetBootstrapper/1.0");
                    using (HttpResponseMessage response = await Client.SendAsync(request))
                    {
                        response.EnsureSuccessStatusCode();
                        byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                        if (bytes == null || bytes.Length < 250000 ||
                            bytes[0] != 0x67 || bytes[1] != 0x6C || bytes[2] != 0x54 || bytes[3] != 0x46)
                        {
                            throw new InvalidDataException("Downloaded file is not a valid GLB: " + item.FileName);
                        }
                        File.WriteAllBytes(destination, bytes);
                    }
                }
                Debug.Log("ASHFALL downloaded: " + item.FileName);
            }

            string textureFolder = "Assets/ASHFALL/Textures";
            Directory.CreateDirectory(textureFolder);
            await DownloadTextureIfAvailable(
                "stone_brick_wall_001_diff_1k.jpg",
                "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/stone_brick_wall_001/stone_brick_wall_001_diff_1k.jpg");
            await DownloadTextureIfAvailable(
                "grass_ground_diff_1k.jpg",
                "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/grass_ground/grass_ground_diff_1k.jpg");

            string creditsDir = "Assets/ASHFALL";
            Directory.CreateDirectory(creditsDir);
            File.WriteAllText(Path.Combine(creditsDir, "CREDITS.txt"),
                "CHARACTER MODEL CREDITS\n" +
                "Plate Armour Knight, Black Knight and Chain Mail Knight by vinish.dev\n" +
                "Source: https://vinish.dev/free-3d-models/knights\n" +
                "License: Creative Commons Attribution 4.0 International (CC BY 4.0)\n" +
                "License: https://creativecommons.org/licenses/by/4.0/\n" +
                "These models may be used commercially with attribution. If modified, identify the changes.\n");

            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("ASHFALL character models and available surface textures imported. Building the Knight Mobile style scene now.");
            ASHFALLSceneBuilder.Build();
            EditorUtility.DisplayDialog("ASHFALL", "Free rigged knight models imported and the test scene was generated. Open the saved scene and press Play.", "OK");
        }
        catch (Exception exception)
        {
            EditorUtility.ClearProgressBar();
            Debug.LogException(exception);
            EditorUtility.DisplayDialog("ASHFALL download error",
                "The free model download did not complete. Check the Console and internet connection.\n\n" +
                exception.Message, "OK");
        }
    }
    private static async Task DownloadTextureIfAvailable(string fileName, string url)
    {
        string folder = "Assets/ASHFALL/Textures";
        string destination = Path.Combine(folder, fileName);
        if (File.Exists(destination) && new FileInfo(destination).Length > 20000) return;

        try
        {
            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.UserAgent.ParseAdd("ASHFALLUnityAssetBootstrapper/1.0");
                using (HttpResponseMessage response = await Client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                    if (bytes == null || bytes.Length < 20000 ||
                        bytes[0] != 0xFF || bytes[1] != 0xD8)
                        throw new InvalidDataException("Texture file was not a valid JPEG: " + fileName);
                    File.WriteAllBytes(destination, bytes);
                }
            }
            Debug.Log("ASHFALL downloaded Poly Haven CC0 texture: " + fileName);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("ASHFALL could not download optional texture " + fileName + ": " + exception.Message);
        }
    }

}
