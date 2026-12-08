using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SaveButton : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClickSave);
    }

    private void OnClickSave()
    {
        Debug.Log("[SaveButton] Clicked!");
        if (SaveLoadManager.Instance != null)
            SaveLoadManager.Instance.Save();
        else
            Debug.LogWarning("[SaveButton] SaveLoadManager.Instance là null!");
    }
}