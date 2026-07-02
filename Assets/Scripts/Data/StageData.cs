using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageData", menuName = "Game/Stage Data")]
public class StageData : ScriptableObject
{
    public string stageName;
    public int chapterIndex;
    public int stageIndex;
    public bool isTutorial;

    [Header("Enemy Deck")]
    public CardData[] enemyCards;

    [Header("Background")]
    public Sprite background;
}