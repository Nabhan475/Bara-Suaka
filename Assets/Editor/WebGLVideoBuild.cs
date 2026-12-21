using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

// Hanya mengubah salinan scene yang dipakai Unity untuk build WebGL.
public sealed class WebGLVideoBuild : BuildPlayerProcessor, IProcessSceneWithReport
{
    public override void PrepareForBuild(BuildPlayerContext context)
    {
        var options = context.BuildPlayerOptions;
        if (options.target != BuildTarget.WebGL) return;

        foreach (var path in AssetDatabase.GetDependencies(options.scenes))
        {
            if (Path.GetExtension(path).ToLowerInvariant() == ".mp4")
                context.AddAdditionalPathToStreamingAssets(path, VideoFile(path));
        }
    }

    // Nama sederhana tanpa spasi dan tetap unik jika file sumber bernama sama.
    private static string VideoFile(string path) => AssetDatabase.AssetPathToGUID(path) + ".mp4";

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.WebGL) return;

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var player in root.GetComponentsInChildren<VideoPlayer>(true))
            {
                if (!player.clip) continue;
                var file = VideoFile(AssetDatabase.GetAssetPath(player.clip));
                player.clip = null;
                player.source = VideoSource.Url;
                player.url = file;
                player.audioOutputMode = VideoAudioOutputMode.Direct;
            }

            // Browser tidak dapat ditutup oleh Application.Quit().
            if (scene.name != "MainMenu") continue;
            foreach (var button in root.GetComponentsInChildren<Button>(true))
                if (button.name == "ExitButton") button.gameObject.SetActive(false);
        }
    }
}
