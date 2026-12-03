using UnityEngine;
using UnityEngine.SceneManagement;

public static class ChefRun
{
    // Change these to your actual scene names
    public const string ChefScene  = "ChefScene";
    public const string VideoScene = "ChefVideo";

    public static BurgerPlayMode Mode = BurgerPlayMode.Guided;

    // Resets to Guided every time you press Play in the editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => Mode = BurgerPlayMode.Guided;

    // Call this when the Guided playthrough is over
    public static void GoToVideo() => SceneManager.LoadScene(VideoScene);

    // Called by the video when it finishes
    public static void StartFullBuild()
    {
        Mode = BurgerPlayMode.FullBuild;
        SceneManager.LoadScene(ChefScene);
    }
}