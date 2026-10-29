using UnityEngine;

[System.Serializable]
public struct FileContent
{
    [TextArea(3,5)]
    public string textData;

    public Sprite image;
}
