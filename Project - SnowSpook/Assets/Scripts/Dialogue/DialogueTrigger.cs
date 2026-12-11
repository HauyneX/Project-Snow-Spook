using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [TextArea(2, 5)]
    [SerializeField] private string[] dialogueLines;
    [SerializeField] private float timePerLine = 3f;

    public void TriggerDialogue()
    {
        DialogueManager.Instance.StartDialogue(dialogueLines, timePerLine);
    }
}
