using TMPro;
using UnityEngine;

public class RegisterUI : MonoBehaviour
{
    public TMP_InputField usernameField;
    public TMP_InputField passwordField;
    public RegisterManager registerManager; 

    public void OnRegisterButtonClicked()
    {
        string username = usernameField.text;
        string password = passwordField.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return;

        StartCoroutine(registerManager.Register(username, password));
    }
}