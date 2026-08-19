using UnityEngine;
using TMPro;
using System.Collections;

public enum MyColor
{
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Purple,
    White,
    Black,
    Salmon,
    Dark_Gray
}

public class TitleManager : MonoBehaviour
{
    public static TitleManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI titleText;

    private Coroutine displayCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("test");
            DisplayTitle("DONT TURN IT ON",
                MyColor.Red);
        }
    }

    public void DisplayTitle(
        string text,
        MyColor color,
        float length = 4f,
        float fadeInDuration = 0.4f,
        float fadeOutDuration = 1f,
        float size = 36f)
    {
        if (displayCoroutine != null)
            StopCoroutine(displayCoroutine);

        displayCoroutine = StartCoroutine(
            DisplayTitleRoutine(
                text,
                size,
                color,
                length,
                fadeInDuration,
                fadeOutDuration
            )
        );
    }

    private IEnumerator DisplayTitleRoutine(
        string text,
        float size,
        MyColor color,
        float length,
        float fadeInDuration,
        float fadeOutDuration)
    {
        titleText.text = text;
        titleText.fontSize = size;

        Color chosenColor = GetColor(color);

        // Start invisible
        chosenColor.a = 0f;
        titleText.color = chosenColor;

        // Fade in
        if (fadeInDuration > 0f)
        {
            float elapsed = 0f;

            while (elapsed < fadeInDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.Clamp01(elapsed / fadeInDuration);
                t = Mathf.SmoothStep(0f, 1f, t);

                chosenColor.a = t;
                titleText.color = chosenColor;

                yield return null;
            }
        }

        // Fully visible
        chosenColor.a = 1f;
        titleText.color = chosenColor;

        // Stay visible
        yield return new WaitForSeconds(length);

        // Fade out
        if (fadeOutDuration > 0f)
        {
            float elapsed = 0f;

            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.Clamp01(elapsed / fadeOutDuration);
                t = Mathf.SmoothStep(0f, 1f, t);

                chosenColor.a = 1f - t;
                titleText.color = chosenColor;

                yield return null;
            }
        }

        // Fully invisible
        chosenColor.a = 0f;
        titleText.color = chosenColor;

        displayCoroutine = null;
    }

    private Color HexToColor(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }

    public Color GetColor(MyColor color)
    {
        switch (color)
        {
            case MyColor.Red:
                return HexToColor("#B70000");

            case MyColor.Orange:
                return HexToColor("#B76300");

            case MyColor.Yellow:
                return HexToColor("#E3CB00");

            case MyColor.Green:
                return HexToColor("#06CB00");

            case MyColor.Blue:
                return HexToColor("#005DEA");

            case MyColor.Purple:
                return HexToColor("#BE00E9");

            case MyColor.White:
                return HexToColor("#FFFFFF");

            case MyColor.Black:
                return HexToColor("#383838");

            case MyColor.Salmon:
                return HexToColor("#FF7573");

            case MyColor.Dark_Gray:
                return HexToColor("#767676");

            default:
                return Color.white;
        }
    }
}