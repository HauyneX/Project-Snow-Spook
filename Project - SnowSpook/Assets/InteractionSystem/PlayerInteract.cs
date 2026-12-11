using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInteract : MonoBehaviour
{
    public Camera cam;
    [SerializeField] private float distance = 3f;
    [SerializeField] private PlayerUI playerUI;
    [SerializeField] private InputActionReference interactAction;
    private void OnEnable()
    {
        interactAction.action.Enable();
    }
    private void OnDisable()
    {
        interactAction.action.Disable();
    }
    void Update()
    {
        playerUI.UpdateText(string.Empty);
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, distance))
        {
            Interactable interactable = hitInfo.collider.GetComponent<Interactable>();
            if (interactable != null)
            {
                playerUI.UpdateText(interactable.promptMessage);

                if (interactAction.action.WasPressedThisFrame())
                {
                    interactable.BaseInteract();
                }

                if (interactAction.action.IsPressed())
                {
                    interactable.BaseInteractHeld();
                }
            }
        }
    }
}