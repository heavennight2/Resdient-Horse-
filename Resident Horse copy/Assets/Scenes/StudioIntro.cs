
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class StudioIntro : MonoBehaviour
{
    public GameObject introPanel;
    public GameObject titlePanel;

    public AudioSource introSound;
    public AudioSource titleSound;

    public float fadeDuration = 1.5f;
    public float holdDuration = 2f;

    public string nextScene = "Mansion";

    private CanvasGroup introGroup;
    private bool titleReady = false;

    void Start()
    {
        Time.timeScale = 1f;

        introPanel.SetActive(true);
        titlePanel.SetActive(false);

        introGroup = introPanel.GetComponent<CanvasGroup>();

        if (introGroup == null)
            introGroup = introPanel.AddComponent<CanvasGroup>();

        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        introGroup.alpha = 0f;

        if (introSound != null)
            introSound.Play();

        yield return StartCoroutine(Fade(0f, 1f));

        yield return new WaitForSecondsRealtime(holdDuration);

        yield return StartCoroutine(Fade(1f, 0f));

        introPanel.SetActive(false);
        titlePanel.SetActive(true);

        if (titleSound != null)
            titleSound.Play();

        yield return new WaitForSecondsRealtime(0.5f);

        titleReady = true;
    }

    void Update()
    {
        if (!titleReady)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            titleReady = false;
            SceneManager.LoadScene(nextScene);
        }
    }

    IEnumerator Fade(float from, float to)
    {
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;

            introGroup.alpha = Mathf.Lerp(
                from, to, timer / fadeDuration);

            yield return null;
        }

        introGroup.alpha = to;
    }
}
