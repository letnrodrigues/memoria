using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.Rendering.Universal;

public class Card : MonoBehaviour, IInteractableObject
{
    [SerializeField] private UnityEngine.GameObject cardBack;
    [SerializeField] private UnityEngine.GameObject HoverLightObject;
    [SerializeField] private UnityEngine.GameObject MatchLightObject;

    public int id { get; private set; }
    public bool isMatched = false;
    public bool isHidden = true;

    private bool _isHover = false;
    private bool _isAnimating = false;
    private bool _isLocked = false;

    private Light2D HoverLight;
    private Light2D MatchLight;

    void Awake()
    {
        HoverLight = HoverLightObject.GetComponent<Light2D>();
        MatchLight = MatchLightObject.GetComponent<Light2D>();
    }

    public void Interact()
    {
        if (_isAnimating) return;
        if (_isLocked) return;

        this.OnSubmit();
    }

    public void OnHover()
    {
        // only hover when it's hidden
        if (!isHidden) return;
        if (_isLocked) return;

        if (_isHover) return;

        _isHover = true;

        float duration = 0.2f;
        float targetIntensity = 0.5f;
        DOTween.To(
            () => 0.0f, t => HoverLight.intensity = t * targetIntensity, 1.0f, duration)
            .SetEase(Ease.InOutSine);
    }

    public void OnHoverExit()
    {
        _isHover = false;

        float duration = 0.2f;
        float baseIntensity = HoverLight.intensity;
        DOTween.To(
            () => 0.0f, t => HoverLight.intensity = (1.0f - t) * baseIntensity, 1.0f, duration)
            .SetEase(Ease.InOutSine);
    }

    public void OnSubmit()
    {
        Messenger<Card>.Broadcast(GameEvent.CARD_SELECTED, this);
    }

    public bool IsFocusable()
    {
        if (isMatched) return false;
        if (_isAnimating) return false;
        if (_isLocked) return false;

        return true;
    }

    public Vector3 GetScreenPosition()
    {
        return Camera.main.WorldToScreenPoint(transform.position);
    }

    public void Lock()
    {
        _isLocked = true;
    }

    public void Unlock()
    {
        _isLocked = false;
    }

    public void InitializeCard(int newId, Sprite image)
    {
        id = newId;
        GetComponent<SpriteRenderer>().sprite = image;
        isMatched = false;
    }

    public void Show()
    {
        AudioManager.Instance.PlaySound("card-flip1");

        float currentAngle = this.transform.rotation.eulerAngles.y;
        float targetAngle = 180.0f;

        _animateRotation(currentAngle, targetAngle);

        isHidden = false;
    }

    public void Hide()
    {
        AudioManager.Instance.PlaySound("card-flip2");

        float currentAngle = this.transform.rotation.eulerAngles.y;
        float targetAngle = 0.0f;

        _animateRotation(currentAngle, targetAngle);

        isHidden = true;
    }

    public void animateMatchShine()
    {
        float targetIntensity = 1.0f;

        Tween fadeIn = DOTween.To(
            () => 0.0f, t => MatchLight.intensity = t * targetIntensity, 1.0f, 0.1f)
            .SetEase(Ease.InCubic);

        Tween fadeOut = DOTween.To(
            () => 0.0f, t => MatchLight.intensity = (1.0f - t) * targetIntensity, 1.0f, 0.25f)
            .SetEase(Ease.OutQuad);


        DOTween.Sequence().Append(fadeIn).Append(fadeOut);
    }

    private void _animateRotation (float startAngle, float endAngle)
    {
        // Set the card to the start angle if, for some reason, it wasn't
        Vector3 startRotation = this.transform.rotation.eulerAngles;
        startRotation.y = startAngle;
        this.transform.rotation = Quaternion.Euler(startRotation);

        _isAnimating = true;

        // Animation params
        float duration = 0.5f;
        float intensity = UnityEngine.Random.Range(2.0f, 15.0f) * Utils.GetRandomSign(); // get a random intensity and direction for the slight x/z movement during flip
        float randomDirection = Utils.GetRandomSign(); // get a random direction for the card flip animation

        DOTween.To(
            () => 0.0f, t => transform.rotation = _getProgressRotation(startAngle, endAngle, t, intensity, randomDirection), 1.0f, duration)
            .SetEase(Ease.InOutSine)
            .OnComplete(() => _isAnimating = false);
    }

    private Quaternion _getProgressRotation (float yAngleStart, float yAngleEnd, float t, float intensity, float randomDirection)
    {
        float yCurrent = ((yAngleEnd - yAngleStart) * t + yAngleStart) * randomDirection;

        // Calculate a small tilt consdering t is 0 <= t <= 1.0; Adjust through intensity factor
        float tiltCurrentAngle = (0.5f - Math.Abs(t - 0.5f)) * intensity;

        Quaternion rotation = Quaternion.Euler(new Vector3(tiltCurrentAngle, yCurrent, tiltCurrentAngle));
        return rotation;
    }
}
