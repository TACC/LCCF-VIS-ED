using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

// Runs one burger station from start to finish, on its own:
// Tutorial -> Guided (timer) -> Video -> Tutorial -> FullBuild (timer) -> Results
public class BurgerStationFlow : MonoBehaviour
{
    [Header("Station Parts")]
    [SerializeField] private BurgerIngredientSpawner spawner;
    [SerializeField] private ChefTutorial tutorial;
    [SerializeField] private ResultsScreen results;

    [Header("Playthrough Timers (seconds)")]
    [SerializeField] private float guidedSeconds = 150f;
    [SerializeField] private float fullBuildSeconds = 150f;

    [Header("Timer UI (use either or both)")]
    [SerializeField] private GameObject timerRoot;
    [SerializeField] private TextMeshProUGUI timerText; 
    [SerializeField] private Image timerFill;

    [Header("Video Between Playthroughs")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject[] hideDuringVideo;
    private bool tutorialFinished;
    private bool videoFinished;

    void Start()
    {
        if (timerRoot != null) timerRoot.SetActive(false);
        StartCoroutine(RunStation());
    }

    private IEnumerator RunStation()
    {
        yield return StartCoroutine(Playthrough(BurgerPlayMode.Guided, guidedSeconds));
        yield return StartCoroutine(PlayVideo());
        yield return StartCoroutine(Playthrough(BurgerPlayMode.FullBuild, fullBuildSeconds));

        results.Show();
    }

    private IEnumerator Playthrough(BurgerPlayMode mode, float seconds)
    {
        // Clean board, right mode
        spawner.ResetStation(mode);

        // Tutorial pages + 3-2-1-GO
        tutorialFinished = false;
        tutorial.StartTutorial(mode, () => tutorialFinished = true);
        yield return new WaitUntil(() => tutorialFinished);

        // Play until the timer runs out
        spawner.BeginChefGame();
        yield return StartCoroutine(RunTimer(seconds));

        spawner.EndGame();
    }

    private IEnumerator RunTimer(float seconds)
    {
        if (timerRoot != null) timerRoot.SetActive(true);

        float left = seconds;
        while (left > 0f)
        {
            left -= Time.deltaTime;
            UpdateTimerUI(Mathf.Max(left, 0f), seconds);
            yield return null;
        }

        if (timerRoot != null) timerRoot.SetActive(false);
    }

    private void UpdateTimerUI(float left, float total)
    {
        if (timerText != null)
        {
            int s = Mathf.CeilToInt(left);
            timerText.text = $"{s / 60}:{s % 60:00}";
        }

        if (timerFill != null)
            timerFill.fillAmount = total > 0f ? left / total : 0f;
    }

    private IEnumerator PlayVideo()
    {
        if (videoPlayer == null || videoPlayer.clip == null)
            yield break; // no video assigned yet: skip straight to playthrough 2

        foreach (var go in hideDuringVideo)
            if (go != null) go.SetActive(false);

        videoFinished = false;
        videoPlayer.isLooping = false;
        videoPlayer.loopPointReached += OnVideoEnded;

        videoPlayer.Prepare();
        yield return new WaitUntil(() => videoPlayer.isPrepared);

        videoPlayer.Play();
        yield return new WaitUntil(() => videoFinished);

        videoPlayer.loopPointReached -= OnVideoEnded;
        videoPlayer.Stop();

        foreach (var go in hideDuringVideo)
            if (go != null) go.SetActive(true);
    }

    private void OnVideoEnded(VideoPlayer vp) => videoFinished = true;

    // Hook a Skip button's OnClick to this if you want one
    public void SkipVideo() => videoFinished = true;

    // Hook the results screen's Play Again button to this
    public void PlayAgain()
    {
        StopAllCoroutines();

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoEnded;
            videoPlayer.Stop();
        }
        foreach (var go in hideDuringVideo)
            if (go != null) go.SetActive(true);
        if (timerRoot != null) timerRoot.SetActive(false);

        results.Hide();
        spawner.ResetCounts();

        StartCoroutine(RunStation());
    }
}