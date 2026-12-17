using UnityEngine;
using TMPro;

// Shows this station's results at the end of both playthroughs.
// Put this on an active object (not on the hidden panel itself).
public class ResultsScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;                 // the results panel, unticked by default
    [SerializeField] private BurgerIngredientSpawner spawner;
    [SerializeField] private TextMeshProUGUI guidedText;       // playthrough 1 line
    [SerializeField] private TextMeshProUGUI fullBuildText;    // playthrough 2 line

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Show()
    {
        spawner.EndGame();

        if (guidedText != null)
            guidedText.text = FormatResult(1, BurgerPlayMode.Guided);

        if (fullBuildText != null)
            fullBuildText.text = FormatResult(2, BurgerPlayMode.FullBuild);

        if (panel != null) panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }

    [Header("Colors")]
    [SerializeField] private Color correctColor = new Color32(0x2E, 0x9E, 0x3F, 0xFF); // green
    [SerializeField] private Color wrongColor   = new Color32(0xD9, 0x3A, 0x2B, 0xFF); // red

    private string FormatResult(int number, BurgerPlayMode mode)
    {
        string green = ColorUtility.ToHtmlStringRGB(correctColor);
        string red   = ColorUtility.ToHtmlStringRGB(wrongColor);

        return $"Playthrough {number}\n" +
               $"<color=#{green}>{spawner.Correct(mode)} correct</color>\n" +
               $"<color=#{red}>{spawner.Wrong(mode)} wrong</color>";
    }
}