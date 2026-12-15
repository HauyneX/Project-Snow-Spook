using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class SceneFadeIn : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Audio Mixer Fade")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string volumeParameter = "MasterVolume";
    [SerializeField, Range(0.0001f, 1f)] private float targetLinearVolume = 1f;

    private void Start()
    {
        StartCoroutine(FadeFromBlack());
    }

    private void Awake()
    {
        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 1f;
            fadeOverlay.blocksRaycasts = true;
        }

        if (audioMixer != null)
        {
            audioMixer.SetFloat(volumeParameter, -80f);
        }
    }


    private IEnumerator FadeFromBlack()
    {
        fadeOverlay.alpha = 1f;
        fadeOverlay.blocksRaycasts = true;
        SetMixerVolume(0.0001f);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            fadeOverlay.alpha = 1f - t;
            SetMixerVolume(Mathf.Lerp(0.0001f, targetLinearVolume, t));

            yield return null;
        }

        fadeOverlay.alpha = 0f;
        fadeOverlay.blocksRaycasts = false;
        SetMixerVolume(targetLinearVolume);
    }

    private void SetMixerVolume(float linear)
    {
        if (audioMixer == null) return;
        float clamped = Mathf.Clamp(linear, 0.0001f, 1f);
        audioMixer.SetFloat(volumeParameter, Mathf.Log10(clamped) * 20f);
    }
}
