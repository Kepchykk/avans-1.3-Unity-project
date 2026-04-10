using UnityEngine;
using UnityEngine.SceneManagement;

public class EnvironmentLoader : MonoBehaviour // laadt selecteerde environment en opent de world editor scene
{
    public void OpenWorld(int environmentId)
    {
        Debug.Log("World openen: " + environmentId);

        SelectedEnvironment.Id = environmentId;

        SceneManager.LoadScene("WorldEditorScene");
    }
}