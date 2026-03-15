using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public float smoothSpeed = 0.1f;

    public Image fillImage;
    public Gradient fillGradient;

    private Coroutine smoothCoroutine;

    public void SetSlider(float amount)
    {
        if (healthSlider == null) return;

        float clamped = Mathf.Clamp(amount, 0f, healthSlider.maxValue);

        if (clamped < healthSlider.value)
        {
            SetSliderImmediate(clamped);
            return;
        }

        SetSliderSmooth(clamped);
    }

    public void SetSliderImmediate(float amount)
    {
        if (healthSlider == null) return;

        if (smoothCoroutine != null) StopCoroutine(smoothCoroutine);
        healthSlider.value = amount;
        UpdateFillColor();
    }

    public void SetSliderSmooth(float amount)
    {
        if (healthSlider == null) return;

        if (smoothCoroutine != null) StopCoroutine(smoothCoroutine);
        smoothCoroutine = StartCoroutine(SmoothTransition(amount));
    }

    public void SetSliderMax(float amount)
    {
        if (healthSlider == null) return;

        healthSlider.maxValue = amount;
        healthSlider.value = amount;
        UpdateFillColor();
    }

    private IEnumerator SmoothTransition(float targetValue)
    {
        float startValue = healthSlider.value;
        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime / Mathf.Max(0.0001f, smoothSpeed);
            healthSlider.value = Mathf.Lerp(startValue, targetValue, time);
            UpdateFillColor();
            yield return null;
        }

        healthSlider.value = targetValue;
        UpdateFillColor();
    }

    private void UpdateFillColor()
    {
        if (fillImage == null || healthSlider == null) return;

        float t = healthSlider.maxValue > 0f ? Mathf.Clamp01(healthSlider.value / healthSlider.maxValue) : 0f;
        fillImage.color = fillGradient.Evaluate(t);
    }
}