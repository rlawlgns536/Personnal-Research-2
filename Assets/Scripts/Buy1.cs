using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class Buy1 : MonoBehaviour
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
        if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 0 && GoldSystem.gold >= StoreManager.price_woodensword)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_woodensword;
            PlayerItem.woodensword = true;
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 1 && GoldSystem.gold >= StoreManager.price_iron_sword)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_iron_sword;
            PlayerItem.iron_sword = true;
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 2 && GoldSystem.gold >= StoreManager.price_containgironcloths)
        {
            GoldSystem.gold = GoldSystem.gold - StoreManager.price_containgironcloths;
            PlayerItem.containgironcloths = true;
        }
    }
}
