using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private string menuScene = "MainMenu";

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClickReturnToMenu);
    }

    private void OnClickReturnToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(menuScene);
    }
}