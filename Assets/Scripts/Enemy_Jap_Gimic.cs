using UnityEngine;
using TMPro;
public class Enemy_Jap_Gimic : MonoBehaviour
{
    public TMP_Text tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Skill1.selected == 1 && Skill2.selected2 != 2)
        {
            tmp.text = "°æ°í! Ä§½ÄµÊ!";
        }
        else if(Skill2.selected2 == 1)
        {
            tmp.text = "°æ°í! Ä§½ÄµÊ!";
        }
        else if (Skill4.selected2 == 1)
        {
            tmp.text = "°æ°í! Ä§½ÄµÊ!";
        }
        else if (Skill3.selected == 1)
        {
            tmp.text = "°æ°í! Ä§½ÄµÊ!";
        }
    }
}
