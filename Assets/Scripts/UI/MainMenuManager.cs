using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private string gameScene = "RPG";
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button quitButton;

    private bool loadOnStart = false;

    private void Start()
    {
        continueButton.interactable = HasSaveFile();

        newGameButton.onClick.AddListener(OnNewGame);
        continueButton.onClick.AddListener(OnContinue);
        quitButton.onClick.AddListener(OnQuit);
    }

    private void OnNewGame()
    {
        loadOnStart = false;
        SceneManager.LoadScene(gameScene);
    }

    private void OnContinue()
    {
        loadOnStart = true;
        SceneManager.LoadScene(gameScene);
        SceneManager.sceneLoaded += LoadAfterScene;
    }

    private void LoadAfterScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Bootstrap" && loadOnStart)
        {
            if (SaveLoadManager.Instance != null)
            {
                SaveLoadManager.Instance.Load();
                loadOnStart = false;
                SceneManager.sceneLoaded -= LoadAfterScene;
            }
        }
    }

    private void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private bool HasSaveFile()
    {
        return File.Exists(@"C:\Users\LENOVO\Downloads\RPG\Save\save.json");
    }
}