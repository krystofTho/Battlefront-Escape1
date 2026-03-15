using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator buttonAnimator;
    [SerializeField] private string hoverTrigger = "PlayHover";
    [SerializeField] private string exitTrigger = "PlayExit";

    private static readonly int HoverHash = Animator.StringToHash("PlayHover");
    private static readonly int ExitHash = Animator.StringToHash("PlayExit");

    private bool isHovered;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonAnimator == null) return;
        isHovered = true;

        buttonAnimator.ResetTrigger(exitTrigger);
        buttonAnimator.SetTrigger(hoverTrigger);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ForceExit();
    }

    private void OnDisable()
    {
        ForceExit();
        isHovered = false;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ForceExit();
            isHovered = false;
        }
    }

    private void ForceExit()
    {
        if (buttonAnimator == null) return;
        if (!isHovered) return;

        isHovered = false;

        buttonAnimator.ResetTrigger(hoverTrigger);
        buttonAnimator.SetTrigger(exitTrigger);
    }
}
