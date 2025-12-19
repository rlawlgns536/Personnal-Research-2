using UnityEngine;
using TMPro;
public class AnswerDecisionSystem : MonoBehaviour
{
    public TMP_Text tmp; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Button_Target.target == true)
        {
            tmp.text = "정답!";
        }
        else if (Button_Target.target == false)
        {
            tmp.text = "오답";
        }
        else if(Attack.tex == 1)
        {
            tmp.text = "";
        }
    }
}
