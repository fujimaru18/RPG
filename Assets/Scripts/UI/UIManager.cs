using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuBar;
    [SerializeField] private CanvasGroup returnBar;

    private bool isMenuActive;
    private bool isReturnActive;


    [SerializeField] private CanvasGroup statsMenu;
    [SerializeField] private CanvasGroup skillsMenu;
    [SerializeField] private CanvasGroup questMenu;

    [SerializeField] private Image menuToggleImage;
    [SerializeField] private Image returnToggleImage;

    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;

    public void ToggleMenu(CanvasGroup target)
    {
        SetMenuState(statsMenu, false);
        SetMenuState(skillsMenu, false);
        SetMenuState(questMenu, false);

        SetMenuState(target, true);
    }

    public void ToggleReturnMenu(CanvasGroup target)
    {
        SetReturnState(target, true);
    }

    public void ToggleMainMenu()
    {
        isMenuActive = !isMenuActive;
        SetMenuState(menuBar, isMenuActive);
        menuToggleImage.sprite = isMenuActive ? closedSprite : openSprite;

        SetMenuState(statsMenu, false);
        SetMenuState(skillsMenu, false);
        SetMenuState(questMenu, false);

        EventSystem.current.SetSelectedGameObject(null);
    }

    private void SetMenuState(CanvasGroup group, bool isActive)
    {
        Time.timeScale = isActive ? 0 : 1;
        group.alpha = isActive ? 1 : 0;
        group.interactable = isActive;
        group.blocksRaycasts = isActive;
    }

    public void ToggleReturnMenu()
    {
        isReturnActive = !isReturnActive;
        SetReturnState(returnBar, isReturnActive);
        returnToggleImage.sprite = isReturnActive ? closedSprite : openSprite;

        EventSystem.current.SetSelectedGameObject(null);
    }

    private void SetReturnState(CanvasGroup group, bool isActive)
    {
        Time.timeScale = isActive ? 0 : 1;
        group.alpha = isActive ? 1 : 0;
        group.interactable = isActive;
        group.blocksRaycasts = isActive;
    }
}
