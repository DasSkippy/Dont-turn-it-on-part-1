using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    public RectTransform content;

    readonly Color normalColor = new Color(0.2735849f, 0.099368095f, 0.099368095f, 1f);
    readonly Color highlightedColor = new Color(0.18867922f, 0.032929864f, 0.032929864f, 1f);
    readonly Color pressedColor = Color.black;
    readonly Color selectedLanguageColor = new Color(0.6f, 0.1f, 0.1f, 1f);

    RectTransform audioPanel, videoPanel, languagePanel, controlsPanel;

    readonly Dictionary<string, Button> languageButtons = new Dictionary<string, Button>();
    string selectedLanguage;

    bool rebinding;

    void Awake()
    {
        BuildUI();
    }

    void BuildUI()
    {
        string[] tabNames = { "Audio", "Video", "Language", "Controls" };
        float tabWidth = 160f;
        float startX = -((tabNames.Length - 1) * tabWidth) / 2f;

        for (int i = 0; i < tabNames.Length; i++)
        {
            int index = i;
            Button tab = CreateButton(content, tabNames[i], new Vector2(startX + i * tabWidth, 0f), new Vector2(150f, 34f));
            tab.onClick.AddListener(() => ShowPanel(index));
        }

        audioPanel = CreatePanel("Audio Panel");
        videoPanel = CreatePanel("Video Panel");
        languagePanel = CreatePanel("Language Panel");
        controlsPanel = CreatePanel("Controls Panel");

        BuildAudioPanel();
        BuildVideoPanel();
        BuildLanguagePanel();
        BuildControlsPanel();

        ShowPanel(0);
    }

    RectTransform CreatePanel(string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(content, false);
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -70f);
        rt.sizeDelta = new Vector2(700f, 320f);
        return rt;
    }

    void ShowPanel(int index)
    {
        audioPanel.gameObject.SetActive(index == 0);
        videoPanel.gameObject.SetActive(index == 1);
        languagePanel.gameObject.SetActive(index == 2);
        controlsPanel.gameObject.SetActive(index == 3);
    }

    // ---- Audio ----

    void BuildAudioPanel()
    {
        float master = PlayerPrefs.GetFloat("Volume_Master", 1f);
        float music = PlayerPrefs.GetFloat("Volume_Music", 1f);
        float dialogue = PlayerPrefs.GetFloat("Volume_Dialogue", 1f);

        AudioListener.volume = master;

        CreateSlider(audioPanel, "Master Volume", 0, master, 0f, 1f, v =>
        {
            PlayerPrefs.SetFloat("Volume_Master", v);
            AudioListener.volume = v;
        });
        CreateSlider(audioPanel, "Music Volume", 1, music, 0f, 1f, v => PlayerPrefs.SetFloat("Volume_Music", v));
        CreateSlider(audioPanel, "Dialogue Volume", 2, dialogue, 0f, 1f, v => PlayerPrefs.SetFloat("Volume_Dialogue", v));
    }

    // ---- Video ----

    void BuildVideoPanel()
    {
        // Brightness is prototype-only for now: it is saved but not yet wired into rendering/post-processing.
        float brightness = PlayerPrefs.GetFloat("Brightness", 0.5f);
        float sensX = PlayerPrefs.GetFloat("SensX", 50f);
        float sensY = PlayerPrefs.GetFloat("SensY", 50f);

        CreateSlider(videoPanel, "Brightness", 0, brightness, 0f, 1f, v => PlayerPrefs.SetFloat("Brightness", v));
        CreateSlider(videoPanel, "X Sensitivity", 1, sensX, 0f, 100f, v =>
        {
            PlayerPrefs.SetFloat("SensX", v);
            CameraController cam = FindFirstObjectByType<CameraController>();
            if (cam != null) cam.sensX = v;
        });
        CreateSlider(videoPanel, "Y Sensitivity", 2, sensY, 0f, 100f, v =>
        {
            PlayerPrefs.SetFloat("SensY", v);
            CameraController cam = FindFirstObjectByType<CameraController>();
            if (cam != null) cam.sensY = v;
        });
    }

    // ---- Language ----

    void BuildLanguagePanel()
    {
        string[] languages = { "English", "Spanish", "French", "German" };
        selectedLanguage = PlayerPrefs.GetString("Language", "English");

        for (int i = 0; i < languages.Length; i++)
        {
            string lang = languages[i];
            Button b = CreateButton(languagePanel, lang, new Vector2(0f, -i * 45f), new Vector2(240f, 34f));
            languageButtons[lang] = b;
            b.onClick.AddListener(() => SelectLanguage(lang));
        }

        HighlightSelectedLanguage();
    }

    void SelectLanguage(string lang)
    {
        selectedLanguage = lang;
        PlayerPrefs.SetString("Language", lang);
        HighlightSelectedLanguage();
    }

    void HighlightSelectedLanguage()
    {
        foreach (KeyValuePair<string, Button> kv in languageButtons)
        {
            ColorBlock colors = kv.Value.colors;
            colors.normalColor = kv.Key == selectedLanguage ? selectedLanguageColor : normalColor;
            kv.Value.colors = colors;
        }
    }

    // ---- Controls ----

    void BuildControlsPanel()
    {
        AddControlRow(0, "Jump", () => KeyBindings.Jump, k => KeyBindings.Jump = k);
        AddControlRow(1, "Sprint", () => KeyBindings.Sprint, k => KeyBindings.Sprint = k);
        AddControlRow(2, "Crouch", () => KeyBindings.Crouch, k => KeyBindings.Crouch = k);
        AddControlRow(3, "Interact", () => KeyBindings.Interact, k => KeyBindings.Interact = k);
    }

    void AddControlRow(int row, string label, Func<KeyCode> getter, Action<KeyCode> setter)
    {
        float y = -row * 45f;

        CreateLabel(controlsPanel, label, new Vector2(-160f, y), new Vector2(200f, 30f), TextAlignmentOptions.MidlineLeft);

        Button rebindButton = CreateButton(controlsPanel, getter().ToString(), new Vector2(140f, y), new Vector2(180f, 34f));
        TextMeshProUGUI buttonLabel = rebindButton.GetComponentInChildren<TextMeshProUGUI>();

        rebindButton.onClick.AddListener(() =>
        {
            if (rebinding) return;
            buttonLabel.text = "Press a key...";
            StartCoroutine(RebindCoroutine(setter, buttonLabel));
        });
    }

    IEnumerator RebindCoroutine(Action<KeyCode> setter, TextMeshProUGUI label)
    {
        rebinding = true;
        yield return null;

        while (true)
        {
            if (Input.anyKeyDown)
            {
                foreach (KeyCode kc in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKeyDown(kc))
                    {
                        setter(kc);
                        label.text = kc.ToString();
                        rebinding = false;
                        yield break;
                    }
                }
            }
            yield return null;
        }
    }

    // ---- UI building helpers ----

    Button CreateButton(Transform parent, string text, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(text + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = Color.white;

        Button btn = go.GetComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = highlightedColor;
        colors.pressedColor = pressedColor;
        colors.selectedColor = normalColor;
        btn.colors = colors;
        btn.targetGraphic = img;

        CreateLabel(rt, text.ToUpper(), Vector2.zero, size, TextAlignmentOptions.Center, true);

        return btn;
    }

    TextMeshProUGUI CreateLabel(Transform parent, string text, Vector2 anchoredPos, Vector2 size, TextAlignmentOptions align, bool stretch = false)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);

        if (stretch)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
        }
        else
        {
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
        }

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 20;
        tmp.color = Color.red;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = align;

        return tmp;
    }

    Slider CreateSlider(RectTransform parent, string label, int row, float value, float min, float max, Action<float> onChanged)
    {
        float y = -row * 55f;

        CreateLabel(parent, label, new Vector2(-150f, y), new Vector2(260f, 24f), TextAlignmentOptions.MidlineLeft);

        GameObject sliderGO = new GameObject(label + " Slider", typeof(RectTransform));
        RectTransform sliderRT = sliderGO.GetComponent<RectTransform>();
        sliderRT.SetParent(parent, false);
        sliderRT.anchorMin = new Vector2(0.5f, 1f);
        sliderRT.anchorMax = new Vector2(0.5f, 1f);
        sliderRT.pivot = new Vector2(0.5f, 0.5f);
        sliderRT.anchoredPosition = new Vector2(140f, y);
        sliderRT.sizeDelta = new Vector2(220f, 20f);

        Slider slider = sliderGO.AddComponent<Slider>();

        GameObject bgGO = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform bgRT = bgGO.GetComponent<RectTransform>();
        bgRT.SetParent(sliderRT, false);
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.sizeDelta = Vector2.zero;
        bgGO.GetComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 1f);

        GameObject fillAreaGO = new GameObject("Fill Area", typeof(RectTransform));
        RectTransform fillAreaRT = fillAreaGO.GetComponent<RectTransform>();
        fillAreaRT.SetParent(sliderRT, false);
        fillAreaRT.anchorMin = new Vector2(0f, 0.25f);
        fillAreaRT.anchorMax = new Vector2(1f, 0.75f);
        fillAreaRT.sizeDelta = new Vector2(-20f, 0f);
        fillAreaRT.anchoredPosition = Vector2.zero;

        GameObject fillGO = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform fillRT = fillGO.GetComponent<RectTransform>();
        fillRT.SetParent(fillAreaRT, false);
        fillRT.anchorMin = Vector2.zero;
        fillRT.anchorMax = Vector2.one;
        fillRT.sizeDelta = Vector2.zero;
        fillGO.GetComponent<Image>().color = new Color(0.65f, 0.1f, 0.1f, 1f);

        GameObject handleAreaGO = new GameObject("Handle Slide Area", typeof(RectTransform));
        RectTransform handleAreaRT = handleAreaGO.GetComponent<RectTransform>();
        handleAreaRT.SetParent(sliderRT, false);
        handleAreaRT.anchorMin = Vector2.zero;
        handleAreaRT.anchorMax = Vector2.one;
        handleAreaRT.sizeDelta = new Vector2(-20f, 0f);

        GameObject handleGO = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform handleRT = handleGO.GetComponent<RectTransform>();
        handleRT.SetParent(handleAreaRT, false);
        handleRT.anchorMin = new Vector2(0f, 0f);
        handleRT.anchorMax = new Vector2(0f, 1f);
        handleRT.sizeDelta = new Vector2(16f, 0f);
        handleGO.GetComponent<Image>().color = Color.white;

        slider.targetGraphic = handleGO.GetComponent<Image>();
        slider.fillRect = fillRT;
        slider.handleRect = handleRT;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = value;

        slider.onValueChanged.AddListener(v => onChanged(v));

        return slider;
    }
}
