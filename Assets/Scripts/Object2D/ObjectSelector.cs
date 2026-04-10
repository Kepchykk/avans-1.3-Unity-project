using UnityEngine;

public class ObjectSelector : MonoBehaviour
{
    public static int SelectedPrefabId;

    public void SelectObject(int id)
    {
        SelectedPrefabId = id;
        Debug.Log("Selected object: " + id);
    }
}