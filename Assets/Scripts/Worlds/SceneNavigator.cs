using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void GoToEnvironments()
    {
        SceneManager.LoadScene("EnvironmentScene");
    }
}