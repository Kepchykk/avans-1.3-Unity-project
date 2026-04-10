using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject objectPrefab;

    public void SpawnObject(Vector2 position)
    {
        Instantiate(objectPrefab, position, Quaternion.identity);
    }
}