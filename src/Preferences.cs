using System.IO;
using MelonLoader;
using UIFramework;
using UnityEngine;
using UnityEngine.InputSystem.Utilities;

namespace RumblePhotoAlbum;

/** 
* <summary>
* Class responsible for Defining MelonPreferences
* </summary>
*/
public class Preferences
{
    internal static MelonPreferences_Category GeneralCategory;
    internal static MelonPreferences_Category FrameCategory;
    internal static MelonPreferences_Category PerformanceCategory;

    internal static MelonPreferences_Entry<bool> ModEnabled;
    internal static MelonPreferences_Entry<bool> ButtonsVisibility;
    internal static MelonPreferences_Entry<bool> Visibility;
    internal static MelonPreferences_Entry<float> GrabThreshold;
    internal static MelonPreferences_Entry<float> ReleaseThreshold;

    internal static MelonPreferences_Entry<string> DefaultColor;
    internal static MelonPreferences_Entry<float> DefaultPadding;
    internal static MelonPreferences_Entry<float> DefaultThickness;
    internal static MelonPreferences_Entry<float> DefaultMetallicness;
    internal static MelonPreferences_Entry<float> DefaultSize;

    internal static MelonPreferences_Entry<float> SpawningFrequency;
    internal static MelonPreferences_Entry<float> GifSpeed;
    internal static MelonPreferences_Entry<float> GifDecodingFrequency;
    internal static MelonPreferences_Entry<bool> EnableAlpha;

    /**
     * <summary>
     * Initializes the MelonPreferences entries and creates the config file if it doesn't exist.
     * </summary>
     */
    internal static void PrefInit()
    {
        string path = Path.Combine(Application.dataPath, "..", MainClass.UserDataPath);
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);


        GeneralCategory = MelonPreferences.CreateCategory("RumblePhotoAlbum", "General Settings");
        GeneralCategory.SetFilePath(Path.Combine(path, "config.cfg"));

        ModEnabled = GeneralCategory.CreateEntry("EnableMod", true, "Enable Mod",
            "Setting this to false will essentially disable all of the mod's functionalities.");
        ButtonsVisibility = GeneralCategory.CreateEntry("ShowActionButtons", true, "Show Action Buttons",
            "If disabled, the 3 buttons on the held picture won't appear. This is useful for content creators who want to use pictures as props.");
        Visibility = GeneralCategory.CreateEntry("ShowOnCamera", true, "Show on Camera",
           "If disabled, this will hide all pictures from legacy camera, as well as LIV and Rock Cam.\nYou can hide/show any individual picture by clicking the corresponding button while holding it.");
        GrabThreshold = GeneralCategory.CreateEntry("GrabThreshold", 0.6f, "Grab Threshold",
            "How much you need to press the trigger to grab a picture, 1.0 is fully pressed 0.0 is not pressed.\nWARNING do not use 1.0 or above, it makes the picture ungrabbable");
        ReleaseThreshold = GeneralCategory.CreateEntry("ReleaseThreshold", 0.4f, "Release Threshold",
            "How little a trigger needs to be pressed to release a picture, 1.0 is fully pressed 0.0 is not pressed at all.\nWARNING anything bellow 0.0 will make you unable to let go of pictures");

        FrameCategory = MelonPreferences.CreateCategory("RumblePhotoAlbum_frame", "Picture Frames");
        FrameCategory.SetFilePath(Path.Combine(path, "config.cfg"));

        DefaultSize = FrameCategory.CreateEntry("DefaultSize", 0.5f, "Default Picture Size",
            "This is the default size of the pictures when they spawn. It will not change the pictures that are already positioned.");
        DefaultColor = FrameCategory.CreateEntry("DefaultColor", "#7dc6e3", "Default Frame Color",
            "You can set the frame color individually by adding a \"color\" field to the picture's JSON config.");
        DefaultPadding = FrameCategory.CreateEntry("DefaultPadding", 0.01f, "Default Frame Padding",
            "You can set the frame padding individually by adding a \"padding\" field to the picture's JSON config.");
        DefaultThickness = FrameCategory.CreateEntry("DefaultThickness", 0.01f, "Default Frame Thickness",
            "You can set the frame thickness individually by adding a \"thickness\" field to the picture's JSON config.");
        DefaultMetallicness = FrameCategory.CreateEntry("DefaultMetallicness", 0f, "Default Frame Metallicness",
            "You can set the frame's metallic property individually by adding a \"metallic\" field to the picture's JSON config.");
        
        PerformanceCategory = MelonPreferences.CreateCategory("RumblePhotoAlbum_performance", "Performance");
        PerformanceCategory.SetFilePath(Path.Combine(path, "config.cfg")); 
        
        SpawningFrequency = PerformanceCategory.CreateEntry("PictureCreationFrequency", 0.02f, "Picture Creation Frequency",
            "How long to wait between picture spawning during the scene initialization. The bigger the number, the longer it will take for all the pictures to appear!.");
        GifSpeed = PerformanceCategory.CreateEntry("GIFPlaybackSpeed", 1f, "GIF Playback Speed",
            "The hardcoded minimum delay between frames is 1000ms, so there is a maximum speed.");
        GifDecodingFrequency = PerformanceCategory.CreateEntry("GIFDecodingFrequency", 0.01f, "GIF Decoding Frequency",
            "How long to wait between parsing two consecutives frames in a GIF. Smaller number means faster loading, but also higher performance impact during scene initialization.");
        EnableAlpha = PerformanceCategory.CreateEntry("EnableTransparency", false, "Enable Transparency",
            "WARNING: this option adds a lag spike on picture creation.\nTo lower the effect, you can enable transparency individually by adding a boolean field \"alpha\" to the picture's JSON config.");
    }
}
public partial class MainClass : MelonMod
{
    /**
     * <summary>
     * Reads the UIF preferences and updates the global config values.
     * </summary>
     */
    private void ReadPreferences()
    {
        modEnabled = Preferences.ModEnabled.Value;
        buttonsVisibility = Preferences.ButtonsVisibility.Value;
        visibility = Preferences.Visibility.Value;
        grabThreshold = Preferences.GrabThreshold.Value;
        releaseThreshold = Preferences.ReleaseThreshold.Value;

        defaultColor = Hex2Color(Preferences.DefaultColor.Value);
        defaultPadding = Preferences.DefaultPadding.Value;
        defaultThickness = Preferences.DefaultThickness.Value;
        defaultMetallicness = Preferences.DefaultMetallicness.Value;
        defaultSize = Preferences.DefaultSize.Value;

        spawningFrequency = Preferences.SpawningFrequency.Value;
        gifSpeed = Preferences.GifSpeed.Value;
        gifDecodingFrequency = Preferences.GifDecodingFrequency.Value;
        enableAlpha = Preferences.EnableAlpha.Value;
    }

    /**
     * <summary>
     * Called when the user saves a configuration in UI Framework
     * </summary>
     */
    private void OnUISaved()
    {
        ReadPreferences();
        // reload whole album
        GameObject.Destroy(photoAlbum);

        // disable buttons and mail tube if needed
        if (spawnButton != null)
        {
            spawnButton.SetActive(modEnabled);
        }
        if (printButton != null)
        {
            printButton.SetActive(modEnabled);
        }
        if (((currentScene == "Park") || (currentScene == "FlatLand")) &&
            (mailTube != null))
        {
            mailTube.gameObject.SetActive(modEnabled);
        }
        MelonCoroutines.Start(LoadAlbum(currentScene));
    }
}
