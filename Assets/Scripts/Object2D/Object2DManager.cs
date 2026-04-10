
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;

public class WorldClickManager : MonoBehaviour
{
    public GameObject[] prefabs;

    // Singleton to avoid multiple managers running Update and spawning duplicates
    public static WorldClickManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Debug.LogWarning("Duplicate WorldClickManager detected — destroying duplicate. " +
                             "Check scene for multiple instances or attached scripts that also spawn objects.");
            Destroy(this);
            return;
        }
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (ObjectSelector.SelectedPrefabId == 0) return;
            // Defensive checks if the selected prefab ID is valid before trying to spawn
            int index = ObjectSelector.SelectedPrefabId - 1;
            if (index < 0 || index >= prefabs.Length)
            {
                Debug.LogError("SelectedPrefabId out of range: " + ObjectSelector.SelectedPrefabId); // betekent dat er een prefab ID is geselecteerd die niet overeenkomt met een prefab in de array
                return;
            }

            // Converteert muis positie naar wereld coördinaten en zet z op 0 voor 2D objecten
            Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0;

            // Instantiate precies 1 object
            GameObject obj = Instantiate(prefabs[index], pos, Quaternion.identity);
            obj.name = prefabs[index].name;

            // zorgt ervoor dat de objecten altijd rechtop staan en niet worden geschaald bij het spawnen, ongeacht de prefab instellingen
            obj.transform.rotation = Quaternion.identity;
            obj.transform.localScale = new Vector3(20, 20, 1);

            var sr = obj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                // Make sure sprite is rendered in front
                sr.sortingOrder = 100;
            }

            // Start saven naar backend en keeps the instantiated object on success/failure
            StartCoroutine(SaveObject(pos, ObjectSelector.SelectedPrefabId, obj));
        }
    }

    IEnumerator SaveObject(Vector3 pos, int prefabId, GameObject instantiated)
    {
        string url = "https://localhost:7222/api/object2d";

        Object2DRequest obj = new Object2DRequest
        {
            EnvironmentId = SelectedEnvironment.Id,
            PrefabId = prefabId,
            PositionX = pos.x,
            PositionY = pos.y,
            RotationZ = 0,
            ScaleX = 1,
            ScaleY = 1,
            SortingLayer = 0
        };

        string json = JsonUtility.ToJson(obj);

        UnityWebRequest request = new UnityWebRequest(url, "POST");

        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(body);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
            Debug.Log("Object saved: " + request.downloadHandler.text);
        else
        {
            Debug.LogError(request.error);
            Debug.LogError(request.downloadHandler.text);
        }
    }
}