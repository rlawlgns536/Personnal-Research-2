using UnityEngine;
using TMPro;
public class HP_Player : MonoBehaviour
{
    public TMP_Text tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tmp.text = Player.hp_total.ToString();
    }
}
