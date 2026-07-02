using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardHoldDetector : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [HideInInspector] public CardData cardData;

    private Coroutine _holdCoroutine;
    private const float HoldTime = 1f;

    public void OnPointerDown(PointerEventData eventData)
    {
        _holdCoroutine = StartCoroutine(HoldRoutine());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_holdCoroutine != null)
        {
            StopCoroutine(_holdCoroutine);
            _holdCoroutine = null;
        }
        // Ẩn popup khi thả tay
        CardInfoPopup.Instance?.Hide();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_holdCoroutine != null)
        {
            StopCoroutine(_holdCoroutine);
            _holdCoroutine = null;
        }
        CardInfoPopup.Instance?.Hide();
    }

    IEnumerator HoldRoutine()
    {
        yield return new WaitForSeconds(HoldTime);
        CardInfoPopup.Instance?.Show(cardData);
        _holdCoroutine = null;
    }
}