using UnityEngine;
using TMPro;
public class StoreItem2 : MonoBehaviour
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
            tmp.text = StoreManager.price_stonesword.ToString();
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 1)
        {
            tmp.text = StoreManager.price_swordofidea.ToString();
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 2)
        {
            tmp.text = StoreManager.price_ironarmor.ToString();
        }
    }
}
