using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public DialogueManager dialogueManager;
    public DialogueHistoryTracker dialogueHistoryTracker;
    public LocationHistoryTracker locationHistoryTracker;
    public QuestManager questManager;

    [Header("Persistent Objects")]
    public GameObject[] persistentObjects;

    private void Awake()
    {
        if (Instance != null)
        {
            CleanUpAndDestroy();
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            MarkPersistentObjects();
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
            DestroyAll();
    }

    private void DestroyAll()
    {
        foreach (GameObject obj in persistentObjects)
            if (obj != null) Destroy(obj);

        Instance = null;
        Destroy(gameObject);
    }

    private void MarkPersistentObjects()
    {
        foreach (GameObject obj in persistentObjects)
            if (obj != null)
                DontDestroyOnLoad(obj);
    }

    private void CleanUpAndDestroy()
    {
        foreach (GameObject obj in persistentObjects)
            if (obj != null) Destroy(obj);
        Destroy(gameObject);
    }
}