using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    string loginUrl = "https://localhost:7222/account/login";

    public IEnumerator Login(string email, string password)
    {
        LoginRequest login = new LoginRequest
        {
            email = email,
            password = password
        };

        string json = JsonUtility.ToJson(login);

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(loginUrl, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Login success");

            var response = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text);

            TokenStorage.Token = response.accessToken;

            Debug.Log("Token opgeslagen: " + TokenStorage.Token);

            SceneManager.LoadScene("EnvironmentScene");
        }
        else
        {
            Debug.LogError("Login failed: " + request.error);
            Debug.LogError(request.downloadHandler.text);
        }
    }
}
