using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MoonLight : MonoBehaviour
{
    private Light2D _light2D;

    public void Awake()
    {
        _light2D = GetComponent<Light2D>();

        AnimateIntensityFlicker();
    }

    private void AnimateIntensityFlicker ()
    {
        // Animation params
        float duration = Random.Range(0.5f, 3.0f);
        float targetIntensity = Random.Range(0.1f, 1.0f);

        DOTween.To(
            () => _light2D.intensity, t => _light2D.intensity = t, targetIntensity, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(1, LoopType.Yoyo)
            .OnComplete(() => AnimateIntensityFlicker());
    }
}
