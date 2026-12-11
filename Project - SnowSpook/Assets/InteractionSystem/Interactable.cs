using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string promptMessage;

    // Called once on the frame the interact button is first pressed.
    // This is what all existing one-click interactables already override - unchanged.
    public void BaseInteract()
    {
        if (Time.timeScale == 0) return;
        Interact();
    }

    protected virtual void Interact()
    {
    }

    // Called every frame the interact button is held down (including the first frame).
    // Only override this for things that need continuous hold behavior, like a valve.
    // One-click interactables can ignore this entirely.
    public void BaseInteractHeld()
    {
        if (Time.timeScale == 0) return;
        InteractHeld();
    }

    protected virtual void InteractHeld()
    {
    }
}