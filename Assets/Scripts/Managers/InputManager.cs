using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InputManager : Manager<InputManager>
{
    public InputContext CurrentContext { get; set; }
    public InputMode CurrentMode { get; private set; }

    public bool isInputAllowed = true;
    private bool _isSubscribed;
    private bool _isNavigating;

    private PlayerControls _controls;
    private IInteractableObject focusObject;
    private IInteractableObject previousFocusObject;
    private GameObject lastUISelectedObject;
    private List<IInteractableObject> focusableObjects = new();

    protected override IEnumerator InitializeSpecifics()
    {
        previousFocusObject = null;
        lastUISelectedObject = null;

        if (_controls == null)
        {
            _controls = new PlayerControls();
            SubscribeToInputEvents();
        }

        _controls.Gameplay.Enable();
        focusableObjects.Clear();

        SceneManager.sceneUnloaded += OnSceneUnloaded;

        return base.InitializeSpecifics();
    }

    private void SubscribeToInputEvents()
    {
        if (_controls == null | _isSubscribed) return;

        _controls.Gameplay.Click.started += HandleClickStarted;
        _controls.Gameplay.Click.performed += HandleClickPerformed;
        _controls.Gameplay.Click.canceled += HandleClickCanceled;

        _controls.Gameplay.Point.performed += HandleMouseMove;

        _controls.Gameplay.Navigate.performed += HandleNavigate;
        _controls.Gameplay.Navigate.canceled += HandleNavigateCancel;
        _controls.Gameplay.Submit.performed += HandleSubmit;

        _controls.UI.Navigate.performed += HandleUINavigate;

        Messenger<InputMode>.AddListener(GameEvent.INPUT_MODE_CHANGED, HandleInputModeChange);

        _isSubscribed = true;
    }

    private void UnsubscribeToInputEvents()
    {
        if (_controls == null | !_isSubscribed) return;

        _controls.Gameplay.Click.started -= HandleClickStarted;
        _controls.Gameplay.Click.performed -= HandleClickPerformed;
        _controls.Gameplay.Click.canceled -= HandleClickCanceled;

        _controls.Gameplay.Point.performed -= HandleMouseMove;

        _controls.Gameplay.Navigate.performed -= HandleNavigate;
        _controls.Gameplay.Navigate.canceled -= HandleNavigateCancel;
        _controls.Gameplay.Submit.performed -= HandleSubmit;

        _controls.UI.Navigate.performed -= HandleUINavigate;

        Messenger<InputMode>.RemoveListener(GameEvent.INPUT_MODE_CHANGED, HandleInputModeChange);

        _isSubscribed = false;
    }

    public void OnEnable()
    {
        if (_controls != null)
        {
            SubscribeToInputEvents();
            _controls.Gameplay.Enable();
        }
    }

    public void OnDisable()
    {
        if (_controls != null)
        {
            UnsubscribeToInputEvents();
            _controls.Gameplay.Disable();
        }
    }

    private void OnSceneUnloaded(Scene current)
    {
        ClearFocusableObjects();
    }

    private void Update()
    {
        if (CurrentMode == InputMode.Mouse) return;

        if (Mouse.current == null) return;

        // Workaround to detect device changes independently of Unity input system emitting events
        bool hasMouseMoved = Mouse.current.delta.ReadValue() != Vector2.zero;
        bool hasMouseButtonClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if (hasMouseMoved || hasMouseButtonClicked)
        {
            SetCurrentInputMode(InputMode.Mouse);
            Messenger<InputMode>.Broadcast(GameEvent.INPUT_MODE_CHANGED, CurrentMode);
        }
    }

    public void SetInputContext (InputContext newContext)
    {
        // Reset any active EventSystem current selection
        EventSystem.current.SetSelectedGameObject(null);
        lastUISelectedObject = null;

        if (newContext == InputContext.Gameplay)
        {
            _controls.UI.Disable();
            _controls.Gameplay.Enable();
        }

        if (newContext == InputContext.UI)
        {
            _controls.UI.Enable();
            _controls.Gameplay.Disable();
        }

        CurrentContext = newContext;
    }

    public void ClearFocusableObjects()
    {
        focusableObjects.Clear();
        previousFocusObject = null;
        focusObject = null;
        lastUISelectedObject = null;
    }

    public void AddFocusableObject(IInteractableObject interactableObject)
    {
        if (!focusableObjects.Contains(interactableObject))
        {
            focusableObjects.Add(interactableObject);
        }
    }

    public void RemoveFocusableObject(IInteractableObject interactableObject)
    {
        focusableObjects.Remove(interactableObject);
    }

    private void HandleInputModeChange(InputMode newMode)
    {
        // Don't execute the workaround when in UI Context, as it is handled by Unity's UI EventSystem
        if (CurrentContext != InputContext.UI) return;
        
        // Workaround for getting focus back on keyboard/gamepad inputs after mouse inputs unfocus elements handled by the Unity's EventSystem
        if (newMode == InputMode.Keyboard)
        {
            if (EventSystem.current.currentSelectedGameObject == null || !EventSystem.current.currentSelectedGameObject.activeInHierarchy)
            {
                GameObject selected = lastUISelectedObject == null? EventSystem.current.firstSelectedGameObject : lastUISelectedObject;
                if (selected == null || !selected.activeInHierarchy)
                {
                    Selectable[] selectables = FindObjectsByType<Selectable>(FindObjectsSortMode.None);
                    selected = selectables.FirstOrDefault((s) => s.IsInteractable() && s.isActiveAndEnabled).gameObject;
                }

                if (selected != null) EventSystem.current.SetSelectedGameObject(selected);
            }
        }
    }

    private void HandleNavigate(InputAction.CallbackContext context)
    {
        SetCurrentDevice(context.control.device);

        if (CurrentContext != InputContext.Gameplay) return;

        if (!isInputAllowed) return;

        Vector2 direction = context.ReadValue<Vector2>();

        if (CurrentMode == InputMode.Gamepad)
        {
            // Prevent sequential direction inputs on gamepads
            if (direction.magnitude < 0.5f)
            {
                _isNavigating = false;
                return;
            }
            if (_isNavigating) return;

            _isNavigating = true;
        } else _isNavigating = false;

        NavigateFocus(direction);
    }

    private void HandleNavigateCancel(InputAction.CallbackContext context)
    {
        _isNavigating = false;
    }

    private void NavigateFocus(Vector2 direction)
    {
        bool isFirstFocus = focusObject == null && previousFocusObject == null;

        if (isFirstFocus)
        {
            IInteractableObject interactable = GameplayManager.Instance.GetFirstFocusableObject();
            if (interactable != null) SetFocus(interactable);

            return;
        }

        IInteractableObject nextInteractable = null;
        float bestScore = float.MaxValue;

        IInteractableObject currentInteractable = focusObject != null? focusObject : previousFocusObject;

        if (currentInteractable == null) return;

        GameObject currentFocusObject = currentInteractable.gameObject;
        foreach (IInteractableObject interactable in focusableObjects)
        {
            GameObject interactableObject = interactable.gameObject;

            if (!interactable.IsFocusable() || currentFocusObject == interactableObject) continue;

            Vector2 offset = interactable.GetScreenPosition() - currentInteractable.GetScreenPosition();
            float dot = Vector2.Dot(direction.normalized, offset.normalized);

            if (dot < 0.5f) continue;

            float score = offset.magnitude / dot;

            if (score < bestScore)
            {
                bestScore = score;
                nextInteractable = interactable;
            }
        }

        if (nextInteractable != null) SetFocus(nextInteractable);
    }

    private void HandleMouseMove(InputAction.CallbackContext context)
    {
        // Debug.Log("Mouse performed");
        SetCurrentInputMode(InputMode.Mouse);

        RaycastHit2D hit = GetRaycastHitFromMouse();

        if (hit && isInputAllowed)
        {
            UnityEngine.GameObject hitObject = hit.transform.gameObject;

            // Debug.Log($"Object hit {hitObject.name}");

            IInteractableObject interactable = hitObject.GetComponent<IInteractableObject>();

            if (interactable == null) RemoveFocus();
            else SetFocus(interactable);

        } else RemoveFocus();
    }

    private void HandleSubmit(InputAction.CallbackContext context)
    {
        SetCurrentDevice(context.control.device);
        if (focusObject == null || !(focusObject as UnityEngine.Object)) return;

        focusObject.Interact();
    }

    private void HandleClickStarted(InputAction.CallbackContext context)
    {
        // Debug.Log($"click started {context.interaction.GetType().Name}");
        // Debug.Log("Click started");

        // TODO: probably click start sound?
    }

    private void HandleClickCanceled(InputAction.CallbackContext context)
    {
        
    }

    private void HandleClickPerformed(InputAction.CallbackContext context)
    {
        SetCurrentInputMode(InputMode.Mouse);

        if (!isInputAllowed) return;

        // Debug.Log("Click performed");

        RaycastHit2D hit = GetRaycastHitFromMouse();

        if (hit)
        {
            UnityEngine.GameObject hitObject = hit.transform.gameObject;

            // Debug.Log($"Object hit {hitObject.name}");

            IInteractableObject interactable = hitObject.GetComponent<IInteractableObject>();
            if (interactable != null) interactable.Interact();
        }
    }

    public void SetFocus(IInteractableObject interactable)
    {
        if (!isInputAllowed) return;

        if (focusObject != null && focusObject != interactable) RemoveFocus();

        focusObject = interactable;
        focusObject.OnHover();
    }

    public void SetFocusToLastFocused()
    {
        if (previousFocusObject == null) return;

        // Don't focus objects if player is making inputs with mouse
        if (CurrentMode == InputMode.Mouse) return;

        SetFocus(previousFocusObject);
    }

    public void RemoveFocus()
    {
        // Workaround for checking an Interface for null
        if (focusObject == null || !(focusObject as UnityEngine.Object)) return;

        previousFocusObject = focusObject;

        focusObject.OnHoverExit();
        focusObject = null;

        if (CurrentContext == InputContext.Gameplay) SetSelectedGameObjectOnUI(null);
    }

    public void SetSelectedGameObjectOnUI(GameObject selected)
    {
        if (CurrentMode == InputMode.Mouse) return;

        EventSystem.current.SetSelectedGameObject(selected);
        if (selected != null) lastUISelectedObject = selected;
    }

    public void HandleUINavigate(InputAction.CallbackContext context)
    {
        SetCurrentDevice(context.control.device);
    }

    public RaycastHit2D GetRaycastHitFromMouse ()
    {
        Vector2 mousePosition = GetMousePosition();

        Ray _ray = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(_ray);

        return hit;
    }

    public Vector2 GetMousePosition()
    {
        Vector2 mousePosition = _controls.Gameplay.Point.ReadValue<Vector2>();

        return mousePosition;
    }

    private void SetCurrentDevice(InputDevice device)
    {
        InputMode mode = CurrentMode;

        if (device is Gamepad) mode = InputMode.Gamepad;
        if (device is Keyboard) mode = InputMode.Keyboard;
        if (device is Mouse) mode = InputMode.Mouse;

        if (mode != CurrentMode) SetCurrentInputMode(mode);
    }

    private void SetCurrentInputMode(InputMode mode)
    {
        if (CurrentMode == mode) return;

        CurrentMode = mode;
        Messenger<InputMode>.Broadcast(GameEvent.INPUT_MODE_CHANGED, CurrentMode);
        // Debug.Log("Current input mode: " + CurrentMode);
    }
}

public enum InputContext
{
    Gameplay,
    UI
}

public enum InputMode
{
    Mouse,
    Keyboard,
    Gamepad
}
