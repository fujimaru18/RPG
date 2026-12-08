using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class ShopKeeper : MonoBehaviour
{
    public static ShopKeeper currentShopKeeper;
    public Animator anim;
    public CanvasGroup shopCanvasGroup;
    public ShopManager shopManager;
    [SerializeField] private List<ShopItems> shopItems;
    [SerializeField] private List<ShopItems> shopWeapons;
    [SerializeField] private List<ShopItems> shopArmour;
    [SerializeField] private Camera shopkeeperCam;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 0, -1);

    public static event Action<ShopManager, bool> OnShopStateChanged;
    private bool playerInRange;
    private bool isShopOpen;

    private const string ShopCanvasName = "ShopCanvas";
    private const string ShopManagerName = "ShopCanvas";
    private const string ShopkeeperCamName = "ShopKeeperCamera";

    void Start()
    {
        TryFindBootstrapReferences();

        if (shopCanvasGroup == null || shopManager == null || shopkeeperCam == null)
            SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Bootstrap")
        {
            TryFindBootstrapReferences();

            if (shopCanvasGroup != null && shopManager != null && shopkeeperCam != null)
                SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void TryFindBootstrapReferences()
    {
        if (shopCanvasGroup == null)
        {
            GameObject go = GameObject.Find(ShopCanvasName);
            if (go != null) shopCanvasGroup = go.GetComponent<CanvasGroup>();
            else Debug.LogWarning($"[ShopKeeper] Không tìm thấy '{ShopCanvasName}'");
        }

        if (shopManager == null)
        {
            GameObject go = GameObject.Find(ShopManagerName);
            if (go != null) shopManager = go.GetComponent<ShopManager>();
            else Debug.LogWarning($"[ShopKeeper] Không tìm thấy '{ShopManagerName}'");
        }

        if (shopkeeperCam == null)
        {
            GameObject go = GameObject.Find(ShopkeeperCamName);
            if (go != null) shopkeeperCam = go.GetComponent<Camera>();
            else Debug.LogWarning($"[ShopKeeper] Không tìm thấy '{ShopkeeperCamName}'");
        }
    }
    void Update()
    {
        if (!playerInRange) return;
        if (Input.GetButtonDown("Interact") && !isShopOpen)
        {
            OpenShop();
        }
        if (Input.GetButtonDown("Cancel") && isShopOpen)
        {
            CloseShop();
        }
    }

    void OpenShop()
    {
        Time.timeScale = 0;
        isShopOpen = true;
        currentShopKeeper = this;
        OnShopStateChanged?.Invoke(shopManager, true);
        shopCanvasGroup.alpha = 1;
        shopCanvasGroup.blocksRaycasts = true;
        shopCanvasGroup.interactable = true;

        shopkeeperCam.transform.position = transform.position + cameraOffset;
        shopkeeperCam.gameObject.SetActive(true);

        OpenItemShop();
    }
    void CloseShop()
    {
        Time.timeScale = 1;
        isShopOpen = false;
        currentShopKeeper = null;
        OnShopStateChanged?.Invoke(shopManager, false);
        shopCanvasGroup.alpha = 0;
        shopCanvasGroup.blocksRaycasts = false;
        shopCanvasGroup.interactable = false;

        shopkeeperCam.gameObject.SetActive(false);
    }

    public void OpenItemShop()
    {
        shopManager.PopulateShopItems(shopItems);
    }
    public void OpenWeaponShop()
    {
        shopManager.PopulateShopItems(shopWeapons);
    }
    public void OpenArmourShop()
    {
        shopManager.PopulateShopItems(shopArmour);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", true);
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerInRange", false);
            playerInRange = false;
        }
    }
}