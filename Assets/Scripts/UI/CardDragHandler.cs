using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CardDragHandler : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public CardData cardData;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    private Transform _originalParent;
    private Vector3 _originalPosition;
    private int _originalSiblingIndex;

    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _originalParent = transform.parent;
        _originalPosition = transform.localPosition;
        _originalSiblingIndex = transform.GetSiblingIndex();

        // Đưa lên top để không bị che
        transform.SetParent(_canvas.transform);
        transform.SetAsLastSibling();

        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.alpha = 0.8f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition +=
            eventData.delta / _canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.alpha = 1f;

        // Tìm drop zone
        var dropZone = FindDropZone(eventData);

        if (dropZone != null)
        {
            dropZone.OnCardDropped(this);
            return;
        }

        // Không có drop zone — kiểm tra kéo ra ngoài tay không
        if (IsDraggedOutOfHand(eventData))
        {
            bool used = CardDropHandler.Instance
                            .TryUseCardNoTarget(cardData);
            if (used)
            {
                DestroyCard();
                return;
            }
        }

        ReturnToHand();
    }

    CardDropZone FindDropZone(PointerEventData eventData)
    {
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            var zone = result.gameObject.GetComponent<CardDropZone>();
            if (zone != null) return zone;
        }
        return null;
    }

    bool IsDraggedOutOfHand(PointerEventData eventData)
    {
        var handUI = HandUIManager.Instance;
        if (handUI == null) return false;

        var handRect = handUI.handContent
                             .parent
                             .GetComponent<RectTransform>();
        if (handRect == null) return false;

        return !RectTransformUtility.RectangleContainsScreenPoint(
            handRect,
            eventData.position,
            eventData.pressEventCamera);
    }

    public void ReturnToHand()
    {
        transform.SetParent(_originalParent);
        transform.SetSiblingIndex(_originalSiblingIndex);
        transform.localPosition = _originalPosition;
    }

    public void DestroyCard()
    {
        // Thông báo cho HandUIManager xóa khỏi danh sách
        HandUIManager.Instance?.RemoveCardFromHand(gameObject);
    }
}