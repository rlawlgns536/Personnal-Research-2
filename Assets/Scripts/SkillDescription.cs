using UnityEngine;
using TMPro;
public class SkillDescription : MonoBehaviour
{
    public TMP_Text tmp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Skill1.selected == 1)
        {
            tmp.text = "공격력 + 10%";
        }
        else if (Skill2.selected2 == 1)
        {
            tmp.text = "상대 기믹 1턴 무시";
        }
        else if (Skill3.selected == 1)
        {
            tmp.text = "2턴동안 데미지 2배";
        }
        else if (Skill4.selected2 == 1)
        {
            tmp.text = "알수 없다";
        }
        else
        {
            tmp.text = "";
        }

    }
}
