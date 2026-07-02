using UnityEngine;

public class BattleFieldUI : MonoBehaviour
{
    public static BattleFieldUI Instance { get; private set; }

    [Header("Player Slots")]
    public CharacterSlotUI playerSlotMain;
    public CharacterSlotUI playerSlotLeft;
    public CharacterSlotUI playerSlotRight;

    [Header("Enemy Slots")]
    public CharacterSlotUI enemySlotMain;
    public CharacterSlotUI enemySlotLeft;
    public CharacterSlotUI enemySlotRight;

    [Header("References")]
    public BattleManager battleManager;

    void Awake()
    {
        Instance = this;
    }

    public void RefreshAll()
    {
        RefreshPlayer();
        RefreshEnemy();
    }

    public void RefreshPlayer()
    {
        SetupSlot(playerSlotMain, battleManager.player.mainCharacter);
        SetupSlot(playerSlotLeft, battleManager.player.reserveLeft);
        SetupSlot(playerSlotRight, battleManager.player.reserveRight);
    }

    public void RefreshEnemy()
    {
        SetupSlot(enemySlotMain, battleManager.enemy.mainCharacter);
        SetupSlot(enemySlotLeft, battleManager.enemy.reserveLeft);
        SetupSlot(enemySlotRight, battleManager.enemy.reserveRight);
    }

    void SetupSlot(CharacterSlotUI slot, CharacterInstance character)
    {
        if (slot == null) return;
        if (character == null || character.isDead)
            slot.SetEmpty();
        else
            slot.Setup(character);
    }

    public void UpdatePlayerHP()
    {
        playerSlotMain?.UpdateHP();
        playerSlotLeft?.UpdateHP();
        playerSlotRight?.UpdateHP();
    }

    public void UpdateEnemyHP()
    {
        enemySlotMain?.UpdateHP();
        enemySlotLeft?.UpdateHP();
        enemySlotRight?.UpdateHP();
    }

    public void RefreshQTEButtons()
    {
        playerSlotLeft?.RefreshQTEButton();
        playerSlotRight?.RefreshQTEButton();
    }

    // Cập nhật nút Ultimate
    public void RefreshUltimateButtons()
    {
        playerSlotMain?.RefreshUltimateButton();
    }
}