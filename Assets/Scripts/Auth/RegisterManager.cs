using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class RegisterManager : MonoBehaviour
{
    string registerUrl = "https://localhost:7222/account/register";

    public IEnumerator Register(string username, string password)
    {
        RegisterRequest register = new RegisterRequest
        {
            email = username,
            password = password
        };

        string json = JsonUtility.ToJson(register);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(registerUrl, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Registratie gelukt!");
            // Gaat terug naar de login scene
            SceneManager.LoadScene("LoginScene");
        }
        else
        {
            Debug.LogError("Registratie mislukt: " + request.error);
            Debug.LogError(request.downloadHandler.text);
        }
    }
}