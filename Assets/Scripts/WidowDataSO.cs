using UnityEngine;

[CreateAssetMenu(fileName = "WindowData",
menuName = "SO/WindowData")]
public class WindowDataSO : ScriptableObject
{
    public string windowName;
    public int value;
}