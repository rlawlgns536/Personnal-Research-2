using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class Buy2 : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void OnButtonClicked()
    {
        if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 0 && GoldSystem.gold >= StoreManager.price_stonesword)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_stonesword;
            PlayerItem.stonesword = true;
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 1 && GoldSystem.gold >= StoreManager.price_swordofidea)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_swordofidea;
            PlayerItem.swordofidea = true;
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 2 && GoldSystem.gold >= StoreManager.price_ironarmor)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_ironarmor;
            PlayerItem.ironarmor = true;
        }
    }
}
