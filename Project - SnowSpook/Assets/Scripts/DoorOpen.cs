using UnityEngine;

public class DoorOpen : Interactable
{
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    protected override void Interact()
    {
        animator.SetBool("DoorOpen", !animator.GetBool("DoorOpen"));
    }
}
