using UnityEngine;
using TMPro;

public class EnemyHp : MonoBehaviour
{
    public TMP_Text tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Encounter.type == 1)
        {
            tmp.text = Enemy_Jap.enemy_hp.ToString();
        }
        else if (Encounter.type == 2)
        {
            tmp.text = Enemy_middleboss.enemy_hp.ToString();
        }
        else if (Encounter.type == 3)
        {
            tmp.text = Enemy_Finalboss.enemy_hp.ToString();
        }
    }
}
