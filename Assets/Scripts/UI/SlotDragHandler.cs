using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotDragHandler : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public SlotPosition slotPosition;

    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;
    private Canvas _canvas;
    private Vector2 _originalPos;
    private Transform _originalParent;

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
        // Chỉ cho kéo nếu đang lượt player và chưa swap
        if (BattleManager.Instance.currentState != BattleManager.GameState.PlayerTurn)
        {
            eventData.pointerDrag = null;
            return;
        }
        if (BattleManager.Instance.player.hasSwappedThisTurn)
        {
            Debug.Log("Đã đổi vị trí lượt này rồi!");
            eventData.pointerDrag = null;
            return;
        }
        // Chỉ cho kéo từ dự bị
        if (slotPosition == SlotPosition.Main)
        {
            eventData.pointerDrag = null;
            return;
        }

        _originalPos = _rectTransform.anchoredPosition;
        _originalParent = transform.parent;

        // Chuyển lên Canvas để kéo tự do
        transform.SetParent(_canvas.transform);
        _canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition +=
            eventData.delta / _canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Trả về vị trí cũ nếu không drop đúng chỗ
        transform.SetParent(_originalParent);
        _rectTransform.anchoredPosition = _originalPos;
        _canvasGroup.blocksRaycasts = true;
    }
}