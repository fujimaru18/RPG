using UnityEngine;

public class Player_ChangeEquipment : MonoBehaviour
{
    public Player_Combat combat;
    public Player_Bow bow;
    public bool usingBow = false;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("ChangeEquipment"))
        {
            combat.anim.CrossFade("Idle", 0.1f);
            SwitchEquipment();
        }
    }
    private void SwitchEquipment()
    {
        usingBow = !usingBow;
        if (usingBow == true)
        {
            combat.enabled = false;
            bow.enabled = true;
        }
        else
        {
            combat.enabled = true;
            bow.enabled = false;
        }
    }
}