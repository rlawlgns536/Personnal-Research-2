using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class Buy3 : MonoBehaviour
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
        if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 0 && GoldSystem.gold >= StoreManager.price_iron_shortsword)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_iron_shortsword;
            PlayerItem.iron_shortsword = true;
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 1 && GoldSystem.gold >= StoreManager.price_featherarmor)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_featherarmor;
            PlayerItem.featherarmor = true;
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 2 && GoldSystem.gold >= StoreManager.price_armorofidea)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_armorofidea;
            PlayerItem.armorofidea = true;
        }
    }
}
