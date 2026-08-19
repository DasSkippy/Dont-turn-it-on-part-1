using System.Collections;
using UnityEngine;
using TMPro;

public class ChatManager : MonoBehaviour
{
    public GameObject chat;
    public GameObject background;
    public GameObject chatText;

    public CanvasGroup chatCanvasGroup;

    public static ChatManager Instance { get; private set; }

    public float displayTime = 5f;
    public float fadeDuration = 1f;

    private Coroutine chatCoroutine;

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

    public void Tellraw(string name, string text, MyColor color)
    {
        GameObject newChat = Instantiate(chatText, background.transform, false);
        TextMeshProUGUI textMesh = newChat.GetComponent<TextMeshProUGUI>();
        textMesh.text = name + ": " + text;
        textMesh.color = TitleManager.Instance.GetColor(color);
        ActivateChat();
    }

    private void ActivateChat()
    {
        // Restart the timer whenever a new chat appears
        if (chatCoroutine != null)
            StopCoroutine(chatCoroutine);

        chat.SetActive(true);
        chatCanvasGroup.alpha = 1f;

        chatCoroutine = StartCoroutine(FadeChat());
    }

    private IEnumerator FadeChat()
    {
        // Stay fully visible
        yield return new WaitForSeconds(displayTime);

        // Fade out
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            chatCanvasGroup.alpha = Mathf.Lerp(
                1f,
                0f,
                elapsed / fadeDuration
            );

            yield return null;
        }

        chatCanvasGroup.alpha = 0f;
        chat.SetActive(false);

        chatCoroutine = null;
    }
}