using UnityEngine;
using UnityEngine.EventSystems;

public class ShopTabButtons : MonoBehaviour, IPointerClickHandler
{
    public enum ShopTab { Items, Weapons, Armour }
    public ShopTab shopTab;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (ShopKeeper.currentShopKeeper == null) return;

        switch (shopTab)
        {
            case ShopTab.Items: ShopKeeper.currentShopKeeper.OpenItemShop(); break;
            case ShopTab.Weapons: ShopKeeper.currentShopKeeper.OpenWeaponShop(); break;
            case ShopTab.Armour: ShopKeeper.currentShopKeeper.OpenArmourShop(); break;
        }
    }

    // Giữ lại các hàm cũ phòng khi cần dùng onClick
    public void OnClickItems() => ShopKeeper.currentShopKeeper?.OpenItemShop();
    public void OnClickWeapons() => ShopKeeper.currentShopKeeper?.OpenWeaponShop();
    public void OnClickArmour() => ShopKeeper.currentShopKeeper?.OpenArmourShop();
}