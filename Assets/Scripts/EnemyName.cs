using UnityEngine;
using TMPro;
public class EnemyName : MonoBehaviour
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
            tmp.text = "뒤틀린 황천의 언매 시험지";
        }
        else if (Encounter.type == 2)
        {
            tmp.text = "뒤틀린 황천의 물리 시험지";
        }
        else if (Encounter.type == 3)
        {
            tmp.text = "뒤틀린 황천의 수학 시험지";
        }
    }
}
