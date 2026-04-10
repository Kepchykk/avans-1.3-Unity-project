using System.Collections.Generic;

[System.Serializable]
public class ObjectData
{
    public int id;
    public int prefabId;
    public float positionX;
    public float positionY;
}

[System.Serializable]
public class ObjectList
{
    public List<ObjectData> items;
}
