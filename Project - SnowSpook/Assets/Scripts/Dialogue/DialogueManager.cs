using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI References")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Typewriter Settings")]
    [SerializeField] private float typingSpeed = 0.03f;

    private Coroutine activeRoutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        dialogueBox.SetActive(false);
    }

    public void StartDialogue(string[] lines, float displayDuration = 3f)
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(PlayLines(lines, displayDuration));
    }

    private IEnumerator PlayLines(string[] lines, float duration)
    {
        dialogueBox.SetActive(true);

        foreach (string line in lines)
        {
            dialogueText.text = "";

            foreach (char letter in line.ToCharArray())
            {
                dialogueText.text += letter;
                yield return new WaitForSeconds(typingSpeed);
            }

            yield return new WaitForSeconds(duration);
        }

        dialogueBox.SetActive(false);
        activeRoutine = null;
    }
}
