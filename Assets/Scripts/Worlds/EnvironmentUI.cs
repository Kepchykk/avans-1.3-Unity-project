using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class EnvironmentUI : MonoBehaviour
{
    public TMP_InputField worldNameInput;
    public TMP_Text worldListText;
    public Transform content;
    public GameObject worldButtonTemplate;

    private List<Environment2D> loadedWorlds = new List<Environment2D>();


    string url = "https://localhost:7222/api/environment2d";

    void Start()
    {
        LoadWorlds();
    }

    // world creeaten
    public void CreateWorld()
    {
        StartCoroutine(CreateWorldCoroutine());
    }

    IEnumerator CreateWorldCoroutine()
    {
        Debug.Log("Aantal geladen werelden: " + loadedWorlds.Count);
  
        string name = worldNameInput.text;
        // naam tussen 1 en 25 karakters
        if (name.Length < 1 || name.Length > 25)
        {
            Debug.LogError("Naam moet tussen 1 en 25 karakters zijn.");
            yield break;
        }

        // naam mag niet al bestaan
        foreach (Environment2D existing in loadedWorlds)
        {
            Debug.Log("Bestaande wereld: " + existing.name);
            if (existing.name == name)
            {
                Debug.LogError("Je hebt al een wereld met deze naam.");
                yield break;
            }
        }

        //maximaal 5 werelden
        if (loadedWorlds.Count >= 5)
        {
            Debug.LogError("Je mag niet meer dan 5 werelden hebben.");
            yield break;
        }

            CreateEnvironmentRequest world = new CreateEnvironmentRequest
        {
            Name = worldNameInput.text,
            MaxHeight = 50,
            MaxLength = 50
        };

        string json = JsonUtility.ToJson(world);
        Debug.Log("JSON SEND: " + json);

        UnityWebRequest request = new UnityWebRequest(url, "POST");

        byte[] body = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(body);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("World created");
            LoadWorlds();
        }
        else
        {
            Debug.LogError(request.error);
            Debug.LogError(request.downloadHandler.text);
            Debug.LogError("ERROR: " + request.downloadHandler.text);
        }
    }

    // loading environmentssss
    public void LoadWorlds()
    {
        StartCoroutine(GetWorlds());
    }

    IEnumerator GetWorlds()
    {   
        UnityWebRequest request = UnityWebRequest.Get(url);

        request.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;

            Debug.Log("RAW JSON: " + json);

            EnvironmentList list = JsonUtility.FromJson<EnvironmentList>(
                "{\"items\":" + json + "}");



            Debug.Log("List items count: " + list.items.Count);
            loadedWorlds = list.items; // sla de geladen werelden op in de lijst
            Debug.Log("loadedWorlds count na toewijzing: " + loadedWorlds.Count); // ← en dit


            // Verwijdert oude knoppen eerst
            foreach (Transform child in content)
            {
                if (child.gameObject != worldButtonTemplate)
                    Destroy(child.gameObject);
            }

            foreach (Environment2D env in list.items)
            {
                CreateEnvironmentButton(env);
            }
            // Force rebuild layout so instantiated buttons are positioned correctly
            if (content is RectTransform rt)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            }
        }
        else
        {
            Debug.LogError(request.error);
        }
    }

    void CreateEnvironmentButton(Environment2D env)
    {
        GameObject btn = Instantiate(worldButtonTemplate, content);

        btn.SetActive(true); // zorgt dat de button zichtbaar is (omdat het een template is die standaard inactief is)

        TextMeshProUGUI text = btn.GetComponentInChildren<TextMeshProUGUI>();
        text.text = env.name;

        Button button = btn.GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            Debug.Log("Gekozen world: " + env.id);
            SelectedEnvironment.Id = env.id;
            FindFirstObjectByType<EnvironmentLoader>().OpenWorld(env.id);
        });
    }
    
    public void DeleteCurrentWorld()
    {
        StartCoroutine(DeleteWorldWithObjects());
    }

    IEnumerator DeleteWorldWithObjects()
    {

        int worldId = SelectedEnvironment.Id;

        //haalt alle objecten op
        string getUrl = "https://localhost:7222/api/object2d/" + worldId;

        UnityWebRequest getRequest = UnityWebRequest.Get(getUrl);
        getRequest.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);
        Debug.Log("OBJECT JSON: " + getRequest.downloadHandler.text);
        yield return getRequest.SendWebRequest();

        if (getRequest.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Fout bij ophalen objects");
            yield break;
        }
        ObjectList list = JsonUtility.FromJson<ObjectList>(
        "{\"items\":" + getRequest.downloadHandler.text + "}");

        //verwijdert elk object
        foreach (var obj in list.items)
        {
            string deleteObjUrl = "https://localhost:7222/api/object2d/" + obj.id;

            UnityWebRequest deleteObj = UnityWebRequest.Delete(deleteObjUrl);
            deleteObj.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);


            yield return deleteObj.SendWebRequest();

            if (deleteObj.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Fout bij verwijderen object: " + obj.id);
            }
            else
            {
                Debug.Log("Object verwijderd: " + obj.id);
            }
        }

        //verwijdert world
        string deleteWorldUrl = "https://localhost:7222/api/environment2d/" + worldId;

        UnityWebRequest deleteWorld = UnityWebRequest.Delete(deleteWorldUrl);
        deleteWorld.SetRequestHeader("Authorization", "Bearer " + TokenStorage.Token);

        yield return deleteWorld.SendWebRequest();

        if (deleteWorld.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("World verwijderd");

            SceneManager.LoadScene("EnvironmentScene");
        }
        else
        {
            Debug.LogError(deleteWorld.downloadHandler.text);
        }
    }
}

// models
[System.Serializable]
public class Environment2D
{
    public int id;
    public string name;
}

[System.Serializable]
public class EnvironmentList
{
    public List<Environment2D> items;
}