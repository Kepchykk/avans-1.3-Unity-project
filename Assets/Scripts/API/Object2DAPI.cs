

using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class Object2DAPI : MonoBehaviour
{
    string apiUrl = "https://localhost:5001/api/object2d";

    public IEnumerator GetObjects()
    {
        UnityWebRequest request = UnityWebRequest.Get(apiUrl);

        string token = TokenStorage.Token;
        request.SetRequestHeader("Authorization", "Bearer " + token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log(request.downloadHandler.text);
        }
        else
        {
            Debug.LogError(request.error);
        }
    }
}