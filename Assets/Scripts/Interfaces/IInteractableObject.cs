using UnityEngine;

public interface IInteractableObject
{
    GameObject gameObject { get; }

    public void Interact();

    public void OnHover();

    public void OnHoverExit();

    public bool IsFocusable();

    public Vector3 GetScreenPosition();
}
