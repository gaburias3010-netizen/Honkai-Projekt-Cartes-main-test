using UnityEngine;

public enum DropZoneType
{
    BattleField,
    EnemyMain,
    EnemyReserveLeft,
    EnemyReserveRight,
    PlayerMain,
    PlayerReserveLeft,
    PlayerReserveRight,
}

public class CardDropZone : MonoBehaviour
{
    public DropZoneType zoneType;

    public void OnCardDropped(CardDragHandler dragHandler)
    {
        var card = dragHandler.cardData;
        if (card == null) return;

        bool used = CardDropHandler.Instance.TryUseCard(card, zoneType);

        if (used)
            dragHandler.DestroyCard();
        else
            dragHandler.ReturnToHand();
    }
}