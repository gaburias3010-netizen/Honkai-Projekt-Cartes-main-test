using UnityEngine;
using UnityEngine.EventSystems;

public class SlotDropZone : MonoBehaviour, IDropHandler
{
    public SlotPosition slotPosition;

    public void OnDrop(PointerEventData eventData)
    {
        // Lấy object đang được kéo
        var dragged = eventData.pointerDrag;
        if (dragged == null) return;

        var dragSlot = dragged.GetComponent<SlotDragHandler>();
        if (dragSlot == null) return;

        // Chỉ cho kéo từ dự bị lên chính
        if (slotPosition != SlotPosition.Main) return;
        if (dragSlot.slotPosition == SlotPosition.Main) return;

        // Gọi swap
        bool isLeft = dragSlot.slotPosition == SlotPosition.ReserveLeft;
        BattleManager.Instance.PlayerSwap(isLeft);
    }
}