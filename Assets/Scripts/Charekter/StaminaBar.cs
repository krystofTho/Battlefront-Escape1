using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    public Slider staminaSlider;
    public float smoothSpeed = 0.1f;

    private Coroutine smoothCoroutine;

    public void SetSlider(float amount)
    {
        if (smoothCoroutine != null)
            StopCoroutine(smoothCoroutine);

        smoothCoroutine = StartCoroutine(SmoothTransition(amount));
    }

    public void SetSliderMax(float amount)
    {
        staminaSlider.maxValue = amount;
        staminaSlider.value = amount;
    }

    private IEnumerator SmoothTransition(float targetValue)
    {
        float startValue = staminaSlider.value;

        float time = 0f;
        while (time < 1f)
        {
            time += Time.deltaTime / smoothSpeed;
            staminaSlider.value = Mathf.Lerp(startValue, targetValue, time);
            yield return null;
        }

        staminaSlider.value = targetValue;
    }
}