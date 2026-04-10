using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public class AuthManager : MonoBehaviour
{
    public string baseUrl = "https://localhost:7222";

    public IEnumerator Login(string email, string password)
    {
        LoginRequest data = new LoginRequest
        {
            email = email,
            password = password
        };

        string json = JsonUtility.ToJson(data);

        UnityWebRequest request = new UnityWebRequest(
            baseUrl + "/account/login",
            "POST"
        );

        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(body);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            LoginResponse response =
                JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text);

            TokenStorage.Token = response.accessToken;

            Debug.Log("Login success");
        }
        else
        {
            Debug.LogError(request.error);
        }
    }
}