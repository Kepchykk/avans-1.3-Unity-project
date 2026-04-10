using UnityEngine;
using UnityEngine.Networking;
using System.Collections;


public class ObjectLoader : MonoBehaviour
{
    public GameObject[] prefabs;

    void Start()
    {
        Debug.Log("Loading objects for environment: " + SelectedEnvironment.Id);
        StartCoroutine(LoadObjects());
    }

    IEnumerator LoadObjects()
    {

        string url = "https://localhost:7222/api/object2d/" + SelectedEnvironment.Id;

        UnityWebRequest request = UnityWebRequest.Get(url);

        request.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("API RESULT: " + request.downloadHandler.text);
            ObjectList list = JsonUtility.FromJson<ObjectList>(
                "{\"items\":" + request.downloadHandler.text + "}");

            foreach (var obj in list.items)
            {
                Vector3 pos = new Vector3(obj.positionX, obj.positionY, 0);

                Instantiate(prefabs[obj.prefabId - 1], pos, Quaternion.identity);
                Debug.Log("API RESULT: " + request.downloadHandler.text);
                Debug.Log("Aantal objects: " + list.items.Count);
            }
        }
        else
        {
            Debug.LogError(request.error);
        }
    }
}