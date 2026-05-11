using UnityEngine;

[System.Serializable]
public class WindowData
{
    public string WindowName;
    public GameObject WindowObject;

    public WindowData(string name, GameObject obj)
    {
        WindowName = name;
        WindowObject = obj;
    }
}