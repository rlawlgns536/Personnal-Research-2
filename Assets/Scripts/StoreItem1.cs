using UnityEngine;
using TMPro;
public class StoreItem1 : MonoBehaviour
{
    public TMP_Text tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 0)
        {
            tmp.text = StoreManager.price_woodensword.ToString();
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 1)
        {
            tmp.text = StoreManager.price_iron_sword.ToString();
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 2)
        {
            tmp.text = StoreManager.price_containgironcloths.ToString();
        }
    }
}
