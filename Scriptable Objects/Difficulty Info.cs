using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Difficulty Info", fileName = "Difficulty ")]
public class DifficultyInfo : ScriptableObject
{
    public string title;
    [TextArea(10, 20)] public string shortDescription;
    [TextArea(10, 20)] public string description;
    public Sprite avatar;

    [Space]

    public float hpModifier;

    public static DifficultyInfo CurrentDifficulty = null;
}