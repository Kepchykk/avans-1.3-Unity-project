using UnityEngine;

public class ObjectPlacement : MonoBehaviour
{
    public ObjectSpawner spawner;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            spawner.SpawnObject(mousePos);
        }
    }
}
