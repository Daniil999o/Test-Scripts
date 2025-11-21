using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Level Info", fileName = "Level ")]
public class LevelInfo : ScriptableObject
{
    public int id;
    public string title;
    [TextArea(10, 20)] public string description;
    public Sprite avatar;

    [Space]

    public int salary;

    public static LevelInfo CurrentLevelInfo = null;
}