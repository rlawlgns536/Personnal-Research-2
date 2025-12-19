using UnityEngine;
using TMPro;
public class StoreItemName3 : MonoBehaviour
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
            tmp.text = "Ã¶ ´Ü°Ë";
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 1)
        {
            tmp.text = "°¡Á× °©¿Ê";
        }
        else if (Mathf.Abs(ItemMove.nextnum - ItemMove.previousnum) % 3 == 2)
        {
            tmp.text = "°³³äÀÇ °©¿Ê";
        }
    }
}
