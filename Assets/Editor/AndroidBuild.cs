using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Android release settings and the build buttons (Tools > Cat Courier)
public static class AndroidBuild
{
    [MenuItem("Tools/Cat Courier/Android Settings")]
    static void Settings()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.productName = "Cat Courier";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.AizhanSagatova.CatCourier");
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.Android.bundleVersionCode = 1; // +1 for every upload to the store
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)25;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)35; // Google Play needs 35, also stops the "Enable Jetpack?" question
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/AppIcon.png");
        if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        AssetDatabase.SaveAssets();
        Debug.Log("Android settings done");
    }

    [MenuItem("Tools/Cat Courier/Build AAB and APK")]
    static void Build()
    {
        if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystorePass))
        {
            Debug.LogError("Open Project Settings > Player > Android > Publishing Settings and select the keystore + type the passwords first");
            return;
        }
        string[] scenes = { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Game.unity" };

        EditorUserBuildSettings.buildAppBundle = true; // store version
        BuildPipeline.BuildPlayer(scenes, "Builds/CatCourier_v1.0.aab", BuildTarget.Android, BuildOptions.None);

        EditorUserBuildSettings.buildAppBundle = false; // apk to install on phones for testing
        BuildPipeline.BuildPlayer(scenes, "Builds/CatCourier_v1.0.apk", BuildTarget.Android, BuildOptions.None);
        Debug.Log("Builds done: Builds/CatCourier_v1.0.aab and .apk");
    }
}
