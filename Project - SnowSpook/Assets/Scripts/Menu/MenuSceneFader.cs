using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneFader : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private string gameSceneName = "CabinScene";

    [Header("Optional Audio Fade")]
    [SerializeField] private AudioSource menuAudio;

    private bool isTransitioning;

    public void StartGame()
    {
        if (isTransitioning) return;
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        isTransitioning = true;
        fadeOverlay.blocksRaycasts = true;

        float startVolume = menuAudio != null ? menuAudio.volume : 0f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            fadeOverlay.alpha = t;

            if (menuAudio != null)
            {
                menuAudio.volume = Mathf.Lerp(startVolume, 0f, t);
            }

            yield return null;
        }

        fadeOverlay.alpha = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}
