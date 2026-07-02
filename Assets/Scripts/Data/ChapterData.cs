using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChapterData", menuName = "Game/Chapter Data")]
public class ChapterData : ScriptableObject
{
    public string chapterName;
    public int chapterIndex;
    public bool isTutorial;
    public Sprite thumbnail;
    public StageData[] stages;
}