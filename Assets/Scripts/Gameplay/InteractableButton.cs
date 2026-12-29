using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractableButton : MonoBehaviour, IInteractableObject
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    public void Interact()
    {
        _button.onClick.Invoke();
    }

    public void OnHover()
    {
        // TODO: emit events?
        InputManager.Instance.SetSelectedGameObjectOnUI(gameObject);
    }

    public void OnHoverExit()
    {
        if (EventSystem.current.currentSelectedGameObject == gameObject)
        {
            InputManager.Instance.SetSelectedGameObjectOnUI(null);
        }
    }

    public bool IsFocusable()
    {
        return true;
    }

    public Vector3 GetScreenPosition ()
    {
        RectTransform rect = GetComponent<RectTransform>();
        Canvas canvas = rect.GetComponentInParent<Canvas>();

        bool useWorldCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay;
        Camera uiCamera = useWorldCamera ? canvas.worldCamera : null;

        return RectTransformUtility.WorldToScreenPoint(uiCamera, rect.position);
    }
}
