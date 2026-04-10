using TMPro;
using UnityEngine;

public class LoginUI : MonoBehaviour // verbindt inputvelden met AuthManager
{
    public TMP_InputField emailField;
    public TMP_InputField passwordField;

    public AuthManager authManager;

    public void Login()
    {
        StartCoroutine(
            authManager.Login(
                emailField.text,
                passwordField.text
            )
        );
    }
}